# Umineko access 0.8, test build

**Built and tested before it was uploaded, but not yet run against the game. That is what this build
is for.**

0.7 named the speakers and the menu buttons. A deeper pass found five more faults, four of them in the
reader, and this build fixes them.

## What changed

**The reader stops repeating itself at startup, and stops losing the first page.** If you start the
reader before the game has written anything, which is the normal way round, it used to say "The log
has no pages in it yet" again and again, several times a second, and skip past whatever the game wrote
while it was doing that. It now says it once and then reads everything after it. In a test run of that
exact case it said it 53 times and lost the first page; it now says it once and reads every page.

**One bad line can no longer stop the reader for good.** A single record it could not read made it
retry that same line for ever, silently: every page after it was lost and the only sign was an error
repeating in its log. Now a line it cannot read is skipped, written to the log, and the next page is
read as normal.

**A page cannot be read out twice.** The engine already leaves out a page it has sent before. The
reader now does the same, which matters if you are running an older engine with this reader.

**Broken characters are dropped instead of spoken.** A byte sequence that was not valid text used to
come out as "replacement character" in the middle of a sentence.

**A corrupt line cannot tie the voice up.** A record far longer than any page is read up to four
thousand characters with a note that the rest was too long, instead of handing the voice five million
characters.

**Speaker names had two more faults.** An announcer or crowd voice such as `staf1010.ogg` was being
named as a character, because the fallback rule read the digits of the voice file number. 212 lines of
these story arcs would have been announced as the wrong person. That rule now applies only to voice
names that really are numbered. Every voice file name the game's script can produce, 42,963 of them,
was run through the lookup and checked one by one.

**The log line is written in one piece now**, so two copies of the game running at once cannot
interleave into one unreadable line. That one is insurance rather than a repair: 6,000 writes from two
processes at once did not produce a broken line with the old code either.

## Check these first

1. **Start the reader first, then the game.** You should hear "Umineko reader ready." once, and then
   nothing until the first page of story. That is the case that used to flood and lose the first page.
2. **Two pages of story, then the bar.** Speaker names and button names should be as they were in 0.7.
3. **Anything odd.** If the reader ever goes quiet in the middle of a session, the log will say so:
   a skipped line is written down now.

## What this build does not do

- A page of text with two different speakers on it is announced with the last of them.
- The log is never rotated. It grows across sessions, and the reader reads all of it at startup to
  count what is in it. That is fine at the sizes seen so far and worth watching over a long game.
- It says what a button is called, not what it does.
