# Accessibility mods: the source branches

Source for the mods published at https://github.com/sightless-coders/mods, which is also where the
code lives: one branch per mod, with `main` holding the page people read and the release zips they
download. This file is the map of those branches.

**One branch per mod.** `main` is this page and the shared notes. Everything else is a mod:

| branch | the game | state |
| --- | --- | --- |
| `coromon-access` | Coromon | v0.1, offline tests pass, never run against the game |
| `kindergarten-access` | Kindergarten 2 and 3 | build started, builds and its tests pass, never run against the game |
| `bloomtown-access` | Bloomtown: A Different Story | build started, builds and its tests pass, never run against the game |
| `rgss-access` | RPG Maker XP, VX and VX Ace | build started: the patcher's Python tests pass, the Ruby tests have not been run, and the loose-file precedence is unconfirmed on a real game |
| `unity-remaster-access` | Unity remasters of old RPG Maker games (Corpse Party 2021 first) | build started: built by Windows CI, never run against a game |
| `umineko-access` | Umineko When They Cry | v0.1: the engine patch and the reader build on Windows CI, which also publishes the zip, and neither has been run against the game |

Crash 4 is an experiment before it is a mod, and the N. Sane Trilogy and Spyro are written off, with
reasons, in [docs/feasibility.md](docs/feasibility.md).

## Rules for every branch

- A README at the branch root saying what the mod does, what it has not been tested on, and what it
  cannot do yet. If nobody has run it against the game, the README says so in the first paragraph.
- Our own code only. No game files, no game assets, no game code copied out of a decompile.
- Windows first, speech through Tolk with the Windows voice as fallback.
- Nothing phones home.
- MIT.
