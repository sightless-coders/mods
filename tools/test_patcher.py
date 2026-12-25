"""Tests for the RGSS patcher.

Run: python3 tools/test_patcher.py

They build an archive of their own, patch a pretend game folder, and check the result with Ruby when
Ruby is available, so the Marshal work is checked against the real thing rather than against itself.
"""

import os
import shutil
import subprocess
import sys
import tempfile
import unittest
import zlib

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import marshal_min
import rgss_patcher


def ruby_available():
    for name in ('ruby', 'miniruby'):
        if shutil.which(name):
            return shutil.which(name)
    for candidate in ('/tmp/ruby-3.1.4/miniruby', '/tmp/ruby-3.1.4/ruby'):
        if os.path.isfile(candidate):
            return candidate
    return None


RUBY = ruby_available()


def make_blob():
    if RUBY:
        code = ('entries = [[1, "Start", "puts 1"], [2, "Main", "puts 2"]];'
                'File.binwrite(ARGV[0], Marshal.dump(entries))')
        with tempfile.NamedTemporaryFile(delete=False, suffix='.rvdata2') as handle:
            path = handle.name
        subprocess.run([RUBY, '-e', code, path], check=True)
        with open(path, 'rb') as handle:
            blob = handle.read()
        os.unlink(path)
        return blob
    return marshal_min.dumps([[1, marshal_min.RString.utf8('Start'), marshal_min.RString.utf8('puts 1')],
                              [2, marshal_min.RString.utf8('Main'), marshal_min.RString.utf8('puts 2')]])


class ArchiveTests(unittest.TestCase):
    def test_round_trip(self):
        files = {'Data/Scripts.rvdata2': b'hello', 'Graphics/Icon.png': b'\x00\x01\x02'}
        blob = rgss_patcher.write_archive(None, files)
        with tempfile.NamedTemporaryFile(delete=False, suffix='.rgss3a') as handle:
            handle.write(blob)
            path = handle.name
        try:
            self.assertEqual(rgss_patcher.read_archive(path), files)
        finally:
            os.unlink(path)

    def test_not_an_archive(self):
        with tempfile.NamedTemporaryFile(delete=False) as handle:
            handle.write(b'not an archive at all')
            path = handle.name
        try:
            with self.assertRaises(rgss_patcher.PatchError):
                rgss_patcher.read_archive(path)
        finally:
            os.unlink(path)


class ScriptListTests(unittest.TestCase):
    def test_append(self):
        blob = make_blob()
        patched = rgss_patcher.append_script(blob, 'RGSS Access', '# our script\n', compress=True)
        entries = rgss_patcher.scripts_of(patched)
        self.assertEqual(len(entries), 3)
        # Added last, so every class it aliases already exists when it loads.
        self.assertEqual(entries[2][1].text(), 'RGSS Access')
        self.assertEqual(entries[2][0], 3)
        self.assertEqual(zlib.decompress(entries[2][2].data).decode('utf-8'), '# our script\n')
        self.assertEqual(entries[0][1].text(), 'Start')
        self.assertEqual(entries[1][1].text(), 'Main')

    def test_refuses_a_blob_that_is_not_a_script_list(self):
        with self.assertRaises(rgss_patcher.PatchError):
            rgss_patcher.append_script(b'\x04\x08{\x00', 'x', 'y', True)

    @unittest.skipUnless(RUBY, 'Ruby is not here')
    def test_ruby_reads_what_we_write(self):
        blob = make_blob()
        patched = rgss_patcher.append_script(blob, 'RGSS Access', 'puts "from the mod"\n', compress=True)
        payload = zlib.compress('puts "from the mod"\n'.encode('utf-8'))
        with tempfile.NamedTemporaryFile(delete=False, suffix='.rvdata2') as handle:
            handle.write(patched)
            path = handle.name
        with tempfile.NamedTemporaryFile(delete=False) as payload_handle:
            payload_handle.write(payload)
            payload_path = payload_handle.name
        try:
            code = ('a = Marshal.load(File.binread(ARGV[0]));'
                    'raise "wrong length" unless a.length == 3;'
                    'raise "wrong name" unless a[2][1] == "RGSS Access";'
                    'raise "wrong encoding" unless a[2][1].encoding == Encoding::UTF_8;'
                    'raise "wrong id" unless a[2][0] == 3;'
                    'raise "code is not the bytes we wrote" unless a[2][2].bytes == File.binread(ARGV[1]).bytes;'
                    'raise "first script lost" unless a[0][1] == "Start";'
                    'raise "last script lost" unless a[1][1] == "Main";'
                    'puts "ruby agrees"')
            result = subprocess.run([RUBY, '-e', code, path, payload_path], capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)
            self.assertIn('ruby agrees', result.stdout)
        finally:
            os.unlink(path)
            os.unlink(payload_path)


class PatchGameTests(unittest.TestCase):
    def setUp(self):
        self.dir = tempfile.mkdtemp()
        self.script = os.path.join(self.dir, 'rgss_access.rb')
        with open(self.script, 'w', encoding='utf-8') as handle:
            handle.write('# RGSS Access test script\n')
        self.archive = os.path.join(self.dir, 'Game.rgss3a')
        with open(self.archive, 'wb') as handle:
            handle.write(rgss_patcher.write_archive(None, {'Data/Scripts.rvdata2': make_blob()}))

    def tearDown(self):
        shutil.rmtree(self.dir, ignore_errors=True)

    def test_patch_writes_a_loose_script_list_and_leaves_the_archive_alone(self):
        with open(self.archive, 'rb') as handle:
            before = handle.read()
        result = rgss_patcher.patch_game(self.dir, self.script)
        self.assertFalse(result['already'])
        self.assertTrue(os.path.isfile(os.path.join(self.dir, 'Data', 'Scripts.rvdata2')))
        with open(self.archive, 'rb') as handle:
            self.assertEqual(handle.read(), before, 'the archive must not change')
        with open(os.path.join(self.dir, 'Data', 'Scripts.rvdata2'), 'rb') as handle:
            entries = rgss_patcher.scripts_of(handle.read())
        self.assertEqual(len(entries), 3)
        self.assertEqual(entries[2][1].text(), 'RGSS Access')

    def test_second_run_says_it_is_already_patched(self):
        rgss_patcher.patch_game(self.dir, self.script)
        self.assertTrue(rgss_patcher.patch_game(self.dir, self.script)['already'])

    def test_dry_run_writes_nothing(self):
        result = rgss_patcher.patch_game(self.dir, self.script, dry_run=True)
        self.assertTrue(result['dry_run'])
        self.assertFalse(os.path.exists(os.path.join(self.dir, 'Data', 'Scripts.rvdata2')))

    def test_no_archive_and_no_scripts(self):
        os.unlink(self.archive)
        with self.assertRaises(rgss_patcher.PatchError):
            rgss_patcher.patch_game(self.dir, self.script)


if __name__ == '__main__':
    unittest.main(verbosity=2)
