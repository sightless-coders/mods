# Umineko access 0.4, test build

**Both halves compile for Windows. Neither has been run against the game.**

The third report from a real Steam install: dialogue reads, and every menu is still a picture you need
a mouse for, so the tester is using OCR to get through the menus. That is the wall this build is for.

## What changed

**The arrow keys now reach buttons.** `shiftCursorOnButton` in the engine was stubbed out with an early
return, so the arrow keys on a screen full of buttons moved nothing and the only way through such a
screen was a mouse. That is why the language picker appeared to need one, and why the game's own menus
did too. The function now walks the real buttons, puts the pointer on the middle of the chosen one, and
tells the reader about it. Enter or Space presses the button you are on, through the engine's existing
keyboard-to-button path.

**The reader says where you are.** Each move writes a focus record and the reader says "Button 2 of 4".
That works even when the buttons are pictures with no text of their own, which is what Umineko's menus
are.

**Dialogue is unchanged.** It already worked in 0.3 and nothing here touches it.

## What to test, in this order

1. **Reach a menu.** Any menu: the language picker if it appears, the title screen's, the in-game
   right-click menu. Press the up and down arrows. You should hear "Button 1 of N", "Button 2 of N",
   and so on, wrapping round at the ends.
2. **Press one.** With the reader naming a button, press Enter or Space. The menu should act on that
   item, not on whatever the pointer happened to be over.
3. **Do it without OCR.** Turn OCR off and get through a menu with the arrow keys and Enter alone. If
   you still need OCR for a particular menu, that menu is the bug report: say which one, and send the
   log.
4. **Check dialogue still reads.** One page of story, one choice, one battle of text, if you get that
   far.

## What to send back

- `umineko-a11y.jsonl` from the game folder, and `UminekoReader.log` from beside the reader.
- Which menu, if any, the arrows still do not reach. The log will show "button focus N of M" lines for
  every menu that works, so the missing ones stand out.
- Whether Enter pressed the button the reader named, or a different one.

## What is proven, and what is not

Proven: the six patches apply to `07th-mod/ponscripter-fork` at `ba457e42`, the engine builds on
Windows CI, the reader builds net48 x64 with no warnings, and the reading pass has a test that runs in
CI.

Not proven: that the arrow keys reach the buttons on a real game. If the menu items are not registered
as buttons, the keys will still do nothing, and the log will say so by having no "button focus" lines.

## Installing

`INSTALL.md` in the zip. Back up the game's engine exe first; that is how you undo it.

## What it needs

Your own copy of Umineko When They Cry. This zip contains no game files and no game content. For NVDA
speech, copy `nvdaControllerClient64.dll` from NVDA's folder into the game folder and rename the copy
to `nvdaControllerClient.dll`.

MIT. Our own code. The engine patches apply to 07th-mod/ponscripter-fork at `ba457e42`.
