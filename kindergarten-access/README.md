# Kindergarten Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Kindergarten 2 and 3**. Version 0.2, MIT licensed. It does not touch a
single game file: it is a BepInEx plugin that reads what the game puts on screen and speaks it.

Status: **built, never run against the game.** The plugin compiles against BepInEx 5 and Unity, and
the part that decides what to say has offline tests. Nobody has played Kindergarten with it.

## What it does

- Speaks each line of text as it appears, once it has stopped changing (the game types dialogue one
  letter at a time, and reading that letter by letter is useless)
- Says the item you have moved to in a menu, with its position: "Continue, 2 of 5". A menu does not
  change its text when the highlight moves, so before 0.2 the reader had nothing new to say while a
  player walked one
- Reads the whole screen on demand, top to bottom then left to right
- Says the same line twice only if it actually changed
- Stays quiet when it has nothing new to say

## Keys

| key | what it does |
| --- | --- |
| F7 | read the whole screen |
| F8 | say the last line again |
| F9 | stop speaking |
| F10 | mute or unmute |

All four are changeable in `BepInEx\config\sightlesscoders.kindergartenaccess.cfg`, along with how
long a line has to stop changing before it is read.

There is also an "ignore text containing" setting, semicolon separated, so a noisy label can be
quieted without touching code.

## Install

1. Install **BepInEx 5.4.x** (the 64-bit build) into the game folder, next to the game's `.exe`. See
   https://docs.bepinex.dev/articles/user_guide/installation/index.html. Run the game once and quit,
   so BepInEx writes its folders.
2. Copy `KindergartenAccess.dll` into `BepInEx\plugins\`.
3. For NVDA or JAWS, put `Tolk.dll` next to the plugin in `BepInEx\plugins\`. Without it the plugin
   uses the Windows voice.
4. Start the game.

## What is not done

- **Nothing is known about the game's own keyboard mode.** The forum says parts 2 and 3 have one; the
  plugin does not add or change navigation. If the keyboard mode does not let you move between the
  things you can click, this plugin will read the screen but you still will not be able to play.
- **Part 1 is not covered.** It has no keyboard mode according to the forum request, so it needs one
  built as well as the speech. That is a separate job and it is not started.
- **It speaks what is drawn, not what it means.** A line is read as the game's text, in screen order.
  Menus with a lot of decoration will be noisy. The selected item is read as the game reports it, which
  is the item itself and its position; it is not a map of what each menu does.
- **It has never been run.** The offline tests cover the decision logic only: what is ready to say,
  what has already been said, ordering and limits. See `tests/`.
- The game's own text may be split across several text objects per line, which would read as
  fragments. That is a guess until someone runs it.

## Menus, and why 0.2 exists

The first tester reported that F7 read the screen but moving through a menu said nothing. That is
not a fault in the scanning: a menu keeps the same words on screen and moves a highlight, so there is
no new text to read.

Coromon had the same fault and was fixed by wrapping the one function that builds its lists. The
Kindergarten games have no such function to wrap, at least none that can be found without their own
assemblies, so this reads Unity's EventSystem instead: whichever object the game has selected is
looked up, its text read from it or from its children, and its position counted among the items
beside it. Both are looked up by name through reflection, so nothing here depends on how a particular
game was built.

What that means for the three parts:

- **Part 2 and 3** are the ones this covers. If their keyboard mode moves the game's own selection,
  the menu announces as it moves.
- **Part 1** is not covered, and this does not change that: it has no keyboard mode to move a
  selection with, so there is nothing here for the watcher to follow. It needs its own navigation
  built first.
- If a game turns out to build its menus some other way again, `BepInEx\LogOutput.log` says which:
  `selection watcher: this game has no EventSystem` means the menus are not Unity's own, and
  `nothing selected` means the selection never moves. That is the answer to send back.

## Building

    dotnet build src/KindergartenAccess.csproj -c Release

Needs the .NET SDK. The plugin targets .NET Framework 4.7.2, the runtime Unity's Mono provides. CI
builds it and runs the tests on Windows: `.github/workflows/build.yml`.

## Helping

It has never been run against the game, so the most useful thing anyone can do is try it: see
[TESTING.md](TESTING.md). If you want to change the code, the build commands, the known gaps and what
we need most are in [CONTRIBUTING.md](CONTRIBUTING.md).

## Licence

MIT. Our own code. No game files, no game content, no game code copied out of a decompile.
