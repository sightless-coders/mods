# Installing Coromon Access

Coromon Access is a mod for Coromon's own mod loader, plus a small companion program that does the
talking. It does not change a single game file.

Unzipping this download gives you a folder called `coromon_access` and four documents. Only the folder
goes into the game; the documents are for reading.

## What you need

- **Coromon** on Windows, Steam or GOG. The mod is written against **v1.5.4**.
- The **chalchiu** mod loader, unzipped next to `coromon.exe`:
  https://github.com/zreezy/chalchiu-coromon/releases
- **PowerShell 7** for the companion: https://aka.ms/powershell
- NVDA or JAWS if you want speech through your screen reader. Put `Tolk.dll` next to the companion in
  `companion\` and it will use NVDA or JAWS; without it the companion speaks through the Windows
  voice.

## Steps

1. Install the loader into the Coromon folder, next to `coromon.exe`. When it works, the game window
   title shows the loader version.
2. Copy the folder `coromon_access` from this download into `Coromon\mods\`. Keep the name exactly
   `coromon_access`, with the underscore: the mod finds itself by that name.
3. Start the companion: `coromon_access\companion\Start-CoromonAccess.cmd`.
4. Start the game. You should hear: "Coromon Access is loaded. Press F4 for your gold, F6 for the
   screen you are on."

## Keys

| key | what it does |
| --- | --- |
| F1 | say the last line again |
| F2 | read the squad: name, level, health, fainted |
| F3 | where you are |
| F4 | how much gold |
| F5 | mute or unmute |
| F6 | which screen you are on |

Every key can be changed in the game: **Mods** on the title screen, then Coromon Access, then
Settings.

## On Coromon 1.4.x

The loader and its own bundled mods are built for 1.5.4. On 1.4.x the loader's **Mod Info** asks for a
module the game does not have, and the title screen then crashes with "attempt to call method 'new' (a
nil value)" in `mods\mod_info\main_menu.lua`. Coromon Access ships a compatibility file that stands in
for that missing module on versions older than 1.5.4, so the other mods load again. The popups that
module would draw are not drawn, because the game on those versions has nothing to draw them with;
Coromon Access still speaks the text.

If you still crash at the title screen on 1.4.x, move `mods\mod_info` and `mods\trainer` out of the
mods folder and report it. That stops the crash but also takes the Mods menu away, so Coromon Access
settings can only be changed once that is sorted.

## To undo

Delete `Coromon\mods\coromon_access`. Nothing else on your machine is touched.

## If it does not work

`TESTING.md` lists what to send back. Two files matter: `speech.txt` and `companion.log`, both in
`mods\coromon_access\`. Do not tidy them first.
