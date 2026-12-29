# Accessibility mods

Mods and companions we built so blind players can play games that never planned for us. Everything
here is our own code. No game content is included, and no game files are redistributed.

**Every mod, its current build and one link to download it: https://sightless-coders.github.io/mods/**
That page is built from the releases themselves, so the build it shows is always the current one, and
it covers mods this file has not caught up with.

**It is made with AI, so a lot of bugs may arise.**

These are test builds. If something does not work, the most useful thing you can tell us is what you
did, what you heard and what you expected instead.

**Something broken?** [Open an issue](https://github.com/sightless-coders/mods/issues) - one per
problem, with the mod, your copy and version of the game, and the log attached to the issue (a .log
or .zip up to 25 MB goes through). No GitHub account? Post it in the
[forum thread](https://forum.audiogames.net/topic/61424/mods-by-us/) and it gets filed here for you.

| mod | the game | state | download |
| --- | --- | --- | --- |
| [LILIS Boxing Manager announcer](lilis-boxing-manager/) | LILIS Boxing Manager, a free browser game on itch.io | first build, 27 December 2026: fight results, week changes and the selected choice spoken, focus kept where you were; run against the live game in the itch frame, not yet heard through NVDA | [lilis-boxing-manager-announcer.user.js](lilis-boxing-manager/lilis-boxing-manager-announcer.user.js) |
| [Oolite speech companion](oolite-speech/) | Oolite, the open source Elite | first working build, 24 December 2026: status, market, scanner and the galaxy chart, all by ear | [oolite-speech.zip](https://github.com/sightless-coders/mods/releases/download/oolite-speech-v1.0/oolite-speech.zip) |
| [Umineko access mod](umineko/) | Umineko When They Cry | test build, 29 December 2026: 0.16 reads each page as it appears with its speaker, and makes every menu walkable with the arrow keys, which were wired backwards until this build. Testers are playing it on the Steam installs of both halves; the Answer Arcs folder has not been run yet | [umineko-access-v0.16.zip](https://github.com/sightless-coders/mods/releases/download/umineko-access-v0.16/umineko-access-v0.16.zip) |
| [HCR Access](hcr-access/) | Hill Climb Racing on PC (Microsoft Store build 1.41.1.0 x86) | first build: coins, gems and pickups spoken, fuel unconfirmed, distance not mapped, and it has never been run against the game | [hcr-access.zip](https://github.com/sightless-coders/mods/releases/download/hcr-access-v0.2/hcr-access.zip) |
| [Coromon Access](coromon-access/) | Coromon | build started: dialog, battle text, choices, popups and screen names spoken, keys for squad, place and gold. 0.2 was run once on Coromon 1.5.4 and almost nothing spoke; 0.3 is the answer to that report and has not been played since | [coromon-access-v0.3.zip](https://github.com/sightless-coders/mods/releases/download/coromon-access-v0.3/coromon-access-v0.3.zip) |
| [Kindergarten Access](kindergarten-access/) | Kindergarten 2 and 3 | build started: reads the game's text as it appears, with keys to read the whole screen. Never run against the game | [kindergarten-access-v0.1.zip](https://github.com/sightless-coders/mods/releases/download/kindergarten-access-v0.1/kindergarten-access-v0.1.zip) |
| [Bloomtown Access](bloomtown-access/) | Bloomtown: A Different Story | build started: the same reader, so the text is spoken. Battles, the map and the calendar are not done. Never run against the game | - |
| [RGSS Access](rgss-access/) | RPG Maker XP, VX and VX Ace games | build started: the message window, choices, battle log, help window and command names are spoken, through a script plus a companion. A patcher adds the script to a packed game without touching its archive, but whether the engine loads the loose script file is unconfirmed. Never run inside a game; its Ruby tests have not been run here either | - |
| [Unity Remaster Access](unity-remaster-access/) | Unity remasters of old RPG Maker games, Corpse Party (2021) first | build started: the same screen reader as Kindergarten and Bloomtown, with its own plugin id and settings, F7 to read the screen and F8 to F10 for repeat, stop and mute. Never run against a game | - |
| [Coffin Access](coffin-andy-leyley/) | The Coffin of Andy and Leyley | works, but the game's only mod loader is broken on the current version and the fix is an unmerged upstream pull request; the zip README gives the branch build and a by-hand install | [coffin-access-0.1.0.zip](https://github.com/sightless-coders/mods/releases/download/coffin-access-v0.1.0/coffin-access-0.1.0.zip) |

## We need help

Doing this alone is not possible. Three things would move it fastest:

- **Testers with the games.** Each mod folder has a \`TESTING.md\` saying exactly what to do and what to
 send back. None of the mods still marked "build started" has ever been run against its game.
- **People who can read a game's code.** Kindergarten and Bloomtown are Unity Mono and can be
 decompiled; knowing which class shows the dialogue, or holds the battle options, is the difference
 between a screen reader and a game reader. Describe it in words; do not send us game code.
- **Second pairs of eyes on the code.** Each mod folder has a \`CONTRIBUTING.md\` with the build
 commands, what is known to be broken, and what a change has to pass.

## Asked for, and what we can do about it

Five more games were asked for in the forum's ideas thread. Which of them can be made playable by
ear, which cannot, and why: [docs/feasibility.md](docs/feasibility.md). In short: Coromon, Kindergarten
2 and 3 and Bloomtown have builds started, Kindergarten 1 still needs a keyboard mode, Crash 4 is an
experiment rather than a promise, and the N. Sane Trilogy and Spyro cannot be made playable by ear.

## What these have in common

- Windows. The mods are written for the Windows builds of their games.
- Speech through the screen reader you already use (NVDA, JAWS), with a Windows voice as fallback
 where the game allows it.
- Nothing phones home. No telemetry, no accounts, no keys.

## Asking for something

If you want a mod for a game that is not here, say so in the forum thread. A game with a text or
script layer we can hook is a much easier yes than one that only has audio.

