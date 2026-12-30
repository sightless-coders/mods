# Umineko access 0.27 (test build)

Two things the game does that line by line missed, both of them information the player needs.

## The date and place banners

"October 4, 1986" is drawn, sits for a moment, and is taken away. It never reaches a newline and it
never sits still long enough to be taken for a finished line, so line by line never read it, and the
date and the place are how the game says where you are.

A banner is now caught on the way out. When the page is replaced by something that is not it, text
that has been steady for a tenth of a second and is not the start of what is arriving is a banner, and
it is said before the new text. A line still being drawn changes every few milliseconds, so it cannot
be mistaken for one: that is the difference between a banner and a line, and it is why this does not
bring back the repeated prefixes.

## The save slots

The save screen shows its slots as buttons with nothing on them. A sighted player counts the grid; a
player on speech has to have memorised the order, as the tester had. The reader now says which slot a
button is as the player moves across it: "Save slot 3 of 15", and the same for load. Nothing changes
about what the engine does; the number is counted in the reader, from the position the engine reports.

## Checked before publishing

- patches 01 through 30 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness, a banner that appears at once, sits 400 ms and is replaced: it is read, once, before
  the text that replaced it
- bridge harness, a line still being drawn: nothing is written until it ends, so the banner rule did
  not bring back the growing prefixes
- bridge harness, a line wrapped over two display lines: still said in two parts with nothing repeated
- bridge harness, a line with a 2 second voice: still waits for the voice, held 2280 ms
- the reader builds with the slot announcement, and the slot labels it keys on are the ones the engine
  actually sends: `savearea` and `loadarea`, seen in the tester's log

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game.

## What to send back

Whether the date and place banners are read now, and whether the save screen says which slot each
button is.
