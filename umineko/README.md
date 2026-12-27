# Umineko access mod

**It is made with AI, so a lot of bugs may arise.**

For **Umineko When They Cry**.

State: test build, 27 December 2026. The engine patch and the reader compile for Windows and both
are in the zip. **Neither has been run against the game yet**, by us or by anyone else, so treat it as
a first look and expect it not to work the first time.

Download: [umineko-access-v0.1.zip](https://github.com/sightless-coders/mods/releases/download/umineko-access-v0.1/umineko-access-v0.1.zip)

## What it does

Umineko runs on Ponscripter, 07th-mod's fork of ONScripter, not Ren'Py, so the reader we use for
Ren'Py games does not carry over. Two pieces:

- **ponscr.exe**, the patched engine. It writes what the game is showing - the page of text, who is
  speaking, the choice menu, the right-click menu, music events - to `umineko-a11y.jsonl` in the game
  folder.
- **UminekoReader.exe**, a small console reader that follows that file and speaks each page, the
  speaker's name when it changes, and the choices. NVDA first, the Windows voice when NVDA is not
  running. It does not touch the game: no input injection, no screen reading, no overlay.

## What you need

Your own copy of the game. It is sold by MangaGamer, and on Steam as
[Question Arcs](https://store.steampowered.com/app/406550) (episodes 1 to 4) and
[Answer Arcs](https://store.steampowered.com/app/639490) (5 to 8). Nothing here contains the game or
any of its files.

## Install

1. Back up the game's engine exe: the program the game starts when you launch it.
2. Put `ponscr.exe` in the game folder, renamed to the same name as the exe you backed up.
3. Put `UminekoReader.exe` in the same folder.
4. For NVDA, copy `nvdaControllerClient64.dll` from NVDA's program folder into the game folder and
   rename the copy to `nvdaControllerClient.dll`. Without it the reader uses the Windows voice.
5. Start the game and the reader. `INSTALL.md` in the zip has the rest, including how to undo it.

## What is known, and what is not

- **Known:** the three patches apply to `07th-mod/ponscripter-fork` at `ba457e42`, the engine
  configures and links with MSYS2's 32-bit mingw, and the reader builds net48 x64 with no warnings.
  That is all, and it is all a compiler can tell you.
- **Not known:** anything about behaviour. Whether the engine writes the right lines in the right
  order, whether the reader speaks them, whether the game even starts with the replaced exe.
- The engine patch is pinned to that engine commit. A game install whose engine is a different build
  may not take this exe.
- It speaks the text, not the meaning: no map of the game's menus, no idea what is selected.

## Trying it

`TESTING.md` on the source branch lists what to do and what to send back. A report that it does not
start is as useful as one that it does.

## Source

On the `umineko-access` branch:
https://github.com/sightless-coders/mods/tree/umineko-access - the three engine patches, the reader's
C# source, and the workflow that builds both on Windows and publishes the zip.
MIT. Our own code. No game files, no game content, no game code.
