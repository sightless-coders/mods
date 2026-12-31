# Trying Kindergarten Access

Nobody has run this against the game. If you have Kindergarten 2 or 3 on Windows and a screen reader,
you can find out whether it works. Kindergarten 1 is not covered yet.

## What you need

- Kindergarten 2 or 3 on Windows
- BepInEx 5.4.x, 64-bit, installed in the game folder, with the game started once and quit
- NVDA or JAWS, and `Tolk.dll` next to the plugin in `BepInEx\plugins\`

## The check, in order

1. Start the game. `BepInEx\LogOutput.log` should contain `Kindergarten Access loaded` and say which
   speech it is using.
2. Press **F7**. It should read whatever is on the title screen. If it says "Nothing on screen",
   the reader is not finding the game's text and that is the thing to report.
3. Start the game and get to the first line of dialogue. It should be read once it has finished
   typing, not while it types.
4. Try the game's own keyboard mode. This is the part nobody knows about: can you move between the
   things you can click with the keyboard alone?
   With 0.2, walking a menu should also say the item you are on: "Continue, 2 of 5". If it does not,
   `BepInEx\LogOutput.log` says why, and that line is worth sending: `selection watcher: this game has
   no EventSystem` means the menu is not built from Unity's own UI, and `nothing selected` means the
   game never marks an item as selected while the keyboard moves.
5. Press **F8** to hear the last line again, **F9** to stop it, **F10** to mute.

## What to send back

- Which of the five steps worked, and the first one that did not
- `BepInEx\LogOutput.log`
- Whether the game's own keyboard mode is usable without sight, in your words
- One example of text on screen that was not read, and one that was read badly (fragments, repeated)

The keyboard mode answer matters more than the speech. Without it the reader can read the screen and
you still cannot play.
