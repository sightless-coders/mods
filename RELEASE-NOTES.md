# Umineko access 0.51 (test build)

This build adds one record to the log and changes nothing else. It is a diagnostic.

## What the last run proved

0.50's record did its job. In Nicco's run the key reaches the game, and it carries the right button:
pressing log is recorded as "activate: enter, over button 138, button 138", the log screen opens, and
its buttons are spoken - "scroll up, button 1 of 1", then "Menu: scroll up, scroll down. 2 buttons."

What it also proved is that the log screen is not the engine's own history. Every activation inside it
records "menu mode 0", which is the engine's "no system screen at all", where the engine's history is
mode 5. The game draws that screen itself, with its own scroll buttons, and the engine's history - the
thing the last four builds were fixing - is never entered in this game at all.

That is why the history has never been spoken and why the last two attempts changed nothing.

## What this build does about it

It records what the game draws, once per sentence, with the first sixty characters:

    text drawn, The old doctor let out a faint sigh... (menu mode 0, event mode 98)

That answers the question the next fix depends on. If the history screen draws text, its lines will
appear in the log with their content, and the next build reads them from the same place. If the screen
appears in the log with no "text drawn" line at all, the history is not text the engine draws - it is
pictures or something else again - and the answer changes completely.

## What to do

Open the pause menu, choose log, press the down arrow once, then the up arrow once, then send both
files. The record fires for dialogue as well, so the jsonl will have several lines; that is expected,
and the ones that matter are the ones between opening the log and leaving it.

## Nothing else changed

No setting moves, no behaviour changes, and the reader is the same as 0.50. Line by line is still on
by default and narration only still off by default.
