# Umineko access 0.20 (test build)

0.19 added line by line reading, and it read nothing on the Answer Arcs. This fixes that and the
save failure, and the log from the tester's run says exactly what both were.

## Saving: the save folder was not a legal Windows path

The new logging answered it on the first save. Every write failed with the same line:

    save: cannot open 'C:\ProgramData\Umineko: When The Seagulls Cry Chiru\global.sav.tmpfile'
          for writing: Invalid argument

The Steam save folder comes from `saveloc.txt`, and on that install it names a folder with a colon in
it. Windows does not allow a colon in a folder name, so every `fopen` in it fails with "Invalid
argument" - `envdata`, `global.sav` and every save slot alike. That is why saving never worked in any
build, and it is not a virus scanner: the folder itself cannot be written, by anything.

0.20 probes the save folder at startup, before anything else uses it, and if a file cannot be created
there it moves to a `saves` folder beside the exe, creating it if needed. It says so out loud the
first time ("The game's own save folder cannot be written, so saves will go to the saves folder next
to the game") and writes both paths to the log. Nothing is lost by the move: nothing could ever have
been written to the old folder.

## Line by line: the Answer Arcs never reaches the break

0.19 handed each line over where the engine finishes drawing it and waits for a click. The Answer
Arcs does not go through that path: the script drives its text through `textgosub`, which returns
before the click-wait, so the per-line stream was empty and the reader, correctly, said nothing. The
page records were still there, which is why page mode kept working and only line mode went quiet.

0.20 hands a line over at the second place every line passes through as well: the point where the
engine goes back to waiting for the player. It is a no-op when nothing new is on screen, so the frames
that arrive for a mouse move cost one string comparison. A line already held for its voice is left
alone by those frames, so the voice wait still works.

## What the log will carry now

Each per-line record has a `held` field: how many milliseconds the line sat between arriving and being
written, which is the length of its own voice when the voice wait worked. Nothing else in the log has a
time on it, so this is the number that says whether the timing is right rather than merely that
something was said.

A save that fails now says one thing, not two: when the global save file fails, the slot's own failure
message is not said on top of it.

## Checked before publishing

- patches 21, 22 and 23 apply clean on ba457e42 after 01 through 20, and the tree they produce is the
  tree they were cut from
- bridge harness: repeated idle frames do not flush a held line; the line is written once when its
  voice ends; a new line replaces a held one in order; a page redrawn with nothing added writes
  nothing; a new page whose first line is the same length as the old page is still a new page; the
  save-folder probe accepts a writable folder and refuses one that cannot be written
- reader unchanged since 0.19, and its own tail test passes

## What to send back

One save on 0.20: whether it says "Saved to slot N", and if it does not, the log now names the folder
it tried and the reason. And line by line again, if you still have the patience: whether any line goes
missing, not just whether it reads.
