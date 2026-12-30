# Umineko access 0.35 (test build)

A long log from Douglas, 2.5 MB and 24 reader sessions, the last of them a 0.33 run in line by line
mode. It shows the mode line working, and it shows the sentence holding not doing its job.

## What the 0.33 run showed

The header says `mode: line by line, narration only off`, so the 0.33 change works and every future
log will say which mode it was.

The holding did not join sentences. In that session 57 speech records were read and 38 utterances
spoken, 14 of them short. A sentence came out as two utterances, 2 ms apart:

    Virgilia. This child has nothing to gain from having
    someone solve the epitaph.

The voice queues rather than interrupting, so it is heard whole with a pause in the middle of the
clause, not cut off. It is wrong all the same.

## Why, and what changed

Two faults, both mine, both in the reader:

- The engine names the speaker on the first fragment of a line and leaves it empty on the rest. The
  reader treated an empty speaker as a change of speaker and said the fragment on its own. An empty
  speaker is now the same speaker continuing.
- The reader also ended the held sentence whenever any record that was not a fragment arrived, and the
  engine's own diagnostics and a music change arrive between fragments. Only a record that ends a line
  ends the sentence now: the page record, a screen, a focus, a choice, a menu or a scene change.

## Still true

The scene cue from 0.34 is in this build and unproven. Saving and loading are still unexercised.

## Checked before publishing

- the reader builds and its tail test passes in the workflow
- all 36 engine patches still apply in order on ba457e42; this build adds no engine patch

## Not checked here

No Windows compiler and no .NET on this machine, so the reader change is compiled by the workflow and
has not been run. What to listen for: a sentence said in one breath, with the name at the front and no
pause in the middle of a clause.
