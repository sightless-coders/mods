# The engine patch

Three patches against **07th-mod/ponscripter-fork at `ba457e42`**, applied in this order:

1. `patches/01-engine.patch` - the mod itself: `src/A11yBridge.cpp`, `src/A11yBridge.h`, the call
   sites in `PonscripterLabel_command.cpp`, `PonscripterLabel_text.cpp` and
   `PonscripterLabel_rmenu.cpp`, plus the build files (`src/CMakeLists.txt` and
   `src/Makefile.ponscripter`).
2. `patches/02-fix1-cbstring.patch` - CBString fixes; pstring has no `c_str`.
3. `patches/03-fix2-rmenu-music.patch` - right-menu items and music events.

The build route is the fork's own, from its `INSTALL.md` and its CI: MSYS2, the **32-bit** mingw32
shell, `./configure` and `make`, producing `src/ponscr.exe`. MSVC will not build this tree.
`.github/workflows/build.yml` in this repository does exactly that on a Windows runner, and that run
is where the `ponscr.exe` in the download comes from.

The patches strip any CR before applying, because the engine tree is LF and a Windows checkout of
these files is not.

## What it does

`A11yBridge` is called from three places in the engine: when a page of text is shown, when the
command layer changes what is on screen, and when the right-click menu opens. It writes one JSON
object per line to `umineko-a11y.jsonl` in the game folder, or to the path in `UMINEKO_A11Y_LOG` if
that is set: the text, who is speaking, the choices, the menu items, and music events.

The reader in `../reader` follows that file. Nothing in the patch reads the screen or injects input;
the game keeps its own keyboard and mouse behaviour.

## What is not proven

The patch compiles and links. It has never been run with Umineko's data in front of it, so whether
those three call sites are the right ones, and whether the lines it writes are in the order the
reader expects, is still an assumption.
