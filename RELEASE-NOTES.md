# Umineko access 0.3, test build

**Both halves compile for Windows. Neither has been run against the game.**

This is the third build, made after the first real Steam report. 0.2 did one useful thing: it said
what was wrong. It wrote its log, and it told us two things at once.

## What the report showed, and what changed

**The reader died on its first pass.** `UminekoReader.log` from the tester showed it start, find the
log 46 seconds later, then throw `ObjectDisposedException: cannot access a closed file` from
`FileStream.get_Position`, once a second, for ever, and never speak. The cause: the tail loop wrapped
a `StreamReader` around a `FileStream` and then asked the closed stream for its position. That is
fixed: the loop now reads the bytes itself, keeps whole lines, holds a half-written line until it is
complete, and never touches a closed stream. The same code has a test that fails on the old version
with the tester's own exception and passes on this one.

**The engine wrote a log and then said nothing more.** Its whole log was four lines: `start`, `hello`,
`main: options parsed`, and `script: opened  in .\` - the script name empty. So the engine got as far
as opening its script and then never reported a page. 0.3 makes the engine say more, so the next
report says where it stops:

- the script line now names the file it opened and the folder, and whether it was named by `pns.cfg`
  or found by searching;
- `main: init ok, event loop starting` and `main: event loop ended` bracket the game's whole life, so
  an early exit or a crash is visible;
- `clickNewPage: page buffer is N chars` is written when a page finishes on screen, and the page is
  emitted there as well as at `newPage`;
- `clickWait: first sentence drawn` proves the per-sentence path runs at all;
- `restoreTextBuffer: a page was redrawn from the menu` still marks the menu path.

**The reader now says what was already in the log.** When it attaches to an existing file it counts
the records by type and writes that to its log, and if the file holds no pages at all it says so
aloud: "The log has no pages in it yet." A log full of engine diagnostics and no pages is a different
report from an empty one, and now it reads that way.

## Two pieces, both in the zip

- `ponscr.exe` - Ponscripter, 07th-mod's fork, with the access patch.
- `UminekoReader.exe` - follows the log and speaks it through NVDA, or the Windows voice.

## What is proven, and what is not

Proven: the five patches apply to `07th-mod/ponscripter-fork` at `ba457e42`, the engine configures and
links with MSYS2's 32-bit mingw, the reader builds net48 x64 with no warnings, and the reader's tail
loop passes a test here that the 0.2 code failed.

Not proven: that the engine emits a page on a real game. That is exactly what 0.3 is asking.

## Installing

`INSTALL.md` in the zip. Back up the game's engine exe first.

## What it needs

Your own copy of Umineko When They Cry. This zip contains no game files and no game content. For NVDA
speech, copy `nvdaControllerClient64.dll` from NVDA's folder into the game folder and rename the copy
to `nvdaControllerClient.dll`.

MIT. Our own code. The engine patches apply to 07th-mod/ponscripter-fork at `ba457e42`.
