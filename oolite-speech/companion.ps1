<#
  Elite speech companion for Oolite - first working build, 24 Dec 2026.
  Reads live game state from Oolite's own debug console (TCP 127.0.0.1:8563)
  and speaks it through Tolk, falling back to the Windows voice, falling back
  to plain text. It never writes to the game.

  Keys: F9 status, F10 market, F11 scanner, F12 nav. Ctrl+C quits.

  Switches:
    -Probe status|market|scanner   send one probe, speak the answer, exit
    -TimeoutSeconds N              how long -Probe waits for Oolite (default 40)
    -NoSpeech                      print instead of speak
#>
param(
    [ValidateSet('status', 'market', 'scanner', 'nav')][string]$Probe,
    [int]$TimeoutSeconds = 40,
    [switch]$NoSpeech
)

$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
if (-not $here) { $here = Split-Path -Parent $MyInvocation.MyCommand.Path }

# ---------------------------------------------------------------- speech ----
$script:speaker = 'none'
$script:sapi = $null

function Initialize-Speech {
    if ($NoSpeech) { $script:speaker = 'none'; return }
    $dll = Join-Path $here 'Tolk.dll'
    if (Test-Path $dll) {
        try {
            $sig = @'
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern void Tolk_Load();
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern bool Tolk_IsLoaded();
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public static extern void Tolk_Output(string str, bool interrupt);
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public static extern void Tolk_TrySAPI(bool trySAPI);
'@
            Add-Type -Namespace TolkNative -Name Api -MemberDefinition $sig
            [TolkNative.Api]::Tolk_Load()
            if ([TolkNative.Api]::Tolk_IsLoaded()) {
                [TolkNative.Api]::Tolk_TrySAPI($true)
                $script:speaker = 'tolk'
                return
            }
        } catch {
            Write-Host "Tolk.dll found but would not load: $($_.Exception.Message)"
        }
    }
    try {
        Add-Type -AssemblyName System.Speech
        $script:sapi = New-Object System.Speech.Synthesis.SpeechSynthesizer
        $script:speaker = 'sapi'
        return
    } catch { }
    $script:speaker = 'none'
}

function Say([string]$text) {
    if (-not $text) { return }
    Write-Host "SPEAK> $text"
    switch ($script:speaker) {
        'tolk' { [TolkNative.Api]::Tolk_Output($text, $true) }
        'sapi' { $script:sapi.SpeakAsyncCancelAll(); $script:sapi.SpeakAsync($text) | Out-Null }
    }
}

# ------------------------------------------------------------- protocol -----
# 4-byte big-endian length, then an XML property list whose root dictionary
# has "packet type". Framing per Oolite's OODebugTCPConsoleProtocol.h.

function Xml-Escape([string]$s) {
    if ($null -eq $s) { return '' }
    $s.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;').Replace('"', '&quot;')
}

function Send-Packet($stream, [hashtable]$dict) {
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.Append('<?xml version="1.0" encoding="UTF-8"?>')
    [void]$sb.Append('<!DOCTYPE plist PUBLIC "-//Apple Computer//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">')
    [void]$sb.Append('<plist version="1.0"><dict>')
    foreach ($k in $dict.Keys) {
        [void]$sb.Append('<key>' + (Xml-Escape $k) + '</key><string>' + (Xml-Escape ([string]$dict[$k])) + '</string>')
    }
    [void]$sb.Append('</dict></plist>')
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($sb.ToString())
    $len = [BitConverter]::GetBytes([uint32]$bytes.Length)
    [Array]::Reverse($len)
    $stream.Write($len, 0, 4)
    $stream.Write($bytes, 0, $bytes.Length)
    $stream.Flush()
}

function Read-Exact($stream, [int]$n) {
    $buf = New-Object byte[] $n
    $got = 0
    while ($got -lt $n) {
        $r = $stream.Read($buf, $got, $n - $got)
        if ($r -le 0) { return $null }
        $got += $r
    }
    return $buf
}

