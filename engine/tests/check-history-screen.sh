#!/bin/sh
# The history screen must draw the page it opens on, and say it.
# Run from the engine tree root.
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
grep -q 'the history screen opened' "$body" || fail "the history entry is not marked in executeSystemLookback"
if grep -A1 'current_button_state.button == 0$' "$body" | grep -q '^ *||'; then
  fail "the history entry still returns before drawing (patch 40's guard), so the screen opens silent"
fi
entry=$(grep -n 'current_button_state.button == 0) {' "$body" | head -1 | cut -d: -f1)
[ -n "$entry" ] || fail "there is no entry branch for the history screen"
draw=$(grep -n 'restoreTextBuffer()' "$body" | head -1 | cut -d: -f1)
[ -n "$draw" ] || fail "the history screen never draws a page"
[ "$entry" -lt "$draw" ] || fail "the entry branch sits after the drawing, so it cannot reach it"
sed -n "${entry},\$p" "$body" | sed -n '1,/^        }$/p' > /tmp/history-entry.txt
[ -s /tmp/history-entry.txt ] || fail "the entry branch could not be read"
if grep -q 'return;' /tmp/history-entry.txt; then
  fail "the entry branch returns before drawing, so the page is never spoken"
fi
grep -q 'forgetLastLogPage' "$body" || fail "opening the history twice would be silent the second time"
echo "the history draws the page it opens on, and says it every time it is opened"
