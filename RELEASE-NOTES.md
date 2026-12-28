# Umineko access 0.10, test build

**Still a finding-out build. One real change, the rest is logging.**

0.9's four log lines answered the first half of the question: the game does hand the name over, and
all four names it showed were sounds, not people.

## What the four lines showed

```
voice name 'ME\A3_05051.WAV' -> ''
voice name 'SE\bell1.wav'    -> ''
voice name 'SE\A5_07201.WAV' -> ''
voice name 'SE\A6_24636.WAV' -> ''
```

`SE\` is the game's sound-effect folder and `ME\` its music-and-ambience folder. The game plays those
through the same command it plays voices through, and it plays several of them before any character
speaks, so the four-line window filled up with door slams and bell tolls before a voice ever arrived.

## What changed

**A sound can no longer be named as a person.** Anything handed over from `SE\` or `ME\` is refused
before any name lookup runs. Without that, a sound file whose number happened to land on a character
code could have been announced as that character.

**The log now looks past the sounds.** The first twelve names that are not sound effects are written
down instead of the first four of everything, and the first sound effect is noted once so the two can
be told apart.

**Each of the first four pages says what was live when it went out**, including the names that had
just gone by:

```
page emitted with speaker 'Nanjo', last names: voice\nan_1e1.ogg | SE\bell1.wav
```

That line is the one that will settle it: it shows whether a voice name was sitting there when the
page was spoken, and if not, what was.

## What to send

Both files as usual, after ten or twenty pages of story. The lines appear at the start of the log.

Nothing else is touched. Reading, naming and speaking behave exactly as they did in 0.9.
