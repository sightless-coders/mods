# Bloomtown Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Bloomtown: A Different Story**. Version 0.1, MIT licensed. It does not
touch a single game file: it is a BepInEx plugin that reads what the game puts on screen and speaks it.

Status: **built, never run against the game.** It compiles and the part that decides what to say has
offline tests. Nobody has played Bloomtown with it, and the game-specific half - battles, the map,
the calendar - is not written.

## What it does

- Speaks each line of text as it appears, once it has stopped changing
- Reads the whole screen on demand, top to bottom then left to right
- Says a line again only when it actually changed
- Stays quiet when there is nothing new

## Keys

| key | what it does |
| --- | --- |
| F7 | read the whole screen |
| F8 | say the last line again |
| F9 | stop speaking |
| F10 | mute or unmute |

Changeable in `BepInEx\config\sightlesscoders.bloomtownaccess.cfg`, with the wait-before-speaking time
and how many lines can be read per look.

There is also an "ignore text containing" setting, semicolon separated, so a noisy label can be
quieted without touching code.

## Install

1. Install **BepInEx 5.4.23.2, 64-bit** into the game folder. That is the version the one existing
   Bloomtown mod (Memoria) ships and is known to work with this build of the game.
2. Run the game once and quit, so BepInEx writes its folders.
3. Copy `BloomtownAccess.dll` into `BepInEx\plugins\`.
4. For NVDA or JAWS, put `Tolk.dll` next to the plugin. Without it the plugin uses the Windows voice.

## What is not done

This is the honest list, and it is long:

- **Battles are read as text, not as choices.** You will hear what a skill says and what happened, but
  nothing tells you which option is selected or how many enemies are left unless the game prints it.
- **The map and the demon world are not addressed.** Bloomtown is walked in 3D. Nothing here says
  where you can go, what is in front of you, or where a door is. This is the same unsolved problem as
  the platformers, in a smaller dose.
- **The calendar, quests and social links are only read as raw text.** No structure, no summaries.
- **It has never been run.** The offline tests cover the decision logic only: what is ready to say,
  what has been said, ordering and limits. See `tests/`.
- The reader is the same one as Kindergarten Access, kept in step by hand. Both are experiments in
  the same shape.

Making this a real mod means the game's assembly in front of someone: decompile it, find the battle
option list and the map/room data, and patch those the way Coromon Access patches Coromon's dialogs.
That work cannot be done blind and has not been done.

## Building

    dotnet build src/BloomtownAccess.csproj -c Release

Needs the .NET SDK. Targets .NET Framework 4.7.2. CI builds it and runs the tests on Windows.

## Helping

It has never been run against the game: see [TESTING.md](TESTING.md) for the steps and what to send
back. The build commands, the known gaps and the work we need help with are in
[CONTRIBUTING.md](CONTRIBUTING.md).

## Licence

MIT. Our own code. No game files, no game content, no game code copied out of a decompile.
