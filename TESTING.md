# Trying Umineko Access

Nobody has run this against the game. You would be the first, and a report that it does not start is
as useful as one that it does.

## What you need

- Umineko When They Cry, installed on Windows
- The zip from the release, and a backup of the engine exe (`INSTALL.md`, step 1)
- NVDA, or the Windows voice if you have not copied the NVDA client file across

## The check, in order

1. Install it (`INSTALL.md`). Start the game.
2. Does the game start at all with the replaced exe? If it does not, stop here and say what happened:
   that is the first thing worth knowing.
3. Look in the game folder: is there an `umineko-a11y.jsonl` file, and is it growing as you play?
4. Start `UminekoReader.exe`. Does it speak the first page, whole lines, in order, not fragments?
5. Play into a conversation with two or more characters. Are the speaker names right, and does it
   only say a name when it changes?
6. Reach a choice. Does it read the choices, and can you tell which one you are on?
7. Press escape or right-click for the game's menu. Is it read?
8. Try the four keys in the README.

## What to send back

- Which step worked and the first that did not
- The last ten lines of `umineko-a11y.jsonl`, if it exists at all
- One line that was spoken badly: what you heard and what the screen said
- Which version of the game you have and where it came from, since the engine build matters
