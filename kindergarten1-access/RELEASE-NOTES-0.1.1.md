# Kindergarten 1 Access 0.1.1 (test build)

This replaces the 0.1 zip from 29 December, which had been downloaded by two people before this
build existed. It is the same plugin with two changes, so it has its own version rather than being
swapped underneath the old one.

A keyboard mode and a reader for Kindergarten 1. Nothing in it has been run against the game.

## What changed since 0.1

- **The real-mouse fallback is now off by default.** It was on. It moves the player's cursor, and a
  click in a game is not always undoable, so it is turned on deliberately rather than being on for
  everyone on their first run. With it off, pressing something that needs it says it was refused
  instead of clicking.
- **Tolk is in the zip.** 0.1 shipped the DLL alone, so anyone using it had to find and place
  Tolk themselves to get NVDA or JAWS instead of the Windows voice. Everything needed now goes into
  `BepInEx\plugins` in one copy.

## Why this one is different

Kindergarten 2 and 3 have a keyboard mode of their own, so our mod for them only had to speak. Part 1
has no keyboard controls at all: its controls are the mouse. A reader on its own would read the screen
and leave you still unable to play it, so this build adds the missing half - a cursor that moves
between the things on screen, says what each one is, and presses the one you pick.

## What it does

- Arrow keys move a cursor between everything clickable, and each move is spoken with its place in
  the list: "Continue, 3 of 12". Tab and Shift+Tab walk the same list in reading order.
- Enter presses the thing you are on.
- The game's text is read as it appears, once it has stopped changing.
- F7 reads the whole screen, F8 repeats the last line, F9 stops speaking, F10 mutes. F5 looks for
  things to press again, F6 says what was found and where you are.

## Which of the game's click paths this can and cannot reach

A Unity game can react to a click in one of three ways, and which one Kindergarten 1 uses is not
public and we do not hold its code. The plugin covers all three, and this is the honest state of
each:

- **Unity's own UI event interfaces.** Reachable. The plugin finds those objects by name and sends
  the click the same way the mouse would.
- **The older `OnMouseDown` on a collider.** Reachable. Unity calls it by name whatever its access,
  so the plugin can call it too.
- **The game working out the click itself.** Not reachable. There is no component to find and nothing
  to call, so the only way in is to do what a sighted player does: move the real cursor onto the
  object and click. That is in this build as a setting, **off by default**. With it off, pressing
  something that needs it says it was refused instead of clicking. If the probe says the game needs
  it and you turn it on, know that it moves your cursor, and a click is not always undoable.

The first line of the log decides which case this game is: `Keyboard mode probe: N interface
clickables, M clickable objects, H hover only, C plain colliders, R reachable`. Zero across the board
means the clickables are not UI or colliders at all, and this approach cannot reach them - that is a
real answer and it changes what gets built next.

## What is not proven

Everything. The plugin compiles against BepInEx 5 and Unity, and the part that decides what to say
and where the cursor moves has offline tests. Nobody has played Kindergarten 1 with it.

In particular: whether the game's clickables are reachable by any of the routes above, whether the
reader finds the game's text, and whether a press does what a mouse would do in that scene.

## What to send

`BepInEx\LogOutput.log` from a run where you started the game and got as far as you could, whether
anything spoke or not. The `Keyboard mode probe:` line in it is the whole answer to the question this
build exists to ask.

## Install

1. Install BepInEx 5.4.x, 64-bit, into the game folder, next to the game's `.exe`. Start the game
   once and quit, so BepInEx writes its folders.
2. Copy everything in this zip into `BepInEx\plugins\`. `Kindergarten1Access.dll` is the plugin;
   `Tolk.dll` and the two libraries beside it are what let it speak through NVDA or JAWS. Without
   Tolk it uses the Windows voice.
3. Start the game. The log should contain `Kindergarten 1 Access loaded` and the probe line.

All keys and settings are in `BepInEx\config\sightlesscoders.kindergarten1access.cfg`.

## Licence

MIT. Our own code. No game files, no game content, no game code taken from a decompile.
