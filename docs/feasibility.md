# The five games asked for on the forum: can they be made playable by ear?

Written 25 December 2026, from the thread
[game ideas, mods, open sourced project](https://forum.audiogames.net/topic/61402/game-ideas-mods-open-sourced-project/):
post 18 (Coromon, Kindergarten 1 to 3), post 21 (Bloomtown), post 22 (Crash Bandicoot N. Sane
Trilogy and Crash 4, Spyro).

Short version:

| game | engine | way in | playable by ear? | what we are doing |
| --- | --- | --- | --- | --- |
| Coromon | Solar2D (Lua) | a maintained Lua mod loader, chalchiu | yes, it is turn based and all text | **building it.** v0.1 written, offline tests pass, not yet run against the game |
| Kindergarten 1, 2, 3 | Unity (Mono) | BepInEx plugin, game code is readable | yes. 2 and 3 already have keyboard-only mode | next after Coromon |
| Bloomtown | Unity 2022, Mono | BepInEx 5.4.23.2, proven by an existing mod | yes, turn-based RPG with dialogue and menus | after Kindergarten |
| Crash 4 | Unreal 4.24 | UE4SS, with a working game config | maybe, and only with assists | not promised. A small experiment is the honest next step |
| Crash N. Sane Trilogy | Vicarious Visions' own Alchemy engine | asset tools only, no code injection | no | not doing it, and this is why |
| Spyro Reignited | Unreal 4.19 | UE4SS works, Lua mods run | no, not by ear | not doing it for now |

"Playable by ear" is the test that matters. A mod that speaks menus is easy on almost anything and
useless if the game itself is a 3D jump you cannot see.

## Coromon - building

Turn-based monster RPG, all of its interface is text, and it is written in Lua on Solar2D. That means
a mod can read the game's own dialogue and battle text directly instead of guessing at pixels.

There is already a mod loader for it: [chalchiu](https://github.com/zreezy/chalchiu-coromon) (MIT,
a maintained fork of Curve's original), kept up to date for Coromon v1.5.4 and shipping a written
reference of the game's own modules, functions and globals. Mods are Lua, can hook any game module,
get a settings page and hotkeys, and there is an offline test harness that runs mods against stand-ins
for the game.

What we built: `coromon-access`, v0.1. It speaks dialog as it appears, battle text, the choices
numbered, and the game's short popups, with keys for the squad, where you are, gold, and repeating the
last line. Speech goes out through a small companion that talks to the screen reader (Tolk), with the
Windows voice as fallback.

What is proven and what is not:

- Proven offline: the mod loads the way chalchiu loads mods, every hook fires, markup is stripped,
  choices are numbered, the speech file never grows past 40 lines, and mute works. `tests/run.lua`
  covers it and passes. chalchiu's own `gamedocs.py check` reports 0 problems against Coromon 1.5.4,
  so every module and function we touch exists in that version.
- Not proven: none of it has run inside the real game. The companion has never been run on Windows.

## Kindergarten 1, 2, 3 - next

Unity, and part 1 ships its dialogue inside `Kindergarten_Data/Managed/Assembly-CSharp.dll`, which
decompiles cleanly, so the text is readable and the display calls can be patched. Parts 2 and 3
already have a keyboard-only mode according to the forum request, which is the half of accessibility
that is usually missing; part 1 needs that added as well as the speech.

The game is a point-and-click story: read the line, pick an answer, click the thing. That is the shape
a screen reader mod can actually deliver.

Route: a BepInEx 5 plugin, Harmony patches on the dialogue and interaction code, speech through Tolk,
and a keyboard navigation layer for part 1.

## Bloomtown - after that

Unity 2022.3.30 on Mono. The proof that modding works is an existing MIT mod,
[Memoria.Bloomtown](https://github.com/Albeoris/Memoria.Bloomtown), which installs BepInEx 5.4.23.2
and patches the game in C#. It is a turn-based Persona-like RPG: dialogue, menus, battle choices,
dungeon exploration.

Route: a BepInEx plugin, first a reader that speaks every piece of text the game puts on screen, then
the parts that need judgement - battle options, the calendar, the social links - spoken properly
rather than as raw UI strings.

The unknown is exploration: the demon world is walked in 3D. Same question as the platformers, in a
smaller dose, and worth answering by trying it rather than guessing.

## Crash 4 - an experiment, not a promise

Unreal Engine 4.24, and UE4SS v4.0.0 runs on it with an official game config. There is already an
accessibility-minded mod for it, [C4Access](https://github.com/drQ2/C4T): invincibility, infinite
double jump, a moon jump, run speed, and a crate locator that shows every crate through walls. That
last one is interesting, because a mod that knows where the crates are can say where they are.

So the technical route exists, which is more than can be said for the N. Sane Trilogy. What is not
known is whether any of it is enough. Crash is a 3D precision platformer: the player has to judge
distance, timing and where the edge is. Assists remove the dying, not the judging.

The honest experiment, if we do it: a Lua mod that speaks the nearest crate's direction and distance,
warns when a pit is close, and says which way the camera and Crash are facing, played by someone who
cannot see it, with the assists on. If that turns out playable, it becomes a real mod. If not, we say
so instead of shipping something that sounds accessible and is not.

## Crash N. Sane Trilogy - no, and why

The trilogy does not run on Unreal at all: it runs on Vicarious Visions' own Alchemy engine. The
modding that exists is asset level - PAK archives, models, textures, sounds, levels
([Alchemist](https://thewarproom.com/showthread.php?tid=97), NST Pak Explorer). There is no public
code loader, no script layer, no debug console, and nothing like UE4SS. Injecting a speech hook would
mean reverse engineering a closed engine from scratch, and even then the game underneath is a 3D
precision platformer with lives.

Two reasons, either of which would be enough: we cannot get in, and getting in would not make it
playable.

## Spyro Reignited - not now

Unreal 4.19, and UE4SS works on it - there is even a repackaged UE4SS on Nexus set up for this exact
engine version, running Lua mods today. So the door is open in a way the N. Sane Trilogy's is not.

But Spyro is a 3D collectathon: glide, charge, fly, judge a jump onto a platform you cannot see, with
levels built around looking. The dialogue has no subtitles in the remaster. A mod could speak menus,
gem counts and the level name. None of that is playing it.

If Crash 4's experiment shows that spoken direction and distance cues work in a 3D platformer, Spyro
is the next place to try the same thing. Until then, promising it would be dishonest.