function Read-Packet($stream) {
    $hdr = Read-Exact $stream 4
    if (-not $hdr) { return $null }
    [Array]::Reverse($hdr)
    $len = [BitConverter]::ToUInt32($hdr, 0)
    if ($len -le 0 -or $len -gt 4194304) { return $null }
    $body = Read-Exact $stream ([int]$len)
    if (-not $body) { return $null }
    return [System.Text.Encoding]::UTF8.GetString($body)
}

function Parse-Packet([string]$text) {
    $h = @{}
    try {
        $doc = New-Object System.Xml.XmlDocument
        $doc.LoadXml($text)
        $dict = $doc.DocumentElement.SelectSingleNode('dict')
        if (-not $dict) { return $h }
        foreach ($node in $dict.ChildNodes) {
            if ($node.NodeType -eq 'Element' -and $node.Name -eq 'key') {
                $v = $node.NextSibling
                while ($v -and $v.NodeType -ne 'Element') { $v = $v.NextSibling }
                if ($v) { $h[$node.InnerText] = $v.InnerText }
            }
        }
    } catch {
        Write-Host "Could not read a packet: $($_.Exception.Message)"
    }
    return $h
}

# ---------------------------------------------------------------- probes ----
# Every field is read inside its own try/catch, so one missing property costs
# one number, not the whole sentence.

$statusJs = @'
(function(){var o={};function g(k,f){try{o[k]=f()}catch(e){o[k]="ERR"}}
g("system",function(){return system.name});
g("credits",function(){return player.credits});
g("fuel",function(){return player.ship.fuel});
g("used",function(){return player.ship.cargoSpaceUsed});
g("cap",function(){return player.ship.cargoSpaceCapacity});
g("missiles",function(){return player.ship.missiles.length});
g("docked",function(){return player.ship.docked});
g("station",function(){return player.ship.dockedStation?player.ship.dockedStation.name:""});
g("fwd",function(){return player.ship.forwardShield});
g("aft",function(){return player.ship.aftShield});
g("legal",function(){return player.legalStatus});
g("hostiles",function(){return player.alertHostiles});
g("rank",function(){return player.rank});
g("score",function(){return player.score});
g("bounty",function(){return player.bounty});
g("cargo",function(){return player.ship.manifest.list.map(function(e){
return {n:(e.displayName||e.commodity||""),q:(e.quantity||0),u:(e.unit==="kg"?1:0)}})});
return JSON.stringify(o)})()
'@

$marketJs = @'
(function(){var m=system.mainStation?system.mainStation.market:null;
if(!m){return JSON.stringify({station:"",items:[]})}
var rows=Object.keys(m).map(function(k){var x=m[k];var nm=k;try{nm=expandDescription("[commodity-name "+k+"]")}catch(e){}
return {k:k,n:nm,p:x.price,q:x.quantity,u:(x.quantity_unit||"0"),s:(x.sort_order||0)}});
rows.sort(function(a,b){return a.s-b.s});
return JSON.stringify({station:(player.ship.docked?player.ship.dockedStation.name:""),items:rows})})()
'@

$navJs = @'
(function(){var g=galaxyNumber,cur=system.ID,INF=1e9,n=256,d=[],prev=[],vis=[],i;
for(i=0;i<n;i++){d.push(INF);prev.push(-1);vis.push(false)}
d[cur]=0;
for(var it=0;it<n;it++){var u=-1,best=INF;
for(i=0;i<n;i++){if(!vis[i]&&d[i]<best){best=d[i];u=i}}
if(u<0){break}
vis[u]=true;
var iu=System.infoForSystem(g,u);
for(var v=0;v<n;v++){if(vis[v]){continue}
var dd=99;try{dd=iu.distanceToSystem(System.infoForSystem(g,v))}catch(e){}
if(dd<=7&&d[u]+dd<d[v]){d[v]=d[u]+dd;prev[v]=u}}}
var out=[];
for(i=0;i<n;i++){if(i===cur||d[i]>=INF){continue}
var jumps=0,x=i;while(x!==cur&&x>=0&&jumps<40){x=prev[x];jumps++}
out.push({n:System.infoForSystem(g,i).name,j:jumps,ly:Math.round(d[i]*10)/10})}
out.sort(function(a,b){return a.j-b.j||a.ly-b.ly});
return JSON.stringify({here:system.name,list:out})})()
'@

