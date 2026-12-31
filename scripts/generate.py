#!/usr/bin/env python3
"""Build the mods site from this repository's releases.

Everything a visitor needs in order to find the current build is read from the
releases themselves: the version from the tag, the date from published_at, the
file name and the size from the asset. No version number, date or file name is
written by hand anywhere in this script or in site/, so the site cannot go stale
when a build is published.

    python3 scripts/generate.py                        build into dist/
    python3 scripts/generate.py --releases-file r.json  offline, from a saved API reply
    python3 scripts/generate.py --print-latest-tags     "slug<TAB>tag" lines, for the workflow

The output is plain HTML and one stylesheet. There is no JavaScript at all, so
every download is reachable with the keyboard and with a screen reader.
"""

from __future__ import annotations

import argparse
import json
import os
import re
import shutil
import sys
import urllib.request
from datetime import datetime, timezone
from html import escape
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SITE = ROOT / "site"
DIST = ROOT / "dist"

# <slug>-v<version>, the tag shape every release in this repo uses.
TAG = re.compile(r"^(?P<slug>.+)-v(?P<version>\d+(?:\.\d+)*)$")

# Never offer a checksum as if it were the build.
NOT_A_BUILD = (".sha256", ".sha1", ".md5", ".sig", ".asc", ".blockmap")

# What a build looks like, best first. A release can carry more than one file,
# and the big download link must not end up on a readme or a checksum just
# because that is the order they were uploaded in.
BUILD_FILES = (
    (".zip", 6),
    (".7z", 6),
    (".tar.gz", 6),
    (".tgz", 5),
    (".exe", 5),
    (".msi", 5),
    (".user.js", 5),
    (".dll", 4),
    (".js", 3),
    (".ps1", 3),
    (".cmd", 3),
    (".bat", 3),
)
NOT_THE_BUILD = (".txt", ".md", ".pdf", ".png", ".jpg", ".jpeg", ".gif", ".json")


def version_key(version: str) -> tuple[int, ...]:
    """0.9 must sort below 0.15, which string comparison gets wrong."""
    return tuple(int(part) for part in version.split("."))


def published(iso: str) -> str:
    """2026-12-28T21:47:18Z -> "28 December 2026", in UTC.

    UTC because that is the time the release itself records; the page says so.
    """
    if not iso:
        return "an unrecorded date"
    moment = datetime.fromisoformat(iso.replace("Z", "+00:00"))
    return f"{moment.day} {moment.strftime('%B %Y')}"


def size(count: int) -> str:
    if count >= 1024 * 1024:
        return f"{count / (1024 * 1024):.1f} MB"
    if count >= 1024:
        return f"{count / 1024:.0f} KB"
    return f"{count} bytes"


def asset_rank(asset: dict, slug: str, version: str) -> tuple[int, int]:
    """How much this file looks like the build of this release.

    The first attached file is not necessarily the download: a release can carry
    a readme or a changelog beside the zip. This orders the files so the one that
    looks like the build comes first, and the size only breaks a tie, so a large
    source tarball cannot outrank the actual build.
    """
    name = asset["name"].lower()
    score = -4
    for suffix, points in BUILD_FILES:
        if name.endswith(suffix):
            score = points
            break
    if version and version in name:
        score += 3
    if slug in name or slug.replace("-access", "") in name:
        score += 2
    if name.endswith(NOT_THE_BUILD):
        score -= 6
    return (score, asset.get("size", 0))


def api(path: str, token: str) -> tuple[list, str]:
    request = urllib.request.Request(
        "https://api.github.com" + path,
        headers={
            "Authorization": f"Bearer {token}",
            "Accept": "application/vnd.github+json",
            "X-GitHub-Api-Version": "2022-11-28",
            "User-Agent": "mods-site-generator",
        },
    )
    with urllib.request.urlopen(request, timeout=30) as reply:
        return json.load(reply), reply.headers.get("Link", "")


def fetch_releases(token: str) -> list[dict]:
    """Every published release, a hundred at a time."""
    releases: list[dict] = []
    path = "/repos/{repo}/releases?per_page=100".format(repo=repository())
    while path:
        page, link = api(path, token)
        releases.extend(page)
        path = ""
        for part in link.split(","):
            if 'rel="next"' in part:
                path = part.split(";")[0].strip().strip("<>").replace(
                    "https://api.github.com", ""
                )
    return releases


def repository() -> str:
    return os.environ.get("GITHUB_REPOSITORY", "sightless-coders/mods")


def base_url() -> str:
    owner, _, name = repository().partition("/")
    return f"https://{owner}.github.io/{name}/"


