# Umineko access 0.24 (test build)

0.23 makes line by line wait for the voice. The log from 0.22 showed three more faults in the same
place, and this fixes them. Whole-page mode is untouched.

## A line lost its first character, and some came out empty

The hand-over was adding up what the engine drew, fragment by fragment, and working out which part
was new. That arithmetic is where the first character went: the fragment that carried the start of a
line was treated as the end of the one before it. Of 113 lines in the log, 20 began with a space where
the first letter should have been, and 24 were empty.

Lines are now taken straight from the page text, which is the engine's own record of what is on
screen: every newline ends a line, and the part after the last newline is the line still being drawn.
No arithmetic, no lost character. A line that is only dots or spaces is not written at all, so there
are no empty records left.

## The reader cut off the line before it

The reader interrupted its own speech to say each new line, so a line that arrived while the previous
one was still being spoken threw the rest of it away. That is the other way text went missing. A
dialogue line is now queued behind the one before it; focus, menus and choices still interrupt,
because those are answers to what the player just did.

## Checked before publishing

- patches 01 through 27 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness, the shapes from the log: a page drawn one character at a time gives one record per
  line, the indented line keeps its first letter and loses only the indent, a line of dots writes
  nothing, a page-ending line with no newline is written, and no record is empty
- bridge harness, a line with a 2 second voice: nothing is written while the voice plays, and `held`
  reads 2280 ms
- the channel the voice starts on is the one the engine is given to watch, so the wait sees the voice
  that is actually playing

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. What the log
will show if it is still wrong: a record that begins with a space, an empty record, or `held` close to
zero on a line that has a voice.

## What to send back

Line by line: whether the first word of a line is ever missing, whether any line is skipped, and
whether the speech now follows the voice instead of running over it.
