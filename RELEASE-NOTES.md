# Umineko access 0.47 (test build)

Narration only now works with line by line, which it has not since the two modes first met.

## What was wrong

The game writes a page's lines one at a time as they are drawn, and writes the page's own record
when the page is finished. The page record is the only record that says whether the game voiced the
page, and narration only needs that answer to know what to skip. A line-by-line read speaks the
lines as they arrive, so it was deciding with the previous page's answer: it skipped a narration
page that followed a voiced one, and read a voiced page that followed a narration one. One page
behind, every page.

Nicco has reported this since 0.40 and nobody could reproduce it, because it is not about what the
reader does with a page - it is about the order the records arrive in.

## The fix

The engine now puts the page's voiced flag on each line as it writes it, at the moment the line is
written, when the answer is already known. The reader uses the flag on the line it is speaking and
falls back to the page record when a line does not carry one, so a reader updated without a new
engine keeps working exactly as it did.

## The test that should have caught it

The old test fixture had the page record before its lines. The game never writes that order, so the
test was checking a sequence that cannot happen, which is how this reached a tester. The fixture is
now built from Nicco's own records from 1 January, in the order the game wrote them, and the test
runs twice: once with the flag on the lines, and once without it, for older engines.

## Confirmed by the reporter

Nicco, who has reported this since 0.40, on 1 January at 11:36 PM, eighty minutes after this build
went up: "Okay, apart from the logs menu and the crash I mentioned earlier, everything seems to be
working perfectly now." That is the fix confirmed on the machine that had the fault.

## Nothing else changed

Line by line is still on by default and narration only still off. This build changes no setting.
