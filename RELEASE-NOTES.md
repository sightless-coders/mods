# Coromon Access, second test build

A screen reader mod for **Coromon**: dialog, battle text, choices, popups, the speaker's name and the
name of each screen, through NVDA, JAWS or the Windows voice.

**Nobody has played Coromon with this yet.** The mod is written against Coromon v1.5.4 and passes its
offline tests; it has not been run against the game. Treat it as something to try, not something that
works, and please say what happened.

## What is in the zip

- `coromon_access\` - the mod, with its companion inside it. That folder goes into `Coromon\mods\`,
  with the underscore in the name: the mod finds itself by that name.
- `INSTALL.md` - how to install it, and what to do on Coromon 1.4.x.
- `TESTING.md` - what to try, in order, and which two log files to send back.
- `README.md` and `LICENSE` - MIT.

It changes no game file. You need your own copy of Coromon and the chalchiu mod loader, which is built
for Coromon 1.5.4.

## On 1.4.x

The loader's own Mod Info needs a module that 1.4.x does not have, and the title screen crashes without
it. This build carries a compatibility file that stands in for that module on versions older than
1.5.4, so the other mods load again. The popups it would draw are not drawn; the text is still spoken.

MIT. Our own code.
