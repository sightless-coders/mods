# Trying Coromon Access

Nobody has run this against the game. If you have Coromon v1.5.4 on Windows and a screen reader, you
are the person who can find out whether it works. Here is exactly what to do and what to send back.

## What you need

- Coromon v1.5.4 on Windows, Steam or GOG
- The chalchiu mod loader installed in the game folder
- NVDA or JAWS, and PowerShell 7 for the companion
- `Tolk.dll` next to the companion if you want it to talk to NVDA or JAWS

On Coromon 1.4.x, delete `mods\mod_info` before starting: the loader's own Mod Info cannot run on
1.4.x and crashes the game on the title screen. The mod itself runs. See INSTALL.md.

## The check, in order

1. Start the companion, then the game. The companion window should say which speech it is using, and
   which file it is reading. If it says "none", it will only print, and that is the first thing to
   report. It also writes `companion.log` beside `speech.txt`: the file it opened, whether the file
   exists, how big it is, every line it spoke, and a "waiting" line every ten seconds.
2. As the game starts you should hear "Coromon Access is loaded. Press F4 for your gold, F6 for the
   screen you are on." If you hear that, the mod is writing and the companion is speaking, and
   anything silent after it is a hook that does not fit your game version. If you hear nothing at
   all, the companion is the half to look at, and its log says why.
3. Press **F4** in the game. It should say your gold. If it does, the mod is loaded and the companion
   is reading the file it writes. If nothing happens, the mod is not loaded: check the game window
   title shows the chalchiu version, and that the folder is called exactly `coromon_access`.
4. Open a dialog with an NPC. The line should be read once, whole, not letter by letter.
5. Find a dialog with a choice. The choices should be read numbered.
6. Get into a battle. The text of the turn should be read as it is written.
7. Press **F6** on any screen. It should name the screen you are on.

## What to send back

- Which of the steps worked, and the first one that did not
- `speech.txt` and `companion.log` from `mods\coromon_access\` after the session
- `chalchiu.log` from the game folder; it now says whether the mod's writes to `speech.txt` are
  landing, and names every game function the mod could not hook on your version
- One example where the game showed something and nothing was said

Do not tidy anything up first. The messy file is the useful one.
