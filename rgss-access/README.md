# RGSS Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **RPG Maker XP, VX and VX Ace** games. Version 0.1, MIT licensed.

Status: **written, never run inside a game.** The script passes a Ruby syntax check and its text
handling has offline tests. Nobody has played an RGSS game with it.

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

1. Put `rgss_access.rb` at the **top** of the game's script list, above everything else. This works
   when you have the game's project open in RPG Maker, or when the game ships its scripts unpacked in
   `Data\Scripts.rvdata2`.
2. Put `companion\` in the game folder and run `Start-RGSSAccess.cmd`. It needs PowerShell 7. For NVDA
   or JAWS, put `Tolk.dll` next to the companion.
3. Start the game.

**Packed games are not covered yet.** Most shipped VX Ace games keep their scripts inside an encrypted
`Game.rgss3a`. Adding a script to one of those needs an unpacker and a repacker, and a patcher that
does it on the player's own copy is not written. That is the next piece of work, and it is why this is
v0.1.

## What is not done

- **No patcher for packed games**, as above. This is the biggest gap.
- **No hotkeys.** RGSS does not give a script the function keys, so "say that again" and "where am I"
  are not there yet. A companion-side key that re-reads the last line is the likely answer.
- **No speaker names.** VX Ace message windows have a face, not a name, so the face image is not
  spoken. Games that draw a name with a custom script will need their own hook.
- **Not run.** Not one game has been tried.

## Tests

    ruby tests/run.rb

Checks the escape-code handling, the speech file format, numbered choices, and that the file never
grows past 40 lines. It runs without RPG Maker because the part it tests does not touch the engine.

**These tests have not been run here.** They need Ruby, and the machine that prepared this release
did not have it, so what is above is what the tests are written to check, not a result. If you have
Ruby, run them and tell us what happened.

## Licence

MIT. Our own code. No game files, no game assets, no game code.
