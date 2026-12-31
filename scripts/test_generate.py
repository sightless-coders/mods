#!/usr/bin/env python3
"""The big download link has to be the build, not whatever was uploaded first.

    python3 scripts/test_generate.py
"""

import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import generate  # noqa: E402


def release(tag, assets, published="2026-12-29T00:00:00Z"):
    return {
        "tag_name": tag,
        "published_at": published,
        "draft": False,
        "prerelease": False,
        "html_url": f"https://example.invalid/{tag}",
        "assets": [
            {"name": name, "browser_download_url": f"https://example.invalid/{name}", "size": size}
            for name, size in assets
        ],
    }


def first(slug, releases):
    return generate.collect(releases, [])[slug][0]["assets"][0]["name"]


class Freshness(unittest.TestCase):
    """A stale copy of a page must be able to say that it is stale."""

    def page(self):
        generate.BUILT = "on 31 December 2026 at 06:13 UTC"
        return generate.page("Umineko access, version 0.38", "<main id=\"main\"></main>", "../style.css")

    def test_the_page_says_when_it_was_built(self):
        self.assertIn("This page was built on 31 December 2026 at 06:13 UTC", self.page())

    def test_the_page_asks_a_cache_not_to_keep_it(self):
        html = self.page()
        self.assertIn('http-equiv="Cache-Control"', html)
        self.assertIn("no-store", html)

    def test_the_version_is_in_the_title_and_not_only_in_a_list(self):
        self.assertIn("<title>Umineko access, version 0.38</title>", self.page())


class DownloadChoice(unittest.TestCase):
    def test_a_readme_uploaded_first_is_not_the_download(self):
        name = first(
            "umineko-access",
            [release("umineko-access-v0.15", [("README.txt", 400), ("umineko-access-v0.15.zip", 3_900_000)])],
        )
        self.assertEqual(name, "umineko-access-v0.15.zip")

    def test_a_checksum_is_left_off_the_page_entirely(self):
        # A checksum is not another way the build comes, so it is not offered as a
        # download. The release page still has it.
        builds = generate.collect(
            [release("umineko-access-v0.15", [("umineko-access-v0.15.zip.sha256", 90), ("umineko-access-v0.15.zip", 3_900_000)])],
            [],
        )
        names = [asset["name"] for asset in builds["umineko-access"][0]["assets"]]
        self.assertEqual(names, ["umineko-access-v0.15.zip"])

    def test_a_large_source_tarball_does_not_outrank_the_build(self):
        name = first(
            "umineko-access",
            [release("umineko-access-v0.15", [("source.tar.gz", 500_000_000), ("umineko-access-v0.15.zip", 3_900_000)])],
        )
        self.assertEqual(name, "umineko-access-v0.15.zip")

    def test_an_exe_release_with_a_readme_beside_it(self):
        name = first("hcr-access", [release("hcr-access-v0.3", [("whats-new.md", 900), ("hcr-access-0.3.exe", 40_000)])])
        self.assertEqual(name, "hcr-access-0.3.exe")

    def test_a_release_with_only_checksums_still_shows_something(self):
        name = first("oolite-speech", [release("oolite-speech-v1.1", [("oolite-speech.zip.sha256", 90)])])
        self.assertEqual(name, "oolite-speech.zip.sha256")

    def test_a_single_asset_is_unchanged(self):
        self.assertEqual(
            first("oolite-speech", [release("oolite-speech-v1.0", [("oolite-speech.zip", 7747)])]),
            "oolite-speech.zip",
        )

    def test_version_numbers_sort_numerically(self):
        builds = generate.collect(
            [
                release("umineko-access-v0.9", [("umineko-access-v0.9.zip", 3_900_000)], "2026-12-28T11:00:00Z"),
                release("umineko-access-v0.15", [("umineko-access-v0.15.zip", 3_900_000)], "2026-12-28T21:00:00Z"),
                release("umineko-access-v0.10", [("umineko-access-v0.10.zip", 3_900_000)], "2026-12-28T13:00:00Z"),
            ],
            [],
        )
        self.assertEqual([b["version"] for b in builds["umineko-access"]], ["0.15", "0.10", "0.9"])

    def test_a_tag_that_is_not_a_version_is_skipped(self):
        builds = generate.collect([release("nightly", [("x.zip", 10)])], [])
        self.assertEqual(builds, {})


if __name__ == "__main__":
    unittest.main(verbosity=2)
