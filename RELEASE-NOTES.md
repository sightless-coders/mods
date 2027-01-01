# Umineko access 0.46 (test build)

Line by line is now what a fresh install starts with, and narration only is not.

## What changed

Line by line on, narration only off, for anyone who has not chosen. Line by line is what a page
sounds like read aloud: each line as its own voice ends, instead of the whole page arriving at once.
Narration only is the narrower reading - it skips the pages the game already voices - and it is still
there on Alt+I for anyone who wants it.

## What it does not do to you

A setting you have already changed is kept. The two modes live in `umineko-reader-settings.txt` next
to the reader, written only when you change one, and a file that is there wins over the new default.
So a player who turned narration only on keeps it, and a player who turned line by line off keeps it
off. Delete the file and the new defaults come back. The build checks both of those in its own test:
a fresh install starts in the new defaults, and a saved choice is not overridden.

## Where it came from

Nicco raised this three times, at 0.40, 0.43 and 0.45: line by line was off while narration only was
on from the start. A point that comes back three times is the design answering, not a preference, so
this is his change. He also confirmed that Alt+G's timing is right and that the log menu's wording is
right, so both of those are closed.

## Still true

Nothing here has been played since 0.44. Line by line is on for everyone now, so a bug that only
appears in that mode is a bug everyone will meet: if a line is skipped, doubled or read in the wrong
order, the log says which mode was running and which records arrived.