$scannerJs = @'
(function(){var h=0,hb=0,t=0,near=null,nd=1e9;
try{system.allShips.forEach(function(s){var r="";try{r=s.primaryRole}catch(e){}
if(r==="player"){return}
try{if(s.isStation){return}}catch(e){}
t++;
var d=-1;try{d=s.position.distanceTo(player.ship.position)}catch(e){}
if(d>=0&&d<nd){nd=d;near={r:r,b:(s.bounty||0)}}
if(s.hasHostileTarget){h++}
if((s.bounty||0)>0){hb++}})}catch(e){}
var e=0,me=0;try{e=player.ship.energy;me=player.ship.maxEnergy}catch(x){}
return JSON.stringify({hostiles:h,bounties:hb,ships:t,energy:Math.round(e),maxEnergy:Math.round(me),
near:(near?near.r:""),nearKm:(near?Math.round(nd/100)/10:0),nearBounty:(near?near.b:0)})})()
'@

# ------------------------------------------------------------- sentences ----

$commodityNames = @{
    'food' = 'Food'; 'textiles' = 'Textiles'; 'radioactives' = 'Radioactives'
    'slaves' = 'Slaves'; 'liquor_wines' = 'Liquor and wines'; 'luxuries' = 'Luxuries'
    'narcotics' = 'Narcotics'; 'computers' = 'Computers'; 'machinery' = 'Machinery'
    'alloys' = 'Alloys'; 'firearms' = 'Firearms'; 'furs' = 'Furs'
    'minerals' = 'Minerals'; 'gold' = 'Gold'; 'platinum' = 'Platinum'
    'gem_stones' = 'Gem stones'; 'alien_items' = 'Alien items'
}
$units = @{ '0' = 'tonnes'; '1' = 'kilos'; '2' = 'grams' }

function Commodity-Name([string]$key, [string]$fallback) {
    if ($commodityNames.ContainsKey($key)) { return $commodityNames[$key] }
    if ($fallback -and $fallback -notmatch '^\[') { return $fallback }
    return ($key -replace '_', ' ')
}

function Status-Sentence([string]$json) {
    $s = $json | ConvertFrom-Json
    if ($s.docked) { $where = "Docked at $($s.station) in $($s.system)" }
    else { $where = "In space in $($s.system)" }
    $parts = @($where + '.')
    if ($s.credits -ne 'ERR') { $parts += "$($s.credits) credits." }
    if ($s.fuel -ne 'ERR') {
        if ([double]$s.fuel -ge 7) { $parts += 'Fuel full, 7 light years.' }
        else { $parts += "Fuel $($s.fuel) light years." }
    }
    if ($s.used -ne 'ERR') {
        if ([double]$s.used -eq 0) { $parts += "Hold empty, $($s.cap) tonnes free." }
        elseif ($s.cargo -and @($s.cargo).Count -gt 0) {
            $items = @()
            foreach ($c in $s.cargo) {
                if ([double]$c.q -gt 0) {
                    $unitWord = ''
                    if ($c.u -eq 1) { $unitWord = ' kilos of' }
                    $items += "$($c.q)$unitWord $($c.n)"
                }
            }
            if ($items.Count -gt 0) { $parts += "Carrying $($items -join ', '), $($s.used) of $($s.cap) tonnes." }
            else { $parts += "Carrying $($s.used) of $($s.cap) tonnes." }
        }
        else { $parts += "Carrying $($s.used) of $($s.cap) tonnes." }
    }
    if ($s.missiles -ne 'ERR') { $parts += "$($s.missiles) missiles." }
    if ($s.fwd -ne 'ERR') { $parts += "Shields $($s.fwd) front, $($s.aft) aft." }
    if ($s.legal -ne 'ERR' -and $s.legal -ne 'Clean') { $parts += "Legal status $($s.legal)." }
    if ($s.hostiles -eq $true) { $parts += 'Hostiles on the scanner.' }
    if ($s.rank -and $s.rank -ne 'ERR') { $parts += "Rank $($s.rank), score $($s.score)." }
    if ($s.bounty -and $s.bounty -ne 'ERR' -and [double]$s.bounty -gt 0) { $parts += "Bounty $($s.bounty) credits." }
    return ($parts -join ' ')
}