def collect(releases: list[dict], projects: list[dict]) -> dict[str, list[dict]]:
    """Group releases into builds by project slug, newest version first."""
    builds: dict[str, list[dict]] = {}
    for release in releases:
        if release.get("draft"):
            continue
        match = TAG.match(release.get("tag_name", ""))
        if not match:
            print(f"skipping {release.get('tag_name')}: not <project>-v<version>", file=sys.stderr)
            continue
        slug = match.group("slug")
        everything = [
            {
                "name": asset["name"],
                "url": asset["browser_download_url"],
                "size": asset.get("size", 0),
            }
            for asset in release.get("assets", [])
        ]
        version = match.group("version")
        assets = [asset for asset in everything if not asset["name"].lower().endswith(NOT_A_BUILD)]
        if not assets:
            # Only checksums attached: list them rather than showing nothing.
            assets = everything
        assets.sort(key=lambda asset: asset_rank(asset, slug, version), reverse=True)
        builds.setdefault(slug, []).append(
            {
                "version": version,
                "tag": release["tag_name"],
                "published": release.get("published_at") or "",
                "prerelease": bool(release.get("prerelease")),
                "release_url": release.get("html_url", ""),
                "assets": assets,
            }
        )
    for slug, items in builds.items():
        items.sort(key=lambda build: version_key(build["version"]), reverse=True)
    return builds


def download_link(asset: dict, version: str, css: str = "download") -> str:
    """A link whose text says what the file is and which version it is.

    "Download" alone is useless in a screen reader's list of links, so the file
    name, the version and the size all go in the link text.
    """
    return (
        f'<a class="{css}" href="{escape(asset["url"], quote=True)}">'
        f"Download {escape(asset['name'])}, version {escape(version)}, {size(asset['size'])}</a>"
    )


def action_link(project: dict, build: dict) -> str:
    if not build["assets"]:
        return (
            '<p class="action"><a class="download" href="'
            + escape(build["release_url"], quote=True)
            + '">Open the release page for version '
            + escape(build["version"])
            + " (this build has no file attached)</a></p>"
        )
    return '<p class="action">' + download_link(build["assets"][0], build["version"]) + "</p>"


def extra_assets(build: dict) -> str:
    if len(build["assets"]) < 2:
        return ""
    more = "".join(
        "<li>" + download_link(asset, build["version"], "small") + "</li>"
        for asset in build["assets"][1:]
    )
    return f'<p>The same build also comes as:</p><ul class="files">{more}</ul>'


def note_on_order(builds: list[dict]) -> str:
    """Say so when a later build was published with a lower version number.

    The site calls the highest version current, because that is what "current"
    means to a player. If the newest publish is not the highest version, saying
    nothing would leave the page quietly wrong.
    """
    if not builds:
        return ""
    newest_version = builds[0]
    newest_publish = max(builds, key=lambda build: build["published"])
    if newest_publish is newest_version:
        return ""
    return (
        '<p class="warn">Note: version '
        + escape(newest_publish["version"])
        + ", published "
        + escape(published(newest_publish["published"]))
        + ", was published after version "
        + escape(newest_version["version"])
        + " but has a lower version number. The highest version is shown as current here; "
        "if that is the wrong way round, say so in an issue.</p>"
    )


# When this run built the pages. Shown on every page, because a copy served from
# a cache is otherwise indistinguishable from a current one: GitHub Pages gives
# its HTML a short life, but a proxy, a browser or an offline copy can hold one
# for far longer, and a stale page naming an old version reads exactly like a
# real report of an old build.
BUILT = ""


def built_line() -> str:
    return (
        '<p class="built">This page was built '
        + escape(BUILT)
        + " from the releases as they were at that moment. If that time is old, "
        "this copy is old: the same address always shows the current build.</p>"
    )


def page(title: str, body: str, css: str) -> str:
    return f"""<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta http-equiv="Cache-Control" content="no-cache, no-store, must-revalidate">
<meta http-equiv="Pragma" content="no-cache">
<meta http-equiv="Expires" content="0">
<meta name="built" content="{escape(BUILT, quote=True)}">
<title>{escape(title)}</title>
<link rel="stylesheet" href="{css}">
</head>
<body>
<a class="skip" href="#main">Skip to main content</a>
{built_line()}
{body}
</body>
</html>
""".replace("&#x27;", "'")


