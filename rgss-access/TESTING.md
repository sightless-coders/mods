# Trying RGSS Access

Nobody has run this inside an RPG Maker game. If you have a VX Ace, VX or XP game with its scripts
unpacked, and a screen reader, you can find out whether it works.

## What you need

- An RPG Maker XP, VX or VX Ace game whose `Data\Scripts.rvdata2` (or `.rvdata`) you can edit
- RPG Maker, or a tool that can edit the script list
- PowerShell 7, and NVDA or JAWS with `Tolk.dll` next to the companion

## The check, in order

1. Add the script to the bottom of the script list, below everything else: either by hand in RPG
   Maker, or by running `Patch-Game.cmd "the game folder"`.
2. Start the game, then run `Start-RGSSAccess.cmd` from the game folder.
3. Does `rgss_access_speech.txt` appear in the game folder as soon as the game starts? If not, the
   script is not running at all. **On a packed game this is the check that matters**: if the patch was
   applied and the file still does not appear, the game is loading its scripts from the archive and
   this route does not work on that game. Say so and stop there.
4. Talk to someone. Each page of the message window should be spoken once, with names and numbers
   filled in rather than `\N[1]` and `\V[3]`.
5. Find a choice. It should be read numbered.
6. Get into a battle. Each battle line should be read as it is added.
7. Move the cursor in a menu. The command under it should be read.

## What to send back

- Which of the seven steps worked, and the first that did not
- `rgss_access_speech.txt`
- One example of text on screen that was never spoken
- Which game and which engine version, since XP, VX and VX Ace differ

Step 3 is the one that matters most: everything else depends on the script being loaded at all.
