# Umineko access 0.34 (test build)

Where this mod is, in four lines:

- **Labels are proven.** A run has read the menus as words: save slot, load slot, locked, Japanese,
  exit, page 1.
- **Line by line is proven.** The developer played 0.31 in line by line and heard it hold a line that
  was only a name and join it to the end of the next one, which is the holding working.
- **Saving and loading are unexercised.** No run has saved, and nobody has loaded.
- **Where a scene is has never been said.** That is what this build adds.

## The scene cue

In the original, the background art says whether you are on the board, in the meta world or in a
hallway. A blind player gets none of that: the dialogue is the same silence either way. The engine
knows the art changed even though it cannot describe it, so when the background changes it now writes
one record naming the art, and the reader says it once:

    Scene: village

It is said queued, never interrupting, so a scene change does not cut a line of dialogue in half. The
same background twice in a row says nothing the second time; a fade re-issues it several times and
that is not a new scene.

The names are the game's own for now. Once a run tells us which ones recur, the recurring ones can be
said in words. No attempt is made to describe the art, and none should be: one short line at the
transition is the whole of it.

## Checked before publishing

- patch 36 applies clean on the tree 01 through 35 produce and reproduces the tree it was cut from
- all 36 patches apply in order on ba457e42, checked with git apply --check in a clean clone
- the reader builds and its tail test passes in the workflow

## Not checked here

No Windows compiler and no .NET on this machine, so neither the engine record nor the reader's new
line has been run. What to listen for: a scene named once when the background changes, and nothing at
all when it does not.
