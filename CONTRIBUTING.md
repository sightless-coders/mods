# Helping with RGSS Access

This is a small mod with one big open question: nobody has run it inside a game, so nobody knows
whether RGSS loads a loose `Data\Scripts.rvdata2` in preference to the packed archive. That question
decides whether the patcher route works at all. Trying it on a packed game is the most useful thing
anyone can do.

## What is here

| file | what it is |
| --- | --- |
| `rgss_access.rb` | the mod: one RGSS script that writes what the game shows to a text file |
| `Patch-Game.cmd` | runs the patcher on a game folder, for people who do not want a command line |
| `tools/rgss_patcher.py` | reads a packed script archive and writes a patched, loose `Data\Scripts.rvdata2`; never writes to the archive |
| `tools/marshal_min.py` | the Ruby Marshal reader and writer the patcher needs, in plain Python |
| `tools/test_patcher.py` | tests for the patcher, needing no game and no RPG Maker |
| `companion/rgss-access.ps1` | the part that speaks, through Tolk (NVDA, JAWS) or the Windows voice |
| `companion/Start-RGSSAccess.cmd` | starts the companion from the game folder |
| `tests/run.rb` | offline tests for the text handling of the script itself |

The script goes at the **bottom** of the game's script list, or the patcher appends it there. It
cannot call a screen reader from inside RGSS, which is why there are two pieces: the script writes,
the companion reads the file and speaks it. Same shape as the other mods here.

## Building and testing

There is nothing to compile. The patcher's tests need only Python 3:

    python3 tools/test_patcher.py

They build an archive, patch a pretend game, and check that the archive is untouched, that a second
run says it is already patched, and that a dry run writes nothing. One of the nine has Ruby read back
what the patcher wrote, and is skipped when Ruby is not installed.

The script's own tests need Ruby:

    ruby tests/run.rb
    ruby -c rgss_access.rb

On Debian or Ubuntu, `apt install ruby`. They check the escape-code handling (`\N[1]`, `\V[3]`,
colours and pacing codes), the format of the speech file, numbered choices, and that the file never
grows past 40 lines.

The companion needs PowerShell 7. With NVDA or JAWS, `Tolk.dll` goes next to the companion; without
it, speech falls back to the Windows voice.

## What is known to be broken or missing

- **The loose-file assumption.** The patcher writes `Data\Scripts.rvdata2` beside the archive and
  leaves the archive as it shipped. Whether the engine prefers the loose file is unconfirmed. If it
  does not, nothing breaks: the mod simply never runs and `rgss_access_speech.txt` never appears.
- **Nobody has played a game with it.** Not one game has been tried, packed or unpacked.
- **No hotkeys.** RGSS does not hand a script the function keys, so "say that again" and "where am I"
  are not there yet. A companion-side key that re-reads the last line is the likely answer.
- **No speaker names.** A VX Ace message window has a face, not a name, so the face is not spoken.
  Games that draw a name with a custom script need their own hook.

## What a change has to pass

- `python3 tools/test_patcher.py` green, and `ruby tests/run.rb` plus `ruby -c rgss_access.rb` green
  when Ruby is available.
- The patcher keeps refusing rather than guessing: an archive it cannot parse, a script list of the
  wrong shape, or anything that would change an existing script stops it.
- Our own code only: no game files, no game assets, nothing copied out of a decompile.
- Nothing phones home. No telemetry, no accounts, no keys.
- MIT, and the README's "what is not done" section updated when something there stops being true.
