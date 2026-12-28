# Umineko access 0.11 (test build)

The speaker name still does not arrive. 0.11 stops guessing where it comes from and listens
at the one place every sound in the engine passes through.

## What 0.10 told us

A six-minute run on 0.10, EP1 opening (Nanjo and Kinzo in the study), wrote four page lines and
every one of them said `speaker ''`. The list of names the engine handed over during those six
minutes held nothing but sound effects:

    ME\A3_05051.WAV
    SE\bell1.wav, SE\A5_07201.WAV, SE\A6_24636.WAV, SE\SE4.WAV
    sys_se\mizu_d2.wav, sys_se\zyosys1.WAV, sys_se\ZS1.WAV

No character voice name reached the engine's `dwave` command at all. So the voice is not coming in
through the door 0.9 and 0.10 were watching, or the game is not playing voices at all. Nothing in
the engine source says the second is impossible: the fork's own tutorial says voices go through
`dwave`. That contradiction is what 0.11 is for.

## What 0.11 changes

- The hook moves from the `dwave` command to `playSound`, the single function every sound in the
  engine goes through: the `dwave` family, the `dv` family, menu click voices, music. Whichever door
  the voice comes in by, its file name is now recorded.
- The name is recorded before the engine checks the file exists, so a voice file that is missing
  from the install still shows up in the log instead of disappearing.
- A name is only treated as a person when it is a voice file: bare (`nan_1e1`) or under `voice\`.
  Anything with another folder - `SE\`, `ME\`, `sys_se\`, `bgm\`, `wav\` - is a sound, whatever its
  first two letters are. 0.10 matched `SE` and `ME` by their letters and let `sys_se\` through.
- A sound can no longer clear the speaker. Before, a bell toll played after a voice wiped the name,
  so the page went out unnamed even when the voice had arrived.

Nothing else changed. The menus, the button names, the reader and the log format are the same as
0.10.

## What to send back

Same as before: `umineko-a11y.jsonl` and `UminekoReader.log` from one session, and how long you
played. Start a new session rather than a saved one, play twenty pages or so.

One thing to check while you play, and say either way: **can you hear the character voices in the
game?** If they are audible and the log still shows no voice file name, the engine is playing them
from somewhere I have not found. If they are not audible, the game's voice setting is off, and that
alone would explain every run so far - the log would show sound effects and never a voice because
the game never asked for one.

## What it should look like in the log when it works

    {"t":"diag","what":"voice name 'voice\\nan_1e1.ogg' -> 'Nanjo'"}
    {"t":"diag","what":"page emitted with speaker 'Nanjo', last names: ..."}
    {"t":"line","spk":"Nanjo","text":"..."}

The `last names` list on the page line is the last four sounds the engine started, so it says which
name was live when the page went out.