function Market-Sentence([string]$json) {
    $s = $json | ConvertFrom-Json
    if (-not $s.items -or $s.items.Count -eq 0) { return 'No station market here.' }
    $out = "Market at $($s.station)."
    foreach ($it in $s.items) {
        $name = Commodity-Name $it.k $it.n
        $price = [math]::Round([double]$it.p / 10, 1)
        $unit = $units[[string]$it.u]
        if (-not $unit) { $unit = 'tonnes' }
        $out += " $name, $price credits, $($it.q) $unit in stock."
    }
    return $out
}

function Scanner-Sentence([string]$json) {
    $s = $json | ConvertFrom-Json
    $parts = @()
    if ([int]$s.hostiles -gt 0) { $parts += "Contact. $($s.hostiles) hostile, $($s.ships) ships in range." }
    elseif ([int]$s.ships -gt 0) {
        if ([int]$s.bounties -gt 0) { $parts += "$($s.ships) ships in range, $($s.bounties) with bounties." }
        else { $parts += "$($s.ships) ships in range, none hostile." }
    }
    else { $parts += 'Scanner clear.' }
    if ($s.near) {
        $bounty = ''
        if ([double]$s.nearBounty -gt 0) { $bounty = ", bounty $($s.nearBounty) credits" }
        $parts += "Nearest is a $($s.near) at $($s.nearKm) kilometres$bounty."
    }
    if ([double]$s.maxEnergy -gt 0) { $parts += "Energy $($s.energy) of $($s.maxEnergy)." }
    return ($parts -join ' ')
}

function Nav-Sentence([string]$json) {
    $s = $json | ConvertFrom-Json
    $list = @($s.list)
    if ($list.Count -eq 0) {
        $script:navHere = $s.here
        $script:navIndex = -1
        return "Nothing within reach of $($s.here)."
    }
    if ($script:navHere -ne $s.here) { $script:navHere = $s.here; $script:navIndex = -1 }
    $script:navIndex++
    $wrapped = $false
    if ($script:navIndex -ge $list.Count) { $script:navIndex = 0; $wrapped = $true }
    $x = $list[$script:navIndex]
    $jumpWord = if ([int]$x.j -eq 1) { '1 jump' } else { "$($x.j) jumps" }
    $tail = ''
    if ($wrapped) { $tail = ' Back at the start.' }
    return "$($x.n), $jumpWord, $($x.ly) light years. $($script:navIndex + 1) of $($list.Count).$tail"
}

function Sentence-For([string]$kind, [string]$json) {
    switch ($kind) {
        'status' { return Status-Sentence $json }
        'market' { return Market-Sentence $json }
        'scanner' { return Scanner-Sentence $json }
        'nav' { return Nav-Sentence $json }
    }
}

function Probe-Js([string]$kind) {
    switch ($kind) {
        'status' { return $statusJs }
        'market' { return $marketJs }
        'scanner' { return $scannerJs }
        'nav' { return $navJs }
    }
}

# ------------------------------------------------------------------ main ----

Initialize-Speech
switch ($script:speaker) {
    'tolk' { Write-Host 'Speech: Tolk.' }
    'sapi' { Write-Host 'Speech: Windows voice (SAPI).' }
    'none' { Write-Host 'Speech: none, printing instead.' }
}

$listener = $null
try {
    $listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, 8563)
    $listener.Start()
} catch {
    Say 'Port 8563 is busy. Another copy of the companion may already be running.'
    Write-Host "Could not listen on 127.0.0.1:8563: $($_.Exception.Message)"
    exit 1
}

$stream = $null
$pending = ''
$script:navHere = ''
$script:navIndex = -1
$lastKey = @{ f9 = $false; f10 = $false; f11 = $false; f12 = $false }
$keysOk = $true
try {
    Add-Type -Namespace Win -Name Keys -MemberDefinition '[DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);'
} catch {
    $keysOk = $false
    Write-Host "Hotkeys are not available in this host: $($_.Exception.Message)"
}

$deadline = (Get-Date).AddSeconds($TimeoutSeconds)

