<#
  Coromon Access speech companion, v0.2.

  Reads the lines the mod writes to speech.txt and speaks them through the screen reader: Tolk when
  it can load (NVDA, JAWS, Narrator and the rest), the Windows voice when it cannot, plain text when
  there is no speech at all.

  Nothing here touches the game. It only reads a text file the mod writes.

  Everything it does goes into companion.log next to speech.txt: the path it opened, whether the file
  exists, how big it is, every line it spoke, and a heartbeat while it waits. If a tester hears
  nothing, that log says which half failed.

  Keys are in the game, not here: F1 last line, F2 squad, F3 place, F4 gold, F6 screen, F5 mute.

  Switches:
    -Path <file>        speech.txt to read (default: the mod folder above this script)
    -LogPath <file>     log to write (default: companion.log next to speech.txt)
    -NoSpeech           print instead of speaking, for checking what arrives
    -Once               read what is there now, speak it, exit
    -PollMilliseconds N how often to look for new lines (default 150)
    -HeartbeatSeconds N how often to write a "still waiting" line (default 10)
#>
param(
    [string]$Path,
    [string]$LogPath,
    [switch]$NoSpeech,
    [switch]$Once,
    [int]$PollMilliseconds = 150,
    [int]$HeartbeatSeconds = 10
)

$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
if (-not $here) { $here = Split-Path -Parent $MyInvocation.MyCommand.Path }
if (-not $Path) { $Path = Join-Path (Split-Path -Parent $here) 'speech.txt' }
if (-not $LogPath) { $LogPath = Join-Path (Split-Path -Parent $Path) 'companion.log' }

# ---------------------------------------------------------------- logging ----
# A log that cannot be written must never stop the speech, so every write is guarded.
function Write-Log([string]$line) {
    try {
        $stamp = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss.fff')
        Add-Content -LiteralPath $LogPath -Value "$stamp $line" -Encoding UTF8 -ErrorAction Stop
    } catch { }
}

function Describe-File {
    if (-not (Test-Path $Path)) { return "speech file missing: $Path" }
    try {
        $item = Get-Item -LiteralPath $Path
        return ("speech file {0}: {1} bytes, last written {2}" -f $Path, $item.Length,
            $item.LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))
    } catch {
        return "speech file $Path exists but could not be read: $($_.Exception.Message)"
    }
}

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
public static extern bool Tolk_TrySAPI(bool trySAPI);
'@
            Add-Type -Namespace TolkNative -Name Api -MemberDefinition $sig
            [TolkNative.Api]::Tolk_Load()
            if ([TolkNative.Api]::Tolk_IsLoaded()) {
                [TolkNative.Api]::Tolk_TrySAPI($true)
                $script:speaker = 'tolk'
                return
            }
            Write-Log 'Tolk.dll found but Tolk_IsLoaded() was false; falling back'
        } catch {
            Write-Log "Tolk.dll found but would not load: $($_.Exception.Message)"
        }
    } else {
        Write-Log "no Tolk.dll in $here; trying the Windows voice"
    }
    try {
        Add-Type -AssemblyName System.Speech
        $script:sapi = New-Object System.Speech.Synthesis.SpeechSynthesizer
        $script:speaker = 'sapi'
        return
    } catch {
        Write-Log "no Windows voice either: $($_.Exception.Message)"
    }
    $script:speaker = 'none'
}

function Say([string]$text, [bool]$interrupt) {
    if ([string]::IsNullOrWhiteSpace($text)) { return }
    switch ($script:speaker) {
        'tolk' { [TolkNative.Api]::Tolk_Output($text, $interrupt); break }
        'sapi' {
            if ($interrupt) { $script:sapi.SpeakAsyncCancelAll() }
            $script:sapi.SpeakAsync($text) | Out-Null
            break
        }
        default { Write-Output $text }
    }
}

# ---------------------------------------------------------------- reading ----
$script:lastSeq = 0
$script:lastText = ''
$script:warnedHeader = $false
$script:lastSeenLength = -1
$script:lastChange = Get-Date
$script:lastBeat = Get-Date
$script:spoken = 0
$script:nagged = $false

function Read-Records {
    if (-not (Test-Path $Path)) { return @() }
    try {
        $text = [System.IO.File]::ReadAllText($Path)
    } catch {
        return @()   # the mod was rewriting it; the next poll will get it whole
    }
    if (-not $text) { return @() }

    $lines = $text -split "`n"
    if (-not $script:warnedHeader) {
        $script:warnedHeader = $true
        if ($lines[0] -notmatch '^#coromon-access 1') {
            Write-Log "not a Coromon Access speech file, or a newer version of it: $Path"
            return @()
        }
        Write-Log "speech file header is Coromon Access v1"
    }

    $records = @()
    for ($i = 1; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if ($line -match '^(\d+)\t([01])\t(.*)$') {
            $records += [pscustomobject]@{ seq = [int]$Matches[1]; interrupt = ($Matches[2] -eq '1'); text = $Matches[3] }
        }
    }
    return $records
}

function Step {
    $records = Read-Records
    if (-not $records -or $records.Count -eq 0) { return }

    $newest = ($records | Measure-Object -Property seq -Maximum).Maximum
    if ($newest -lt $script:lastSeq) {
        Write-Log "sequence went backwards ($newest < $($script:lastSeq)): the game restarted or the file was replaced"
        $script:lastSeq = 0
    }

    foreach ($record in $records) {
        if ($record.seq -le $script:lastSeq) { continue }
        Say $record.text $record.interrupt
        $script:lastSeq = $record.seq
        $script:lastText = $record.text
        $script:spoken = $script:spoken + 1
        $kind = 'queued'
        if ($record.interrupt) { $kind = 'interrupt' }
        Write-Log ("spoke #{0} {1}: {2}" -f $record.seq, $kind, $record.text)
    }
}

# ---------------------------------------------------------------- main ----
Initialize-Speech
Write-Log "Coromon Access companion starting; speech through $($script:speaker); polling every $PollMilliseconds ms"
Write-Log (Describe-File)
Write-Host "Coromon Access: reading $Path, speech through $($script:speaker). Ctrl+C quits."
Write-Host (Describe-File)
Write-Host "Log: $LogPath"

if ($Once) {
    Step
    Write-Log ("one-shot: spoke {0} line(s), newest seq {1}" -f $script:spoken, $script:lastSeq)
    exit 0
}

while ($true) {
    try {
        Step
    } catch {
        Write-Log "reading failed: $($_.Exception.Message)"
    }

    # A tester who hears nothing still sends this log, so say what the file is doing every so often.
    $now = Get-Date
    if (($now - $script:lastBeat).TotalSeconds -ge $HeartbeatSeconds) {
        $script:lastBeat = $now
        $length = -1
        if (Test-Path $Path) {
            try { $length = (Get-Item -LiteralPath $Path).Length } catch { }
        }
        if ($length -ne $script:lastSeenLength) {
            $script:lastSeenLength = $length
            $script:lastChange = $now
        }
        $quiet = [int]($now - $script:lastChange).TotalSeconds
        Write-Log ("waiting: {0}; newest seq {1}; spoke {2} line(s); file unchanged for {3}s" -f (Describe-File), $script:lastSeq, $script:spoken, $quiet)
        if ($script:spoken -eq 0 -and -not $script:nagged) {
            $script:nagged = $true
            Write-Host "Nothing spoken yet, and the file has not changed. $(Describe-File)" -ForegroundColor Yellow
        }
    }

    Start-Sleep -Milliseconds $PollMilliseconds
}
