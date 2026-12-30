# Umineko access 0.30 (test build)

A tester's log from the Steam install, 182 records from the start menu into the first scene. Most of
it is good news, and the one fault in it is not where I first thought it was.

## What his log shows working

- The start menu names all four buttons: website, exit1, web, start.
- The in-game menu names save, load, tips, log, title, exit, jp, new.
- The save screen names its slots and its pages.
- Line by line runs, and joins the wrapped lines into one line instead of saying the screen twice.
- Speakers come out as Nanjo and Kinzo, taken from the script's own name boxes, and the narration
  between them stays nameless. That last part is the thing that goes wrong most often.

## The fault, and what it is not

Every save on that install leaves this in the log:

    save: cannot open 'C:\ProgramData\Umineko4hdz\sav\save9.dat.tmpfile' for writing:
          No such file or directory

The save itself is fine. The game writes a slot twice: `save9.dat` in the save folder, which is the
file the load reads, and then a second copy inside the `sav` folder, which the engine's own code
treats as optional and calls "not an error" when it fails. The path in the log is the second one. The
first write succeeded, and the reader saying "Saved to slot 9" was true.

## What 0.30 changes

- The `sav` folder is made in whichever save folder is in use, not only in the fallback folder 0.29
  created. The engine makes that folder when it first sets the save directory, and on this install it
  did not, so the optional copy failed on every save. The mod no longer depends on the engine's own
  timing, and the error line stops appearing in logs.
- A failed save now names the folder it tried to write into, in the same sentence: "Save failed: the
  game could not write save slot 9 in 'C:\...\'." A log that names the path is one somebody can act
  on; one that says only "failed" is not.
- Nothing else changes. The success message is still only said after the write that matters returns
  clean.

## Checked before publishing

- patch 33 applies clean on the tree 01 through 32 produce, and reproduces the tree it was cut from
- the sentence the reader gets on a failure now carries the folder, and the success sentence is
  unchanged
- the engine patches 01 through 33 apply in order on ba457e42, checked with git apply --check

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. The two things
to look for in the next log are that the "No such file or directory" line is gone, and that a save
still says "saved to slot 9" with the slot that was chosen.

## Load is still untested

The log shows the load screens being walked, and no load. Nobody has loaded a save with this mod yet.
What should happen is that the game returns to the saved scene and the reader reads the page it comes
back to. If it says nothing, or the game does something unexpected, that is what to report.

## What to send back

One save and one load, and the two files as before: `umineko-a11y.jsonl` and `UminekoReader.log`.
