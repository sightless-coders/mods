# Umineko access 0.23 (test build)

0.22 reads whole lines in line by line mode. Two things were wrong with it, and both are fixed
here: the speech did not wait for the voice, and a line could go missing.

## The speech talked over the voice

A line is held until its own voice stops, and that hold was watching one fixed mixer channel. The
voice does not play there. It plays on whatever channel the sound was started on, so the hold saw
silence, wrote the line at once, and the reader said it while the voice was still acting. The engine
now passes the channel the voice started on and the hold watches that one.

## A line could go missing

0.22 writes a line when the engine ends it with a newline. Two shapes of line never get one:

- the last line of a page, which ends when the page ends rather than with a newline
- a line cut off when the page is replaced under it: a name box, a choice, a lookback, or the next
  page arriving

The first is now written as soon as the text stops growing, which is two quiet frames after the last
character; one quiet frame was not enough, because the engine pauses inside a line while it draws it.
The second is written before the new text starts, so the order on screen is the order that is read.

## Checked before publishing

- patches 01 through 26 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness, a line with a 2 second voice: nothing is written while the voice plays, the record
  appears when it stops, and `held` reads 2280 ms
- bridge harness, a page whose last line has no newline: the line is written
- bridge harness, a line cut off by the page being replaced: it is written before the new text
- bridge harness, the channel bookkeeping: the channel the voice started on is the one the engine
  is given to watch
- the changed engine files compile clean against the engine's own headers, and the first version of
  this patch did not: a declaration inside a `case` of the event loop stopped the build, which is
  what the check is for

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. What the log
will show if the voice wait is still wrong: `held` close to zero on lines that have a voice.

## What to send back

Line by line: whether the speech waits for the voice now, and whether any line goes missing. A log
from a run where a line disappeared would say which one.
