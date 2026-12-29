# Umineko access 0.21 (test build)

0.20 closed the game the moment it opened, on every install. That is my fault and it is fixed here.
Everything 0.20 was meant to do, the save folder and line by line on the Answer Arcs, is still in.

## Why 0.20 closed at launch

0.20 began handing lines over on every turn of the game loop, from the very first one. The engine does
not make the place it keeps the current line until the script's first command runs, and that happens
after the loop is already turning. On that first turn the hand-over read a pointer that was still
null, and the game died before the title screen. The last line in the log, `main: init ok, event loop
starting`, is exactly where it died.

0.21 only hands a line over once the engine has made that place: the buffers are set to null when
the engine starts, and every hand-over checks the buffer for the current language before reading it. The save-folder check can no longer
stop startup either: if it cannot make a folder anywhere, the game starts on its own path and says so
in the log. A save that cannot be written must never stop the game from running.

## Still in from 0.20

Saving works: the save folder on that install names a folder with a colon in it, which Windows does
not allow, so every write failed there. 0.20 probes the folder at startup and moves to a `saves`
folder beside the exe when it cannot be written, and says so out loud the first time.

Line by line works on the Answer Arcs: the script drives its text through `textgosub`, which returns
before the click-wait 0.19 was watching, so the per-line stream was empty. It is handed over where the
engine goes back to waiting for the player as well now.

## Checked before publishing

- patches 21 through 24 apply clean on ba457e42 after 01 through 20, and the tree they produce is the
  tree they were cut from
- the changed engine files compile clean against the engine's own headers (`g++ -fsyntax-only`),
  which is what caught the first attempt at this fix before it went out
- bridge harness: given a save folder that cannot be written, the probe returns a `saves` folder
  beside the exe and creates it; given a good folder it returns it unchanged; when no folder at all
  can be written it returns nothing and the game carries on (exit 0, no crash)
- reader unchanged since 0.19, and its own tail test passes

## Not checked here

This machine has no Windows compiler, so the guard is compiled but the launch itself has not been run
on Windows. What the log will show if it is still wrong: a `page` record before the script has
started, or nothing after `main: init ok, event loop starting`.

## What to send back

One save on 0.21: whether it says "Saved to slot N", and if it does not, the log names the folder it
tried and the reason. And line by line, if you still have the patience: whether any line goes missing,
not just whether it reads.
