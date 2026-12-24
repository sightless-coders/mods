# Accessibility mods

Mods and companions we built so blind players can play games that never planned for us. Everything
here is our own code. No game content is included, and no game files are redistributed.

**It is made with AI, so a lot of bugs may arise.**

These are test builds. If something does not work, the most useful thing you can tell us is what you
did, what you heard and what you expected instead.

| mod | the game | state | download |
| --- | --- | --- | --- |
| [Oolite speech companion](oolite-speech/) | Oolite, the open source Elite | first working build, 24 December 2026: status, market, scanner and the galaxy chart, all by ear | [oolite-speech.zip](https://github.com/sightless-coders/mods/releases/download/oolite-speech-v1.0/oolite-speech.zip) |
| [Umineko access mod](umineko/) | Umineko When They Cry | builds in progress: the engine patch and the screen-reader reader compile for Windows, but neither has been run against the game yet, and the builds are in a private repository for now, so there is nothing to download here | - |
| [HCR Access](hcr-access/) | Hill Climb Racing on PC (Microsoft Store build 1.41.1.0 x86) | first build: coins, gems and pickups spoken, fuel unconfirmed, distance not mapped, and it has never been run against the game | [hcr-access.zip](https://github.com/sightless-coders/mods/releases/download/hcr-access-v0.2/hcr-access.zip) |
| [Coffin Access](coffin-andy-leyley/) | The Coffin of Andy and Leyley | works, but the game's only mod loader is broken on the current version and the fix is an unmerged upstream pull request; the zip README gives the branch build and a by-hand install | [coffin-access-0.1.0.zip](https://github.com/sightless-coders/mods/releases/download/coffin-access-v0.1.0/coffin-access-0.1.0.zip) |

## What these have in common

- Windows. The mods are written for the Windows builds of their games.
- Speech through the screen reader you already use (NVDA, JAWS), with a Windows voice as fallback
  where the game allows it.
- Nothing phones home. No telemetry, no accounts, no keys.

## Asking for something

If you want a mod for a game that is not here, say so in the forum thread. A game with a text or
script layer we can hook is a much easier yes than one that only has audio.
