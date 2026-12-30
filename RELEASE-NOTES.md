# Umineko access 0.32 (test build)

Three small things from the 0.31 run. None of them is a crash; all of them are the kind of wrongness
that makes a mod feel unfinished.

## Page numbers, whatever the case

The save and load screens still said "Page1" to "Page5". The rule that turns a numbered button into
words compared the word case-sensitively, and the script spells this one with a capital: Page1. The
rule now ignores case, in the engine and in the reader, so it says page 1.

## No more "the log has no pages in it yet"

The reader said that at the start of every run. It was meant to explain a reader started late against
an empty log, and in practice it was a line of noise in a log people send us. It is written to the
reader's own log now and not spoken.

## A redraw does not say the position twice

When a screen was redrawn the engine sent the same focus record again, and the player heard the
button they were already on, twice. In the 0.31 run 42 of the 180 things said were repeats of that
kind. A redraw no longer counts as a move. A real move to a different button still changes what was
last said, so it is still spoken, and moving back to an earlier button is still spoken.

## What this build does not prove

The line by line fix from 0.31 is in this build and still unproven: the 0.31 run was whole page, so
the sentence holding never ran. A line by line run is what tests it.

## Checked before publishing

- patch 35 applies clean on the tree 01 through 34 produce and reproduces the tree it was cut from
- all 35 patches apply in order on ba457e42, checked with git apply --check in a clean clone
- the reader's tail test still runs in the build

## Not checked here

No Windows compiler and no .NET on this machine. The reader and the engine are both compiled by the
workflow and neither has been heard in the game.

## Load is still untested

Nobody has loaded a save with this mod.
