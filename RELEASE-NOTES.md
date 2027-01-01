# Umineko access 0.49 (test build)

This one is about the log screen again, and this time it may still be silent. Please read the second
half before you judge it.

## What went wrong twice

The log screen has been silent since 0.42. Two builds since then tried to fix it by making it speak
on the way in, and neither of them ever ran. Both looked for the moment the screen opens by checking
the button value the game sends with it, and the game never sends the value they looked for: choosing
an item in the pause menu arrives with that item's own number, four for log, not zero. So the code
sat there, checked a condition that is never true, and did nothing.

That is my error, twice, and it is the reason this build does something different rather than trying
the same thing a third time.

## What this build does

The screen now recognises its own opening: the first time it is called after a menu opens, whatever
button value came with it. When that happens it steps back one page if the page it is on is empty,
and it draws that page through the same path every other history page goes through, so what is said
is what is on the screen.

There is one more thing, and it is the important one for the next report.

## It now says what it had to say

Opening the log writes a record before it draws anything: "history entered, button N, page X chars,
previous page Y chars". If the screen speaks, you get that record and the page. If it stays silent,
the record is still there, and the two numbers say whether the screen found a page to read or opened
on nothing.

Until this build, a silent screen and a screen that never opened left exactly the same file. That is
what made the last two attempts guesswork, and it is why this build exists.

## What to send

Open the pause menu, choose log, press the down arrow once, then the up arrow once, then send both
files, the jsonl and the reader log, whether it spoke or not. The jsonl is the one that matters. If
it spoke, the files prove it. If it did not, the files say why, which is the only thing that will
get this fixed properly rather than by another guess.

## Nothing else changed

Everything after the first call into the screen is exactly 0.47: the same scrolling, the same
buttons, the same exit. Line by line is still on by default, narration only still off, no setting
moves, and the narration only fix confirmed in 0.47 is untouched.
