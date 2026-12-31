# Umineko access 0.40 (test build)

The tester's second pair of logs, taken on 0.39, shows the game still fast-forwarding while the
reader worked perfectly, and shows that two of 0.39's three fixes never reached his machine. This
build answers the first and puts a light on the second.

## The reader's keys are letters the game never reads

0.39 moved the keys off Ctrl and onto Alt, on the reasoning that the engine ignores Alt. It does
ignore Alt. It reads the letter underneath: s turns its fast-forward on, l advances the page, n moves
a menu cursor, q is its quit dialog. An Alt chord is invisible to the game only while Windows takes
the letter for the reader, and RegisterHotKey fails silently, so a key the system refused quietly
became a game key. The keys are Alt+B (say the last line again), Alt+E (stop speaking), Alt+I
(narration only), Alt+U (line by line) and Alt+G (quit). B, E, I, U and G are letters the engine never
reads at all. If Windows refuses one of them the reader says which, out loud, at start.

## Both logs now say what is happening

The reader writes every hotkey it takes into its own log, and the result of each registration at
start. The engine writes when its fast-forward turns on and off, and what turned it on: Ctrl, the
letter s, or the skip item in the right-click menu. The last session could not say whether a reader
key had been pressed at all, and that is what turned the diagnosis into a guess.

## Names are matched in any case

The history screen still said "UONCUR, button 1 of 1" on 0.39. The engine's own cursor sprites are
spelled UONCUR and DONCUR in capitals, and the name table was compared exactly, so 0.39's lower-case
entries never matched. It is compared without regard to case now, in the engine and in the reader, so
those two buttons read "scroll up" and "scroll down".

## Still open

The history screen itself is still silent on this build. 0.39 hooked the point where the engine
redraws the text buffer when the history is opened, and the tester's logs show that function never
runs on the Question Arcs: there the log screen is drawn by the game's own script. That needs a
different hook and is not in this build.

## What has not changed

Saving and loading work and are not touched. Save slots are numbered and count the slots on the
screen: "Save slot 3 of 4" on a screen with four slots and five page buttons.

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
