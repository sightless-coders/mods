# Umineko access 0.37 (test build)

The install no longer asks for a rename by hand.

## The installer

The zip now carries `Install-UminekoAccess.cmd`. Put it, `ponscr.exe` and `UminekoReader.exe` in the
game folder and double-click it. It:

- finds the game's own engine, by name for the Umineko exes and otherwise by there being exactly one
  candidate in the folder;
- backs that engine up once, as `<name>.original`, and never touches the backup again, so running it
  after every new build cannot destroy the original;
- asks before it replaces anything, then copies `ponscr.exe` over the game's exe;
- stops and changes nothing if it cannot tell which file the engine is, rather than guessing at a
  path.

The rename was never needed for saves or for finding the game's files; it is needed because the
game's shortcut and Steam start the file with the game's own name.

## From 0.36, unchanged

The scene cue says a word rather than an id: chess1 is said as "chess", and a name that is not words
falls back to "a new scene". The id stays in the reader's log.

## Checked before publishing

- the installer is included in the zip and the install document matches it step for step
- all 36 engine patches still apply in order on ba457e42; this build adds no engine patch
- the reader builds and its tail test passes in the workflow

## Not checked here

There is no Windows machine here, so the installer has not been run: its logic has been read and
nothing else. The first run of it is the test, and it changes nothing if it cannot find the engine.
