# Umineko access 0.26 (test build)

0.25 writes a line once, when it stops being drawn. It then said the first part of a wrapped line
again when the rest of it arrived: "next game ready." and then "next game ready.  Can you...?".
Eleven records in one run did that, and this fixes it.

## What was wrong

The engine lays one line of dialogue out over more than one line on screen. At the wrap the text goes
quiet, which looks exactly like the end of a line from where the bridge sits, so the part so far was
written. When the rest of the line arrived it was written as the whole line, and the first part was
said a second time.

## The fix

The bridge now remembers what it has already said of the line it is on, and when the rest arrives it
says only the rest. The memory is cleared at every newline, so the next line is untouched. This is a
record of what has been said, not the arithmetic on drawn characters that lost a first letter in 0.22:
nothing is measured or subtracted, the text is only ever cut at the end of what was already said.

## Checked before publishing

- patches 01 through 29 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness, one line wrapped over two display lines with a pause at the wrap: two records,
  "next game ready." and "Can you...?\"", with no record beginning with the one before it
- bridge harness, the next line after a wrapped one: said in full, so the cut resets at the newline
- bridge harness, a page of several lines: one record per line, in order, the line of dots silent
- bridge harness, a line with a 2 second voice: the record waits for the voice and held reads 2280 ms

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. What the log
will show if it is still wrong: a record whose text begins with the text of the one before it.

## What to send back

Line by line: whether a line that wraps is now said once, in order, and whether the voice still waits
for its line.
