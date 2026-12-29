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

- A file `umineko-a11y.jsonl` appears in the game folder as soon as the game starts, before any text.
  Its first line is a `start` record naming the exe folder, the working directory and every path the
  engine tried to open. If the file is not there at all, the engine is not the one running.
- `UminekoReader.log`, beside `UminekoReader.exe`, always. It says when the reader started, which
  `umineko-a11y.jsonl` it is watching, whether that file exists, and every line it reads. If the
  reader does nothing, this file says why.
- The reader says "Umineko reader ready" when it starts, and names the voice it got: "speaking through
  NVDA", or "speaking through the Windows voice, NVDA not found" if step 4's file is missing or NVDA is
  not running. With no log file yet it adds "No log file yet", which means it is running and waiting for
  the game. The same line is in `UminekoReader.log`, so a run can be checked without hearing it.
- If the log holds records but no pages, the reader says "The log has no pages in it yet." That means
  the engine is running and has not drawn a page, which is the most useful thing to report.
- The reader speaks each page once, says the speaker's name when it changes, and reads the choice
  menu.
- Ctrl+Alt+R repeats the last line, Ctrl+Alt+S stops speech, Ctrl+Alt+N toggles narration-only,
  Ctrl+Alt+Q quits the reader.
- The game's text is spoken a page at a time. If a page is silent, the reader's log shows whether the
  line arrived.

## To undo

Put the backed-up exe back, and delete `UminekoReader.exe`, `UminekoReader.log` and
`umineko-a11y.jsonl`. Nothing else is changed: no registry, no installer, no files outside the game
folder.

## If it does not work

`TESTING.md` lists what to send back.
