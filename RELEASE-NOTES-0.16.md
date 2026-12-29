# Umineko access 0.16 (test build)

The reader now speaks each page while it is on screen, instead of when the player leaves it. Two menu
fixes come with it, and the reader says which voice it is using.

## The page arrives when it appears

0.15 handed a page over from `newPage()`, which only runs when the player advances, so the reader
spoke the page that had just been replaced. On a run of three pages the reader was one page behind,
and the last page of a session was never spoken at all.

0.16 hands the page over from `clickNewPage()`, at the moment the page is finished and the engine
waits for the player, which is while it is still on screen. The name latch from 0.14 and 0.15 is
untouched: a page whose name line arrives after it is still corrected before it is written.

A page that grows while it is the page on screen (the script writes it in two bursts) is now held and
said once, whole. Before this the first half was written and the rest came out as a second utterance.

## The arrows

Up and Down were swapped, so every menu walked backwards: pressing Up moved down the screen. They now
mean what they say. The walk also follows the screen now (top to bottom, then left to right) instead of
the order the script happened to create the buttons in, and a button with no picture and no name of any
kind is left out so the walk never stops on something invisible.

## The reader says which voice it has

One line at startup, said aloud and written to `UminekoReader.log`: "Umineko reader ready, speaking
through NVDA", or "speaking through the Windows voice, NVDA not found". It comes from the backend the
reader already chose, so nothing new is waited on.

## Checked before publishing

- patch 18 applies clean on ba457e42 after 01 through 17, and the result matches the tree it was cut from
- A11yBridge.cpp, PonscripterLabel_text.cpp and PonscripterLabel_event.cpp pass g++ -fsyntax-only
  against the fork's own headers
- harness on the real bridge, replaying the engine's own call order: before, page 1 was spoken with
  page 2's name, page 3 was never spoken, and a two-burst page came out as two utterances; after, all
  three pages are spoken in order with their own names, the name that arrives after the click still
  lands on its page, and the two-burst page is one utterance
- the ordering rule for the arrow walk is unit-tested on a screen whose button numbers do not follow
  the layout

## What to send back

`umineko-a11y.jsonl` and `UminekoReader.log` from one session, twenty pages or so. The thing to check
while playing is that a page is read as it appears, not after the next one arrives, and that Up and
Down move the way they look.
