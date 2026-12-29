# Umineko access 0.18 (test build)

0.17 reads on the Answer Arcs. This one is about saving, which has been closing the game since 0.9.

## What closed the game on a save

The engine writes `envdata` and then `global.sav` before it writes the save slot, and stock
ponscripter called `exit(-1)` when `global.sav` could not be written. That exit takes the game down
with no message, no dialog and nothing more in the log, at the instant a save slot is pressed.

The log says the game never went through its own quit path. This engine writes "main: event loop
ended, exiting normally" on a clean shutdown, and that line is missing from all seven sessions in the
0.17 log. The 0.9 and 0.16 logs end the same way: the save screen, a save slot, then nothing.

0.17's notes said the save screen's button order was probably why the game closed. It was not. The
walk order is right now and the game still closed, so the cause was in the save routine.

## What changed

- The game no longer exits when `global.sav` cannot be written. It tries three times, 150 ms apart -
  a virus scanner holding a file it has just seen written makes the final rename fail - and if it
  still fails it says so out loud and stays open. The slot save is written anyway, so a save made
  that way still works.
- The log names the save folder and the exact error for every file the engine writes: the path it
  could not open, the path it could not rename, and why. A failed save used to be invisible.
- A save that works says "Saved to slot N", and one that fails says that instead, so a blind player
  knows which happened without going back to the title screen to look.
- The "Save to this slot? Yes / No" dialog is reported as a screen. It was drawn on a path the
  bridge did not report, so it was completely silent.

## Checked before publishing

- patch 20 applies clean on ba457e42 after 01 through 19, and the tree it produces is the tree it was
  cut from
- the engine job is the first compile of the changed files; the reader is unchanged

## What to send back

One save attempt: `umineko-a11y.jsonl` and `UminekoReader.log`, and whether the game stayed open. If
it stayed open, the log says which file it could not write and why.
