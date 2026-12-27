# Helping with Umineko Access

## What is here

| file | what it is |
| --- | --- |
| `engine/patches/01-engine.patch` | the mod itself: `src/A11yBridge.cpp` and its header, the call sites in the text, command and right-menu code, and the build files |
| `engine/patches/02-fix1-cbstring.patch` | CBString fixes, applied second |
| `engine/patches/03-fix2-rmenu-music.patch` | right-menu items and music events, applied third |
| `reader/Program.cs` | the console reader: tails the log, decides what to say, hotkeys |
| `reader/Nvda.cs` | NVDA speech backend, MIT code from Nornageste-mh/Framework |
| `.github/workflows/build.yml` | builds both on Windows and publishes the zip |

## Building

    dotnet build reader/UminekoReader.csproj -c Release

The engine: clone `07th-mod/ponscripter-fork`, check out `ba457e42`, apply the three patches in
order, then `./configure` and `make` in MSYS2's MINGW32 shell. MSVC will not build it. The workflow
does the whole thing on windows-latest.

## What we need most

1. **A run report.** Nothing has been run. `TESTING.md` says what to do.
2. **Where the engine shows its text.** If you know ponscripter's text path better than we do, the
   hook points in `01-engine.patch` are the place to look.
3. **The NVDA client file.** The reader looks for `nvdaControllerClient.dll`; NVDA ships
   `nvdaControllerClient64.dll`. Anyone who knows the tidy way to load either name is welcome to it.

## Rules for a change

- No game files, no game assets, no game code. The patches are our code against an open source
  engine; the game is not in this repository.
- Windows first, speech through NVDA with the Windows voice as fallback.
- If a change is unverified, say so in the README, not only in a commit message.

## Licence

MIT. By sending a change you agree it can be released under the same licence.
