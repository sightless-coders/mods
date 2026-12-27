# LILIS Boxing Manager announcer

**It is made with AI, so a lot of bugs may arise.**

A userscript for **LILIS Boxing Manager**, a free browser game by namfo25:
https://namfo25.itch.io/lilis-boxing-manager

State: first build, 27 December 2026. It has been run against the live game inside the itch page's
frame: fight results, week changes, dialogs, focus and the choice buttons all behave there. It has
**not** been heard through NVDA yet, because the machine it was tested on has no screen reader.

Download: [lilis-boxing-manager-announcer.user.js](lilis-boxing-manager-announcer.user.js) - one
file, 18 KB.

## What it fixes

The game is all real HTML: native buttons, inputs and headings, no canvas. It is readable in
principle. What it does not have is ARIA or focus management, so every action re-renders the screen,
focus drops to the body, and NVDA says nothing about what just happened.

The script patches the running page in the browser. It changes nothing on the server, and it
contains nothing of the game.

- **Results and messages are spoken.** Every dialog (fight result, the attribute picker, the press
  conference) becomes a real dialog: its text goes into a live region, focus moves to its first
  button, and Tab stays inside it.
- **A week going by is spoken.** The game itself prints nothing after Rest or a training camp, so
  the script compares the career line, the stat tiles and the Freshness and Form bars before and
  after, and announces only what changed. Training gains are read from the game's own local save,
  because the game never shows the gain on that screen.
- **Focus stays where you were.** After a re-render, focus goes back to the control you used, or to
  the new screen's heading if that control is gone.
- **The selected choice is exposed.** aria-pressed on the fighting style and difficulty buttons,
  aria-current on the tabs, aria-pressed on the language buttons.
- **Both languages.** English and French, using the game's own labels.

## What you need

- Chrome or Edge on Windows.
- Tampermonkey (or another userscript manager).
- The game, in the browser. Nothing else: no account, no download of ours.

## Install

1. Install Tampermonkey from the Chrome Web Store, or from the Edge Add-ons store.
2. Chrome 120 and later, and current Edge, block userscripts until you allow them. Open
   `chrome://extensions` (or `edge://extensions`), open Tampermonkey's **Details**, and turn on
   **Allow user scripts**. Without that switch nothing runs, and nothing tells you why.
3. Open the script's link above and accept Tampermonkey's install prompt. If it opens as plain text
   instead, copy it into a new script in the Tampermonkey dashboard and press Ctrl+S.
4. Play at https://namfo25.itch.io/lilis-boxing-manager and press **Run game**.

The script has to run inside the game's frame. Tampermonkey does that by default, so do not add
`@noframes` to it. The game cannot be opened at its own address either: itch sends direct links to a
hotlink page, so the itch page is the only way in.

To undo it, disable or delete the script in Tampermonkey. Nothing else is touched.

## What was verified, and what was not

Verified by running it against the live game, with real clicks, and reading what went into the live
region and the accessibility tree after each step:

- A fight result: "Fight result - Barcelone Regional Gala. Lili vs Viktor "Diesel" Demir. Lost by KO.
  0-1 rounds. Purse earned. €1,150. Ranking points. +3. Injury - 8 sem", with focus on Continue.
- A week action: "Week 2 of year 1. Record 0 wins, 0 losses, 0 draws. Freshness 76%. Form 60%.
  Physical condition OK. Power 22.6, up from 19".
- Closing a result: "Week 3 of year 1. Record 0 wins, 1 losses, 0 draws. Freshness 57%. Form 50%.
  Physical condition 8sem."
- The attribute picker: the whole list spoken, focus on the first attribute, and Tab wrapping from
  Close back into the dialog.
- The style buttons: aria-pressed read back as Brawler false, Technician true, All-Rounder false,
  with focus returning to the button just picked.
- The tabs: aria-current on the active one, focus returning to it, and the new panel's heading spoken.
- French: switching language and taking a week action announces the French line as written.

Not verified:

- **NVDA itself.** There is no screen reader on the machine this was tested on. What is checked is
  the exact text handed to a live region, and that Chrome exposes the regions as `status` and
  `alert` and an open result as `dialog`, which is what a screen reader reads. The speech was not
  heard.
- **The install through Tampermonkey.** The delivered file was injected straight into the game frame,
  which is the same code in the same document, but not through the extension.
- **Skills, Career and Business** (coach, gym, sponsors, investments) were not clicked. They are the
  same panel and button pattern as the screens that were tested.
- **Firefox.**

One dependency worth knowing: the training-gain line reads the game's own save
(`lilisBoxingManagerSave_v1`). If the author renames that key, that one sentence stops appearing and
everything else keeps working.

## The game is not ours

LILIS Boxing Manager belongs to namfo25: https://namfo25.itch.io/lilis-boxing-manager. Nothing of it
is included here - no code, no art, no files. This is a userscript that edits the live page in the
browser and never leaves it. If the author adds ARIA or changes the markup, this may stop doing
anything useful; it does not break the game when it cannot find what it expects.

Our own code.
