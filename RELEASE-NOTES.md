# Umineko access 0.48 (test build)

The history screen now speaks the page it opens on. This is the screen that opens when you choose
log from the pause menu.

## What was wrong

0.42 was meant to make that screen speak on the way in, and it never did. Its one line ran only if
the page buffer already had text in it at the moment the screen opened, and at that moment it is
empty: the newest buffer is the page being built, not the page on screen. So the guard skipped
itself, the screen drew nothing, and a blind player who chose log heard the two buttons and not one
word of the history.

Nicco's log from 1 January shows it exactly. At 16:25:02 he pressed log and heard "scroll up, button
1 of 1". For the next eleven seconds he heard only button names as he moved between scroll up and
scroll down, and then he left the screen. No page was ever sent to the reader, which is why the
reader said nothing: the reader has spoken history pages since 0.39.

## What changed

The history now opens the way every other history page is drawn, instead of returning before the
drawing. What is said is therefore what is on the screen, because it is the drawing that says it,
and there is no separate guess about which page to read.

Two smaller things came with it. If the newest buffer is empty, the screen opens on the newest page
that has text rather than on nothing. And opening the history is treated as a fresh start, so
pressing log twice in a row says the page again instead of being silent the second time.

## The test that would have caught it

The guard was the bug, so a test that only reads the reader would have passed on 0.42, 0.46 and
0.47: the reader has handled a history record since 0.39 and the engine never sent one. The build
now checks the engine source it actually compiles, and fails if the history entry returns before
the drawing or opens without drawing a page. That check fails on 0.47 and passes on this build.

The reader has its own test as well: a history record that carries the same text as the dialogue
line before it, with no scrolling in between, which must be spoken as history. That is the exact
thing Nicco's log shows was missing.

## Nothing proven yet

Nobody has tested this build. The fault is understood from Nicco's log rather than guessed at, and
the test fails on the build he has, but that is not the same as hearing it work on his machine. If
you have the log screen, please press log and send the log file whether it speaks or not: the log
file is what says which of us is right.

Nothing else changed. Line by line is still on by default and narration only still off. No setting
moves in this build, and the narration only fix confirmed in 0.47 is untouched.
