# Kindergarten Access 0.2 (test build)

This build says the menu item you move to. Nothing in it has been run against the game yet.

## What was wrong

The first tester reported that F7 read the screen but that walking a menu said nothing. That is not
a fault in the scanning: a menu keeps the same words on screen and moves a highlight, so there is no
new text for a reader that watches text to notice. Before this build a blind player could hear a menu
listed once and then nothing while walking it, which is the same as not having it.

## What this build does

It watches Unity's own selection instead of the screen. Whichever object the game has selected is
read out with the text it carries, or the text of its children, and its position among the items
beside it: "Continue, 2 of 5". When the selection has not moved, nothing is said.

It also writes two lines to `BepInEx\LogOutput.log` when the menus cannot be followed, so a report
can say which case it is rather than "it does not work":

- `selection watcher: this game has no EventSystem` - the menus are not Unity's own UI, and this way
  of following them cannot work there.
- `selection watcher: the game has an EventSystem but nothing selected` - the menus are Unity's, but
  the game never marks what is selected, so there is nothing to follow until it does.

## What is not proven

Everything. The plugin has never been run against Kindergarten 1, 2 or 3. The decision logic - what
to say, what has already been said, the label and the position - has offline tests, and the plugin
compiles against BepInEx 5 and Unity. That is not the same as hearing it work.

Two things in particular are guesses until someone runs it. Whether the games keep what is selected
on Unity's EventSystem at all, and whether a menu item's words are on the object itself or split
across children. The two log lines above are there to answer the first of those.

## What to send

`BepInEx\LogOutput.log` from a run where you opened a menu and walked it, whether it spoke or not.
That file says whether the game has an EventSystem, whether anything was selected, and what the
plugin did with it.

## Part 1 is still not covered

Kindergarten 1 has no keyboard mode, so there is nothing for a reader to follow there. Parts 2 and 3
have one and that is what this build is for. Part 1 needs a keyboard mode built for it before speech
can be added to it, and that is a separate job.

## Install

1. Install BepInEx 5.4.x, 64-bit, into the game folder, next to the game's `.exe`. Start the game
   once and quit, so BepInEx writes its folders.
2. Copy everything in this zip into `BepInEx\plugins\`. The DLL is the plugin, `Tolk.dll` and the two
   libraries beside it are what let it speak through NVDA or JAWS. Without Tolk the plugin uses the
   Windows voice.
3. Start the game.

F7 reads the whole screen, F8 repeats the last line, F9 stops speaking, F10 mutes. All four can be
changed in `BepInEx\config\sightlesscoders.kindergartenaccess.cfg`.
