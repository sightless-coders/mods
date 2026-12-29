# Coromon Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **Coromon**. Version 0.3, MIT licensed. It does not change a single game
file: it is a mod for the game's own mod loader and a small companion that does the talking.

Status: **run against the game once, on Coromon 1.5.4 (Steam).** The report was that the game
loaded and almost nothing was heard: no screen names, no dialog, no battle text, and JAWS not
reached. 0.3 is the answer to that report. It has not been played since, so treat it as something to
try, not something that works.

## What it does

- Reads dialog aloud as each page appears, without the game's markup
- Reads battle text as it is written
- Reads the choices, numbered, so "2" is an answer you can give
- Reads the game's short popups: item picked up, level up, and so on
- Reads the bigger message boxes that stop the game until you close them
- Says who is speaking in the dialogs that carry a speaker
- Reads the game's bars: the place name on the top bar, the button hints on the bottom bar, and the
  title over a list
- Reads the tutorial and story slides, which are neither dialogs nor popups
- Says the name of each screen as it opens, the pause menu included, and names any other screen the
  game's menu builder opens

## Keys

| key | what it does |
| --- | --- |
| F1 | say the last line again |
| F2 | read the squad: name, level, health, fainted |
| F3 | where you are |
| F4 | how much gold |
| F6 | which screen you are on |
| F5 | mute or unmute |

Every key can be changed in the game: **Mods** on the title screen, then Coromon Access, then
Settings.

## Install

1. Install the **chalchiu** mod loader into your Coromon folder, next to `coromon.exe`. Take the
   latest release from https://github.com/zreezy/chalchiu-coromon/releases and unzip it there. The
   game window title shows the loader version when it works.
2. Copy the folder `coromon_access` into `Coromon\mods\`.
3. Check the companion can talk: `coromon_access\companion\Test-CoromonAccess.cmd`.
4. Start the companion: `coromon_access\companion\Start-CoromonAccess.cmd`.
5. Start the game.

The companion needs nothing installed: it uses the Windows PowerShell that Windows already has. It
speaks through **JAWS** directly, through **NVDA** when `Tolk.dll` sits beside it in the companion
folder, and through the Windows voice when neither is there. It says which one it picked when it
starts.

## What is not done

- **Menus are named, not read.** You hear "Items" when the bag opens and "Pause menu" when the pause
  menu opens, but nothing tells you what is in a list or which item is selected. Arrow keys between
  menu entries are still silent.
- **The world is not described.** Nothing tells you where you can walk, what is in front of you, or
  where a trainer is standing.
- **Battles are read, not driven.** You hear what happened and what the options are, but choosing a
  skill still means finding it on screen.
- **It has not been played.** The offline tests are the only checks anyone has run: they load the mod
  the way the loader does and check what it says. See `tests/run.lua`.
- 0.3's companion has not been run on Windows yet. The 0.2 one was, by the tester whose report
  this build answers.

## How it is put together

- `init.lua`, `hooks.lua`, `speech.lua`, `status.lua`, `text.lua`: the mod. It hooks the game's own
  dialog objects (`classes.interface.dialog.dialog`, `battleDialog`, `BattleCornerDialog`,
  `RogueDialog`) and its notification toasts, and writes what it finds to `speech.txt` in this folder.
- `companion/coromon-access.ps1`: reads `speech.txt` and speaks the new lines. It never touches the
  game, and it writes `companion.log` beside `speech.txt`: the voice it chose and why, the file it
  opened, every line it spoke, and a note when the game has sent nothing. JAWS is reached through
  JAWS's own API, NVDA through Tolk, and the Windows voice last.
- `compat.lua`: Coromon 1.4.x has no `MessageToast` module, and chalchiu's own Mod Info crashes on the
  title screen without it. On versions older than 1.5.4 the mod registers a do-nothing stand-in, so
  the other mods load and the mod count stays at 7. On 1.5.4 it does nothing.
- `tests/run.lua`: offline tests. `lua5.1 tests/run.lua /path/to/chalchiu .`

The game's Lua cannot call a screen reader directly, which is why there are two pieces.

## Helping

It has never been run against the game, so the most useful thing anyone can do is try it: see
[TESTING.md](TESTING.md) for the steps and what to send back. If you want to change the code, build
instructions, the known gaps and what we need most are in [CONTRIBUTING.md](CONTRIBUTING.md).

## Licence

MIT. Our own code. No game files, no game content, no game code copied.
