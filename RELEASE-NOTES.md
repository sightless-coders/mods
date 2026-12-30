# Umineko access 0.29 (test build)

Saving still failed on the tester's install, and his own log says why.

## What was wrong

His game's save folder cannot be written at all: its name contains a colon, which Windows does not
allow. 0.20 moved the saves to a `saves` folder beside the game, and that folder is created and
written to. But the game keeps its slots in a folder of its own inside the save folder, `sav`, and the
engine makes that folder while the script loads - before the move to the fallback happens. So the
fallback folder had no `sav` in it, and the save failed again, in a different place:

    save: cannot open '...\Umineko.When.They.Cry.AA\saves\sav\save1.dat.tmpfile' for writing:
          No such file or directory

## The fix

The fallback folder is now created in the shape the game expects: `saves` and `saves\sav` inside it.
A save then has a folder to write into. Nothing else about saving changes, and an install whose own
save folder works is not touched at all.

## Checked before publishing

- patches 01 through 32 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness, given a save folder that cannot be written: the fallback is returned, and both the
  `saves` folder and the `sav` folder inside it exist, and a slot file can be written in it
- the documents were corrected in the same commit: README and INSTALL.md now say that saving is
  confirmed on the developer's install and not yet on the tester's, that the Question Arcs has not
  been run with this build, and that loading has not been tried

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. The test that
matters is one save on the tester's install: the log should show the slot written, with no
"No such file or directory" after it.

## What a save and a load should say

So that a tester can tell us whether it worked:

- On the save screen, as you move across the slots: "Save slot 3 of 15".
- After saving: "Saved to slot 3". If you hear a failure instead, the log names the folder it tried
  and the reason.
- On the load screen: "Load slot 3 of 15". Loading itself has not been tested at all. What should
  happen is that the game returns to the saved scene and the reader reads the page it comes back to.
  If it says nothing, or the game does something unexpected, that is exactly what to report.

## What to send back

One save and one load. If either fails, the log names the folder and the reason, and that is enough
to go on.
