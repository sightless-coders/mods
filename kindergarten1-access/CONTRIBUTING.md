# Working on Kindergarten 1 Access

A BepInEx 5 plugin that gives Kindergarten 1 a keyboard cursor and a screen reader. It is built from
what the scene contains, never from the game's code: nothing here is copied out of a decompile.

## Build and test

    dotnet build src/Kindergarten1Access.csproj -c Release
    dotnet run --project tests/Tests.csproj -c Release

The plugin targets .NET Framework 4.7.2 (Unity's Mono). The tests are a console program and must print
`All checks passed`.

## Where things are

| file | what it is |
| --- | --- |
| `src/Plugin.cs` | BepInEx entry point, settings, keys, the reader loop, the cursor |
| `src/TargetCollector.cs` | finds clickables by all three routes a Unity game can use, and reports counts |
| `src/ClickInvoker.cs` | presses a target: event system, `OnMouseDown`, or a real mouse click |
| `src/ClickTarget.cs` | the target model, reading order, arrow-key movement. No Unity types |
| `src/ScreenScanner.cs` | finds the text on screen (UI Text and TextMeshPro, by name) |
| `src/ScreenTextQueue.cs` | decides what to say and when. No Unity types |
| `src/Speaker.cs` | Tolk (NVDA, JAWS), then the Windows voice, then the log |
| `DESIGN.md` | what is known about the game's input, and what is guessed |

`ClickTarget.cs` and `ScreenTextQueue.cs` deliberately contain no Unity types: that is what lets the
tests run without a game.

## Rules for a change

- **Nothing game-specific.** No class names, no scene names, no assumptions about how this game
  clicks. If a change needs the game's internals, it belongs in `DESIGN.md` as a finding first.
- **The tests must still pass**, and a change to the ordering or navigation rules needs a test that
  fails without it.
- **The probe stays honest.** If a new route is added, it gets its own count in `ProbeResult.Summary`,
  because that line is how a tester tells us what the game does.
- **No new dependency** on `UnityEngine.UI` or TextMeshPro at compile time. They are reached by name
  through reflection, so the plugin loads in a game that has neither.
- **Nothing is copied from the game**, and the licence stays MIT.

## Known gaps

- Never run against the game. Everything about how this game reacts is unconfirmed; see `DESIGN.md`.
- The collection walks every `MonoBehaviour` and `Collider` in the scene. That is fine on a small 2D
  game and has not been measured on this one.
- The reader finds text by component type, not by what the game means by it. Busy screens will be
  noisy, and text split across several components reads as fragments.
- The real-mouse fallback moves the cursor and clicks. It only runs for a target that has a collider
  and no handler, and it is the least tested path here.
