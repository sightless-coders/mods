# Trying Bloomtown Access

Nobody has run this against the game, and it is only the reader: it speaks the text the game draws,
and nothing more. If you have Bloomtown on Windows and a screen reader, you can find out how far that
gets you.

## What you need

- Bloomtown: A Different Story on Windows
- BepInEx 5.4.23.2, 64-bit, installed in the game folder, with the game started once and quit
- NVDA or JAWS, and `Tolk.dll` next to the plugin in `BepInEx\plugins\`

## The check, in order

1. Start the game. `BepInEx\LogOutput.log` should contain `Bloomtown Access loaded`.
2. Press **F7** on the title screen. It should read what is there.
3. Get into a conversation. Lines should be read once, whole.
4. Open a menu. Say whether the menu is readable: what it says, whether it is in a sensible order,
   and whether you can tell what is selected.
5. Get into a battle and say what you hear: the skills, the options, the enemy, or none of it.

## What to send back

- Which of the five steps worked, and the first one that did not
- `BepInEx\LogOutput.log`
- For step 5 especially: what you heard versus what you needed to know to choose an action

Step 5 is the one that decides whether this becomes a real mod. The reader is the easy half.