if ($Probe) {
    Write-Host "Waiting up to $TimeoutSeconds seconds for Oolite on 127.0.0.1:8563 ..."
} else {
    Say 'Companion ready. Start Oolite now. F9 status, F10 market, F11 scanner, F12 nav.'
    Write-Host 'Waiting for Oolite on 127.0.0.1:8563. F9 status, F10 market, F11 scanner, F12 nav.'
}

while ($true) {
    if (-not $stream -and $listener.Pending()) {
        $client = $listener.AcceptTcpClient()
        $stream = $client.GetStream()
        $stream.ReadTimeout = 5000
        Write-Host 'Oolite connected.'
        if (-not $Probe) { Say 'Connected to Oolite.' }
    }

    if ($stream) {
        try {
            while ($stream.DataAvailable) {
                $raw = Read-Packet $stream
                if (-not $raw) { throw 'connection closed' }
                $pkt = Parse-Packet $raw
                $type = $pkt['packet type']
                switch ($type) {
                    'Request Connection' {
                        Send-Packet $stream @{ 'packet type' = 'Approve Connection'; 'console identity' = 'Sightless Coders Elite companion' }
                        Write-Host "Approved connection from Oolite $($pkt['Oolite version'])."
                    }
                    'Ping' {
                        Send-Packet $stream @{ 'packet type' = 'Pong'; 'message' = [string]$pkt['message'] }
                    }
                    'Close Connection' {
                        Write-Host "Oolite closed the connection: $($pkt['message'])"
                        $stream = $null
                        if (-not $Probe) { Say 'Oolite has closed.' }
                    }
                    'Console Output' {
                        $color = $pkt['color key']
                        $msg = $pkt['message']
                        if ($color -eq 'exception') {
                            Write-Host "Game reported: $msg"
                        } elseif ($color -eq 'command-result' -and $pending) {
                            $sentence = Sentence-For $pending $msg
                            Say $sentence
                            $pending = ''
                            if ($Probe) { $listener.Stop(); exit 0 }
                        }
                    }
                }
            }
        } catch {
            Write-Host "Connection dropped: $($_.Exception.Message)"
            $stream = $null
            if (-not $Probe) { Say 'Lost the game connection. Restart Oolite to reconnect.' }
        }
    }

    if ($Probe -and -not $stream -and (Get-Date) -gt $deadline) {
        Write-Host 'No connection from Oolite in time.'
        Say 'No connection from Oolite. Start the game with the companion already running.'
        $listener.Stop()
        exit 2
    }

    if ($Probe -and $stream -and -not $pending -and (Get-Date) -gt $deadline) {
        Write-Host 'Connected but no answer in time.'
        $listener.Stop()
        exit 3
    }

    if (-not $Probe -and $keysOk) {
        $keys = @(
            @{ name = 'f9'; code = 0x78; kind = 'status' },
            @{ name = 'f10'; code = 0x79; kind = 'market' },
            @{ name = 'f11'; code = 0x7A; kind = 'scanner' },
            @{ name = 'f12'; code = 0x7B; kind = 'nav' }
        )
        foreach ($k in $keys) {
            $down = ([Win.Keys]::GetAsyncKeyState($k.code) -band 0x8000) -ne 0
            if ($down -and -not $lastKey[$k.name]) {
                if (-not $stream) {
                    Say 'Oolite is not connected.'
                } elseif ($pending) {
                    Say 'Still reading the last one.'
                } else {
                    $pending = $k.kind
                    Send-Packet $stream @{ 'packet type' = 'Perform Command'; 'message' = (Probe-Js $k.kind) }
                }
            }
            $lastKey[$k.name] = $down
        }
    }

    # In -Probe mode the single command goes out as soon as the game is up.
    if ($Probe -and $stream -and -not $pending -and $script:probeSent -ne $true) {
        Start-Sleep -Milliseconds 800
        $pending = $Probe
        $script:probeSent = $true
        Send-Packet $stream @{ 'packet type' = 'Perform Command'; 'message' = (Probe-Js $Probe) }
        Write-Host "Sent $Probe probe."
    }

    Start-Sleep -Milliseconds 50
}
