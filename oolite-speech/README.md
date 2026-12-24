# Oolite speech companion

**It is made with AI, so a lot of bugs may arise.**

For **Oolite**, the open source Elite. A companion program that reads live values out of a running
game and speaks them, so the game can be played by ear.

Status: first working build, 24 December 2026, checked against Oolite 1.94.2-7 by running the game
and reading live values out of it.

## What it does

It talks to Oolite's own debug console and speaks what it finds through Tolk (which covers NVDA,
JAWS and the rest), falling back to the Windows voice, then to plain text. It only reads: it never
changes the game, the save or the settings.

- F9: status. Where you are, credits, fuel, cargo space, missiles, shields.
- F10: the whole market, cheapest first: commodity, price and stock.
- F11: the scanner. How many ships, how many have bounties, and the nearest contact with its range
  and bounty.
- F12: the chart browser. Walks every system in the galaxy nearest first and speaks each one; press
  again for the next, until it says "Back at the start."

## Install

1. In Oolite, enable the debug console (the game's own setting for it).
2. Put `Start-EliteSpeech.cmd` and `companion.ps1` in one folder.
3. Start Oolite, then run `Start-EliteSpeech.cmd`.
4. Keys as above. `-Probe status` (see the script's own help) prints one answer and exits, which is
   how to check the connection without playing.

## What is known broken or limited

- Setting a destination in the game from the companion is not done: F12 browses and speaks the
  chart, it does not press the game's own chart keys.
- No buying or selling. Reading is the job.
- Windows only, and it needs Oolite's debug console switched on.

## Licence

Our own code, written from the protocol description in Oolite's header and wiki. No upstream source
copied, no game assets.
