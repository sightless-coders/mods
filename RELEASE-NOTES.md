# Umineko access 0.44 (test build)

Narration only and line by line together, which was broken quietly.

## What was wrong

Line by line does not read the page record; it reads the drawn-line records that arrive as
each line is drawn. Those carry the speaker only on the first fragment of a page and leave it
empty on the rest, and the reader was also letting the last fragment's empty speaker overwrite
the sentence's. Narration only decides what to skip from the speaker. So with both on, every
fragment looked like narration, and narration only read everything, voiced dialogue included,
without saying a word about it.

Arvin's log from his own run shows it exactly: a voiced page whose name box says Kinzo, then
"Fidati del mio giudizio." and "Evita di bere." read aloud with narration only on.

## The fix

The page record is the only one that always carries the speaker and whether the game voiced
the page. Line by line keeps both now, even though it does not read the page itself, the
fragments inherit them, and a sentence no longer loses its speaker to an empty continuation.

## What the two modes do together

They compose. Line by line reads each line as its own voice ends; narration only skips the
lines the game voiced. The reader says the narration as it appears and stays quiet through the
voiced dialogue, which is the same rule it applies in whole page mode.

## Test

The smoke test now starts the reader with both modes on and replays his records from that run.
It fails if the voiced dialogue is read, and it fails if the narration is not.

# Umineko access 0.43 (test build)

Nicco played 0.40 for nine minutes and sent both logs. Six things came back. This is what each one
turned into.

## The description says less, and only when the picture knows something the words do not

He said the scene labels, "black", "white", "the chessboard of murders", add nothing to the dialogue.
He is right about the first two, and his log says why: 24 announcements in nine minutes, 8 of them
"black", 6 "a new scene", 3 "text", 2 "bg". 0.42 had already removed those. His point goes further
than that, though, and this build takes it the rest of the way: a folder only names a room, and the
dialogue names its own rooms, so "At the main building" repeated what he was about to hear. A place is
named now only when the picture carries something the words do not, which is what the hand-made table
is for. In his nine minutes that is one line: the chessboard of murders.

## Narration only no longer drops dialogue the game never voiced

He said Alt+I skips some dialogue. It does. Narration-only dropped every page that carried a speaker
name, on the assumption that a name means a voice. The engine now says whether a voice actually played
while the page was on screen, and only those pages are dropped. A page with a name and no voice is
read.

## Alt+G asks first

He pressed it once, the reader vanished, every key went dead and the only way back was restarting the
reader by hand. It says "Press Alt+G again to stop the reader" now, and only a second press within
five seconds quits.

## Alt+E stays, and here is the difference

He is right that Alt on its own stops NVDA's speech. On NVDA, then, Alt+E adds nothing. It is not
redundant without NVDA: the reader speaks through SAPI there, and only the reader can cancel its own
queue. It stays, and the README says what it is for.

## Alt+B works, and the one thing I did not change

Alt+B works in his log. He would make line by line the default. I think he is right about that, and I
have not done it here, because it changes how every page is read for every player and that is Arvin's
call rather than mine. The setting is remembered: one press of Alt+U today, and it stays on.

## The keys all registered

His log opens with "hotkeys: Alt+B, Alt+E, Alt+I, Alt+G, Alt+U all taken", so Windows gave the reader
all five and the question from last night is answered: the chords were never refused, and every press
of every key he made is written down in the log.

# Umineko access 0.42 (test build)

Two things: the description of where a scene is, said plainly for the first time, and the history
screen saying its page on the way in.

## The history screen opens by saying its page

A tester pressed log in the pause menu, heard "UONCUR, button 1 of 1", and left three seconds later
without hearing a word of the history. The engine's history is entered with the button that means
"nothing was pressed", and that path returns before the page is drawn, so the screen opened in
silence and stayed silent until it was scrolled.

It says the page it opens on now, and that is the page already on screen, so the history begins where
the player was. Scrolling still reads each page as it goes by. The two buttons are named in any case
now, so they read "scroll up" and "scroll down" rather than UONCUR and DONCUR.

## The description names the place, once, at a pause

What it used to say: from 0.34 the reader announced every background as the script changed it. On the
Question Arcs the file names are air_in1a.png and mlib_1ar.png, which carry digits and cannot be said
as words, so a room said "Scene: a new scene"; a fade said "Scene: black" or "Scene: white"; the title
picture said "Scene: bg"; the text cards said "Scene: text". In one tester's four minutes of play that
was twenty announcements, and not one of them said where he was.

What it says now: the place is the picture's folder, not its file, and it is named once when the place
changes, in the pause just before the next line:

    At the airport. Nanjo. "Tch, ed eccoti qui..."

A fade, the title picture, a text card and any folder without a name say nothing at all. Replayed
against his own two logs, the same records give two announcements in the four-minute session and seven
in the 33-minute one, in place of twenty and eighty.

The names it knows are the airport, the main building and the chessboard of murders. The table grows by
asking a player what was happening when a name came up, never by guessing from the id.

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
