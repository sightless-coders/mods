# Umineko access 0.52 (test build)

A menu now says what is on it when it opens, instead of waiting for you to press an arrow. This is
the first build that changes something you will notice.

## What was wrong underneath everything

Every report of a silent screen has had the same shape, and this is the cause of it. A screen that
appeared said nothing until the player pressed an arrow key: the arrow was the only thing that ever
announced what was on a screen. So a screen you had just opened was silent, and if you pressed Enter
on it - which is what anyone would do - it pressed nothing and closed again.

Nicco's last run shows it plainly. He opened the log four times. Each time the engine recorded the
press, and each time the screen opened and said nothing at all. In the run before, he happened to
press an arrow after opening it, which is the only reason the scroll buttons were ever heard.

## What this build does

A screen announces its buttons when it appears, without a key press. The announcement is made once
per distinct set of buttons, so a redraw does not repeat it, and the first arrow after it says where
you are rather than reading the whole menu again.

So the log screen now speaks as soon as it appears: you will hear what its buttons are the moment it
opens, rather than having to guess that it opened at all.

## What else changed

The per-character drawing record from 0.51 is gone. It did its job - it showed the game drawing the
dialogue text and nothing during the log screen, which confirmed the log is drawn by the game itself
- and it made the log unreadable, so it has been taken out. The activation record stays.

## What is still not fixed

The history text itself is still not read. We know now that Umineko draws its own log screen rather
than using the engine's, so the engine's history code was never the answer. The next question is
what that screen draws its text with, and the answer decides the next build.

## What to do

Open the pause menu, choose log, and see whether the screen speaks as it opens. Then press the down
arrow once and the up arrow once. Send both files whatever happens.

## Nothing else changed

No setting moves. Line by line is still on by default and narration only still off by default.
