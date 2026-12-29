# The site

This folder is the source of the mods website: <https://sightless-coders.github.io/mods/>

It is built, not written. `scripts/generate.py` reads the repository's releases through the API
and writes the pages into `dist/`, which is never committed. `.github/workflows/site.yml` runs it
on every published release, on a daily schedule and from the Run button, then publishes `dist/` to
GitHub Pages.

## The two README files

`README.md` is two different documents in this repository, on purpose:

- `README.md` on the `umineko-access` branch is the Umineko project page: what the mod does, how to
  install it, what is not done.
- `README.md` on `main` is the repository index: the table of every mod.

Merging the branch into `main` will therefore conflict on `README.md` every time. That conflict is not
damage and nothing is broken: keep `main`'s index, and take the project page from the branch into
`umineko/README.md`, which is where the index links to. This note exists because the next person to hit
that conflict will otherwise think they caused it.

## Where each fact on a page comes from

| on the page | comes from |
| --- | --- |
| the version | the release tag, `<project>-v<version>` |
| the date | the release's published date, shown in UTC |
| the file name and size | the attached file that looks like the build |
| the project's name, game, one sentence | `projects.json` in this folder |
| which build is current | the highest version number, not the newest tag created |

Nothing else is typed by hand, so a version number on the site cannot go stale. That is the whole
point: the README said 0.4 while 0.15 was the current build, and a tester had no way to tell.

A release can carry more than one file. The big download link goes to the one that looks like the
build, scored on its extension (zip, 7z, exe, msi, dll, userscript, script), on whether its name
carries the version and the project, and on it not being a readme or a changelog; size only breaks a
tie, so a large source tarball cannot outrank the build. Checksums are left off the page rather than
offered as a download. The other files are listed under the main link, and
`scripts/test_generate.py` holds that choice still.

A project with no release still gets a page, saying there is nothing to download yet. When a
release appears, the page fills in by itself.

## Adding a mod

1. Add an entry to `projects.json`: `slug`, `name`, `game`, `what` (one sentence), `source` (the
   folder in this repository), and `note` if there is something to say before someone downloads.
2. Publish a release with the tag `<slug>-v<version>`, for example `my-game-access-v0.1`, with the
   build attached.

That is all. If the release's tag does not match a slug in `projects.json`, the build prints a note
and the mod gets no page until the slug is added.

A mod whose build lives in the repository rather than in a release, like the LILIS userscript, can
set `repo_file` instead of publishing a release.

## The `-latest` tags

The workflow moves one tag per project, `<slug>-latest`, onto that project's newest build. That tag
is a pointer, not a record: it is meant to move, so a link handed out in a forum post keeps working
for years. The versioned tags and the releases behind them are the record of what was published and
when, and the workflow never moves, edits or deletes those. No branch is ever force pushed.

## Building it locally

    GITHUB_TOKEN=... python3 scripts/generate.py          # straight from the API
    python3 scripts/generate.py --releases-file rel.json  # from a saved API reply
    python3 scripts/check_site.py dist                    # the screen-reader rules

`check_site.py` fails if a page loses its `lang`, its title, its single `h1`, its heading order, its
skip link, or if a link loses its text, or if anything gains an image, a table or a script. The
workflow runs it before publishing, so the site cannot quietly stop being readable.

## Turning it on, once

The repository's Pages source has to be set to GitHub Actions, which needs an owner of the
repository and cannot be done by the workflow itself:

Settings, then Pages, then under Build and deployment set Source to **GitHub Actions**.

After that the site is at <https://sightless-coders.github.io/mods/> and every run publishes to it.
