#!/usr/bin/env python3
"""Fail the build if a page stops being readable by a screen reader.

The site exists for blind players, so the rules that make it usable are checked
here rather than trusted to whoever edits the generator next. Standard library
only: it runs on the runner with nothing installed.

    python3 scripts/check_site.py dist
"""

import sys
from html.parser import HTMLParser
from pathlib import Path

VAGUE = {"download", "click here", "here", "more", "this link", "link", "read more"}
HEADINGS = {"h1", "h2", "h3", "h4", "h5", "h6"}
FORBIDDEN = {"img", "script", "table", "iframe", "svg", "object", "embed", "video", "audio"}


class Page(HTMLParser):
    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.lang = ""
        self.title = ""
        self.headings = []
        self.links = []
        self.forbidden = []
        self.has_main = False
        self._tag = None
        self._text = []
        self._in_title = False

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if tag == "html":
            self.lang = (attrs.get("lang") or "").strip()
        if tag in FORBIDDEN:
            self.forbidden.append(tag)
        if tag == "main":
            self.has_main = True
        if tag == "title":
            self._in_title = True
        if tag in HEADINGS:
            self._tag = tag
            self._text = []
        if tag == "a":
            self.links.append({"href": attrs.get("href") or "", "text": []})

    def handle_endtag(self, tag):
        if tag == "title":
            self._in_title = False
        if tag in HEADINGS and self._tag == tag:
            self.headings.append((tag, " ".join("".join(self._text).split())))
            self._tag = None
        if tag == "a" and self.links:
            self.links[-1]["text"] = " ".join("".join(self.links[-1]["text"]).split())

    def handle_data(self, data):
        if self._in_title:
            self.title += data
        if self._tag:
            self._text.append(data)
        if self.links and not isinstance(self.links[-1]["text"], str):
            self.links[-1]["text"].append(data)


def check(path: Path, root: Path) -> list[str]:
    page = Page()
    page.feed(path.read_text(encoding="utf-8"))
    name = str(path.relative_to(root))
    problems = []

    if not page.lang:
        problems.append(f"{name}: <html> has no lang attribute")
    if not page.title.strip():
        problems.append(f"{name}: no <title>")
    h1s = [text for tag, text in page.headings if tag == "h1"]
    if len(h1s) != 1:
        problems.append(f"{name}: {len(h1s)} h1 headings, want exactly 1")
    levels = [int(tag[1]) for tag, _ in page.headings]
    for before, after in zip(levels, levels[1:]):
        if after > before + 1:
            problems.append(f"{name}: heading level jumps from h{before} to h{after}")
    if not page.has_main:
        problems.append(f"{name}: no <main> landmark")
    if page.forbidden:
        problems.append(f"{name}: contains {sorted(set(page.forbidden))}, which no page needs")
    if not page.links:
        problems.append(f"{name}: no links at all")
    else:
        first = page.links[0]
        if first["href"] != "#main":
            problems.append(f"{name}: the first link is not the skip link (it is {first['href']!r})")
        if first["text"].lower() != "skip to main content":
            problems.append(f"{name}: the skip link does not say what it does ({first['text']!r})")
    for link in page.links:
        if not isinstance(link["text"], str):
            link["text"] = " ".join("".join(link["text"]).split())
        if not link["text"]:
            problems.append(f"{name}: a link with no text ({link['href']!r})")
        elif link["text"].lower().strip(".") in VAGUE:
            problems.append(f"{name}: link text {link['text']!r} says nothing about the file")
        if not link["href"]:
            problems.append(f"{name}: a link with no href ({link['text']!r})")
    return problems


def main() -> int:
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "dist")
    pages = sorted(root.rglob("*.html"))
    if not pages:
        print(f"no pages in {root}", file=sys.stderr)
        return 1
    problems = []
    for path in pages:
        problems.extend(check(path, root))
    for problem in problems:
        print(f"FAIL {problem}", file=sys.stderr)
    print(f"checked {len(pages)} pages, {len(problems)} problems")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