def index_page(projects: list[dict], builds: dict[str, list[dict]], site: dict) -> str:
    with_build = [p for p in projects if builds.get(p["slug"]) or p.get("repo_file")]
    without = [p for p in projects if not (builds.get(p["slug"]) or p.get("repo_file"))]
    out = [
        '<main id="main">',
        "<h1>Accessibility mods</h1>",
        "<p>Mods and companions so blind players can play games that never planned for us. "
        "Every one is our own code, made with AI, and most are test builds that want your reports.</p>",
        "<p>Each mod below shows the build that is current right now, the day it was published, "
        "and one link that downloads it. The link goes straight to the file, so you never have to "
        "work out which of the releases is the current one.</p>",
    ]
    for project in with_build:
        items = builds.get(project["slug"]) or []
        out.append(f'<h2>{escape(project["name"])}</h2>')
        out.append(f'<p class="game">{escape(project["game"])}</p>')
        if items:
            current = items[0]
            when = escape(published(current["published"]))
            tag = " (test build)" if current["prerelease"] else ""
            out.append(
                f'<p class="current">Current build: version '
                f'<strong>{escape(current["version"])}</strong>, published {when}{tag}.</p>'
            )
            out.append(f'<p>{escape(project["what"])}</p>')
            out.append(action_link(project, current))
        else:
            out.append(
                '<p class="current">No numbered build yet. The current file is in the repository, '
                "and it changes with the source rather than with a release.</p>"
            )
            out.append(f'<p>{escape(project["what"])}</p>')
            out.append(
                '<p class="action"><a class="download" href="'
                + escape(repo_file_url(project), quote=True)
                + '">Download '
                + escape(Path(project["repo_file"]).name)
                + "</a></p>"
            )
        out.append(
            f'<p class="more"><a href="{escape(project["slug"])}/">'
            f'All about {escape(project["name"])}, and its older builds</a></p>'
        )
    if without:
        out.append("<h2>Mods with no build yet</h2>")
        out.append(
            "<p>These have source and no build to download. Each one has its own page saying what "
            "it does and where the code is.</p>"
        )
        out.append("<ul>")
        for project in without:
            out.append(
                f'<li><a href="{escape(project["slug"])}/">{escape(project["name"])}</a> '
                f'for {escape(project["game"])}: {escape(project["what"])}</li>'
            )
        out.append("</ul>")
    out.append(footer(site))
    out.append("</main>")
    return page(site["title"], "\n".join(part for part in out if part), "style.css")


def repo_file_url(project: dict) -> str:
    return f"https://github.com/{repository()}/raw/main/{project['repo_file']}"


def project_page(project: dict, builds: list[dict], site: dict) -> str:
    slug = project["slug"]
    out = [
        '<nav aria-label="All mods"><p><a href="../">All mods</a></p></nav>',
        '<main id="main">',
        f'<h1>{escape(project["name"])}</h1>',
        f'<p class="game">{escape(project["game"])}</p>',
        "<h2>Current build</h2>",
    ]
    if builds:
        current = builds[0]
        when = escape(published(current["published"]))
        tag = " This is a test build." if current["prerelease"] else ""
        out.append(
            f'<p>Version <strong>{escape(current["version"])}</strong>, published {when}.{tag}</p>'
        )
        out.append(note_on_order(builds))
        out.append(action_link(project, current))
        out.append(extra_assets(current))
    elif project.get("repo_file"):
        out.append(
            "<p>No numbered build yet. The file below is the current one, and it changes with the "
            "source rather than with a release.</p>"
        )
        out.append(
            '<p class="action"><a class="download" href="'
            + escape(repo_file_url(project), quote=True)
            + '">Download '
            + escape(Path(project["repo_file"]).name)
            + "</a></p>"
        )
    else:
        out.append(
            "<p>No build has been published yet, so there is nothing to download. When there is one, "
            "it appears here on its own.</p>"
        )
    out.append("<h2>What it does</h2>")
    out.append(f'<p>{escape(project["what"])}</p>')
    if project.get("note"):
        out.append("<h2>Before you download</h2>")
        out.append(f'<p>{escape(project["note"])}</p>')
    if len(builds) > 1:
        out.append("<h2>Older builds</h2>")
        out.append(
            f"<p>The {len(builds) - 1} earlier builds, newest first. Nothing is deleted, so a build "
            "you were sent months ago still downloads.</p>"
        )
        out.append('<ul class="versions">')
        for build in builds[1:]:
            when = escape(published(build["published"]))
            if build["assets"]:
                link = download_link(build["assets"][0], build["version"], "small")
            else:
                link = (
                    f'<a class="small" href="{escape(build["release_url"], quote=True)}">'
                    f"Open the release page for version {escape(build['version'])}</a>"
                )
            mark = " (test build)" if build["prerelease"] else ""
            out.append(
                f"<li>Version {escape(build['version'])}, published {when}{mark}: {link}</li>"
            )
        out.append("</ul>")

    out.append("<h2>Links that keep working</h2>")
    stable = f"{base_url()}{slug}/"
    if builds:
        first = "This page always shows the newest build, and its address never changes."
    else:
        first = "This page's address never changes, and it will show the first build here."
    out.append(
        first
        + " That makes it the one to give out: <a href=\""
        + escape(stable, quote=True)
        + '">'
        + escape(stable)
        + "</a></p>"
    )
    if builds:
        out.append(
            f'<p>The tag <code>{escape(slug)}-latest</code> is moved onto each new build as it is '
            f'published, so <a href="https://github.com/{repository()}/tree/{escape(slug)}-latest">'
            f"the {escape(slug)}-latest tag</a> also points at the newest one. Moving that tag is "
            "deliberate: it is a pointer, not a record. The numbered tags and the releases behind "
            "them are the record, and they are never moved.</p>"
        )
    out.append(
        f'<p><a href="https://github.com/{repository()}/releases">All releases of every mod</a>. '
        f'Source: <a href="https://github.com/{repository()}/tree/main/{escape(project["source"])}">'
        f'{escape(project["source"])}</a> in the repository.</p>'
    )
    out.append(footer(site))
    out.append("</main>")
    title = f'{project["name"]}, version {builds[0]["version"]}' if builds else project["name"]
    return page(title, "\n".join(part for part in out if part), "../style.css")


