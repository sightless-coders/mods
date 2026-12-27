# Installing Umineko Access

Nothing here has been run against the game. This is the install we think is right, written before
anyone has tried it. If a step does not match what you see, say so in the forum thread: that is a
useful bug report.

## What you need

- Your own copy of **Umineko When They Cry**, installed on Windows. Nothing here contains the game or
  any of its files.
- The game's engine is a build of **ponscripter-fork**; the patch is made against `ba457e42`.

## Steps

1. **Find the engine exe.** It is the program the game starts when you launch it, in the game folder.
   Copy it somewhere safe first: that copy is how you undo this.
2. **Replace it.** Put `ponscr.exe` from the zip into the game folder and rename it to the same name
   as the exe you just backed up.
3. **Put the reader in the same folder.** `UminekoReader.exe`, next to the game.
4. **For NVDA**, copy `nvdaControllerClient64.dll` from NVDA's program folder (usually
   `C:\Program Files (x86)\NVDA`) into the game folder and rename the copy to
   `nvdaControllerClient.dll`. Without that file the reader speaks through the Windows voice instead,
   which works but is worse.
5. **Start the game, then start `UminekoReader.exe`.** Either order; the reader starts at the end of
   the log, so it does not replay old lines.

## What you should see

- A file `umineko-a11y.jsonl` appears in the game folder as you play. If it does not appear, the
  engine is not writing and nothing will be spoken.
- The reader speaks each page once, says the speaker's name when it changes, and reads the choice
  menu.
- Ctrl+Alt+R repeats the last line, Ctrl+Alt+S stops speech, Ctrl+Alt+N toggles narration-only,
  Ctrl+Alt+Q quits the reader.

## To undo

Put the backed-up exe back, and delete `UminekoReader.exe` and `umineko-a11y.jsonl`. Nothing else is
changed: no registry, no installer, no files outside the game folder.

## If it does not work

`TESTING.md` lists what to send back.
