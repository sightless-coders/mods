# The design, and what is known about Kindergarten 1's input

Written 29 December 2026, before anything was run against the game. The point of this file is to
separate what we know from what we are guessing, because this mod is the first one where the game has
no keyboard controls to build on.

## What we know about the game

- **It is Unity, and it is Mono, so its code can be decompiled.** The game's dialogue lives in
  `Kindergarten_Data/Managed/Assembly-CSharp.dll` (a decompiler such as dnSpy reads it). Two sources:
  the game's engine is listed as Unity on PCGamingWiki, and a 2025 thread on r/kindergartensub
  answers exactly this question for the first game.
  - https://www.pcgamingwiki.com/wiki/Kindergarten
  - https://www.reddit.com/r/kindergartensub/comments/1oh3bwn/wheres_the_text/
- **Two engine builds are recorded for it**: Unity 5.6.4f1 for the 2017 release, and Unity 2020.3.26f1
  for the current build (both verified on PCGamingWiki, 2019-08-18 and 2022-12-01). That matters
  because Unity's input APIs changed between those versions, so a plugin that assumed one of them
  would be wrong for the other.
- **No mods exist for it.** The Steam discussions say so, and ModDB has no mods for the game. There is
  no existing mod loader setup to copy, and no community knowledge of its internals.
- **The game is point and click.** Its own controls are the mouse; the forum request that started
  this says part 1 has no keyboard mode, which is what the request asked us to add.

## What we do not know, and cannot know without the game

**How Kindergarten 1 decides that something has been clicked.** Nothing public says, and we do not
hold a copy of the game or its `Assembly-CSharp.dll` to read. Every claim about its input would be a
guess, so the plugin does not make one.

A Unity game can react to a click in three ways, and they are not exclusive:

1. **uGUI event interfaces.** The object carries a component implementing
   `UnityEngine.EventSystems.IPointerClickHandler` (or `ISubmitHandler`), and the EventSystem
   dispatches the click. This is how most menus made in Unity since 4.6 work.
2. **The old mouse messages.** The object has a `Collider` and a script with `OnMouseDown`, which
   Unity calls on whatever the pointer is over. Very common in games from the Unity 5 era, which this
   one started as.
3. **A hit test of the game's own.** The game raycasts from the camera itself and checks
   `Input.GetMouseButtonDown`, so no component on the object announces that it is clickable.

## How the plugin covers all three

- **Route 1** is found by walking every `MonoBehaviour` in the scene and checking whether its type
  implements one of the event interfaces, by name, so no compile-time reference to `UnityEngine.UI`
  is needed. Pressing it goes through `ExecuteEvents`, exactly as a real click would, with a direct
  call to `OnPointerClick` as the fallback.
- **Route 2** is found by walking every `Collider` and looking for an `OnMouseDown` method on its
  object or a parent, private methods included, because Unity calls them by name whatever their
  access. Pressing it invokes `OnMouseDown` and then `OnMouseUp`.
- **Route 3** cannot be detected, only survived: every collider that has no handler is kept aside, and
  if the scene offers nothing better, those become the cursor's targets and pressing one moves the
  real cursor to the object's screen position and clicks. That is what a sighted player does, and it
  works whatever the game's own hit test looks like.
- **The probe** counts all of it and says so, in the log and out loud on the first scene:
  `Keyboard mode probe: N interface clickables, M clickable objects, H hover only, C plain colliders,
  R reachable.` A tester's first log therefore answers the question this file cannot.

If the probe comes back `0 interface clickables, 0 clickable objects, 0 plain colliders`, then the
game's clickables are not colliders or UI at all, and a keyboard layer built this way cannot reach
them. That result is worth having: it is the difference between "build it" and "it needs a different
approach", and it arrives in the first log rather than after a week of guessing.

## The keyboard model

- Targets are put in reading order: rows from top to bottom, left to right inside a row. Two targets
  within a small fraction of the screen height are treated as one row, so a menu with uneven heights
  still reads down its list.
- An arrow key moves to the nearest target in that direction, with sideways drift penalised, so the
  key that means "right" does not jump to something far above. At the edge of the screen it stays
  put rather than wrapping.
- Every move is spoken with its place in the list: "Continue, 3 of 12".
- The target list is rebuilt when the scene changes, and can be rebuilt on demand with F5. Focus is
  kept by identity where the same thing is still there.

## What is proven, and what is not

Proven, here:

- The plugin compiles against BepInEx 5.4.21 and Unity 2021.3 reference assemblies, 0 warnings.
- The ordering, navigation and speech-decision logic passes its offline tests: reading order, row
  tolerance and overlapping rows, a row with one thing in it, all four directions, the edges,
  nearest-in-direction, two things in the same place, and the reader's rules for what to say and when
  (`tests/`).
- Keeping the cursor's place across a rescan is tested too: the same target after the list grows, after
  the screen scrolls, after the target has gone, and when the old position is past the end of the new
  list.
- The real mouse fallback is a setting (`Use the real mouse when a thing has no click handler`). Turned
  off, a press that needs it reports that it was refused instead of clicking.

Not proven, and not provable without the game:

- That Kindergarten 1 uses any of the three routes in a way this plugin can drive. The probe is the
  test.
- That the reader finds the game's text. It looks for `UnityEngine.UI.Text` and TextMeshPro by name,
  which is the same code as our Kindergarten 2 and 3 mod, and that one has not been run either.
- That pressing a target does what a mouse would do in this game, in this scene.
- Anything about performance: the collection walks every MonoBehaviour and every Collider in the
  scene, which is fine for a small 2D game and unmeasured on this one.

## What would make this better, in order

1. A tester's log from the first scene. The probe line alone decides the next step.
2. A copy of the game's `Assembly-CSharp.dll` to read, which would let us name the actual click path
   and stop covering three routes blindly. We do not have one, and we do not ask anyone to send game
   files.
3. Confirmation of which of the game's builds a tester has, since the engine version differs between
   the 2017 release and the current one.
