# Umineko Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Umineko When They Cry** on Windows. Version 0.4, MIT licensed.

Status: **both halves compile for Windows and neither has been run against the game.** The engine
patch and the reader are built on Windows CI (`.github/workflows/build.yml`). Nothing has been heard in
play: not one page of Umineko has been spoken by this yet, by us or by anyone else.

Download: [umineko-access-v0.4.zip](https://github.com/sightless-coders/mods/releases/download/umineko-access-v0.4/umineko-access-v0.4.zip)

**0.4 is for the menus.** Dialogue reads; the menus did not, because the engine function that moves
the pointer between buttons with the arrow keys had been stubbed out with an early return. It is
implemented now: the arrows walk the buttons, the reader says "Button 2 of 4", and Enter or Space
presses the one you are on. Before this, every menu in the game needed a mouse, which is why the
tester was getting through them with OCR.

0.3 fixed the reader, which used to die on its first pass, and made the engine report its script, its
startup and every page it draws. 0.2 was the first build that could say why it failed at all.

## Why this exists

The forum's ideas thread asked for Umineko. It does not run on Ren'Py, so the reader we use for
Ren'Py games does not carry over. It runs on **Ponscripter**, 07th-mod's fork of ONScripter, and that
is what this patches.

## What it does

Two pieces, both in the zip:

- **ponscr.exe**, the patched engine. It writes what the game is showing - the page of text, who is
  speaking, the choice menu, the right-click menu, music events - to `umineko-a11y.jsonl` in the game
  folder.
- **UminekoReader.exe**, a small console reader that follows that file and speaks each page, the
  speaker's name when it changes, and the choices. NVDA first, the Windows voice when NVDA is not
  running. It does not touch the game: no input injection, no screen reading, no overlay.

## Keys

| key | what it does |
| --- | --- |
| Ctrl+Alt+R | say the last line again |
| Ctrl+Alt+S | stop speaking |
| Ctrl+Alt+N | narration only: skip lines the game already voices |
| Ctrl+Alt+Q | quit the reader |

In the game itself, the arrow keys move between buttons on a screen that has no text to read, and
Enter or Space presses the one you are on. The reader says "Button 2 of 4" as you move. That is how a
mouse-only screen, such as the language picker, can be answered without a mouse.

## What is not done

- **Nothing here has been run against the game.** The bridge's hook point, the shape of the lines it
  writes and the reader's speech are all unverified.
- **The logs are the point of this build.** The engine writes `umineko-a11y.jsonl` in the game folder
  from the moment it starts, and the reader writes `UminekoReader.log` beside itself. If it does not
  work, send both.
- **NVDA speech needs a file next to the reader.** It looks for `nvdaControllerClient.dll`, which
  NVDA does not ship under that name any more. Copy `nvdaControllerClient64.dll` from NVDA's program
  folder and rename the copy, or the reader falls back to the Windows voice. `INSTALL.md` has the
  steps.
- **It speaks the text, not the meaning.** There is no map of the game's menus, no idea what is
  selected, and no handling of full-screen graphics.
- **The engine patch is pinned.** It applies to `07th-mod/ponscripter-fork` at `ba457e42`. A game
  install whose engine is a different build may not take this exe.

## Install

See [INSTALL.md](INSTALL.md). Short version: back up the engine exe, put `ponscr.exe` in its place
under the same name, put `UminekoReader.exe` next to it, start both.

## Building

    dotnet build reader/UminekoReader.csproj -c Release

The engine needs MSYS2's 32-bit mingw, `./configure` and `make` in a clone of the fork at `ba457e42`
with the four patches applied in order; `.github/workflows/build.yml` does exactly that on a Windows
runner and puts the zip in a release.

## Licence

MIT. Our own code. No game files, no game content, no game code. `reader/Nvda.cs` is MIT code from
Nornageste-mh/Framework, credited in that file.
