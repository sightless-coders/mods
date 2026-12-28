# Umineko access 0.9, test build

**This build changes nothing except logging. Nothing about how the mod reads, names or speaks has
been touched.**

The speaker's name is still missing from every line. The name comes from the voice file the line
plays, and 0.8 read that name and got nothing, so the next thing needed is the name itself.

## What it adds

Four lines in the log at the start of a session, and nothing else:

- The first four voice names the game hands over, and what each one turned into. For example:
  `voice name 'nan_1e1' -> 'Nanjo'`.
- The first four pages, and the speaker that went out with each: `page emitted with speaker 'Nanjo'`.

Between them they say whether the name arrives at all, in what shape, and whether it survives to the
page. If no voice-name line appears at all, the game is not playing voices the way the mod expects,
and that is the answer too.

## What to send

Both files as usual: `umineko-a11y.jsonl` and `UminekoReader.log`. Ten seconds of story after the
first page is enough; the lines appear at the very start.

Everything else is as it was in 0.8, including the check list.
