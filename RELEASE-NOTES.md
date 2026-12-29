# Coromon Access, third test build (0.3)

A screen reader mod for **Coromon**: dialog, battle text, choices, popups, the bars, the tutorial
slides, the speaker's name and the name of each screen, through JAWS, NVDA or the Windows voice.

**0.2 was run against the game once, on Coromon 1.5.4 (Steam), and almost nothing spoke.** This build
is the answer to that report. It has not been played since, so treat it as something to try, not
something that works, and please say what happened.

## What was wrong, and what changed

The report was: the game loads, but the F-key reports do not speak, several menus and prompts are
silent, JAWS is not detected, and the battle tutorial has no speech at all.

- **Nothing spoke at all, and that was the companion.** It needed PowerShell 7, which is not
  installed on Windows by default, and it refused to run a script that came out of a downloaded zip
  unless the script policy allowed it. Either one gives a window with an error and total silence.
  The companion now uses the Windows PowerShell every Windows already has, and starts with the
  policy override a downloaded script needs.
- **JAWS is now reached directly.** The companion talks to JAWS through JAWS's own API, with no DLL
  to download. NVDA still needs `Tolk.dll` beside the companion; the Windows voice is the last
  resort. The companion says which one it picked as soon as it starts.
- **Silence is now diagnosable.** The companion says "companion is running, speaking through JAWS",
  writes `companion.log` (which 0.2's instructions promised but 0.2 never wrote), and after twenty
  seconds without a word from the game it says so out loud. `Test-CoromonAccess.cmd` says one test
  line without starting the game.
- **The tutorial slides are read.** The game's tutorial and story slides go through a slide builder
  that none of the dialog hooks ever see. That is why the battle tutorial was silent.
- **The bars are read.** The top bar's place name, the bottom bar's button hints, a list's title and
  the battle header now speak. These are the game's own prompts and nothing else says them.
- **The pause menu announces itself**, and any other screen the game's menu builder opens is named
  from the game's own name for it.
- **The mod finds its own folder.** If the folder is renamed after unzipping, the mod asks the loader
  what it is called instead of writing to a name that does not exist.
- **Nothing is said twice.** Two hooks noticing the same screen at the same instant now produce one
  line, not two.

## What is in the zip

- `coromon_access\` - the mod, with its companion inside it. That folder goes into `Coromon\mods\`,
  with the underscore in the name.
- `INSTALL.md` - how to install it, and what to do on Coromon 1.4.x.
- `TESTING.md` - what to try, in order, and which files to send back.
- `README.md` and `LICENSE` - MIT.

It changes no game file. You need your own copy of Coromon and the chalchiu mod loader, which is built
for Coromon 1.5.4.

## On 1.4.x

The loader's own Mod Info needs a module that 1.4.x does not have, and the title screen crashes without
it. This build carries a compatibility file that stands in for that module on versions older than
1.5.4, so the other mods load again. The popups it would draw are not drawn; the text is still spoken.

MIT. Our own code.
