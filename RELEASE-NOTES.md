# Umineko access 0.19 (test build)

0.18 stopped a failed save from closing the game. This one adds line by line reading, which a tester
asked for: each line as it appears, instead of the whole page once the voices have finished.

## Line by line

The engine now writes every line of dialogue as its own record, as well as the page it belongs to.
The page records are untouched, so a reader that does not know the new ones behaves exactly as it did
in 0.18, and this engine can be used with the 0.18 reader.

A line is held until its own voice stops, then written. Voices are OGG, and the engine decodes them
and plays them on its wave channel (playOGG decodes the file and hands it to playWave on
MIX_WAVE_CHANNEL), so Mix_Playing on that channel really does go false when the voice ends; the check
runs on the frame tick the engine already pumps, with a 30-second cap so a stuck channel cannot
swallow a line. That is what keeps line by line from talking over the acting. A line with no voice
file, which is narration, goes out as soon as it is drawn. If a line's voice is cut off because the
player clicked on, the held line is written first, so the order stays the order on screen.

Only the part of the page that is new is written, and it is worked out from the text rather than the
length: a page drawn again with nothing added - the engine restores the buffer when you come back
from the system menu - writes nothing the second time, and a page that cleared and came back with a
line of the same length is still recognised as a new page.

The wait this replaces is not small. In the run that prompted it, 64 page records averaged 2.8
display lines each, 12 of them were longer than three lines, and the longest was 629 characters over
four paragraphs read as one utterance. That last one is the case that changes most.

Ctrl+Alt+L turns it on and off, and says "Line by line" or "Whole page". It is off unless you turn it
on: most players are listening to the voices, and having the text spoken over them is worse than
waiting.

## The settings file

Both reading settings are now remembered between runs, in a small file next to the reader:

    umineko-reader-settings.txt

It holds two lines, `line by line = on` or `off` and `narration only = on` or `off`, and it is written
whenever either one changes. Deleting it puts both back to off. Nothing else is stored there.

## Checked before publishing

- patch 21 applies clean on ba457e42 after 01 through 20, and the tree it produces is the tree it was
  cut from
- bridge harness, six sequences: three lines of a page come out as three records with their speaker
  and the page-end flag; the page record is still written once; a page that clears does not inherit
  the old page's length; a page redrawn with nothing added writes nothing; a new page whose first line
  is exactly as long as the old page is still a new page; a name line that arrives after its text
  replaces the speaker the voice file suggested
- reader harness: whole-page mode reads the page and ignores the per-line records; line mode reads the
  per-line records and ignores the page; "Saved to slot 3" is read in both modes; two identical lines
  in a row are both read; the settings file is written and read back
- the reader's own tail test still passes

## What to send back

A run with line by line on: whether each line is said once, after its voice and before the next one,
and whether the speaker is right when two characters trade lines. The log now carries both the page
records and the per-line ones.
