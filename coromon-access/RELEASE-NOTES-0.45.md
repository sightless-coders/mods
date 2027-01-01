Coromon Access 0.45, a test build. Nothing here has been run against the game since 0.4.

## Menus are read now

0.4 hooked the game's list navigation builder. Coromon's menus are not built that way: they are grid
boxes in a grid view, so the hook sat on a path the menus never take, and every menu stayed silent
while nothing in the log looked wrong. 0.45 hooks the grid view instead: the item that holds the
selection is read as you move, with its position ("Continue, 2 of 5").

The list navigation hook stays as a fallback, for any screen that really builds a list.

## The log says which path a menu came through

Every line the menus speak is logged with the path it came from, for example
`[menu] gridbox: Continue, 2 of 5`. When the selection moves and no label can be read, that is
logged too, with the shape of the item, so the next report says where its label actually lives. Each
screen logs how many menu lines have been spoken under it, so a screen whose menus stay silent shows
up as a screen line with nothing under it, instead of as silence we have to guess about.

## Tolk is bundled

The companion reaches NVDA through Tolk. Tolk is no longer developed and its published builds are
gone from GitHub, so this zip carries it: `companion\Tolk.dll`, 64-bit, with `LICENSE-Tolk.txt`
beside it. It is redistributed unmodified from https://github.com/dkager/tolk at commit
e5149f0cb6ef9b941673017e0e7b7c409e485fbe, under the GNU Lesser General Public Licence v3, and that
address is where its source is. `nvdaControllerClient64.dll` and `SAAPI64.dll`, beside it, are that
repository's own `libs/x64` builds.

**What the bundle does not fix.** If speech comes out in a Windows voice rather than NVDA, that is a
different problem and we want to hear about it. One report already had a working Tolk that detected
SAPI and spoke through the Windows voice, so the DLL is not what makes NVDA talk.

## To try first

Menus: the title screen, the pause menu, and any mod's settings page. If one is still silent, the
`chalchiu.log` now says whether the grid view was hooked, and whether the selection moved without a
label being readable.