def footer(site: dict) -> str:
    return (
        '<footer><p>Made by Sightless Coders. It is made with AI, so a lot of bugs may arise. '
        "Dates on this page are UTC. "
        f'<a href="https://github.com/{repository()}">The repository</a>. '
        f'<a href="https://forum.audiogames.net/topic/61424/mods-by-us/">The forum thread</a>.</p>'
        "</footer>"
    )


def write_json(builds: dict[str, list[dict]], projects: list[dict], site: dict) -> None:
    data = {
        "repository": f"https://github.com/{repository()}",
        "site": base_url(),
        "projects": [
            {
                "slug": project["slug"],
                "name": project["name"],
                "game": project["game"],
                "what": project["what"],
                "page": f"{base_url()}{project['slug']}/",
                "current": (
                    {
                        "version": builds[project["slug"]][0]["version"],
                        "tag": builds[project["slug"]][0]["tag"],
                        "published": builds[project["slug"]][0]["published"],
                        "assets": builds[project["slug"]][0]["assets"],
                    }
                    if builds.get(project["slug"])
                    else None
                ),
                "builds": builds.get(project["slug"], []),
            }
            for project in projects
        ],
    }
    (DIST / "releases.json").write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")


def main() -> int:
    global BUILT
    parser = argparse.ArgumentParser()
    parser.add_argument("--releases-file", help="read the API reply from this file instead of the API")
    parser.add_argument("--print-latest-tags", action="store_true", help="print slug<TAB>tag for the workflow")
    args = parser.parse_args()

    BUILT = datetime.now(timezone.utc).strftime("on %d %B %Y at %H:%M UTC")

    site = json.loads((SITE / "projects.json").read_text(encoding="utf-8"))
    projects = sorted(site["projects"], key=lambda project: project["name"].lower())

    if args.releases_file:
        releases = json.loads(Path(args.releases_file).read_text(encoding="utf-8"))
    else:
        token = os.environ.get("GITHUB_TOKEN")
        if not token:
            print("GITHUB_TOKEN is not set, and no --releases-file was given", file=sys.stderr)
            return 2
        releases = fetch_releases(token)

    builds = collect(releases, projects)

    if args.print_latest_tags:
        known = {project["slug"] for project in projects}
        for slug in sorted(builds):
            if slug not in known:
                print(f"{slug} has releases but no page; add it to site/projects.json", file=sys.stderr)
            print(f"{slug}\t{builds[slug][0]['tag']}")
        return 0

    if DIST.exists():
        shutil.rmtree(DIST)
    DIST.mkdir(parents=True)
    (DIST / ".nojekyll").write_text("", encoding="utf-8")
    shutil.copyfile(SITE / "style.css", DIST / "style.css")
    (DIST / "index.html").write_text(index_page(projects, builds, site), encoding="utf-8")
    for project in projects:
        folder = DIST / project["slug"]
        folder.mkdir()
        (folder / "index.html").write_text(
            project_page(project, builds.get(project["slug"], []), site), encoding="utf-8"
        )
    write_json(builds, projects, site)

    known = {project["slug"] for project in projects}
    for slug in builds:
        if slug not in known:
            print(f"note: {slug} has releases but no entry in site/projects.json", file=sys.stderr)
    print(f"wrote {DIST} for {len(projects)} projects")
    return 0


if __name__ == "__main__":
    sys.exit(main())
