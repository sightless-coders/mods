# Umineko access 0.33 (test build)

Where this mod actually is, in three lines, because it is easy to lose:

- **Labels are proven.** A run has read the menus as words: save slot, load slot, locked, Japanese,
  exit, page 1. One run, not two: the second log we were sent turned out to be the same file.
- **Line by line is unproven.** The sentence holding has never run in a log we have seen.
- **Saving and loading are unexercised.** No run has saved, and nobody has loaded.

## The one change in this build

The reader now writes its mode into its own log at startup, next to the runtime and the exe folder:

    mode: line by line, narration only off

Every log so far has been silent about this, and a whole-page run was read as if it had exercised the
line by line code. A line in the header settles it without a follow-up question, for us and for
whoever reads the log next.

## What to run

A line by line run is the thing worth having: the whole page mode cannot test the sentence holding,
because it never uses it. Turn line by line on, play for a while, and send the two files. The log will
say which mode it was in.

## Checked before publishing

- the reader builds and its tail test passes in the workflow
- all 35 engine patches still apply in order on ba457e42; this build adds no engine patch

## Not checked here

No Windows compiler and no .NET on this machine, so the reader change is compiled by the workflow and
has not been run.
