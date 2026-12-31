# Umineko access: the diagnostic build

Not published, not released, not posted. Two patches and one built reader exe.

## Why the first build wrote nothing

The mod's only hook into the reading path was in `PonscripterLabel::restoreTextBuffer()`
(`PonscripterLabel_text.cpp:260`). In ponscripter-fork at `ba457e42` that function is called from exactly
two places, both in `PonscripterLabel_rmenu.cpp`: line 62, when the player leaves the system (right-click)
menu, and line 672, for the history/lookback screen. Normal reading never calls it, so `emitLine()` never
ran, so `A11yBridge::init()` - which is lazy and only called from the emit functions - never ran either,
and no `umineko-a11y.jsonl` was created. Not one line, not even the `hello` line. That is the whole of
"the game runs, the mod does nothing, it didn't even create a log", on any build.

The reader has no log of its own either: it only prints one line to its console. And its tail loop
swallowed `IOException` and `UnauthorizedAccessException` with an empty catch, so a missing or
unreadable file was invisible.

Steam is not the cause. `ScriptHandler.cpp:78-88` tries `0.u`, `00.u`, `0.utf`, `00.utf`, `0.txt`,
`00.txt`, `nscr_sec.dat`, `nscript.___`, `pscript.dat`, `nscript.dat`, in that order, and shows
"Missing Game Data" and exits if none is found. A Steam install with `0.utf`, or one 07th-Mod has
converted to `0.u`, is found either way. The game started, so the engine had its script.

## What patch 04 changes (engine)

Applies to `07th-mod/ponscripter-fork` at `ba457e42` after patches 01, 02 and 03.

- `main()` opens the log at startup, before anything else, and writes a `start` line: the exe's folder,
  the working directory, and every path it tried with ok/fail for each. It tries `UMINEKO_A11Y_LOG`,
  then `<exe folder>\umineko-a11y.jsonl`, then `umineko-a11y.jsonl` in the working directory, then
  `%TEMP%`. A missing log becomes impossible unless the disk is unwritable.
- The page hook moves to `PonscripterLabel::newPage()`, which the reading path calls when a page is
  finished and the text is still in `current_text_buffer`. That is the fix, not just the logging.
- `ScriptHandler::readScript()` records which script file it opened and in which folder, or that it
  found none.
- `restoreTextBuffer()` keeps its emit and adds a `diag` line, so a report shows whether the menu path
  was ever hit.
- Every diagnostic line is `{"t":"diag","what":"..."}`, which the reader ignores.
- Fast-forward is written down as it changes: `skip flag on` and `skip flag off` when the game's own
  skip is set or cleared, `Ctrl is down: the page is being skipped` and `Ctrl is up: skipping stops`,
  `the letter s was pressed: the game's own skip`, and `the skip item in the right-click menu was
  chosen`. A page that runs away can now be traced to what started it.

## What the reader change does

- Writes `UminekoReader.log` next to the exe, always: start, exe folder, working directory, arguments,
  runtime, which voice it picked, which jsonl it watches and whether that file exists, when it appears,
  its format, how much history it skipped, every line it reads, and every error.
- Defaults to the jsonl next to the exe, not to the process working directory, so a shortcut with its
  own "Start in" no longer points it at the wrong folder.
- Writes `hotkey: Alt+B, say the last line again` (and the same for E, I, U and G) every time a key
  is taken, and `hotkeys: ... all taken` or `hotkeys refused: ...` once at start, so a log says both
  which keys the reader holds and which of them was pressed.
- Says which voice it is using at startup, once, and writes the same words to `UminekoReader.log`:
  "Umineko reader ready, speaking through NVDA", or "Umineko reader ready, speaking through the Windows
  voice, NVDA not found" when the DLL is missing or NVDA is not running. With no jsonl yet the line adds
  "No log file yet: <name>", so a blind tester knows the reader is alive, which voice it got, and what it
  is waiting for.
- Adds a heartbeat every 60 seconds, so a log that stops growing is visible.

## Build

Engine: clone the fork at `ba457e42`, apply `01`, `02`, `03`, then `04` (strip CR first, as the existing
workflow does), `./configure`, `make` in MSYS2's MINGW32 shell. The 04 patch applies clean to a fresh
clone after 01-03 (checked with `git apply --check`), and `A11yBridge.cpp`, `Ponscripter.cpp`,
`ScriptHandler.cpp` and `PonscripterLabel_text.cpp` pass `g++ -fsyntax-only` against the fork's own
headers. `PonscripterLabel.cpp` only fails the syntax pass on two Linux-only lines (`readlink`,
`dirname` at 850 and 861) that this patch does not touch.

Reader: `dotnet build reader/UminekoReader.csproj -c Release`. The exe here was built that way, net48
x64, 0 warnings, 0 errors. It has not been run.

## What to ask the tester for, once there is a build

1. `UminekoReader.log` from the game folder - that now exists even if nothing else works.
2. `umineko-a11y.jsonl` if it is there, or plainly "not there". The `start` line names the exe folder
   and the working directory, so we can tell a wrong folder from a dead engine.
3. Which exe they renamed, and whether the game still shows its own title screen.
