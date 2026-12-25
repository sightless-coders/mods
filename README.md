# Unity Remaster Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Unity remasters of old RPG Maker games**. Version 0.1, MIT licensed.

This is the same reader as Kindergarten Access and Bloomtown Access: it speaks the text the game puts
on screen. Status: **never run against any of the games below, and never run inside a game at all.**
The build and the offline tests run on Windows CI (`.github/workflows/build.yml`), and the first run
on this branch passed both: the plugin compiled and the offline tests went green. Nothing has been
run against a game.

## Why this exists

The forum's ideas thread asked for RPG Maker classics and their remasters. Two different things are
called that:

- **RPG Maker MV and MZ games**, remaster or not, are already covered by
  [The Questers' Whitestick](https://github.com/dengopaiv/QuestersWhitestick), which speaks dialogue,
  menus, battles and the map. That includes **Ib (2022)** and **The Witch's House MV**, which look like
  remakes but are still RPG Maker MV underneath.
- **Remasters rebuilt in Unity** are not covered by it, and that is what this is for. The confirmed one
  so far is **Corpse Party (2021)**, which is Unity 2020.

## What it does

- Speaks each line of text as it appears, once it has stopped changing
- Reads the whole screen on demand, top to bottom then left to right
- Says a line again only when it changed
- An "ignore text containing" setting, so a noisy label can be quieted from the config

## Keys

| key | what it does |
| --- | --- |
| F7 | read the whole screen |
| F8 | say the last line again |
| F9 | stop speaking |
| F10 | mute or unmute |

## Install

1. Install **BepInEx 5.4.x, 64-bit** into the game folder and run the game once so BepInEx writes its
   folders.
2. Copy `UnityRemasterAccess.dll` into `BepInEx\plugins\`.
3. For NVDA or JAWS, put `Tolk.dll` next to the plugin. Without it the plugin uses the Windows voice.

## What is not done

- **Nothing here has been run against a game.** Not Corpse Party, not anything else.
- **It reads text, not meaning.** Dialogue and menus come out as the game draws them; nothing knows
  what is selected, what the choices are, or what a puzzle needs.
- **Which games it suits is a guess.** Text-heavy scenes with dialogue boxes are the good case. A
  game that draws its text as pictures, or animates it per character in a custom way, may read badly.
- The reader is a copy of the one in Kindergarten Access and Bloomtown Access, kept in step by hand.

## Building and testing

    dotnet run --project tests/Tests.csproj
    dotnet build src/UnityRemasterAccess.csproj -c Release

Targets .NET Framework 4.7.2. CI does the same on Windows.

## Licence

MIT. Our own code. No game files, no game content, no game code.
