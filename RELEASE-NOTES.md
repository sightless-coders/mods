# Umineko access 0.6, test build

**Built and tested before it was uploaded, but not yet run against the game. That is what this build
is for.**

0.5 got the reader talking to the menus. This one is about what it says when it gets there.

## What changed

**The menus now say what you are standing on.** Every button in Umineko's menus is a picture with the
word drawn into the picture, so there is no line of text for the game to hand over. The engine does
know each picture's own name, and the game's names are its own words for its buttons. A menu that used
to say "button 3 of 4" now says "system, button 3 of 4". Where a button really is text - the game's
choices are - the button's own words are read out.

**It stops repeating itself.** Moving round a menu used to announce the same position again and
again: one run said "1 of 4" over a thousand times without stopping, because the game redraws many
times a second and every redraw was being reported. You now hear a position once, when it changes,
and the whole list once when the screen opens.

**It stops re-reading the page.** The game sometimes hands the same page over twice, the second time
with the next part stuck on the end, and the reader said the whole paragraph again before going on.
Now it says only the part that is new.

**The stray characters in the dialogue are gone.** A few lines had odd characters in the middle,
where the game draws a dash or a symbol with its own picture-font code rather than a real character.
Those codes are dropped now instead of being read out as noise.

**0.5 already did this:** the arrow keys move between buttons, and Enter or Space presses the one you
are on. That has not changed.

## Check these first

1. **A menu, from the moment it opens.** You should hear the whole list once, then a name as you move
   between items: "system, button 3 of 4". If a menu is still silent, that menu's buttons are the ones
   to tell us about.
2. **The in-game right-click menu**, which is the four-button bar: clear, language, system, and the
   sprite toggle.
3. **Two pages of story, one after the other.** You should hear each page once. No paragraph twice.
4. **The opening scene's dialogue**, where the dash lines were. It should read cleanly, with no odd
   noises where the dashes are.
5. **Send both files whatever happens:** `umineko-a11y.jsonl` and `UminekoReader.log`. The log says
   which bridge version wrote it, which is the first thing we need.

## What this build does not do

- A button whose picture has no meaningful name comes out as that name, cleaned up. It is the game's
  own word for the button, not an invented one, but it may read oddly.
- It says what a menu item is called, not what it does.
- **No line carries a speaker's name.** Every line in the last log came through without one, so the
  reader says the text but not who says it. That is a separate fault from the three fixed here, and it
  is the next one.
- Voices, music and pictures are untouched.
