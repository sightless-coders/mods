# Umineko access 0.15 (test build)

0.14 held each page until the engine waits for input, which was right, but it only gave a page a
name when the page had none. A page that had inherited the previous speaker kept it, so a
two-hander still came out one line behind.

0.15 changes one thing: a name line that arrives while a page is still held replaces whatever that
page was holding. The script writes the speech first and its name after, so the name is the later
and the better fact. Narration is still never named, because the rule only applies to a page that
reads as speech.

## What 0.14 got right, and stays

- the first page of a session now carries its name instead of waiting for the next one
- the dot runs are gone from the spoken text: "...Very few people" is read as "Very few people",
  and "............Again." as "Again."
- narration between two speeches is read without a name
- menus, bar labels, the reader and the log format are unchanged

## Checked before publishing

- patch 17 applies clean on ba457e42 in order after 01 through 16
- A11yBridge.cpp passes g++ -fsyntax-only against the fork's own headers, no errors
- harness on the real code, the exact shape from the 0.14 run: a speech whose name arrives after it
  gets that name; the next speech, which had inherited the previous speaker, gets its own name
  instead; narration with a late name arriving after it stays unnamed
- the log now writes up to 60 page lines and 60 name lines instead of 4 and 24, so a whole session
  can be replayed and checked against the text

## What to send back

`umineko-a11y.jsonl` and `UminekoReader.log` from one session, twenty pages or so. The thing to
check while playing is the two-hander: Kinzo and Nanjo talking to each other should each get their
own name, not each other's.
