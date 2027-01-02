# Kindergarten 1 Access

**It is made with AI, so a lot of bugs may arise.**

A keyboard mode and a screen reader for **Kindergarten 1**. Version 0.1, MIT licensed. It changes no
game file: it is a BepInEx plugin.

Status: **built, never run against the game.** It compiles against BepInEx 5 and Unity, and the part
that decides what to say and where to move has offline tests that pass. Nobody has played
Kindergarten 1 with it. See `DESIGN.md` for why this one is a different job from our Kindergarten 2
and 3 mod.

## Why this exists

Kindergarten 1 has no keyboard controls at all, so a screen reader alone would read the screen and
still leave you unable to play. This plugin adds the missing half: a cursor that moves between the
things on screen, says what each one is, and presses the one you pick. The reader sits on top of it,
the same reader as our other Unity mods.

## What it does

- Moves a cursor between everything clickable, with the arrow keys or Tab, and says each one with its
  place in the list: "Continue, 3 of 12".
- Presses the one you are on with Enter.
- Speaks the game's text as it appears, once it has stopped changing.
- Reads the whole screen on demand, top to bottom then left to right.
- Says nothing twice, and stays quiet when there is nothing new.

## Keys

| key | what it does |
| --- | --- |
| arrow keys | move the cursor between clickable things |
| Enter | press the thing you are on |
| Tab / Shift+Tab | next / previous thing in reading order |
| F5 | look for things to press again |
| F6 | say what was found, and where you are |
| F7 | read the whole screen |
| F8 | say the last line again |
| F9 | stop speaking |
| F10 | mute or unmute |

All of them are changeable in `BepInEx\config\sightlesscoders.kindergarten1access.cfg`.

One setting matters: **Use the real mouse when a thing has no click handler**, off by default. Some
games work out what was clicked themselves, and for those a real click is the only way in, so the
plugin can move the cursor and click. That is off until you turn it on, because it moves the cursor
and a click is not always undoable. With it off, pressing something that needs it says it was refused
rather than clicking something you did not pick.

## Install

1. Install **BepInEx 5.4.x** (the 64-bit build) into the game folder, next to the game's `.exe`. See
   https://docs.bepinex.dev/articles/user_guide/installation/index.html. Run the game once and quit,
   so BepInEx writes its folders.
2. Copy `Kindergarten1Access.dll` into `BepInEx\plugins\`.
3. For NVDA or JAWS, put `Tolk.dll` next to the plugin in `BepInEx\plugins\`. Without it the plugin
   uses the Windows voice.
4. Start the game. `BepInEx\LogOutput.log` should contain `Kindergarten 1 Access loaded` and a
   `Keyboard mode probe:` line saying how many clickables it found.

## What is not done

- **It has never been run.** Nothing here has been tested against the real game.
- **Nobody knows how Kindergarten 1 takes its clicks.** The plugin covers all three routes a Unity
  game can use and reports which one this game actually has; see `DESIGN.md`. If the probe reports
  nothing reachable, that is the finding, and the next step is different from this one.
- **It speaks what is drawn, not what it means.** A line is read as the game's text in screen order.
  There is no "where am I" beyond the cursor position and the count.
- **Keyboard navigation of the cursor is by screen position**, so a game that scatters clickables
  around the screen will move around more than a tidy menu would.

## Building

    dotnet build src/Kindergarten1Access.csproj -c Release

Needs the .NET SDK. The plugin targets .NET Framework 4.7.2, the runtime Unity's Mono provides. The
offline tests are a plain console program:

    dotnet run --project tests/Tests.csproj -c Release

## Licence

MIT. Our own code. No game files, no game content, no game code copied out of a decompile.
