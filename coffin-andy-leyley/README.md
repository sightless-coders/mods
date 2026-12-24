# Coffin Access

**It is made with AI, so a lot of bugs may arise.**

Screen reader access for **The Coffin of Andy and Leyley**. Version 0.1.0, MIT licensed. It does
not touch a single game file: it hooks the running game and speaks what the game draws.

Download: [coffin-access-0.1.0.zip](https://github.com/sightless-coders/mods/releases/download/coffin-access-v0.1.0/coffin-access-0.1.0.zip)

## The caveat, before anything else

The game's only mod loader, Tomb, does not work on the current version of the game. Its last
release, v0.6.0-beta, stops on a black screen after the loading screen with the 3.0.x game. The
fix exists as an unmerged pull request upstream (codeberg.org/basil/tomb, pull 21, branch
feat/v3-support). Until that is merged and released, the loader has to be built from that branch,
or the mod has to be installed by hand, which means editing game files.

So: the mod is built and installable, and the loader it wants is not ready for the game as it
ships. The zip's README gives both routes, the branch build and the by-hand install.

## What it speaks

- The dialogue, a page at a time, as soon as the page appears
- Who is speaking, before the line
- Narration and item pickups, which have no speaker
- The choices, numbered, and the one you are on as you move
- The inventory: name, how many, and the description
- Menus, and the options inside them
- The save and load file list
- "blocked" when a wall stops you walking

## Keys

F1 say the last line again, F2 what is around you, F3 where you are and which way you face,
F4 shut up, F5 read the window again, F6 turn descriptions on and off, 1 to 9 pick a numbered
choice. The game's own keys are unchanged.

## Speech

NVDA when it is running, the Windows voice when it is not, and braille through NVDA. Nothing needs
installing for either.

## What is not done

- Walking the maps is not solved: you get blocked walls, what is nearby and where you are, but no
  route finding.
- The game's picture-only puzzles are not described.
- It has not been played through inside the real game. What was tested is the game's own message
  code and its own dialogue data.

The zip carries the full README, the licence and an install script.
