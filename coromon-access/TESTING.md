# Trying Coromon Access

Coromon Access has been run against the game once, on Coromon 1.5.4 (Steam), and almost nothing spoke.
This build is the answer to that report. If you have Coromon on Windows and a screen reader, you are
the person who can find out whether it worked. Here is exactly what to do and what to send back.

## What you need

- Coromon on Windows, Steam or GOG. 1.5.4 is what it is written against.
- The chalchiu mod loader installed in the game folder
- A screen reader: JAWS works with nothing else to install, NVDA needs `Tolk.dll` in the companion
  folder, and the Windows voice is the last resort

Nothing else to install. The companion uses the Windows PowerShell that is already on Windows.

On Coromon 1.4.x, delete `mods\mod_info` before starting: the loader's own Mod Info cannot run on
1.4.x and crashes the game on the title screen. The mod itself runs. See INSTALL.md.

## The check, in order

1. **Before the game**, in `mods\coromon_access\companion\`, double-click
   `Test-CoromonAccess.cmd`. You should hear "Coromon Access companion test. Speaking through JAWS"
   (or through the Windows voice). If you hear that, the talking side works and anything silent later
   is the game's side.
2. Start the companion: `Start-CoromonAccess.cmd`. It should say "Coromon Access companion is
   running. Speaking through JAWS", and its window says which file it is reading.
3. Start the game. As it starts you should hear "Coromon Access is loaded. Press F4 for your gold,
   F6 for the screen you are on." That line means the mod is writing and the companion is reading.
4. Press **F4** in the game. It should say your gold. If it does, the keys work.
5. Open a dialog with an NPC. The line should be read once, whole, not letter by letter.
6. Find a dialog with a choice. The choices should be read numbered.
7. Walk into a new area. The top bar's place name should be read.
8. Open the pause menu. It should say "Pause menu", and each screen you go into should name itself.
9. Get into a battle. The header, the turn's text and the choices should be read.
10. Find the tutorial (a new save starts with it). Its slides should be read.
11. Press **F6** on any screen. It should name the screen you are on.

## What to send back

- Which of the steps worked, and the first one that did not
- `speech.txt` and `companion.log` from `mods\coromon_access\`
- `chalchiu.log` from the game folder; it says whether the mod's writes to `speech.txt` are landing,
  and names every game function the mod could not hook on your version
- One example where the game showed something and nothing was said

Do not tidy anything up first. The messy file is the useful one.
