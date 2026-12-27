# Umineko access 0.2, test build

**Both halves compile for Windows. Neither has been run against the game.**

This is the second build. The first one, 0.1, did nothing on a real game and wrote no log at all. The
cause was ours and it is fixed here: the bridge was hooked into a function the engine only calls when
the player leaves the right-click menu or opens the history, never during ordinary reading, and the log
was only opened when the first event arrived. So nothing arrived, nothing opened, nothing was written.
No log was the symptom, not a missing file.

## What changed

- The page hook now sits in `PonscripterLabel::newPage()`, which the reading path calls when a page is
  finished. That is the fix, not the logging.
- The log is opened at startup, from `main()`, before anything else, and its first line records the
  exe's folder, the working directory, and every path the bridge tried to open with ok or fail for
  each. A silent failure is no longer possible.
- The engine records which script file it opened, or that it found none.
- The reader writes `UminekoReader.log` beside itself, always: when it started, which file it watches
  and whether it exists, every line it reads, and every error. It used to swallow read errors with an
  empty catch.
- The reader says "Umineko reader ready" aloud, or "No log file yet: umineko-a11y.jsonl", so a blind
  tester hears whether it is alive.
- The reader looks for the jsonl beside its own exe rather than in whatever folder it was started from.

## Two pieces, both in the zip

- `ponscr.exe` - Ponscripter, 07th-mod's fork, with the access patch. It writes the page of text, who
  is speaking, the choices, the right-click menu and music events to `umineko-a11y.jsonl` in the game
  folder.
- `UminekoReader.exe` - follows that file and speaks it through NVDA, or the Windows voice when NVDA
  is not running.

## What is proven, and what is not

Proven: the four patches apply to `07th-mod/ponscripter-fork` at `ba457e42`, the engine configures and
links with MSYS2's 32-bit mingw, and the reader builds net48 x64 with no warnings. That is all.

Not proven: everything else. Nothing here has been heard. Whether the new hook fires on a real game,
whether the lines it writes are in the order the reader expects, and whether the speech sounds right
are all still assumptions. Expect it not to work the first time, and please say what happened.

## Installing

`INSTALL.md` in the zip. Back up the game's engine exe first; that is how you undo it.

## What it needs

Your own copy of Umineko When They Cry. This zip contains no game files and no game content. For NVDA
speech, copy `nvdaControllerClient64.dll` from NVDA's folder into the game folder and rename the copy
to `nvdaControllerClient.dll`; without it the reader uses the Windows voice.

MIT. Our own code. The engine patches apply to 07th-mod/ponscripter-fork at `ba457e42`.
