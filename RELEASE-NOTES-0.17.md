# Umineko access 0.17 (test build)

0.16 stopped the reader reading anything on the Answer Arcs. This fixes that, and takes back one
change from 0.16 that made the save screen worse.

## Reading came back

0.16 handed the page over from one place only, `clickNewPage()`, on the reasoning that the page is
then still on screen. The Answer Arcs ends a page on a path that never reaches that function, so no
page was handed over at all: the log shows the script's speeches and its name lines being read, and
not one page written. The page is handed over from `newPage()` again as well, which is where 0.15 had
it. The bridge drops a page it has already written, so a page seen at its break is not said twice:
three pages, three lines, in the harness.

The early hand-over stays. Where the engine does reach `clickNewPage()` the page is still written
while it is on screen; where it does not, the page arrives one page late, as it did in 0.15. Reading
late is better than not reading.

## The save screen

0.16 sorted the arrow-key walk by where a button sits on the screen. On the save screen most of the
hit areas carry no rectangle of their own, so the slots and the buttons came out interleaved -
"savearea, savearea, savearea, savearea, Load, exit, savearea..." - and pressing what looked like a
slot could land on Exit. That is most likely why the game closed on a save. The walk keeps the
engine's own button order again, as it was before 0.16, with the Up and Down fix from 0.16 still in
place. The position sort comes back when it can be tried on a real save screen.

## Checked before publishing

- patch 19 applies clean on ba457e42 after 01 through 18, and the result matches the tree it was cut from
- PonscripterLabel.cpp and PonscripterLabel_event.cpp pass g++ -fsyntax-only
- harness, both paths: a page handed over at its break and again from `newPage()` is written once,
  with its own speaker; a page whose break never arrives is still written from `newPage()`

## What to send back

`umineko-a11y.jsonl` and `UminekoReader.log` from one session with story text in it, and whether the
save screen's buttons walk in an order you can follow.
