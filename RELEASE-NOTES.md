# Umineko access 0.50 (test build)

This build adds one line to the log and changes nothing else. It is a diagnostic, not a fix.

## Why

The log screen has now been reported silent twice with a file that cannot say why. In both runs the
engine's records stop at the moment the log item was reached: no history record, no screen record, and
nothing at all after it, while the reader kept running and read the whole file. That leaves three
possibilities which look identical from the outside:

- the key never reached the game,
- the key reached it but the game thought the mouse was over nothing, so it activated nothing,
- the game stopped at that moment.

## What this build does about it

Every attempt to activate anything now writes one line to the log, before any screen code runs:

    activate: enter, over button 4, button 4, menu mode 7, event mode 4

`over button` is what the game believes the pointer is on, `button` is what it is about to activate,
and the two modes say which screen it was on. It is written on the key release, which is the moment
the game acts.

That one line answers the question in a single run. If it is missing when you press Enter on the log
item, the key is not reaching the game. If it is there with `over button 0`, the game did not know
which item you were on. If it is there with the right number and nothing follows it, the game stopped
there and the record says where.

## What to do

Open the pause menu, choose log, press the down arrow once, then the up arrow once, then send both
files, the jsonl and the reader log, whether it spoke or not.

If the log screen does open this time, the files will say so, because 0.49 already writes a record
when it opens: "history entered, button N, page X chars, previous page Y chars".

## Nothing else changed

No setting moves, no behaviour changes, and the reader is the same as 0.49. Line by line is still on
by default and narration only still off by default - a player who has chosen otherwise keeps their
choice, which is how it has been since 0.46. The narration fix confirmed in 0.47 and the log screen
work of 0.49 are untouched.
