# Umineko access 0.22 (test build)

0.21 launches, saves, and reads pages. In line by line mode it spelled the dialogue out letter by
letter, and this fixes that. Page mode is unchanged.

## What was wrong

The engine draws a line one character at a time, and the per-line hand-over in 0.21 ran on every one
of those draws. So the bridge was handed a fragment each time, worked out that the fragment was new
text, and wrote it out: one record per letter. The reader said each record as it arrived, which is
why the dialogue came out spelled. The tester's log is unambiguous: of 755 line records, 745 hold a
single character, and the first six read N, o, t, i, c, e.

That also explains the second thing in the log. Every record carried `held: 0`, because a record
holding one letter has no voice to wait for: the voice wait had nothing to wait on.

## The fix

The hand-over now adds what it is given to the line being drawn and only writes a record when the
line has ended. The engine writes a newline at the end of every line, and the end of a page hands
over whatever is left of its last line, so nothing is dropped and nothing is split.

`held` now means what it was meant to mean: the time from the line's first character to the moment
its record is written, which is the line's own voice when the voice wait is working.

## Checked before publishing

- the whole series, patches 01 through 25, applies clean on ba457e42 and produces the tree it was cut
  from
- bridge harness, drawing a line one character at a time: exactly one record per line, spaces intact,
  three lines give three records in order, and the last line of a page is written at the page end
- bridge harness, voice wait: with the voice playing after the line is drawn, the record waits for it
  and `held` reads 2205 ms for a 2 second voice
- page mode is untouched: it is a different code path, and the reader still reads pages in whole-page
  mode

## Not checked here

There is no Windows compiler on this machine, so this has not been run against the real game. What
the log will show if it is still wrong: records whose `text` is one character, or `held` that stays 0
on lines that have voices.

## What to send back

Line by line again: whether each line is said as a sentence, and whether the log's `held` numbers are
now around the length of a spoken line rather than 0.
