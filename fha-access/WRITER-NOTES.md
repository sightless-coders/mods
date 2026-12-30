# What the writer must emit for the map to be usable

A design note. No writer code exists, and none is written here. It settles what the
writer has to tell the reader for the map to make sense to a blind player, and - just
as important - what it must not claim.

Sources: `mapmenumanager.tjs` and `map10.csv`-`map82.csv` from the tester's own 2005
`data.xp3` (KiriKiri 2.25.11.909), the marker table in the downloads folder, and the
TJS2 language reference for one comparison rule that decides a case below. Line
numbers are from the decoded script.

## 1. A map is places and markers, and they are two different things

`loadMapData` (line 1721) reads one CSV per map slot, no header, columns:

    phase, map, place, condition, character, target, flowchart, place-condition

Phase and map carry over from the row above when blank, so the file is a set of
blocks: one per time of day.

From those rows the game builds two separate things:

**Place labels** (`makePlaceIcon`, line 376). One per distinct place name in the
block. These are decoration: a `FadeLayer` with `hitThreshold 256` and no click
handler at all. **They cannot be selected.** In the marker table 134 of the 396 rows
are these - rooms that are named on the map with nothing to pick there.

**Markers** (`makeCharaIcon`, line 388, created in the loop at 560). A marker exists
only when the row's character field is non-empty *and* its condition passes. The two
rules that matter:

    if(tmp[3] != "" && !checkCondition(flags, tmp[3]))  chara = "";   // line 1735
    if(chara == void) continue;                                       // line 592

