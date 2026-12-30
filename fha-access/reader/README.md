# FhaReader

Speech companion for Fate/hollow ataraxia. It reads the log the game side writes
and speaks it: dialogue with its speaker, choices, and the map as a list of markers
with a position. It never touches the game: no input injection, no screen reading,
no overlay.

That is the whole of it: dialogue and the map. The minigames the game contains are out
of scope on purpose - the reader says nothing there, and that is the promise rather
than a gap in it.

Two halves, one contract. The other half (the writer) is not decided yet: it may end
up a TJS patch inside the game or a process beside it. This half does not care, and
`../CONTRACT.md` is the whole of what the two share.

## Shape, and what is borrowed

Deliberately the same shape as the Umineko reader, because a player who has used
that one should not have to learn a second reader:

| file | where it comes from |
| --- | --- |
| `Lines.cs` | new. Every decision the reader makes, with no Windows in it, so it can be tested without a game or a voice |
| `Json.cs` | new, the same hand-rolled field extractor idea as Umineko's |
| `Tail.cs` | Umineko's, unchanged. Reads whole lines from a growing file and leaves a half line for the next pass |
| `Nvda.cs` | Umineko's, unchanged except the namespace. MIT, from Nornageste-mh/Framework |
| `Speech.cs` | Umineko's two voices in the same order: NVDA, then the Windows voice |
| `Program.cs` | Umineko's shell: tail loop, hotkeys, settings file, diagnostic log |
| `DryRun.cs` | new. The reader with a voice that writes instead of speaking, so the whole path can be run with nobody listening |

## Keys

| key | what it does |
| --- | --- |
| Ctrl+Alt+R | repeat the last thing said |
| Ctrl+Alt+S | stop speaking |
| Ctrl+Alt+M | say the whole map or menu again |
| Ctrl+Alt+N | narration only (skip lines the game already voices) |
| Ctrl+Alt+L | line by line / whole page |
| Ctrl+Alt+Q | quit the reader |

The two settings are written to `fha-reader-settings.txt` next to the exe, one line
each, and read at start.

## Files it leaves behind

- `FhaReader.log`, next to the exe, always. It is the only way to tell a reader that
  is waiting from a reader that never started, and it is what a bug report needs.
- `fha-reader-settings.txt`, when a setting changes.
- `fha-a11y.jsonl` is read, never written.

## NVDA

`Nvda.cs` looks for `nvdaControllerClient.dll` next to the reader. NVDA no longer
ships that name: copy `nvdaControllerClient64.dll` from NVDA's program folder and
rename the copy. Without it the reader falls back to the Windows voice and says so
at start.

## Building

    dotnet build reader/FhaReader.csproj -c Release

`ci/fha-reader.yml` is the same build on the mods repository's Windows runner
(windows-latest): the tests, the net48 build, the headless run against the canned
log, and a check that the real voice loads. It goes at `.github/workflows/` in the
repository and runs on pushes to the `fha-access` branch.

Targets .NET Framework 4.8, x64, because that is what the Umineko reader ships and
what System.Speech and the NVDA client expect.

## Running it with no voice at all

    FhaReader.exe --log visit.jsonl --headless said.txt

Reads the log from the beginning, writes one line per utterance to `said.txt`, and
exits. `interrupt` is what the real voice would cut short, `queued` is what would
wait its turn. This is how the Windows build checks that a log line becomes the
right sentence in the right order without a screen reader in the room.

    FhaReader.exe --speech-selftest

Loads the real voice, says one sentence, exits. On a machine with no audio device
the sound goes nowhere and that is reported, not fatal; what it shows is that
System.Speech is found at run time.

Neither of these proves NVDA. Only a machine with NVDA and someone listening does
that.

## Testing without Windows

    dotnet run --project tests/Tests.csproj        # the decisions, against records
    dotnet build tests/check/Check.csproj          # the shipped files, compile only

`tests/Tests.csproj` ends with the headless run over `tests/fixtures/visit.jsonl`,
compared line for line with `tests/fixtures/visit.expected.txt` - the same check the
Windows build makes against the shipped exe.

`tests/Tests.csproj` runs the reader's own code on .NET 8 with a fake voice: speakers,
fragments, dedupe, screens, focus, long lines, escapes, and the tail. `tests/check`
compiles `Program.cs`, `Lines.cs`, `Json.cs`, `Tail.cs` and `Nvda.cs` against a stub
voice, which is what keeps the shipped shell honest on a machine that has no Windows.

`Speech.cs` is the one file that needs Windows (System.Speech), and it is the same
call pattern as the Umineko reader's, which has been in testers' hands since 0.1.

## Licence

MIT for our own code. `Nvda.cs` is MIT code from Nornageste-mh/Framework, credited in
the file.
