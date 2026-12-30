# Umineko access 0.31 (test build)

Two things a tester heard in the 0.30 run, both in speech rather than in the game.

## Dialogue came out in pieces

One sentence arrived as several speech records, one per drawn line, and several of them carried a
hold of 0 because the next line came at once. Said one at a time the voice cuts itself off at every
fragment: "In the corner of this room, which was much larger than", then "what most people would call
a study," and so on.

Line by line now holds the fragments and says the sentence once it is whole. The text and the timing
come from the same records as before; only the moment of speaking changes, from every fragment to
every finished sentence. A record that is not a fragment, such as the end of the page, says anything
still held before it is handled, so nothing waits behind a sentence that never closes.

## Button names were read out as the script spells them

A save screen said "savearea" eight times, the load screen said "loadarea" nine times, and the menu
said "unlock", "jp", "exit1" and "Page1 b". These are the game's own sprite names.

- The names are now words: save slot, load slot, locked, Japanese, exit.
- A trailing " b" is the button's other state, not a word, and is dropped: Page1 b is page 1.
- Numbered names are said as words and numbers: ep4 1 is episode 4, page2 is page 2.
- A screen with the same button repeated says it once with a count: "8 save slots", not eight of them
  in a row.

The reader does the same mapping itself, so a log from an older engine reads correctly too.

## Still true from 0.30

The sav folder is made in whichever save folder is in use, and a failed save names the folder it tried
to write into. The success message is unchanged and still only follows the write that the load reads.

## Checked before publishing

- patch 34 applies clean on the tree 01 through 33 produce and reproduces the tree it was cut from
- all 34 patches apply in order on ba457e42, checked with git apply --check in a clean clone
- the reader's tail test is unchanged and still runs in the build

## Not checked here

No Windows compiler and no .NET on this machine, so neither half has been run: the engine change and
the reader change are both built by the workflow and have not been heard in the game. What to listen
for: a sentence said once instead of in pieces, and a save screen that says save slots rather than
savearea.

## Load is still untested

Nobody has loaded a save with this mod. If you have one to load, that is the most useful thing left.
