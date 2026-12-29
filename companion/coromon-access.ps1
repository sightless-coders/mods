<#
  Coromon Access speech companion, v0.3.

  Reads the lines the mod writes to speech.txt and speaks them through the screen reader. Nothing here
  touches the game; it only reads a text file the mod writes.

  Which voice it uses, in this order:
    1. Tolk, if Tolk.dll sits in this folder. Tolk reaches NVDA, JAWS, Narrator and the rest, and
       says which one it found.
    2. JAWS, through JAWS's own API, when JAWS is running. No download, no DLL.
    3. The Windows voice (SAPI), which is always there.
  If none of them work it prints the lines to the window instead, so nothing is lost.

  It writes companion.log beside speech.txt: which voice it picked and why, the file it is reading,
  every line it spoke, and a "waiting" note while the game has not sent anything.

  Switches:
    -Path <file>        speech.txt to read (default: the mod folder this script sits inside)
    -NoSpeech           print instead of speaking, for checking what arrives
    -Once               read what is there now, speak it, exit
    -Test               say one test line, then exit
    -Quiet              do not say the "companion is running" line at startup
    -PollMilliseconds N how often to look for new lines (default 150)
#>

param(
    [string]$Path,
    [switch]$NoSpeech,
    [switch]$Once,
    [switch]$Test,
    [switch]$Quiet,
    [int]$PollMilliseconds = 150
)

# A speech failure must never stop the reading loop, so errors are caught where they happen.
$ErrorActionPreference = 'Continue'

$script:Here = $PSScriptRoot
if (-not $script:Here) { $script:Here = Split-Path -Parent $MyInvocation.MyCommand.Path }
$script:ModFolder = Split-Path -Parent $script:Here
$script:LogPath = Join-Path $script:ModFolder 'companion.log'
$script:speaker = 'none'
$script:voiceName = 'nothing (printing only)'
$script:tolk = $null
$script:jaws = $null
$script:sapi = $null
$script:lastSeq = 0
$script:firstRead = $true
$script:sawRecords = $false
$script:waitingSaid = $false
$script:started = Get-Date
$script:lastFind = [datetime]::MinValue

# ---------------------------------------------------------------- logging ----

function Write-Log {
    param([string]$message)
    $line = "{0:yyyy-MM-dd HH:mm:ss}  {1}" -f (Get-Date), $message
    try {
        if (Test-Path $script:LogPath) {
            if ((Get-Item $script:LogPath).Length -gt 2MB) { Remove-Item $script:LogPath -Force }
        }
        Add-Content -Path $script:LogPath -Value $line -Encoding UTF8
    } catch {
        # A log we cannot write is not a reason to stop talking.
        $script:LogPath = Join-Path $script:Here 'companion.log'
        try { Add-Content -Path $script:LogPath -Value $line -Encoding UTF8 } catch { }
    }
    Write-Host $line
}

# ---------------------------------------------------------------- speech ----

function Initialize-Tolk {
    $dll = Join-Path $script:Here 'Tolk.dll'
    if (-not (Test-Path $dll)) {
        Write-Log "No Tolk.dll in $($script:Here), so Tolk is not available (NVDA needs it)."
        return $false
    }
    try {
        if (-not ('TolkNative.Api' -as [type])) {
            $signatures = @'
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern void Tolk_Load();
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl)]
[return: MarshalAs(UnmanagedType.I1)]
public static extern bool Tolk_IsLoaded();
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
[return: MarshalAs(UnmanagedType.I1)]
public static extern bool Tolk_Output([MarshalAs(UnmanagedType.LPWStr)] string str, bool interrupt);
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl)]
[return: MarshalAs(UnmanagedType.I1)]
public static extern bool Tolk_TrySAPI(bool trySAPI);
[DllImport("Tolk.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern IntPtr Tolk_DetectScreenReader();
'@
            Add-Type -Namespace TolkNative -Name Api -MemberDefinition $signatures
        }
        # SAPI is asked for before loading, so a machine with no reader still has a voice.
        [void][TolkNative.Api]::Tolk_TrySAPI($true)
        [TolkNative.Api]::Tolk_Load()
        if (-not [TolkNative.Api]::Tolk_IsLoaded()) {
            Write-Log "Tolk.dll loaded but reported itself not loaded."
            return $false
        }
        $found = 'a screen reader'
        try {
            $pointer = [TolkNative.Api]::Tolk_DetectScreenReader()
            if ($pointer -ne [IntPtr]::Zero) {
                $found = [System.Runtime.InteropServices.Marshal]::PtrToStringUni($pointer)
            } else {
                $found = 'no screen reader (Tolk found none)'
            }
        } catch { }
        $script:speaker = 'tolk'
        $script:voiceName = $found
        Write-Log "Tolk is loaded; it detected: $found"
        return $true
    } catch {
        # A Tolk.dll of the wrong type for this PowerShell lands here.
        Write-Log "Tolk.dll could not be used: $($_.Exception.Message)"
        return $false
    }
}

