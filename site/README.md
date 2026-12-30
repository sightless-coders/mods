# The site

This folder is the source of the mods website: <https://sightless-coders.github.io/mods/>

It is built, not written. `scripts/generate.py` reads the repository's releases through the API
and writes the pages into `dist/`, which is never committed. `.github/workflows/site.yml` runs it
on every published release, when a `build` run finishes, hourly, and from the Run button, then
publishes `dist/` to GitHub Pages.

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

## Why the site has two triggers

The workflow starts on `release: published` and on `workflow_run` from `build`. Both are needed, and
neither replaces the other:

- A release a person publishes, from the web page or the API, fires `release: published`.
- A release that `build.yml` publishes fires nothing. It creates the release with the workflow's own
  `GITHUB_TOKEN`, and GitHub does not create workflow runs from events caused by that token.

So dropping either one loses half the releases: without the `release` trigger every build the mods
workflow publishes goes unseen, and without the `workflow_run` trigger every release published by
hand goes unseen. The two facts look like one fact that could be simplified away, and they are not.

The schedule is the third trigger and the safety net for what the two event triggers miss: a run
that failed, and a release edited or deleted by hand. It runs hourly. It ran once a day until
30 December 2026, which left a release off the site for up to a day.

### A hand-published release builds but cannot deploy

A hand-published release runs the site workflow on the release tag, and the `github-pages`
environment allows the `main` branch only, with no tags allowed. Every build step succeeds and the
deploy is rejected:

    Tag "<tag>" is not allowed to deploy to github-pages due to environment protection rules.

The site keeps the previous build until the next hourly run, which runs on `main` and deploys
normally. That is the trade on purpose: up to an hour of lag, rather than widening what may deploy to
the live site. It cost coromon-access 0.4 twenty three minutes on 30 December 2026, until a manual
run caught it up.

If hand-published releases ever need to land immediately, the change belongs in the repository
settings and not in the workflow: **Settings, then Environments, then `github-pages`, then
Deployment branches and tags, then Add deployment branch or tag rule**, with a tag rule matching
`*-v*`. Only this workflow deploys to Pages, so the rule would not open a second path in practice.

### A skipped run is normal

`build` runs twice for one release: once from the push and once from the Run button. Only the
Run-button run publishes, so a rebuild started by a push run could only ever deploy the previous
build. The site job skips those, so a `site` run whose trigger was a push build shows as **skipped**
rather than failed, and the publishing build's own rebuild follows within a minute.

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
