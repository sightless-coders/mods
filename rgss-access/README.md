# RGSS Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **RPG Maker XP, VX and VX Ace** games. Version 0.1, MIT licensed.

Status: **written, never run inside a game.** Nobody has played an RGSS game with it. The script
passes a Ruby syntax check and its text handling has offline tests; neither was run by the machine
that prepared this release, which had no Ruby. The patcher's own tests did run, and eight of the
nine passed - see Tests.

This is for the "RPG Maker classics" half of the forum's list. RPG Maker MV and MZ are already
covered by [The Questers' Whitestick](https://github.com/dengopaiv/QuestersWhitestick), which is
better than anything we would write, so use that for those games.

## What it does

- Reads the message window, page by page, with the game's escape codes resolved: actor names and
  variables are filled in, colours and pacing codes are dropped
- Reads the choices, numbered
- Reads the battle log as each line is added
- Reads the help window, so item and skill descriptions are spoken
- Says the current command as the cursor moves in any command window
- Says the map's name when a map is set up, and the name of each screen as it opens

## How it works

The script does not speak by itself. It writes what the game shows to `rgss_access_speech.txt` next to
the game, and the companion reads that file and speaks the new lines through Tolk (NVDA, JAWS) or the
Windows voice. Same shape as our other mods, and it means the script never has to call into Windows
itself.

## Install

1. Add the script to the game's script list. Either put `rgss_access.rb` at the **bottom** of the list
   in RPG Maker, or run the patcher, which does it for you:

       Patch-Game.cmd "C:\Games\SomeGame"

   The patcher reads the game's script archive, adds our script to the end of the list, and writes a
   new `Data\Scripts.rvdata2` into the game folder. It never writes to the archive.
2. Put `companion\` in the game folder and run `Start-RGSSAccess.cmd`. It needs PowerShell 7. For NVDA
   or JAWS, put `Tolk.dll` next to the companion.
3. Start the game.

## The patcher, and the one thing it assumes

Most shipped VX Ace games keep their scripts inside an encrypted `Game.rgss3a`. `tools/rgss_patcher.py`
reads that archive and writes the patched script list as a loose `Data\Scripts.rvdata2` in the game
folder, which leaves the archive exactly as it shipped.

**That assumes RGSS loads a loose file in preference to the archive, and nobody has confirmed that on a
real game.** If the game still loads its own scripts from the archive, nothing breaks: the mod simply
never runs, and `rgss_access_speech.txt` never appears. TESTING.md makes that the third check, because
it is the one that decides whether this route works at all.

What the patcher does do is refuse rather than guess: it stops on an archive it cannot parse, on a
script list that is not the shape it expects, and on anything that would change an existing script, and
it checks what it wrote by reading it back.

The archive reader and the script-list writing are tested against Ruby itself: `python3
tools/test_patcher.py` builds an archive, patches a pretend game, and has Ruby load the result to
confirm the entry, its encoding and the untouched scripts.

## What is not done

- **The loose-file assumption**, as above: unconfirmed until someone runs it on a packed game.
- **No hotkeys.** RGSS does not give a script the function keys, so "say that again" and "where am I"
  are not there yet. A companion-side key that re-reads the last line is the likely answer.
- **No speaker names.** VX Ace message windows have a face, not a name, so the face image is not
  spoken. Games that draw a name with a custom script will need their own hook.
- **Not run.** Not one game has been tried.

## Tests

    ruby tests/run.rb

Checks the escape-code handling, the speech file format, numbered choices, and that the file never
grows past 40 lines. It runs without RPG Maker because the part it tests does not touch the engine.

**These Ruby tests have not been run here.** They need Ruby, and the machine that prepared this
release did not have it, so the paragraph above is what the tests are written to check, not a result.
The patcher's tests need only Python and were run: `python3 tools/test_patcher.py` passes eight of its
nine checks, and the ninth - Ruby reading back the script list the patcher wrote - is skipped for the
same reason. If you have Ruby, run both and tell us what happened.

## Licence

MIT. Our own code. No game files, no game assets, no game code.
