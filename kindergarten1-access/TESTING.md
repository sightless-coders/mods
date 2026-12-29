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
   route. If it says 0 of everything, the log will say plainly that it found nothing to press on that
   screen. Stop there and send the log: it means this game does not expose its clickables the way this
   plugin expects, and that changes what we build next.
3. On the title screen, press **F6**. It should say how many things it found. Then press the arrow
   keys and Tab: each one should say a label and a count, like "New game, 1 of 3".
4. Press **Enter** on the first one. The menu should react as if you had clicked it.
5. Get into the game and to the first line of dialogue. It should be read once it has finished typing,
   not while it types.
6. Press **F7** to read the whole screen, **F8** to hear the last line again, **F9** to stop it, and
   **F10** to mute.
7. When something new appears (a new screen, a dialogue choice), press **F5** and then the arrow keys,
   and see whether the things you can click are in the list. The cursor should stay on the same thing
   it was on when the screen only grows or scrolls.

## If the mouse fallback misbehaves

Some screens may be reachable only by a real mouse click, which moves the cursor. If you see the
cursor jump on its own, or the game reacts in the wrong place, or it clicks something you did not
pick: open `BepInEx\config\sightlesscoders.kindergarten1access.cfg`, set
`Use the real mouse when a thing has no click handler` to `false`, and restart the game. Everything
else keeps working, and the log will say that a press needed the mouse and was refused. Send us the
log either way; a screen that needs the mouse is worth knowing about.

## What to send back

- The `Keyboard mode probe:` line, exactly as it appears
- Which of the seven steps worked, and the first one that did not
- `BepInEx\LogOutput.log`
- Which build of the game you have, and whether it is Steam or somewhere else
- One example of a thing you could click with the mouse but the cursor never reached, and one that
  the reader said badly (fragments, repeated, or nothing)
- Whether you had to turn the real mouse off, and on which screen

The probe line matters more than the speech. Without it we are guessing about the game's input.
