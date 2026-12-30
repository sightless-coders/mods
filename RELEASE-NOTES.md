# Umineko access 0.28 (test build)

A name the game is hiding must stay hidden. This build makes the reader name a speaker only from the
game's own name box.

## What it used to do

The reader could take a name from the voice file: the voice of a line says who is speaking, and the
mod used that when the name box was empty. It also carried the previous speaker over to a line that
had no name of its own.

Both are wrong, and one of them gives the story away. In episode five a man telephones Natsuhi and
speaks in Battler's voice, and the game does not say who he is. The voice file for that call is
Battler's, so the mod was naming him Battler - which is exactly the mystery the scene is built on.

## What it does now

The only source of a name is the script's own name line, which is what the game puts in the name box.
A line with no name line has no name, and the reader says the line without one. Nothing is carried
over from the previous line, and the voice file names nobody.

The game's voice acting is fair for everyone: a sighted player hears the same voice and can wonder who
it is. What the mod must not do is answer the question for them.

## Checked before publishing

- patches 01 through 31 apply clean on ba457e42 and produce the tree they were cut from
- bridge harness: a line whose voice is Battler's but which has no name box is read with no name
- bridge harness: a line that does have a name box is read with its name
- bridge harness: the line after a named one, with no name box of its own, is read with no name, so
  nothing is carried over

## Not checked here

No Windows compiler on this machine, so this has not been run against the real game. What to watch
for: a line that used to have a name and now has none. That would mean the script's name line is not
reaching the mod for that line, and it is worth a log.

## What to send back

Whether names still appear where the game shows one, and whether the phone call in episode five is now
read without a name.
