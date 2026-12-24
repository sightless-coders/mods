# HCR Access

**It is made with AI, so a lot of bugs may arise.**

An external reader for **Hill Climb Racing on PC**. It reads a few numbers out of the running game
and speaks them through NVDA, or the Windows voice when NVDA is not running. It never writes to the
game's memory, never injects code and never touches the installed package.

Download: [hcr-access.zip](https://github.com/sightless-coders/mods/releases/download/hcr-access-v0.2/hcr-access.zip)

## Read this first

- It is written for the **Microsoft Store build 1.41.1.0 x86**. The offsets are addresses inside
  that build; another build will not match.
- **Nobody has run it against the game.** The addresses for coins and gems were confirmed on that
  build; fuel is a pointer chain that is probably right but was never confirmed on a real game, so
  if it reads a number that is not a sensible percentage it stays silent instead of speaking
  nonsense. Distance has no confirmed address at all, and the reader says "not mapped" rather than
  guessing.
- It is PowerShell 7. You need PowerShell 7 installed.

## What it reads

- Coins and gems, from addresses confirmed on that build, on demand
- Coin and gem pickups, announced as they happen (can be turned off)
- Fuel, through the unconfirmed pointer chain, staying quiet when the number is not sensible
- Which screen you are on, once you have taught it the screens
- "Not mapped" for distance

## Keys

Ctrl+1 coins, Ctrl+2 gems, Ctrl+3 fuel, Ctrl+0 status, Ctrl+Alt+Q quit. They work while the game
has the focus.

## Teaching it the screens, once, about five minutes

Run `Run-State.cmd`. It says "Screen mapping". For each screen you care about: go to that screen in
the game, come back to the window, press Enter, type a name like "garage", press Enter again. It
records for two seconds and says "Recorded". Do at least two screens, then press Enter on an empty
name to save `state-map.txt`. From then on the reader says the name of the screen whenever it
changes. Adding a screen later means recording all of them again, because the map is rebuilt.

## How to run

Start Hill Climb Racing, then run `Run-HCR-Access.cmd` from the folder. The zip also carries
`Run-Hunt.cmd` (search for an address by watching a value change) and a `tests/` folder with a
self-test and a hunt simulation that need no game and no Windows.

## What is not done

- Fuel warnings, until fuel reads a sensible value
- Distance
- A playthrough: the two tests in `tests/` are the only checks anyone has run, and they were
  written alongside the reader

`config.txt` holds the offsets and the keys, and the README in the zip explains each setting.