function Initialize-Jaws {
    try {
        if (-not ('NativeWindow.Api' -as [type])) {
            Add-Type -Namespace NativeWindow -Name Api -MemberDefinition @'
[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
'@
        }
        if ([NativeWindow.Api]::FindWindow('JFWUI2', $null) -eq [IntPtr]::Zero) {
            Write-Log "JAWS is not running (no JFWUI2 window), so its API is not tried."
            return $false
        }
        $jawsClass = [type]::GetTypeFromCLSID([guid]'CCE5B1E5-B2ED-45D5-B09F-8EC54B75ABF4')
        $script:jaws = [Activator]::CreateInstance($jawsClass)
        if (-not $script:jaws) {
            Write-Log "JAWS is running but its API object came back empty."
            return $false
        }
        $script:speaker = 'jaws'
        $script:voiceName = 'JAWS'
        Write-Log "JAWS is running and its API is in use."
        return $true
    } catch {
        Write-Log "JAWS is running but its API refused this program: $($_.Exception.Message)"
        $script:jaws = $null
        return $false
    }
}

function Initialize-Sapi {
    try {
        $script:sapi = New-Object -ComObject SAPI.SpVoice
        $script:speaker = 'sapi'
        $script:voiceName = 'the Windows voice'
        Write-Log "Using the Windows voice (SAPI)."
        return $true
    } catch {
        Write-Log "The Windows voice is not available either: $($_.Exception.Message)"
        $script:speaker = 'none'
        $script:voiceName = 'nothing (printing only)'
        return $false
    }
}

function Initialize-Speech {
    if ($NoSpeech) {
        $script:speaker = 'none'
        $script:voiceName = 'nothing (printing only, -NoSpeech)'
        Write-Log "Speech is off (-NoSpeech); lines are printed."
        return
    }
    if (Initialize-Tolk) { return }
    if (Initialize-Jaws) { return }
    if (Initialize-Sapi) { return }
    Write-Log "No screen reader and no Windows voice: lines will be printed, not spoken."
}

function Say-Jaws {
    param([string]$text, [bool]$interrupt)
    # SayString(text, flush) is a COM method on JAWS's own API object.
    try {
        $null = $script:jaws.SayString($text, $interrupt)
        return
    } catch { }
    # Some JAWS versions want the third (result) argument spelled out.
    $result = $false
    $null = $script:jaws.GetType().InvokeMember(
        'SayString',
        [System.Reflection.BindingFlags]::InvokeMethod,
        $null, $script:jaws, @($text, $interrupt, [ref]$result))
}

function Say {
    param([string]$text, [bool]$interrupt)
    if ([string]::IsNullOrWhiteSpace($text)) { return }
    try {
        switch ($script:speaker) {
            'tolk' { [void][TolkNative.Api]::Tolk_Output($text, $interrupt) }
            'jaws' { Say-Jaws $text $interrupt }
            'sapi' {
                $flags = 1                      # SPF_ASYNC
                if ($interrupt) { $flags = 3 }  # plus SPF_PURGEBEFORESPEAK
                $null = $script:sapi.Speak($text, $flags)
            }
            default { Write-Output $text }
        }
    } catch {
        Write-Log "Could not speak a line: $($_.Exception.Message)"
        Write-Output $text
    }
    Write-Log ("said: " + $text)
}

# ---------------------------------------------------------------- reading ----

function Find-SpeechFile {
    param([string]$candidate)
    if ($candidate -and (Test-Path -LiteralPath $candidate)) {
        return (Resolve-Path -LiteralPath $candidate).Path
    }
    # The mod folder may have been renamed on install; speech.txt is still the newest one in mods\.
    $modsFolder = Split-Path -Parent $script:ModFolder
    if ($modsFolder -and (Test-Path -LiteralPath $modsFolder)) {
        try {
            $found = Get-ChildItem -LiteralPath $modsFolder -Filter 'speech.txt' -Recurse -File -ErrorAction SilentlyContinue |
                Sort-Object LastWriteTime -Descending | Select-Object -First 1
            if ($found) {
                Write-Log "Reading $($found.FullName) instead of the default path."
                return $found.FullName
            }
        } catch { }
    }
    return $null
}

function Read-Records {
    param([string]$file)
    if (-not $file -or -not (Test-Path -LiteralPath $file)) { return @() }
    try {
        $text = [System.IO.File]::ReadAllText($file, [System.Text.Encoding]::UTF8)
    } catch {
        return @()   # the mod was rewriting it; the next poll will get it whole
    }
    if (-not $text) { return @() }

    $lines = $text -split "`n"
    if ($lines[0] -notmatch '^#coromon-access 1') {
        Write-Log "Not a Coromon Access speech file, or a newer version of it: $file"
        return @()
    }

    $records = @()
    for ($i = 1; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if ($line -match '^(\d+)\t([01])\t(.*)$') {
            $records += [pscustomobject]@{
                seq       = [int]$Matches[1]
                interrupt = ($Matches[2] -eq '1')
                text      = $Matches[3]
            }
        }
    }
    return $records
}

function Step {
    param([string]$file)
    $records = Read-Records $file
    if (-not $records -or $records.Count -eq 0) { return }

    $newest = ($records | Measure-Object -Property seq -Maximum).Maximum
    if ($newest -lt $script:lastSeq) { $script:lastSeq = 0 }   # the game restarted, or the file was replaced

    if ($script:firstRead) {
        # Starting mid-session: say only the line that is current, not the whole buffer.
        $script:firstRead = $false
        if ($newest -gt 0) {
            $latest = $records | Where-Object { $_.seq -eq $newest } | Select-Object -First 1
            Say $latest.text $true
            $script:lastSeq = $newest
            $script:sawRecords = $true
        }
        return
    }

    foreach ($record in $records) {
        if ($record.seq -le $script:lastSeq) { continue }
        Say $record.text $record.interrupt
        $script:lastSeq = $record.seq
        $script:sawRecords = $true
    }
}

# ---------------------------------------------------------------- main ----

Write-Log "Coromon Access companion starting. Folder: $($script:Here)"
Initialize-Speech

$speechFile = Find-SpeechFile $Path
if ($speechFile) {
    Write-Log "Speech file: $speechFile"
} else {
    Write-Log "No speech.txt found yet; looking again while the companion runs."
}

if ($Test) {
    Say "Coromon Access companion test. Speaking through $($script:voiceName)." $true
    Start-Sleep -Milliseconds 1500
    exit 0
}

if (-not $Quiet) {
    Say "Coromon Access companion is running. Speaking through $($script:voiceName)." $true
}

if ($Once) {
    Step $speechFile
    exit 0
}

while ($true) {
    if (-not $speechFile) {
        if (((Get-Date) - $script:lastFind).TotalSeconds -ge 5) {
            $script:lastFind = Get-Date
            $speechFile = Find-SpeechFile $Path
            if ($speechFile) { Write-Log "Speech file: $speechFile" }
        }
    }

    if ($speechFile) { Step $speechFile }

    # Silence is the one thing a player cannot diagnose, so say what is missing, once.
    if (-not $script:sawRecords -and -not $script:waitingSaid -and ((Get-Date) - $script:started).TotalSeconds -ge 20) {
        $script:waitingSaid = $true
        if ($speechFile) {
            Write-Log "No lines have arrived from the game yet."
            Say "The companion is running, but the game has not sent any text yet. Check that the Coromon Access folder is in the mods folder, then start Coromon." $true
        } else {
            Write-Log "No speech file exists yet."
            Say "The companion is running, but it cannot find the game's speech file. Check that the Coromon Access folder is in the mods folder, then start Coromon." $true
        }
    }

    Start-Sleep -Milliseconds $PollMilliseconds
}
