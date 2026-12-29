# Trying Kindergarten 1 Access

Nobody has run this against the game. If you have Kindergarten 1 on Windows and a screen reader, you
can find out whether it works, and the first thing in the log answers the question we cannot answer
ourselves.

## What you need

- Kindergarten 1 on Windows (say which build you have if you know it: the 2017 release and the current
  one are different Unity versions)
- BepInEx 5.4.x, 64-bit, installed in the game folder, with the game started once and quit
- NVDA or JAWS, and `Tolk.dll` next to the plugin in `BepInEx\plugins\`

## The check, in order

1. Start the game. `BepInEx\LogOutput.log` should contain `Kindergarten 1 Access loaded`, which speech
   it is using, and a line starting `Keyboard mode probe:`.
2. **Send us that probe line before anything else.** It says how many clickables it found and by which
   route. If it says 0 of everything, stop there and send the log: it means this game does not expose
   its clickables the way this plugin expects, and that changes what we build next.
3. On the title screen, press **F6**. It should say how many things it found. Then press the arrow
   keys and Tab: each one should say a label and a count, like "New game, 1 of 3".
4. Press **Enter** on the first one. The menu should react as if you had clicked it.
5. Get into the game and to the first line of dialogue. It should be read once it has finished typing,
   not while it types.
6. Press **F7** to read the whole screen, **F8** to hear the last line again, **F9** to stop it, and
   **F10** to mute.
7. When something new appears (a new screen, a dialogue choice), press **F5** and then the arrow keys,
   and see whether the things you can click are in the list.

## What to send back

- The `Keyboard mode probe:` line, exactly as it appears
- Which of the seven steps worked, and the first one that did not
- `BepInEx\LogOutput.log`
- Which build of the game you have, and whether it is Steam or somewhere else
- One example of a thing you could click with the mouse but the cursor never reached, and one that
  the reader said badly (fragments, repeated, or nothing)

The probe line matters more than the speech. Without it we are guessing about the game's input.
