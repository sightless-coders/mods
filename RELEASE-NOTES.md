# Umineko access 0.25 (test build)

0.24 fixed the missing first character and the empty records, and made line by line read together
with the voice. It then read each line again every time the engine drew another character, so the
reader said "y", "yo", "you", "you w" and so on until the line was finished. This fixes that.

## What was wrong

The bridge wrote the line so far whenever the text on screen changed, and the engine changes the text
on every character it draws. So one line became thirty records, each a little longer than the last,
each with the speaker's name on it.

## The fix

Nothing is written while a line is still being drawn. A line is written once, when it has stopped
being drawn: either the engine ends it with a newline, the page ends, or the text has been quiet for a
quarter of a second, which is how the last line of a page ends on this script. A quarter of a second
rather than a single frame, because the engine pauses inside a line while it draws and a pause is not
an end.

The voice wait is unchanged and still works: the record is written when the line ends and held until
the line's own voice stops.

## Checked before publishing

- patches 01 through 28 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness, a line drawn one character at a time with a pause in the middle: one record, with
  the whole sentence, and held reading the time the line took to draw
- bridge harness, the same line when a second caller reports an empty page between draws: still one
  record
- bridge harness, a page of several lines: one record per line, in order, the line of dots silent
- bridge harness, a line with a 2 second voice: the record waits for the voice and held reads 2280 ms

## One thing this build does not do

A line cut off half-drawn because the page changes under it is not written. Writing it there is what
caused the repeated prefixes in 0.24, and a half line said aloud is worse than one that is not said.
If a line goes missing at a page change, that is the place to look, and it needs a different guard
than the one that failed.

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. What the log
will show if it is still wrong: records whose text is a prefix of the next one.

## What to send back

Line by line: whether each line is said once, in order, together with its voice.
