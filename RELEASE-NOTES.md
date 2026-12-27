# Umineko access 0.1, test build

**Both halves compile for Windows. Neither has been run against the game.**

Two pieces, both in the zip:

- `ponscr.exe` - Ponscripter, 07th-mod's fork, with the access patch. It writes the page of text, who
  is speaking, the choices, the right-click menu and music events to `umineko-a11y.jsonl` in the game
  folder.
- `UminekoReader.exe` - follows that file and speaks it through NVDA, or the Windows voice when NVDA
  is not running.

## What is proven, and what is not

Proven: the three patches apply to `07th-mod/ponscripter-fork` at `ba457e42`, the engine configures
and links with MSYS2's 32-bit mingw, and the reader builds net48 x64 with no warnings. That is all.

Not proven: everything else. Nothing here has been heard. The bridge's hook points, the shape of the
lines it writes and the reader's speech are all assumptions until someone runs it. Expect it not to
work the first time, and please say what happened.

## Installing

`INSTALL.md` in the zip. Back up the game's engine exe first; that is how you undo it.

## What it needs

Your own copy of Umineko When They Cry. This zip contains no game files and no game content. For NVDA
speech, copy `nvdaControllerClient64.dll` from NVDA's folder into the game folder and rename the copy
to `nvdaControllerClient.dll`; without it the reader uses the Windows voice.

MIT. Our own code. The engine patch applies to 07th-mod/ponscripter-fork at `ba457e42`.
