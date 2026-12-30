# Glossary: the game's terms in English and Spanish

A translation aid for the terms the game's own map tables use: areas, rooms,
characters, and the words the map puts on its icons. It ships with the reader so that
a label never falls back to Japanese in the middle of an English sentence, or the
reverse.

It is not game text. No dialogue, no scene scripts, no scene titles. Those stay in the
game's own files and the player's own install.

## Rules

1. **Names and UI words only.** A room, a person, a badge word, a button on the map.
2. **No clean equivalent: say the original.** A term is said as the game says it
   rather than given an invented reading. `幽霊洋館(妹)` and `幽霊洋館(姉)` are the
   example: two buildings share the name, the bracket is the only thing that tells
   them apart, so the bracket survives translation.
3. **The Spanish patch does not translate these tables.** With patch v6.0.0 installed,
   `map10.csv` is identical to the 2005 original apart from a byte-order mark. The
   Spanish room names a blind player hears come from this file, not from the patch.
   The room names a sighted player sees are pictures (`mp_place-<name>`), and where a
   player can see the patch's own word, the patch's word wins over this file.
4. **State words are ours**, marked `ours` in the `source` column: moves the story,
   new and optional, seen, unidentified, nobody here. The exclamation mark and the
   "new" mark are kept as different sentences on purpose - one says the story moves,
   the other says there is nothing here the player has to do. The Spanish ones are
   written to follow the marker as a masculine noun, so the same word is right for
   every marker.

## Building a label from a raw icon string

The rule a writer follows, so that two writers produce the same words:

- strip a leading `!` (story scene) or `&` (phantom, drawn but not selectable) and a
  trailing `/N` (how many scenes deep the "new" check looks);
- a `?` at the start or the end means the character is unidentified: say the
  unidentified word, never the name the table holds;
- otherwise match the longest known person name at the start and translate what is
  left as a word (`私服`, `制服`, `H`);
- anything left over that is not in this file is said as the original string.

## Coverage

94 rows: 4 phases, 7 areas, 42 spots, 22 people, 14 words, 5 state words. Every
distinct term in the marker table is covered, with two deliberate exceptions:

- the map names that appear in the spot column, because a travel marker is stored as a
  place with a map name in the character column (`学校`, `柳洞寺`, `衛宮邸`). They are
  in this file as areas.
- `return`, which is the return button, covered as the word `戻る`.

## The file

`glossary/fha-glossary.csv`, UTF-8, columns `kind,term,en,es,source,note`. `kind` is
one of `phase`, `area`, `spot`, `person`, `word`, `badge`.

Built from the tester's own 2005 `data.xp3` (`map10.csv`-`map82.csv`), with the
translations that were already in the marker table. The `es` column is a translation,
not the patch's own wording.
