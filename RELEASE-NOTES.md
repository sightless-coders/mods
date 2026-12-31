# Umineko access 0.39 (test build)

A tester played the Question Arcs on a GOG copy and sent both logs. Four things came out of it: the
reader's own keys fought the game, the history screen was silent, the save slots had no numbers, and
saving and loading themselves worked, so they are not touched.

## The reader's keys no longer fast-forward the game

Every reader key was Ctrl+Alt and a letter. The game reads a Ctrl key press as "skip this page" and
acts on it as the key goes down, before any chord is finished, so pressing a reader key skipped
dialogue. Fast-forward is used constantly, so this was the worst of the four.

The keys are Alt now: Alt+R, Alt+S, Alt+N, Alt+L, Alt+Q. The engine does not read Alt at all, so the
game never sees them.

## The history screen says the history

Opening the log said "UONCUR, button 1 of 1" and nothing else. Two faults:

- The page itself was sent down the path used for redrawing a page already on screen, which drops
  anything it has already said. It goes out as its own record now and is read again, marked
  "History:".
- The two buttons are the engine's own default sprites, uoncur.bmp and doncur.bmp, which read out as
  "UONCUR" and "DONCUR". They are "scroll up" and "scroll down".

## Save slots are numbered

On this install every slot is named "savearea w". The trailing " w" is the button's other state, like
the " b" the page buttons carry, and it was not being stripped, so the slot name never became "save
slot" and every slot was announced as "savearea w". It is stripped now.

The number was also wrong when it did appear: the position the engine sends counts every button on the
screen, so the ninth button of fifteen was called slot nine when the screen holds eight slots and five
page buttons. The reader counts the slots on the screen and says "Save slot 3 of 8".

## Still open

- The Question Arcs has now been started by a tester, on a GOG copy, and this is the first build that
  carries these fixes. Nothing in it has been tried by anyone yet.
- Whether the game's own Ctrl-skip behaves exactly as this reads is from the engine's source, not from
  a report yet.
