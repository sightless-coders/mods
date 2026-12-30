# The log contract

The reader and the game side only meet here. Whatever writes the log (a TJS patch
inside the game, a companion process beside it, or a test harness) produces these
records, and `FhaReader` speaks them. Nothing else about the two halves is shared,
so this file is the thing to keep true.

## Scope: dialogue and the map, nothing else

Fate/hollow ataraxia also contains minigames: separate games inside the game, with
their own controls and their own idea of what is on screen. They are out of scope.
Not a gap to be filled later, not something this contract has records for. A player who
reaches one hears nothing from the reader there, and that is the promise being kept
rather than broken.

Saying so is deliberate. An unmentioned feature reads as an omission; a promised one
reads as a broken promise. This is neither.

**File.** `fha-a11y.jsonl`, UTF-8, one JSON object per line, `\n` terminated, written
next to the reader (or wherever `--log` points). The reader may start before the file
exists and picks it up when it appears.

**Writing rules that matter.**

- Write whole lines. The reader consumes only up to the last `\n`, so a half-written
  line is read on the next pass rather than cut in half.
- Append; never rewrite the file in place. A shorter file makes the reader start over.
- No newlines inside a string. Escape `"` and `\`; `\uXXXX` is understood.
- Unknown record types are ignored, so a writer may add fields freely.

## Records

### `line` - a page of dialogue

```json
{"t":"line","spk":"Taiga","text":"Morning, Shirou."}
```

Spoken as `Taiga. Morning, Shirou.` The speaker is said only when it changes. The
same page twice in a row (same speaker, same text) is said once. A `status` field of
`"1"` marks a message that is not dialogue (`{"t":"line","status":"1","text":"Saved
to slot 3"}`): it is read in both reading modes.

### `say` - one drawn line, for line-by-line reading

```json
{"t":"say","spk":"Saber","text":"This is the"}
{"t":"say","spk":"","text":"first time"}
{"t":"say","spk":"","text":"I have seen this."}
```

Only used when the writer can see each drawn line rather than each page. The speaker
goes on the first fragment and is left empty on the rest. The reader holds fragments
and says the sentence once it ends, so a fragment never arrives as its own utterance.
Fragments are ignored unless line-by-line mode is on.

### `choice`

```json
{"t":"choice","n":2,"of":3,"text":"Go to school"}
```

Spoken as `Choice 2 of 3: Go to school`, interrupting whatever is being said.

### `screen` - a map or a menu, whole

```json
{"t":"screen","of":3,"title":"Morning, Emiya residence",
 "buttons":["storehouse: Illya, moves the story, not seen",
            "living room: Saber, seen",
            "own room: Taiga, seen"]}
```

Spoken once, on arrival: `Morning, Emiya residence. storehouse: Illya, moves the
story, not seen, living room: Saber, seen, own room: Taiga, seen. 3 markers.` A run of
identical labels is said once with a count (`2 no characters`). The same screen sent
again is not repeated, so a redraw is harmless.

The title carries where and when: phase and area. Each button label carries one
marker: spot, character, badge, and whether it has been seen. Take the terms from the
install's own tables at run time - `map%02d.csv` and the game's scene list, read the
way `loadMapData` reads them - and say them in the language the player chose, through
a glossary of the game's terms. A table built from one install is the fallback for a
writer that cannot read the game, not the source; `WRITER-NOTES.md` section 5 says why.

**One marker per button, and only markers that can be picked.** 134 rows in the
reference table are rooms with nobody in them; the game draws those as labels and
creates no marker for them, so they must not be sent as buttons. `WRITER-NOTES.md`
section 6 proposes the shape that keeps rooms and markers apart (`places` and
`markers`), with the states a marker can be in and what the writer must not claim.
That note is the one to follow for the map; this paragraph is here so the two do not
disagree.

**The two badges mean different things, and must stay different sentences.**

- The exclamation mark means picking this marker moves the main story on.
- "New" means only that the player has not seen it yet: it is optional, and safe to
  skip.

A player deciding what to do next is asking two questions - does this move the story,
and is this something I can poke at - and one urgency word answers neither. So the
reader says "moves the story" for one and "new, optional" for the other, and never a
single word that covers both. If a writer cannot tell which badge a marker carries, it
says neither rather than picking one.

### `focus` - the cursor moved

```json
{"t":"focus","n":2,"of":3,"label":"living room: Saber, seen"}
```

Spoken as `living room: Saber, seen, button 2 of 3`, interrupting. The same position
twice in a row is not repeated.

### `scene`, `menu`, `bgm`

```json
{"t":"scene","name":"Emiya residence, day 2"}
{"t":"menu","item":"Config"}
{"t":"bgm","file":"bgm/bgm03.ogg"}
```

`scene` is queued (never cuts a line); `menu` interrupts; `bgm` is only spoken when
the reader is started with `--announce-music`.

### `diag`, `hello`, `start`

```json
{"t":"hello","bridge":"tjs 0.1"}
{"t":"start","bridge":"tjs 0.1"}
{"t":"diag","what":"map data loaded: map10.csv"}
```

Written to the reader's own log, never spoken. `hello` and `start` say which bridge
is running, which is the first thing a bug report needs.

## A whole visit, as a writer should produce it

```json
{"t":"hello","bridge":"tjs 0.1"}
{"t":"scene","name":"Morning, Emiya residence"}
{"t":"screen","of":3,"title":"Morning, Emiya residence","buttons":["storehouse: Illya, moves the story, not seen","living room: Saber, seen","own room: Taiga, seen"]}
{"t":"focus","n":1,"of":3,"label":"storehouse: Illya, moves the story, not seen"}
{"t":"line","spk":"Illya","text":"You came to see me?"}
{"t":"choice","n":1,"of":2,"text":"Say you were worried"}
```

## What the reader will not do

It does not know what a marker means, which icon is which, or what language the
install is in. It says the strings it is given. That is deliberate: the marker table
holds the meaning, and the writer holds the language.
