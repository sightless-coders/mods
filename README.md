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
Answer Arcs. 0.18 stops a save that cannot be written from closing the game, and says which file it
could not write. 0.19 added line by line reading, off by default, and 0.20 fixed the save folder and
made line by line work on the Answer Arcs. 0.21 fixes 0.20, which closed the game the moment it
opened: it started reading lines before the engine had anywhere to keep them. 0.22 makes line by
line read whole lines: 0.21 handed over each character as the engine drew it. 0.23 waits for each
line's voice before it is read, and stops losing a line when the page changes under it. 0.24 takes
lines straight from the page text, so no line loses its first character and none comes out empty,
and the reader queues a line instead of cutting off the one before it. 0.25 writes a line once, when
it has stopped being drawn, instead of writing it again on every draw. 0.26 stops a wrapped line
from being said twice: when the rest of a line arrives, only the rest is said. 0.27 reads the date and
place banners, which are gone before a line ever finishes, and names the save slot a button is. 0.28
names a speaker only from the game's own name box, so it can never give away a voice the story is
hiding. 0.29 creates the folder the game keeps its save slots in when saves have moved beside the
game. 0.30 makes that folder in whichever save folder is in use, not only in the fallback one, so the
engine's own second copy of a slot stops failing, and a save that does fail now names the folder it
tried to write into. 0.31 says each finished sentence once instead of every fragment of it, and says
the game's own button names as words: save slot, not savearea. 0.32 says page numbers whatever case
the script uses them in, stops announcing an empty log at startup, and stops repeating a button that
was only redrawn. 0.33 writes the reading mode into the reader's log at startup, so a log says whether
it exercised line by line. 0.4 was the build that made the menus usable at all: the
engine function that moves the pointer between buttons with the arrow keys had been stubbed out, and
it is implemented now.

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
| Alt+B | say the last line again |
| Alt+E | stop speaking |
| Alt+I | narration only: skip lines the game already voices. It works with line by line as well as with whole page |
| Alt+U | line by line: say each line as its own voice ends, instead of the whole page |

0.47 fixes narration only with line by line: the game writes a page's lines before the record that
says whether the page was voiced, so the reader was deciding one page behind. The lines now carry
that flag themselves.

**What a fresh install starts with (0.46):** line by line on, narration only off. Line by line is what
a page sounds like read aloud, one line at a time as its voice ends; narration only is the narrower
reading and is turned on when wanted. Both are remembered once you change one, in
`umineko-reader-settings.txt` next to the reader, so a choice you made in an earlier build is kept and
is never flipped by a new default. Delete that file and the defaults come back.
| Alt+G | quit the reader: it asks first, and a second press within five seconds does it |

Two things decide those keys, and both were learned from a tester's logs.

Not Ctrl: the game treats a Ctrl key press as "skip this page" and acts on it the moment the key goes
down, so a Ctrl chord fast-forwards the dialogue before the reader ever sees it.

And not just any letter: the engine ignores the Alt key, but it does read the letter underneath it.
Its own keys include s, which turns fast-forward on, l, which advances the page, and n, which moves a
menu cursor. An Alt chord is invisible to the game only while Windows takes the letter for the
reader, and that can fail silently. B, E, I, U and G are letters the engine never reads at all, so a
key Windows refuses costs the reader that key and nothing else. The reader says so at start if it
could not take one.

In the game itself, the arrow keys move between buttons on a screen that has no text to read, and
Enter or Space presses the one you are on. The reader says "Button 2 of 4" as you move. That is how a
mouse-only screen, such as the language picker, can be answered without a mouse.

On the save and load screens it says which slot each button is - "Save slot 3 of 4" - because the
game's own slot buttons carry no number and there is otherwise no way to know which slot you are on.
It counts the slots on the screen, so the page buttons are not counted as slots.

## How line by line reads a wrapped line

The game lays one line of dialogue out over more than one line on screen, and from the outside the
pause at the wrap looks exactly like the end of a line. Line by line therefore says a wrapped line in
two parts: the first part at the wrap, the rest when the line ends. The same words, in order, with
nothing repeated.

The alternative was to wait for the end of the whole line and say it once. That risks a line the game
never ends the way we expect being not said at all, which is worse than hearing it in two pieces. The
two-part reading is a deliberate choice, made on the tester's word: he preferred it, "instead of
having possible hiccups".

## What is not done

- **Half the game is untested.** Every run so far has been on the Answer Arcs install, by the
  developer and by two testers. The Question Arcs (episodes 1-4) has not been run with this build.
  It may well work; nobody knows yet, and that is the largest unknown here.
- **Saving is confirmed on the developer's install only.** On a tester's Steam install, whose save
  folder is `C:\ProgramData\Umineko4hdz\`, the log shows the slot itself written and the engine's
  optional second copy of it failing, because the `sav` folder inside the save folder was missing.
  The save was real and the reader was right to say so; 0.30 makes that folder, so the failure line
  stops appearing. A save on an install whose own save folder cannot be written at all is still
  unconfirmed, and no tester has yet loaded a save.
- **Loading has not been tried.** Saving has. The load screen, the lookback and the log screen have
  not been exercised at all.
- **A line by line reading works and is still young.** The developer has played it and heard it hold a
  line that was only a name and join it to the next one, so the holding works. It has not yet survived
  a full chapter of play.
- **Where a scene is.** The art carries where a scene is, and a blind player gets none of it. The
  reader names a place only when the picture carries something the words do not, and the table of
  those names is small and hand-made: the chessboard of murders, and whatever a player tells us to
  add. It says the name once when the place changes, just before the next line. Everything else says
  nothing: not a fade, not the title picture, not a room whose name the dialogue is about to give
  itself. Before 0.43 it announced every background and one tester's nine minutes held twenty-four
  announcements, eight of them the word "black".
- **Installing.** From 0.37 the zip carries `Install-UminekoAccess.cmd`, which backs the game's engine
  up once and copies the patched one over it, so a new build no longer needs a rename by hand.
- **The pause menu.** From 0.38 a list of control items is said as a menu with its items and how many
  there are, not as numbered story choices; the script's format marker is stripped. Story choices still
  say choice.
- **Line by line joins a sentence.** 0.31 to 0.34 held the fragments but still said them separately
  when the speaker went from named to empty, which is how the engine marks the rest of a line. 0.35
  treats an empty speaker as the same speaker, so a sentence is said in one utterance.
- **The logs are the point of this build.** The engine writes `umineko-a11y.jsonl` in the game folder
  from the moment it starts, and the reader writes `UminekoReader.log` beside itself. If it does not
  work, send both.
- **NVDA speech needs a file next to the reader.** It looks for `nvdaControllerClient.dll`, which
  NVDA does not ship under that name any more. Copy `nvdaControllerClient64.dll` from NVDA's program
  folder and rename the copy, or the reader falls back to the Windows voice. `INSTALL.md` has the
  steps.
- **It speaks the text, not the meaning.** There is no map of the game's menus, no idea what is
  selected, and no handling of full-screen graphics.
- **The engine patch is pinned.** It applies to `07th-mod/ponscripter-fork` at `ba457e42`, the head
  of their `mod` branch. That is one commit past their latest release (v4.0.1, July 2025) and the commit
  is documentation, so the exe here is their current engine plus the reading patch. Every build compares
  that base against their latest release before it compiles and fails if their engine has moved ahead,
  so a build cannot quietly ship their newer fixes rolled back.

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
