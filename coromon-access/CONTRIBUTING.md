# Helping with Coromon Access

This is a small mod with a big missing piece: nobody has run it against the game. The most useful
thing anyone can do is try it and tell us what happened. After that, the menus.

## What is here

| file | what it is |
| --- | --- |
| `init.lua`, `hooks.lua`, `screens.lua`, `speech.lua`, `status.lua`, `text.lua` | the mod: a Lua mod for the chalchiu loader |
| `companion/coromon-access.ps1` | the part that speaks, through Tolk or the Windows voice |
| `tests/run.lua` | offline tests that need no game |

The mod runs inside Coromon and writes what the game says to `speech.txt` in its own folder. The
companion reads that file and speaks it. Coromon's Lua cannot call a screen reader, which is why there
are two pieces.

## Building and testing

The release zip is this folder, `coromon-access/`, without `CONTRIBUTING.md` and `tests/`: everything
else is what ships, and `coromon_access/` inside it is the mod folder that goes into the game's `mods`
directory. Nothing is generated, so the zip is made from this tree as it stands.

There is nothing to compile. The tests need Lua 5.1 and a chalchiu checkout (the loader is MIT):

    git clone https://github.com/zreezy/chalchiu-coromon
    lua5.1 tests/run.lua ../chalchiu .
    lua5.1 tests/menu_test.lua .

That loads the mod the way the loader does, against stand-ins for the game's dialog and screen
modules, and checks what lands in the speech file. On Debian or Ubuntu, `apt install lua5.1`.

There is a second check that needs no game either, and it is worth running after any change: the
loader's own reference checker.

    python3 ../chalchiu/tools/gamedocs/gamedocs.py check . --version 1.5.4

It reports any module, function or global we mention that does not exist in Coromon 1.5.4. It says
0 problems today.

## What is known to be broken or missing

- **Nobody has played it.** It has never been run inside Coromon, and the companion has never been run
  on Windows at all.
- **Menus are named, not read.** You hear "Items" when the bag opens; nothing tells you what is in it
  or what is selected.
- **The world is not described.** No "what is in front of me", no trainers, no doors.
- **Battles are read, not driven.** The text is spoken; choosing a skill still means finding it on
  screen.
- Some dialogs may not go through the functions we hook. If a line appears in the game and nothing is
  said, that is exactly the bug we want to hear about.

## What we need most

1. **A Windows tester with Coromon v1.5.4 and NVDA or JAWS.** `TESTING.md` says what to do and what to
   send back.
2. **The bag and the menus.** The game reference in chalchiu lists every menu module and its
   functions. Reading the item list out of `itemScreen`, the squad out of `SquadScreen` and the
   options out of `settingsScreen` is the next real feature, and it can be written against the
   reference plus the offline tests, without the game.
3. **A second pair of eyes on the hooks.** If you know Solar2D or Coromon's Lua, tell us a better
   place to hook than the dialog's `addText`.

## Sending a change

Fork, make the change on its own branch, and open a pull request. Two rules for the pull request to be
taken:

- `lua5.1 tests/run.lua ../chalchiu .` still passes, and a new feature comes with a test for it.
- No game files, no game assets, and no code copied out of the game. Describe what the game does in
  your own words instead.

Bug reports are just as welcome as code: open an issue with `speech.txt`, `chalchiu.log`, and the one
thing you did that was not spoken.

## Licence

MIT. By sending a change you agree it can be released under the same licence.
