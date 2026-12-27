# Installing Coromon Access 0.2

A screen reader for Coromon, for Windows. Two pieces: a mod for the game's own mod loader, and a
small companion that does the talking. Nothing of the game is changed and no game file is touched.

## What you need

- Coromon on Windows, Steam or GOG. Built against 1.5.4; 1.4.x is handled too (see step 4).
- The **chalchiu** mod loader in your Coromon folder, next to `coromon.exe`:
  https://github.com/zreezy/chalchiu-coromon/releases (take the latest release and unzip it into the
  game folder). When it works, the game's window title shows the loader version and a mod count.
- **PowerShell 7**: https://aka.ms/powershell
- NVDA or JAWS. For those, put `Tolk.dll` in the companion folder. Without it the companion falls
  back to the Windows voice, which your screen reader may not read out.

## Where each piece goes

Unzip this file so that the game ends up with this:

    Coromon\
      coromon.exe
      iphlpapi.dll            <- from the chalchiu loader
      mods\
        coromon_access\       <- this zip
          init.lua
          compat.lua
          hooks.lua
          screens.lua
          speech.lua
          status.lua
          text.lua
          companion\
            Start-CoromonAccess.cmd
            coromon-access.ps1
            Tolk.dll          <- optional, you add this

The folder name matters: it must be exactly `coromon_access`, lower case, with the underscore. The
mod writes its speech file inside that folder, and it looks for its own folder by that name.

## One thing first: your game version

Read the version at the bottom of the title screen, or in the window title.

- **Coromon 1.5.4:** keep every mod you have. The title bar should say **7 mod(s) loaded**, and the
  **Mods** button on the title screen opens the settings.
- **Coromon 1.4.x:** delete the folder `mods\mod_info`. The loader's own Mod Info does not run on
  1.4.x: it needs a module 1.4.x does not have (this build supplies a stand-in for that one) and it
  also uses a screen style that only exists in 1.5.x, which crashes the game on the title screen.
  That is the loader's mod, not this one. Without it the title bar says **6 mod(s) loaded**, which is
  expected, and there is no Mods button, so the keys below cannot be rebound. Coromon Access itself
  runs either way.

## Steps

1. Copy the `coromon_access` folder into `Coromon\mods\`.
2. Start the companion: double-click `mods\coromon_access\companion\Start-CoromonAccess.cmd`. A
   window opens and stays open; leave it open while you play. It says which voice it is using and
   which file it is reading.
3. Start the game. The title bar should say **7 mod(s) loaded** on 1.5.4, or **6** on 1.4.x where
   `mod_info` is removed, which is expected.
4. What you should hear, in this order:
   - "Coromon Access is loaded. Press F4 for your gold, F6 for the screen you are on."
   - the name of each screen as it opens
   - dialog text, battle text, and the choices numbered
5. Keys: **F1** say the last line again, **F2** the squad, **F3** where you are, **F4** gold,
   **F6** which screen, **F5** mute. On 1.5.4 they can be changed in the game: **Mods** on the title
   screen, then Coromon Access.

To undo it: delete `mods\coromon_access` and stop the companion window. Nothing else was touched.

## If you hear nothing

The load line tells us which half to look at, so please send:

- `mods\coromon_access\companion.log` (the companion writes it as it runs)
- `mods\coromon_access\speech.txt` (what the mod wrote)
- `chalchiu.log` from the game folder

Heard the load line but nothing after it: the mod is writing and the companion is speaking, so it is
a hook that does not fit your game version, and `chalchiu.log` now names each one. Heard nothing at
all: the companion is the half to look at, and `companion.log` says why.

Send them to the forum thread (https://forum.audiogames.net/topic/61402/game-ideas-mods-open-sourced-project/)
or open an issue at https://github.com/sightless-coders/mods/issues and attach the files.