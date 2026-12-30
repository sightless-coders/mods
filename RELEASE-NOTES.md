# Umineko access 0.36 (test build)

The scene cue from 0.34 works and it read out the script's own id: "Scene: chess1". A number on the
end of a name read aloud sounds like a fault, so the cue now says the word.

- The trailing number is dropped: chess1 is said as "chess".
- Separators become spaces, so a name written with underscores is still words.
- A name that still carries a number or punctuation inside it is not something anyone can say, so the
  cue falls back to "a new scene" rather than reading an id aloud.
- The id itself is still written in the reader's log on every change, so the names can be turned into
  proper words once we have seen which ones recur.

The cue is still one short queued line at the transition, and still says nothing when the background
does not change.

## Not in this build

The install still asks for the engine to be renamed to the game's own exe name. That step is being
looked at separately; nothing about it changed here.

## Checked before publishing

- the reader builds and its tail test passes in the workflow
- all 36 engine patches still apply in order on ba457e42; this build adds no engine patch

## Not checked here

No Windows compiler and no .NET on this machine, so the reader change is compiled by the workflow and
has not been run. What to listen for: a scene named with a word rather than a number, and "a new scene"
where the name is not a word.
