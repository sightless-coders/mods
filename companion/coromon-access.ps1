<#
  Coromon Access speech companion, v0.1.

  Reads the lines the mod writes to speech.txt and speaks them through the screen reader: Tolk when
  it can load (NVDA, JAWS, Narrator and the rest), the Windows voice when it cannot, plain text when
  there is no speech at all.

  Nothing here touches the game. It only reads a text file the mod writes.

  Keys are in the game, not here: F1 last line, F2 squad, F3 place, F4 gold, F5 mute.

  Switches:
    -Path <file>        speech.txt to read (default: the mod folder above this script)
    -NoSpeech           print instead of speaking, for checking what arrives
    -Once               read what is there now, speak it, exit
    -PollMilliseconds N how often to look for new lines (default 150)
#>
param(
    [string]$Path,
    [switch]$NoSpeech,
    [switch]$Once,
    [int]$PollMilliseconds = 150
)

$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
if (-not $here) { $here = Split-Path -Parent $MyInvocation.MyCommand.Path }
if (-not $Path) { $Path = Join-Path (Split-Path -Parent $here) 'speech.txt' }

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
$script:warnedHeader = $false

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
        if ($lines[0] -notmatch '^#coromon-access 1') {
            $script:warnedHeader = $true
            Write-Host "Not a Coromon Access speech file, or a newer version of it: $Path"
            return @()
        }
        $script:warnedHeader = $true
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
    if ($newest -lt $script:lastSeq) { $script:lastSeq = 0 }   # the game restarted, or the file was replaced

    foreach ($record in $records) {
        if ($record.seq -le $script:lastSeq) { continue }
        Say $record.text $record.interrupt
        $script:lastSeq = $record.seq
    }
}

# ---------------------------------------------------------------- main ----
Initialize-Speech
Write-Host "Coromon Access: reading $Path, speech through $($script:speaker). Ctrl+C quits."

if ($Once) {
    Step
    exit 0
}

while ($true) {
    Step
    Start-Sleep -Milliseconds $PollMilliseconds
}
