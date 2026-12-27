# Umineko Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Umineko When They Cry** on Windows. Version 0.2, MIT licensed.

Status: **both halves compile for Windows and neither has been run against the game.** The engine
patch and the reader are built on Windows CI (`.github/workflows/build.yml`). Nothing has been heard in
play: not one page of Umineko has been spoken by this yet, by us or by anyone else.

Download: [umineko-access-v0.2.zip](https://github.com/sightless-coders/mods/releases/download/umineko-access-v0.2/umineko-access-v0.2.zip)

**0.2 is the first build that can tell you why it failed.** 0.1 wrote nothing at all: its page hook
sat in a function the engine only calls when the player leaves the right-click menu, so ordinary
reading never reached it, and the log only opened when the first event arrived. 0.2 hooks the page
path, opens the log at startup with the paths it tried, and the reader keeps a log of its own. If
nothing works, the two logs say where it stopped.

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