`chara == void` looks like an odd way to test for an empty string. It is not a bug
and it is not a no-op: in TJS2 `void` converts to the empty string, so an empty
character field compares equal to void and the row is skipped. The language reference
says so twice - "void は…文字列として扱われた場合、空文字列 ( '' )になります"
(<https://krkrz.github.io/docs/tjs2/j/contents/factor.html>) and the worked example
where `var b = ""; if(b == void)` is true (<https://www.tjs2.info/TJS0109.html>).

So: **a character whose condition fails does not leave an empty marker. It leaves a
room with no marker at all.** The room name stays on the map; the person is simply
not there. 130 of the 167 character markers in the table are conditional, so this is
the normal case, not an edge case.

## 2. Six ways two visits to "the same" map can differ

1. **The phase block.** Morning, afternoon, night and lunch are different sets of
   rows (189 / 170 / 29 / 8 rows in the table). A marker in the afternoon list is not
   a marker that was locked in the morning; it is a different map state.
2. **A character condition failing.** 130 markers, conditions over the level counter,
   read flags, and story flags. Result: room stays, marker goes.
3. **A place condition failing.** 20 rows, 5 distinct expressions - `凛帰国`,
   `!凛帰国`, `双子館`, `学校`. When it fails the place label *and every marker in
   that place* are skipped (line 533). 8 markers hang off this, including all four
   `幽霊洋館(姉)` rows and the school courtyard.
4. **A room changing its name.** `空室` (empty room) and `凛の部屋` (Rin's room) are
   two rows pointing at the same scene with opposite place conditions. When Rin comes
   home, one label disappears and the other appears. A player who memorised "empty
   room" will find a room that is not called that any more.
5. **The playthrough.** Advance markers (to the afternoon, to the night, to the next
   day) are not drawn at all on a first playthrough: `if(tf.playCount < 1) continue;`
   (line 571).
6. **Badges.** A marker can carry the exclamation mark, a "new" mark (an unread scene
   within the `/N` depth in the flowchart), the "?" silhouette (an unidentified
   character), and the Spanish patch adds a "no translation" mark for scenes in
   `untled_scenes`. All of these are drawn as pictures. The two marks mean different
   things and the reader must keep them apart: the exclamation means picking this
   marker moves the main story on, and "new" means only that the player has not seen
   it, so it is optional and safe to skip. One word for both would answer neither
   question.

## 3. "There but not selectable" is real in the code and unused in this edition

The game does have the state the question asks about. A character field beginning
with `&` becomes `newtype = "phantom"` (line 1745); with `DISP_UNSELECTABLE_CHARA=1`
(line 11) the icon gets `clickable = false`, and hovering it draws a `選択不可` ("not
selectable") overlay (line 1483) while clicking it returns immediately (line 1545).
A sighted player sees a picture instead of an action.

In this edition's map tables, **no row uses it.** Zero of 396. The branch is compiled
in and never taken by the data. So the writer must handle it if it ever appears, but
it is not where a player's confusion will come from.

## 4. What the writer can know, and where it stops

| question | inside the game (TJS) | beside the game (a process) |
| --- | --- | --- |
| which rows are in this map and phase | yes | yes, if the CSVs are loose files |
| does this character's condition pass | yes: `checkCondition(flags, cond)` on the game's own flag table | **no**: no flag table |
| does this place's condition pass | yes | **no** |
| is this marker new / story | yes: `flow_tracker_object.checkBeRead` and the seen flag | **no**: needs the flowchart and the read flags |
| first playthrough or later | yes: `tf.playCount` | **no** |
| is the scene translated | yes | yes, `untled_scenes` is a static list in the script |

The flag table is the wall. It lives in the game's runtime (`global.tf`), not in any
file the reader or a companion process can open, and the save file is the only copy
of it on disk.

And re-implementing `checkCondition` outside is the wrong road even where the flags
are known: it works by splitting the expression on `!()|&<>=`, substituting each
flag name with its value *at the first occurrence of that name*, then evaluating the
resulting text (line 1779). Two implementations of that have to agree on every
awkward case - a name that is a substring of another name, a name containing a
character from the split set - and a second implementation that disagrees with the
first is a bug that only shows up in front of a player. If the writer is outside the
game, it must be *told* the answers by the game, not compute them.

## 5. Where the labels come from: the install's own tables, not a baked copy

The preferred writer is a patch inside the game, and an inside writer needs no table
shipped with the mod at all: `map%02d.csv` and the game's own scene list are right
there, read when the map opens, exactly as `loadMapData` reads them. Three reasons
this beats the table in the downloads folder:

1. **Nothing derived from the game leaves the machine.** Those CSVs carry the game's
   own room and character names. A copy of them shipped in the mod is a derived
   publication of somebody else's text.
2. **The labels follow the player's install.** A Spanish player should hear the
   Spanish patch's names; a copy built from one install is wrong for another, and
   wrong again when a patch renames something.
3. **Nothing goes stale.** A baked table is a snapshot of one edition. A runtime read
   cannot disagree with the game in front of the player.

What the language switch still needs is a **glossary, not a table**: the game's terms
mapped to the player's language, one entry per distinct room, character and badge
word - a few hundred entries, not 396 rows. Where a term has no clean translation,
say the original term rather than inventing one. That is the same rule the scene
titles already follow.

The table in the downloads folder is then three things, none of which is the mod's
data source: the reference the glossary is built from, the evidence for what the map
contains, and the fallback below.

**Fallback.** If the probe comes back negative and the writer has to sit beside the
game as a process, it cannot read the archive's CSVs at run time and cannot evaluate
a single condition (section 4). Then a table is the only way to say anything at all:
a copy that travels with the mod, built from the player's own install at first run if
that can be made to work. Even then it buys the smaller promise in section 7. Do not
bake one before that decision.

## 6. What the writer must emit

For the map, one record per screen with rooms and markers kept apart, and the
language already chosen (the writer holds the terms, so it composes the words):

    {"t":"screen","kind":"map","map":"衛宮邸","phase":"morning","of":3,
     "places":["storehouse","living room","own room"],
     "markers":[
       {"n":1,"place":"storehouse","who":"Illya","state":"open","badge":"story",
        "scene":40,"flow":"衛宮邸・1日目.fcf"},
       {"n":2,"place":"living room","who":"Saber","state":"open","badge":"new",
        "scene":2,"flow":"衛宮邸・1日目.fcf"},
       {"n":3,"place":"own room","who":"Taiga","state":"open","badge":"seen",
        "scene":1,"flow":"衛宮邸・1日目.fcf"}]}

and the focus, with the state repeated so a marker that cannot be picked can say so
when the cursor lands on it rather than only when the list is read:

    {"t":"focus","n":2,"of":3,"label":"living room: Saber","state":"open","badge":"new"}

Fixed vocabularies, no free text:

- `state`: `open` (the game would let you pick it), `unavailable` (drawn and not
  selectable - the phantom case; emit it only if the tables ever produce one).
- `badge`: `story`, `new`, `seen`, `unknown` (the "?" silhouette), `none`. These are
  the record's names, not the words: the reader says "moves the story" for `story` and
  "new, optional" for `new`, because those are two different things a player is
  deciding between. If the writer cannot tell them apart, send `none` and say less.
- `who`: the character as the game shows them. A name, `someone` for "?", or left
  out for a room with nobody in it. Never a name the game is hiding: the CSV holds
  the real character behind a "?" in some rows, and the game deliberately does not
  show it.
- `place` and `who` are the install's own terms, translated through the glossary.

Three rules about what the record must **not** contain:

1. **No reason field.** There is no "locked" or "not yet" state in this game to
   report, and a flag name is both unreadable (`アーチャー撃破` is "Archer defeated")
   and a spoiler. The writer knows why a room is empty; the player must not be told.
2. **No place-only rows as buttons.** 134 rows in the table are rooms with no marker.
   Sending one as a button gives the player something that does nothing when pressed.
   They belong in `places`, and `places` is what lets the reader answer "which rooms
   are on this map" on request.
3. **No invented room.** If the place condition failed, the room is not on the map.
   Do not list it as "not available": the player has never seen it, the game is not
   withholding it in any sense the player could act on, and naming it gives away a
   story fact.

## 7. What this means for the promise to the player

- "This room is empty at the moment" is true, sayable, and useful. It is also all the
  game itself conveys - a sighted player sees an empty room and no way to act on it.
- "You cannot go there yet, because of X" is not sayable. The game has no such state,
  and the reason is a story flag.
- "The map changed because the time of day changed" is sayable and worth saying: it is
  the difference between a map that is smaller and a map that lost something.
- If the writer ends up as a process beside the game rather than a patch inside it, we
  promise less: rooms, who is in them, and the current phase - no badges, no
  first-playthrough rule, no name swaps. A smaller true promise beats a fuller one
  that is sometimes wrong.

The reader's own part, once the records exist: on arrival say the map name, the phase
and how many markers there are; say the room list and the empty rooms on the map key
(Ctrl+Alt+M), not on every arrival, so the map does not become a recital.

## 8. Three things to confirm on a real machine

Cheap for the tester, and they close the last assumptions:

1. Open the map before Rin returns (or at any point where `凛帰国` is false): is the
   empty room shown as a room with nothing in it, and is there any icon at all where a
   character would be? This confirms that a failed character condition leaves no
   marker, on the real build and not just in the script.
2. On a first playthrough, are the "to the afternoon / to the night / to the next day"
   markers absent? They should be.
3. Does the `選択不可` overlay ever appear on a map? We believe never in this edition.

## 9. What this note does not settle

The writer's mechanism. Whether it is a TJS patch inside the game or a process beside
it decides how much of section 4's left column is available, and that still depends on
the loose-file probe. Nothing here touches cxdec, the repack, or the remaster.
