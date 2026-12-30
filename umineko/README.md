# Umineko Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Umineko When They Cry** on Windows. MIT licensed.

**The current build, and every earlier one: <https://sightless-coders.github.io/mods/umineko-access/>**

That page is built from the releases themselves, so it always names the current build, and it lists
every older build with its own link, newest first. Nothing is deleted, so if a bug report comes from a
build someone was sent a while ago, that exact build can still be downloaded.

This repository holds several unrelated projects, and GitHub only marks a full release as "Latest", so
the badge on the releases page belongs to another project. Use the page above, not the badge.

## With the 7th Mod translation

Install **7th Mod** first, then run `Install-UminekoAccess.cmd` in the same game folder. There is no
choice to make between them: this mod's engine is 7th Mod's own engine with the reading patch applied,
so a player keeps the translation and gets the reading.

Run the installer again after any 7th Mod update. 7th Mod's installer puts its own engine back, which is
what it should do; ours goes on afterwards. Nothing else is touched, and the backup the installer makes
is never replaced.

Status: test build, being played by testers on the Steam install of the **Answer Arcs** (Chiru,
episodes 5-8). The **Question Arcs** (episodes 1-4) has not been run with this build, so treat it as
unproven. Menus read with their labels, dialogue reads with its speaker, and the reader says at
startup which voice it is using.

**What the recent builds changed.** 0.15 fixed a two-hander where each speaker inherited the other's
name. 0.16 read each page while it was on screen and fixed the arrow keys, which had been wired
backwards so every menu walked the wrong way. 0.17 put back the page hand-over that 0.16 broke on the
Answer Arcs. 0.4 was the build that made the menus usable at all: the engine function that moves the
pointer between buttons with the arrow keys had been stubbed out, and it is implemented now.

0.3 fixed the reader, which used to die on its first pass, and made the engine report its script, its
startup and every page it draws. 0.2 was the first build that could say why it failed at all.

## Why this exists

The forum's ideas thread asked for Umineko. It does not run on Ren'Py, so the reader we use for
Ren'Py games does not carry over. It runs on **Ponscripter**, 07th-mod's fork of ONScripter, and that
is what this patches.

07th Mod tried this themselves and stopped. Their fork has a `screen-readers` branch whose first commit
is "Initial screen-reader text retrieval. Very much WIP"; it is 245 commits behind their `mod` branch
and has not moved since. That is why this is a patch of its own on their current engine rather than a
change to that branch.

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

- **It has been played, but not widely.** Testers are running it on the Steam installs of both
  halves. What is still unproven is the Answer Arcs folder, where nobody has run it yet.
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

See [INSTALL.md](https://github.com/sightless-coders/mods/blob/umineko-access/INSTALL.md). Short version: back up the engine exe, put `ponscr.exe` in its place
under the same name, put `UminekoReader.exe` next to it, start both.

## Building

    dotnet build reader/UminekoReader.csproj -c Release

The engine needs MSYS2's 32-bit mingw, `./configure` and `make` in a clone of the fork at `ba457e42`
with the four patches applied in order; `.github/workflows/build.yml` does exactly that on a Windows
runner and puts the zip in a release.

## Licence

MIT. Our own code. No game files, no game content, no game code. `reader/Nvda.cs` is MIT code from
Nornageste-mh/Framework, credited in that file.
