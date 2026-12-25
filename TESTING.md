# Trying Unity Remaster Access

Nobody has run this against a game. The first target is **Corpse Party (2021)**, which is Unity 2020.

## What you need

- The game on Windows
- BepInEx 5.4.x, 64-bit, in the game folder, with the game started once and quit
- NVDA or JAWS, with `Tolk.dll` next to the plugin

## The check, in order

1. Start the game. `BepInEx\LogOutput.log` should say `Unity Remaster Access loaded` and which speech
   it found.
2. Press **F7** on the title screen. It should read what is there. If it says "Nothing on screen", the
   reader cannot see this game's text and that is the thing to report.
3. Get into the story. Lines should be read once, whole, not letter by letter.
4. Open a menu. Say whether it is readable: what it says, in what order, and whether you can tell what
   is selected.
5. Try the game's own controls. Say what you can and cannot do without sight.

## What to send back

- Which of the five steps worked, and the first that did not
- `BepInEx\LogOutput.log`
- One line that was read badly (fragments, repeated, out of order)
- Whether the game is worth the work at all: step 5 decides that, not the reader

Step 5 matters most. A reader on a game you cannot play is not worth polishing.
