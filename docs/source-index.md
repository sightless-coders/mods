# Accessibility mods: the source branches

Source for the mods published at https://github.com/sightless-coders/mods, which is also where the
code lives: one branch per mod, with `main` holding the page people read and the release zips they
download. This file is the map of those branches.

**One branch per mod.** `main` is this page and the shared notes. Everything else is a mod:

| branch | the game | state |
| --- | --- | --- |
| `coromon-access` | Coromon | v0.1, offline tests pass, never run against the game |

Not here yet, in the order we will get to them: `kindergarten-access` (1, 2 and 3),
`bloomtown-access`. Crash 4 is an experiment before it is a mod, and the N. Sane Trilogy and Spyro
are written off, with reasons, in [docs/feasibility.md](docs/feasibility.md).

## Rules for every branch

- A README at the branch root saying what the mod does, what it has not been tested on, and what it
  cannot do yet. If nobody has run it against the game, the README says so in the first paragraph.
- Our own code only. No game files, no game assets, no game code copied out of a decompile.
- Windows first, speech through Tolk with the Windows voice as fallback.
- Nothing phones home.
- MIT.
