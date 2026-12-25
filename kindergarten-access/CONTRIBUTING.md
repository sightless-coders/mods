# Helping with Kindergarten Access

The plugin is written and it compiles; what it has never done is run against Kindergarten. The most
useful thing anyone can do is try it and say what happened. After that, the game's own dialogue code
is the missing knowledge.

## What is here

| file | what it is |
| --- | --- |
| `src/Plugin.cs` | the BepInEx plugin: looks at the screen, decides what to say, keys |
| `src/ScreenScanner.cs` | finds the game's text, both Unity's own UI text and TextMeshPro |
| `src/ScreenTextQueue.cs` | decides what is ready to say, what was already said, and in what order |
| `src/Speaker.cs` | speech through Tolk (NVDA, JAWS), then the Windows voice |
| `tests/` | offline tests for `ScreenTextQueue`, which needs no game and no Unity |

The interesting logic is in `ScreenTextQueue.cs`, and it has no Unity types in it on purpose, so it
can be tested without a game. Everything that touches Unity is thin.

## Building and testing

Needs the .NET SDK (8 or newer; the plugin itself targets .NET Framework 4.7.2, which is what Unity's
Mono provides).

    dotnet run --project tests/Tests.csproj      # the offline tests
    dotnet build src/KindergartenAccess.csproj   # the plugin DLL

The build pulls `BepInEx.Core` and `UnityEngine.Modules` from NuGet for compiling only, so the output
is just `KindergartenAccess.dll`. Nothing of Unity's is shipped next to it. CI does the same on
Windows: `.github/workflows/build.yml`.

## What is known to be broken or missing

- **Nobody has played it.** It has never been loaded by the game.
- **It may read fragments.** If Kindergarten draws one line of dialogue across several text objects,
  it will be spoken in pieces. That is a guess until someone runs it.
- **There is no navigation.** The plugin reads the screen; it does not move between the things you can
  click. Whether that is needed depends on the game's own keyboard mode, which we know nothing about.
- **Part 1 is not covered.** It needs a keyboard mode built as well as the speech, and that is a
  separate job that has not started.
- Menus with a lot of decoration will be noisy, and there is no "what can I click" yet.

## What we need most

1. **A Windows tester with Kindergarten 2 or 3.** `TESTING.md` says what to do and what to send back,
   and the most valuable answer is about the game's keyboard mode, not the speech.
2. **Someone who can read the game's assembly.** `Kindergarten_Data\Managed\Assembly-CSharp.dll`
   decompiles cleanly. Knowing the class and method that shows dialogue and the one that handles a
   click would turn this from a screen reader into a game reader. Describe what you find in words;
   do not send us the decompiled code.
3. **A tester for part 1**, to say whether it can be played with a mouse alone, which decides how
   much keyboard work it needs.

## Sending a change

Fork, one branch per change, pull request. For a pull request to be taken:

- `dotnet run --project tests/Tests.csproj` passes, and new behaviour comes with a test.
- No game files, no game assets, no decompiled code, no dumps of the game's classes.
- If your change is about what to say, it belongs in `ScreenTextQueue.cs` where it can be tested.

Bug reports are just as welcome: open an issue with `BepInEx\LogOutput.log` and what you expected to
hear.

## Licence

MIT. By sending a change you agree it can be released under the same licence.
