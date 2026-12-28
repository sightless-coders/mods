# Umineko access 0.7, test build

**Built and tested before it was uploaded, but not yet run against the game. That is what this build
is for.**

0.6 said the menus would name themselves. On your machine they did not, and this build has the reason.

## What changed

**The menu buttons are named now, and 0.6 could never have found them.** The game keeps each picture
button's own name, and 0.6 did go and read it, but the lookup stopped at the first fifty picture
slots. That number is the game's count of sound channels, not of pictures, and Umineko numbers its
menu bar buttons in the hundreds. So all four came back empty on every screen, whatever their names
were. The lookup now runs to the real picture count, a thousand.

**The four-button bar is system, clear, the sprite toggle, and language.** The sprite toggle switches
between the old and the new picture set, so it reads as "old sprites" or "new sprites" depending on
which one is showing. That order is the game's own, read from its script.

**Every line now carries the speaker's name.** The name comes from the voice file the line plays, and
Umineko names those files after the character: `nan_1e1` is Nanjo, `bea_3e2069` is Beatrice. 0.6 only
understood the older numbered file names, which this release does not use, so every line arrived
nameless. The table of names was built from the game's own script by matching each voice file against
the speaker comment the script keeps beside its line. Where a name could not be established, the line
stays silent rather than guess: a wrong name is worse for you than no name.

**If a button still has no name, the log will say why.** This build writes one line per unnamed
screen, giving each such button's key, type, picture slot and the two name fields the engine holds
for it. Send the log and that line says where the words for that menu are kept.

## Check these first

1. **The four-button bar.** Right arrow through it and you should hear "system, button 1 of 4",
   "clear, button 2 of 4", "old sprites" or "new sprites, button 3 of 4", "language, button 4 of 4".
2. **Story lines.** You should hear the speaker, then the line: "Nanjo. Again. So, you still haven't
   overcome your love of alcohol?"
3. **A menu.** Open one from the bar and walk it.
4. **Send both files whatever happens:** `umineko-a11y.jsonl` and `UminekoReader.log`.

## What this build does not do

- Speaker names cover the whole cast of these story arcs, including Eva-Beatrice and the seven sisters.
  A character whose voice files carry no name in the script stays silent instead of being guessed at.
- A page of text that has two different speakers on it is announced with the last of them. Pages are
  almost always one speaker, but a mixed page will name only one.
- It says what a button is called, not what it does.
- Voices, music and pictures are untouched.
