# Umineko access 0.14 (test build)

Two things fixed: the speaker was one line behind, and lines that open with a run of dots were read
as a string of "dot dot dot" before the words.

## The latch

0.13 named every page from whatever name line had been read so far. The script writes a speech, then
its name line, so by the time a page was written the name for that page had not arrived yet - and the
name that did arrive landed on the next page. Every speaker was one line behind, which is the worst
kind of wrong: the player believes the wrong person said it.

0.14 holds each page until the engine comes back to the point where it waits for the player. By then
the whole script burst for that page has been read, including the name line that follows it, so a
late name still reaches the page it belongs to and a name that arrives first is already in place.
Narration is still never named, and a speech that runs over two pages keeps its speaker on both.

The log now also carries the line that follows each name line, so a report shows directly whether
the name sits before or after its speech.

## The dots

Lines like "...Very few people would associate that color" and "............Again." were read with
every dot spoken. A page is now spoken from its first real word, keeping the opening quote but
dropping the dots behind it: "Again.  ...So, you still have not."

## Checked before publishing

- patch 16 applies clean on ba457e42 in order after 01 through 15
- A11yBridge.cpp, ScriptHandler.cpp, PonscripterLabel_event.cpp, PonscripterLabel_sound.cpp and
  PonscripterLabel_command.cpp all pass g++ -fsyntax-only against the fork's own headers, no errors
- harness on the real code, four cases: a name arriving after its page names that page; a name
  arriving before its page names it; narration with a name arriving after it stays unnamed; the next
  speech page keeps the speaker; and the dot runs are stripped from both a quoted and an unquoted
  line

## What to send back

`umineko-a11y.jsonl` and `UminekoReader.log` from one session, twenty pages or so, and whether the
names now match the speaker in the text.
