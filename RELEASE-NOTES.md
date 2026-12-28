# Umineko access 0.5, test build

**The engine patch compiles and the new logic is tested here. The reader is C# and was not built
here. Nothing in this build has been run against the game.**

This comes from the 28 December log: 5,189 lines, of which 2,592 are "button focus N of M" and 2,592
are the same sentence again as a diagnostic. Not one button name, not one page of text. So the hook
was working and the content was not travelling with it.

## What changed

**Every focus record now carries the name of the button.** The engine had no name to send before,
because Umineko's menus are pictures: `spbtn` puts a button over a sprite, and the words are baked
into the bitmap, so there is no caption string anywhere in the script. What the engine does have is
the sprite's own name, and the game's names are meaningful: `bmp\r_click\r_btn_system.png` is the
System button, `r_btn_language.png` the language one, `r_btn_oimages.png` and `r_btn_nimages.png` the
old and new sprite sets. So the reader now says "system, button 3 of 4" instead of "button 3 of 4".
Where a button really is text - the ones the `select` command builds, which is how the game's choices
work - the button's own words are used, cleaned of the inline colour codes.

**A menu is read out once when it appears.** The first frame of a screen of buttons now writes the
whole list, so you hear "Menu: clear, language, system, old sprites. 4 buttons." before you start
moving. It is written once per screen, not on every repaint.

**The duplicate is gone.** Each move wrote a diagnostic and a focus record with the same words, which
is why the log was twice as long as it needed to be. The diagnostic is gone; the focus record carries
the information.

**The log says which contract it is.** The first line and the hello line both say bridge 3 now; 0.4
said 2 on one line and 1 on the other. The reader logs "engine bridge 3" next to its own start, so a
tester's two files always pair up. A 0.5 reader still reads a 0.4 log, and a 0.4 reader still runs
against a 0.5 engine: the new records are ignored by the old reader, and the old records are still
spoken as "Button 2 of 4".

## About the dialogue

The 0.4 notes said dialogue already worked. This log is the first evidence from a Steam install, and
it shows no dialogue records at all: no page of text, no choice. What the log does show is the player
in menus for the whole 80 seconds, moving between 4 buttons and then 8.

That is not the same as "dialogue is broken". The text hook sits in the engine's page boundary, on
the path the game uses for every page of story (`processText` -> `clickNewPage` -> `newPage`), and it
has never been seen to fire because this session never reached the story. So dialogue is unproven in
both directions: this build changes nothing about it, and it is the first thing to check with a run
that gets past the menus.

## What to test, in this order

1. **Hear a menu.** Get to any menu and press up or down. You should hear the list once when the
   screen appears, then the name of the button you land on: "system, button 3 of 4".
2. **Get into the story.** Arrow to the item you want and press Enter or Space. If the menu acts and
   the game moves on, the arrow-key path is complete.
3. **Hear a page.** Once a page of story is on screen you should hear who is speaking and the text.
   If you hear nothing at all here, that is the next thing to fix, and the log will now say so: the
   reader writes "no pages" when the log has no page in it.
4. **Send both files** whatever happens: `umineko-a11y.jsonl` and `UminekoReader.log`. They now say
   which bridge version wrote them, which is the first thing we need.

## What this build does not do

- It cannot name a button whose sprite is named nothing meaningful. Those come out as the name the
  game gave it, cleaned up, rather than invented.
- It does not describe what a menu item will do, only what it is called.
- Voices, music and pictures are untouched.
