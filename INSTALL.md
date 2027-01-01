# Installing Umineko Access

These steps have been used on the Answer Arcs install, by the developer and by two testers. The
Question Arcs (episodes 1-4) has not been run with this build, so if you are installing it for that
half you are the first, and what you see is worth reporting. If a step does not match what you see,
say so in the forum thread: that is a useful bug report.

## What you need

- Your own copy of **Umineko When They Cry**, installed on Windows. Nothing here contains the game or
  any of its files.
- The game's engine is a build of **ponscripter-fork**; the patch is made against `ba457e42`. If the
  game has been updated and the engine is a different build, the exe in this zip may not fit it.
- If you use the **7th Mod** translation, install that first. This mod is not a second install: it goes
  into the same folder, and its engine is 7th Mod's engine with the reading patch on top, so the
  translation and the reading work together. Run this installer again after any 7th Mod update, because
  7th Mod's installer restores its own engine.

## What has been tested, and what has not

- Tested: starting the game, reading pages, reading line by line, the menus and the save screen, and
  saving on the developer's install.
- Not tested: the Question Arcs, loading a save, the lookback and log screens, and saving on an
  install whose own save folder cannot be written. 0.29 and 0.30 deal with the `sav` folder the game
  keeps its slots in: 0.29 makes it in the fallback `saves` folder, and 0.30 makes it in whichever
  save folder is in use. Neither has been tried on an install that cannot write its own save folder.

## Steps

1. **Put the files in the game folder.** `ponscr.exe`, `UminekoReader.exe` and
   `Install-UminekoAccess.cmd` all go into the folder the game starts from.
2. **Run the installer.** Double-click `Install-UminekoAccess.cmd`. It finds the game's own engine,
   backs it up once as `<name>.original`, and copies `ponscr.exe` over it. Run it again after a new
   build and it only replaces the engine; the backup is never touched again. If it cannot tell which
   file is the engine, it says so and changes nothing.

   The rename matters because the game's shortcut, and Steam, start the file with the game's own name.
   Nothing else depends on it: saves go where the game already keeps them, and the engine finds its
   files from the folder it sits in.
   If 7th Mod has been installed or updated, this is the step that puts the reading engine back on top
   of it. Nothing of 7th Mod's own files are changed.
3. **Put the reader in the same folder.** `UminekoReader.exe`, next to the game. It writes its own
   log beside itself, so where it sits is where that log will be.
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
  menu. The name it says is the one the game puts in its name box, and nothing when the box is empty:
  the mod never guesses a speaker from the voice.
- The date and place banners are read ("October 4, 1986"), although they are on screen only briefly.
- On the save and load screens it says which slot each button is, "Save slot 3 of 4", because the
  game's own slot buttons carry no number. It counts the slots on the screen, not the page buttons.
- Alt+B repeats the last line, Alt+E stops speech, Alt+I toggles narration-only, Alt+U switches to
  line by line (each line as its own voice ends, instead of the whole page), and Alt+G quits the
  reader. They are Alt and not Ctrl because the game reads a Ctrl press as "skip this page", and the
  letters are b, e, i, u and g because the game reads other letters as its own keys: s turns on
  fast-forward and l advances the page. If Windows refuses one of the keys, the reader says which at
  start. Line by line is on from the start in 0.46, and a setting you change is remembered.
- The game's text is spoken a line at a time by default (line by line on, narration only off). Both
  are remembered in `umineko-reader-settings.txt` once you change one, so an earlier choice is kept.
  If a page is silent, the reader's log shows
  whether the line arrived.
- The reader names where a scene is only when the picture carries something the words do not, and it
  says it once, just before the next line. In practice that is rare: fades, the title picture and
  ordinary rooms say nothing, because the dialogue names its own rooms.
- Narration only (Alt+I) skips a page only when the game actually voiced it. A page with a name on it
  and no voice is read. It works with line by line on as well as with whole page: from 0.44 the two
  modes are meant to be used together.
- Alt+G asks before it quits: "Press Alt+G again to stop the reader." A second press within five
  seconds stops it. There is no way back from a stopped reader but starting it again, which is why it
  asks.
- If the game's save folder cannot be written, the mod says so once and saves to a `saves` folder
  beside the game instead.

## To undo

Put the backed-up exe back, and delete `UminekoReader.exe`, `UminekoReader.log` and
`umineko-a11y.jsonl`. Nothing else is changed: no registry, no installer, no files outside the game
folder.

## If it does not work

`TESTING.md` lists what to send back.
