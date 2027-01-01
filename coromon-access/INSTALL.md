# Installing Coromon Access 0.45

A screen reader for Coromon, for Windows. Two pieces: a mod for the game's own mod loader, and a
small companion that does the talking. Nothing of the game is changed and no game file is touched.

## What you need

- Coromon on Windows, Steam or GOG. Built against 1.5.4; 1.4.x is handled too (see step 4).
- The **chalchiu** mod loader in your Coromon folder, next to `coromon.exe`:
  https://github.com/zreezy/chalchiu-coromon/releases (take the latest release and unzip it into the
  game folder). When it works, the game's window title shows the loader version and a mod count.
- A screen reader. **Nothing to install for JAWS**: the companion talks to JAWS directly. **NVDA
  needs `Tolk.dll`, and this zip now carries it** in the companion folder, so there is nothing to
  download. With neither reader, the companion still speaks through the Windows voice.

  The Tolk DLL here is the 64-bit build, which is the one Coromon needs: a 32-bit `Tolk.dll` fails
  with "an attempt was made to load a program with an incorrect format (0x8007000B)", which looks
  like a broken file but only means the wrong one. Tolk is by Davy Kager, GNU Lesser General Public
  Licence v3, redistributed unmodified from https://github.com/dkager/tolk at commit
  e5149f0cb6ef9b941673017e0e7b7c409e485fbe, with `LICENSE-Tolk.txt` beside it.

PowerShell 7 is no longer needed. The companion uses the Windows PowerShell that every Windows
already has.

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
          menu.lua
          speech.lua
          status.lua
          text.lua
          companion\
            Start-CoromonAccess.cmd
            Test-CoromonAccess.cmd
            coromon-access.ps1
            Tolk.dll          <- shipped here, for NVDA
            nvdaControllerClient64.dll
            SAAPI64.dll
            LICENSE-Tolk.txt

The folder name matters: it must be exactly `coromon_access`, lower case, with the underscore.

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
2. Check that the companion can talk: open `mods\coromon_access\companion\` and double-click
   **Test-CoromonAccess.cmd**. It should say "Coromon Access companion test. Speaking through JAWS"
   (or through the Windows voice). If you hear that, everything on the talking side is working.
3. Start the companion for real: double-click **Start-CoromonAccess.cmd**. A window opens and stays
   open; leave it open while you play. It says which voice it is using and which file it is reading.
4. Start the game. The title bar should say **7 mod(s) loaded** on 1.5.4, or **6** on 1.4.x where
   `mod_info` is removed, which is expected.
5. What you should hear, in this order:
   - "Coromon Access companion is running. Speaking through JAWS."
   - "Coromon Access is loaded. Press F4 for your gold, F6 for the screen you are on."
   - the name of each screen as it opens, including the pause menu
   - dialog text, battle text, the tutorial's slide text, the bars, and the choices numbered
6. Keys: **F1** say the last line again, **F2** the squad, **F3** where you are, **F4** gold, **F6**
   which screen, **F5** mute. On 1.5.4 they can be changed in the game: **Mods** on the title
   screen, then Coromon Access.

To undo it: delete `mods\coromon_access` and stop the companion window. Nothing else was touched.

## If you hear nothing

The companion now says which voice it picked, so the first question is already answered in its
window. It writes `companion.log` beside `speech.txt`: the voice it chose and why, the file it is
reading, every line it spoke, and a note after twenty seconds if the game has sent nothing.

Please send:

- `mods\coromon_access\companion.log` (the companion writes it as it runs)
- `mods\coromon_access\speech.txt` (what the mod wrote)
- `chalchiu.log` from the game folder

Heard the companion's own line but nothing from the game: the talking side works, so the mod is not
writing. `chalchiu.log` says whether its writes to `speech.txt` are landing, and names every game
function the mod could not hook on your version. Heard nothing at all, not even the test line: the
companion is the half to look at, and `companion.log` says which voice it tried and what failed.

Send them to the forum thread (https://forum.audiogames.net/topic/61402/game-ideas-mods-open-sourced-project/)
or open an issue at https://github.com/sightless-coders/mods/issues and attach the files.
