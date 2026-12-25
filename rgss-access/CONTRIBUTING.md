# Helping with RGSS Access

This is a small mod with two big missing pieces: nobody has run it inside a game, and most shipped
RPG Maker games keep their scripts packed where this cannot reach them. Trying it on a game with its
scripts unpacked is the most useful thing anyone can do. After that, the patcher.

## What is here

| file | what it is |
| --- | --- |
| `rgss_access.rb` | the mod: one RGSS script that writes what the game shows to a text file |
| `companion/rgss-access.ps1` | the part that speaks, through Tolk (NVDA, JAWS) or the Windows voice |
| `companion/Start-RGSSAccess.cmd` | starts the companion from the game folder |
| `tests/run.rb` | offline tests for the text handling, needing no game |

The script goes at the top of the game's script list, above `▼ Material` and everything else. It
cannot call a screen reader from inside RGSS, which is why there are two pieces: the script writes,
the companion reads the file and speaks it. Same shape as the other mods here.

## Building and testing

There is nothing to compile. The tests need Ruby:

    ruby tests/run.rb

On Debian or Ubuntu, `apt install ruby`. They check the escape-code handling (`\N[1]`, `\V[3]`,
colours and pacing codes), the format of the speech file, numbered choices, and that the file never
grows past 40 lines. A syntax check on its own is worth running after any change to the script:

    ruby -c rgss_access.rb

The companion needs PowerShell 7. With NVDA or JAWS, `Tolk.dll` goes next to the companion; without
it, speech falls back to the Windows voice.

## What is known to be broken or missing

- **Nobody has played a game with it.** It has never been run inside RPG Maker XP, VX or VX Ace, and
  the companion has never been run against a real game at all.
- **Packed games are not covered.** Most shipped VX Ace games keep their scripts in an encrypted
  `Game.rgss3a`. A patcher that adds the script to the player's own copy is not written, and that is
  the biggest gap.
- **No hotkeys.** RGSS does not hand a script the function keys, so "say that again" and "where am I"
  are not there yet. A companion-side key that re-reads the last line is the likely answer.
- **No speaker names.** A VX Ace message window has a face, not a name, so the face is not spoken.
  Games that draw a name with a custom script need their own hook.

## What a change has to pass

- `ruby tests/run.rb` green, and `ruby -c rgss_access.rb` clean.
- Our own code only: no game files, no game assets, nothing copied out of a decompile.
- Nothing phones home. No telemetry, no accounts, no keys.
- MIT, and the README's "what is not done" section updated when something there stops being true.
