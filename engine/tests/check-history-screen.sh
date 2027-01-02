#!/bin/sh
# The history screen must open on a page, and must say what it had to say when
# it cannot. Run from the engine tree root.
set -u
src=src/PonscripterLabel_rmenu.cpp
body=/tmp/history-lookback.txt
sed -n '/^void PonscripterLabel::executeSystemLookback()/,/^}/p' "$src" > "$body"
fail() {
  echo "FAIL: $1"
  echo "--- executeSystemLookback as built ---"
  cat "$body"
  exit 1
}
[ -s "$body" ] || fail "executeSystemLookback was not found in $src"
# The entry is the first call in a system session, not a particular button value.
grep -q 'a11y_lookback_entered' "$body" || fail "the entry is not detected by the session flag"
# Choosing an item in the pause menu arrives with that item's own number. A patch
# that looks for 0 here never runs; two of them were shipped that way.
grep -q 'current_button_state.button == 0) {' "$body" && fail "the entry is keyed on the button value again"
grep -q 'history entered, button' "$body" || fail "no diagnostic record on entry, so a silent screen cannot be told from one that never opened"
grep -q 'while (' "$body" && fail "a loop is back in the history entry; the buffers are a ring with no end"
entry=$(grep -n 'if (entering) {' "$body" | head -1 | cut -d: -f1)
[ -n "$entry" ] || fail "there is no entry branch"
draw=$(grep -n 'restoreTextBuffer()' "$body" | head -1 | cut -d: -f1)
[ -n "$draw" ] || fail "the history screen never draws a page"
[ "$entry" -lt "$draw" ] || fail "the entry branch sits after the drawing, so it cannot reach it"
sed -n "${entry},\$p" "$body" | sed -n '1,/^        }$/p' > /tmp/history-entry.txt
[ -s /tmp/history-entry.txt ] || fail "the entry branch could not be read"
grep -q 'return;' /tmp/history-entry.txt && fail "the entry branch returns before the drawing, so the page is never spoken"
grep -q 'forgetLastLogPage' "$body" || fail "opening the history twice would be silent the second time"
echo "the history opens on a page, detects its entry by the session flag, and says what it had to say"

# 0.50: every activation attempt writes one line, so a silent screen can no longer
# hide whether the key reached the game. This must sit on the key-release path that
# actually activates, before any screen code runs.
event=src/PonscripterLabel_event.cpp
grep -q 'activate: enter, over button' "$event" || fail "no activation record in the key handler, so a silent screen still cannot be told from a key that never arrived"
grep -q 'SDL_KEYUP' "$event" || fail "the activation record is not on the key release that activates"
echo "every activation attempt writes a record"

# 0.51: the record that says what the game draws, so a screen the engine's own history
# does not own can still be identified from a log.
grep -q 'text drawn, %.60s' src/PonscripterLabel_text.cpp || fail "no record of what the engine draws, so a screen drawn by the game itself cannot be told from one that draws nothing"
grep -q 'num_chars_in_sentence == 0' src/PonscripterLabel_text.cpp || fail "the drawing record is not limited to one per sentence"
echo "what the game draws is recorded, once per sentence"
