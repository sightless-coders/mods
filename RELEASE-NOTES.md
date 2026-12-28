# Umineko access 0.12 (test build)

0.12 takes the speaker from the script, not from voices. On a plain Steam install there are no
voices to listen to, so this is the only place the game says who is talking.

## Where the name comes from

The script marks the speaker with a line of its own: a line starting with a semicolon and ending in a
Japanese character, holding the character's Japanese name. 07th-Mod's own script parser treats those
lines as exactly that, and the engine skips them as comments. 0.12 catches each one as the engine
passes it, holds it, and puts the English name on the speech that follows.

A name is only used on a page that reads as speech, so narration between two speeches is read
without a name instead of being read as if the character were saying it. The name stays in place
across narration until the script names someone else.

The Japanese is mapped to English by a table inside the build. A name with no certain entry is not
spoken at all, and the log says so. A wrong name is worse for the player than no name.

## What the log will say, either way

Every page line carries how many name lines have been seen so far, so a run that finds none says so
instead of leaving a gap:

    page emitted with speaker 'Kyrie', script name lines seen: 7, last names: ...
    page emitted with speaker '', script name lines seen: 0 (none yet), last names: ...

The first 24 names are logged with the English they turned into, so an unmapped name shows as:

    script name line: '<the name>' -> ''

**This is the question 0.12 answers.** If the count stays at 0 for a whole session, then the plain
Steam script carries no speaker information at all - the same 07th-Mod patch that adds the voices is
what puts those name lines in. In that case no build can name the speaker from a vanilla script, and
the honest choice is the 07th-Mod patch or living without names. If the count goes up, the names are
there and what is left is filling in the table.

## What else is unchanged

The voice hook from 0.11 is still there and still correct, it just has nothing to do on this install.
Menus, the four-button bar, button names and the reader are the same as 0.11.

## What to send back

`umineko-a11y.jsonl` and `UminekoReader.log` from one session, and how long you played. Start a new
session rather than a saved one, and read twenty pages or so - enough for several characters to
speak.

## What a good run looks like

- Speech lines are spoken with a name: "Nanjo. ......Kinzo-san, ...your body only appears to be
  well..."
- Narration between speeches is spoken with no name in front of it.
- The page diag lines show the count going up.
- No name is ever spoken for a line that the text itself makes clear is someone else.
