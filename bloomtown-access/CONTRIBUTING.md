# Helping with Bloomtown Access

What exists is the reader: it speaks the text the game draws. What does not exist is the half that
makes a turn-based RPG playable - the battle options, the map, the calendar. That half needs someone
with the game in front of them.

## What is here

| file | what it is |
| --- | --- |
| `src/Plugin.cs` | the BepInEx plugin: looks at the screen, decides what to say, keys |
| `src/ScreenScanner.cs` | finds the game's text, both Unity's own UI text and TextMeshPro |
| `src/ScreenTextQueue.cs` | decides what is ready to say, what was already said, and in what order |
| `src/Speaker.cs` | speech through Tolk (NVDA, JAWS), then the Windows voice |
| `tests/` | offline tests for `ScreenTextQueue`, no game and no Unity needed |

The reader is the same one as Kindergarten Access. The two are kept in step by hand, which is a
weakness and a fair thing to fix.

## Building and testing

Needs the .NET SDK (8 or newer; the plugin targets .NET Framework 4.7.2).

    dotnet run --project tests/Tests.csproj      # the offline tests
    dotnet build src/BloomtownAccess.csproj      # the plugin DLL

BepInEx 5.4.23.2, 64-bit, is the loader version the one existing Bloomtown mod ships, so that is the
one to install into the game folder.

## What is known to be broken or missing

- **Nobody has played it.** It has never been loaded by the game.
- **Battles are text, not choices.** You hear what happened; nothing says what is selected or what
  the options are unless the game prints them.
- **The map is not addressed.** Bloomtown is walked in 3D, and nothing here says where you can go.
- **The calendar, quests and social links** are read as raw text, with no structure.
- The reader may read fragments if the game splits a line across several text objects.

## What we need most

1. **A Windows tester with Bloomtown.** `TESTING.md` says what to do; the battle section is the one
   that decides whether this becomes a real mod.
2. **Someone who can read the game's assembly.** Bloomtown is Unity Mono, and an existing MIT mod
   (`Albeoris/Memoria.Bloomtown`) already patches it in C#, which proves it can be done. What we need
   is the class and method behind the battle action list and the map/room data. Describe them in
   words; do not send decompiled code.
3. **Someone to merge the reader** with Kindergarten Access's copy, so there is one version of it.

## Sending a change

Fork, one branch per change, pull request. For it to be taken:

- `dotnet run --project tests/Tests.csproj` passes, and new behaviour comes with a test.
- No game files, no game assets, no decompiled code.
- Anything about what to say belongs in `ScreenTextQueue.cs`, where it can be tested.

Bug reports: open an issue with `BepInEx\LogOutput.log` and what you needed to know that you did not
hear.

## Licence

MIT. By sending a change you agree it can be released under the same licence.
