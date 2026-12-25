# Helping with Unity Remaster Access

## What is here

| file | what it is |
| --- | --- |
| `src/Plugin.cs` | the BepInEx plugin: looks at the screen, decides what to say, keys, settings |
| `src/ScreenScanner.cs` | finds the game's text, Unity UI or TextMeshPro, by reflection |
| `src/ScreenTextQueue.cs` | decides what is ready to say, what was already said, in what order |
| `src/Speaker.cs` | speech through Tolk, then the Windows voice |
| `tests/` | offline tests for the queue, no game and no Unity needed |

## Building and testing

    dotnet run --project tests/Tests.csproj
    dotnet build src/UnityRemasterAccess.csproj -c Release

Needs the .NET SDK 8 or newer. The plugin targets .NET Framework 4.7.2, which is what Unity's Mono
provides. Nothing of Unity's is shipped next to the DLL.

## What we need most

1. **Testers.** `TESTING.md` says what to do. Corpse Party (2021) first, then any other Unity remaster
   of an RPG Maker game.
2. **A list of which games are Unity and which are RPG Maker MV.** Half the "remasters" are still RPG
   Maker underneath, and Whitestick already covers those. Getting this wrong wastes a tester's evening.
3. **Someone who can read a game's assembly** and say which class draws dialogue, so the reader can
   stop guessing and start knowing what is selected.

## Rules for a change

- `dotnet run --project tests/Tests.csproj` passes, and new behaviour comes with a test.
- No game files, no game assets, no decompiled code in the repository.
- Anything about what to say belongs in `ScreenTextQueue.cs`, where it can be tested.

## Licence

MIT. By sending a change you agree it can be released under the same licence.
