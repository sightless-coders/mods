# Umineko access 0.38 (test build)

Three things: the pause menu, the first scene name in words, and a stray name with no line after it.

## The pause menu is a menu

The pause menu arrived as a story choice and was read out as "Choice 1 of 6: ^Music/SoundEffect+",
four times in one session. Both halves of that were wrong.

At the source there is no flag that separates the two: the script writes a story choice and its own
control menus with the same command. What does separate them is how the script writes the text - every
control menu item begins with a format marker, `^`, and a story choice does not. So a list where every
item carries the marker is said as a menu:

    Menu: Music/SoundEffect+, Music/SoundEffect-, Voice+, Voice-, Toggle Drop Shadow, Exit. 6 items.

Moving through it still speaks each item with its place, so he knows where he is. A list without the
marker is a story choice and still says "Choice 1 of 2", because there the word is carrying
information. A mixed list stays a choice, which is the old behaviour.

The marker itself is stripped everywhere now, including on older builds that send the pause menu down
the choice path.

## The first scene name in words

Arvin was on the chessboard of murders when the cue said "chess1". The picture is not the information -
what matters is that the murders are being laid out as a chess problem - so the cue says
"Scene: the chessboard of murders". That is the first entry in the table, and the pattern for the rest:
ask him what happened, not what it looked like.

## A speaker with no line

One utterance in his log was a bare name: "Beatrice." and nothing else. A fragment that is only spaces
carries no words and is now dropped instead of being spoken as a name on its own.

## Checked before publishing

- patch 37 applies clean on the tree 01 through 36 produce and reproduces the tree it was cut from
- all 37 patches apply in order on ba457e42, checked with git apply --check in a clean clone
- the reader builds and its tail test passes in the workflow

## Not checked here

No Windows compiler and no .NET on this machine. What to listen for: the pause menu said as a menu with
its items and how many there are, the chess scene named in words, and a story choice still saying
"choice".
