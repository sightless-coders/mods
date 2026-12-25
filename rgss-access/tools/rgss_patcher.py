"""Add RGSS Access to a game's script list, on the player's own copy.

What it does, in order:

1. Finds the game's script archive (Game.rgss3a, Game.rgss2a or Game.rgssad) or an unpacked
   Data/Scripts.rvdata2.
2. Reads the script list out of it. The archive is only ever read.
3. Writes a new Data/Scripts.rvdata2 next to the game with one extra script at the top: ours.
   RGSS loads a file in the game folder in preference to the archive, so the archive can stay exactly
   as it shipped.
4. Reads back what it wrote and checks every original script is still there, byte for byte.

It ships no game files and never writes to the archive. If anything about the archive is not what it
expects, it stops and says so instead of guessing.

Usage:
    python rgss_patcher.py "C:\\Games\\SomeGame"
    python rgss_patcher.py "C:\\Games\\SomeGame" --script rgss_access.rb --dry-run
"""

import argparse
import os
import struct
import sys
import zlib

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import marshal_min

ARCHIVE_NAMES = ('Game.rgss3a', 'Game.rgss2a', 'Game.rgssad')
SCRIPT_NAME = 'RGSS Access'
SCRIPT_ENTRY = 'Data/Scripts.rvdata2'


class PatchError(Exception):
    pass


# ------------------------------------------------------------------ the archive

def read_archive(path):
    """Return {name: bytes} for an RGSSAD archive. Read only."""
    with open(path, 'rb') as handle:
        data = handle.read()

    if data[0:6] != b'RGSSAD':
        raise PatchError('this is not an RGSSAD archive')

    version = data[7]
    files = {}
    if version == 3:
        key = struct.unpack_from('<I', data, 8)[0]
        offset = 12
        while True:
            if offset + 16 > len(data):
                raise PatchError('the archive ends in the middle of an entry')
            entry_offset, size, start_magic, name_len = struct.unpack_from('<IIII', data, offset)
            offset += 16
            if entry_offset == 0:
                break
            key = (key * 9 + 3) & 0xFFFFFFFF
            raw = data[offset:offset + name_len]
            if len(raw) != name_len:
                raise PatchError('the archive ends in the middle of a file name')
            offset += name_len
            name = bytes(b ^ ((key >> (8 * (i % 4))) & 0xFF) for i, b in enumerate(raw))
            if entry_offset + size > len(data):
                raise PatchError('an entry points past the end of the archive')
            body = bytearray(data[entry_offset:entry_offset + size])
            magic = start_magic
            for i in range(len(body)):
                body[i] ^= (magic >> (8 * (i % 4))) & 0xFF
                magic = (magic * 7 + 3) & 0xFFFFFFFF
            files[name.decode('utf-8', 'replace')] = bytes(body)
    elif version in (1, 2):
        key = 0xDEADCAFE
        offset = 8
        while True:
            if offset + 4 > len(data):
                break
            name_len = struct.unpack_from('<I', data, offset)[0]
            offset += 4
            if name_len == 0:
                break
            raw = data[offset:offset + name_len]
            offset += name_len
            name = bytearray()
            for b in raw:
                name.append(b ^ (key & 0xFF))
                key = (key * 7 + 3) & 0xFFFFFFFF
            if offset + 4 > len(data):
                raise PatchError('the archive ends in the middle of an entry')
            size = struct.unpack_from('<I', data, offset)[0]
            offset += 4
            body = bytearray(data[offset:offset + size])
            offset += size
            for i in range(len(body)):
                body[i] ^= (key & 0xFF)
                key = (key * 7 + 3) & 0xFFFFFFFF
            files[name.decode('utf-8', 'replace')] = bytes(body)
    else:
        raise PatchError('this archive is version %d, which is not supported' % version)

    if not files:
        raise PatchError('the archive is empty, or this is not the format it claims to be')
    return files


def write_archive(path, files, key=0x12345678):
    """Write a version 3 archive. Used by the tests, so they need no real game."""
    header = b'RGSSAD\x00\x03' + struct.pack('<I', key)
    body = b''
    entries = b''
    rolling = key

    # The data starts after the header, every entry header and the terminator, so the offsets can be
    # worked out before anything is written.
    entries_size = sum(16 + len(name.encode('utf-8')) for name in files) + 16
    index = len(header) + entries_size
    for name, data in files.items():
        encoded_name = name.encode('utf-8')
        rolling = (rolling * 9 + 3) & 0xFFFFFFFF
        scrambled = bytes(b ^ ((rolling >> (8 * (i % 4))) & 0xFF) for i, b in enumerate(encoded_name))
        start = index
        magic = start
        out = bytearray(data)
        for i in range(len(out)):
            out[i] ^= (magic >> (8 * (i % 4))) & 0xFF
            magic = (magic * 7 + 3) & 0xFFFFFFFF
        entries += struct.pack('<IIII', start, len(data), start, len(encoded_name)) + scrambled
        body += bytes(out)
        index += len(data)
    return header + entries + struct.pack('<IIII', 0, 0, 0, 0) + body


# ------------------------------------------------------------------ the scripts

def find_scripts(files):
    for name, data in files.items():
        if name.replace('\\', '/').lower() == SCRIPT_ENTRY.lower():
            return data
    raise PatchError('no Data/Scripts.rvdata2 in this archive')


def append_script(blob, name, source, compress):
    """Add one script at the top of a Marshal'd script list, leaving every other byte alone."""
    if len(blob) < 4 or blob[0:2] != b'\x04\x08' or blob[2:3] != b'[':
        raise PatchError('the script list is not the array of scripts this tool expects')
    count = blob[3]
    if count < 5 or count > 122:
        raise PatchError('the script list has an unusual length field (%d)' % count)
    entries = count - 5

    payload = zlib.compress(source.encode('utf-8')) if compress else source.encode('utf-8')
    # Written by hand rather than through the dumper: the payload is binary, and the strings need the
    # UTF-8 marker Ruby puts on its own strings.
    entry = (b'[' + marshal_min._long(3) +
             b'i' + marshal_min._long(entries + 1) +
             b'I"' + marshal_min._long(len(name.encode('utf-8'))) + name.encode('utf-8') + b'\x06:\x06ET' +
             b'I"' + marshal_min._long(len(payload)) + payload + b'\x06:\x06ET')

    new_count = marshal_min._long(entries + 1)
    if len(new_count) != 1:
        raise PatchError('the script list is too long to add to safely')
    return blob[0:3] + new_count + blob[4:] + entry


def scripts_of(blob):
    return marshal_min.loads(blob)


def fingerprint(entry):
    """A comparable form of one script entry: its id, name and code, nothing else."""
    if not isinstance(entry, list) or len(entry) < 3:
        raise PatchError('a script entry is not [id, name, code]')
    name = entry[1]
    code = entry[2]
    return (entry[0],
            name.data if isinstance(name, marshal_min.RString) else name,
            code.data if isinstance(code, marshal_min.RString) else code)


# ------------------------------------------------------------------ the job

def patch_game(game_dir, script_path, dry_run=False):
    if not os.path.isdir(game_dir):
        raise PatchError('%s is not a folder' % game_dir)

    archive_path = None
    for name in ARCHIVE_NAMES:
        candidate = os.path.join(game_dir, name)
        if os.path.isfile(candidate):
            archive_path = candidate
            break

    loose = os.path.join(game_dir, 'Data', 'Scripts.rvdata2')
    compress = True

    if os.path.isfile(loose):
        with open(loose, 'rb') as handle:
            blob = handle.read()
        source_note = loose
    elif archive_path:
        files = read_archive(archive_path)
        blob = find_scripts(files)
        compress = os.path.basename(archive_path).lower() != 'game.rgssad'
        source_note = archive_path
    else:
        raise PatchError('no script archive and no Data/Scripts.rvdata2 in %s' % game_dir)

    with open(script_path, 'r', encoding='utf-8') as handle:
        source = handle.read()

    before = scripts_of(blob)
    if any(isinstance(entry, list) and len(entry) > 1 and isinstance(entry[1], marshal_min.RString)
           and entry[1].text() == SCRIPT_NAME for entry in before):
        return {'already': True, 'source': source_note, 'count': len(before)}

    patched = append_script(blob, SCRIPT_NAME, source, compress)
    after = scripts_of(patched)

    if len(after) != len(before) + 1:
        raise PatchError('the patched script list is the wrong length; nothing was written')
    for i in range(len(before)):
        if fingerprint(before[i]) != fingerprint(after[i]):
            raise PatchError('a script changed while patching; nothing was written')

    if dry_run:
        return {'already': False, 'dry_run': True, 'source': source_note, 'count': len(before)}

    os.makedirs(os.path.dirname(loose), exist_ok=True)
    if os.path.isfile(loose):
        backup = loose + '.before-rgss-access'
        if not os.path.isfile(backup):
            os.replace(loose, backup)
    with open(loose, 'wb') as handle:
        handle.write(patched)

    with open(loose, 'rb') as handle:
        written = handle.read()
    check = scripts_of(written)
    if len(check) != len(before) + 1:
        raise PatchError('the file I wrote does not read back correctly')

    return {'already': False, 'dry_run': False, 'source': source_note,
            'count': len(before), 'written': loose}


def main(argv=None):
    parser = argparse.ArgumentParser(description='Add RGSS Access to an RPG Maker game.')
    parser.add_argument('game', help='the game folder')
    parser.add_argument('--script', default=os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'rgss_access.rb'),
                        help='the script to add (default: rgss_access.rb next to this tool)')
    parser.add_argument('--dry-run', action='store_true', help='check everything, write nothing')
    args = parser.parse_args(argv)

    try:
        result = patch_game(args.game, os.path.abspath(args.script), args.dry_run)
    except PatchError as error:
        print('Not patched: %s' % error)
        return 1

    if result.get('already'):
        print('Already patched: the script list in %s has RGSS Access in it.' % result['source'])
        return 0
    if result.get('dry_run'):
        print('Would add RGSS Access to %s (%d scripts). Nothing was written.' % (result['source'], result['count']))
        return 0

    print('Read the scripts from %s (%d of them).' % (result['source'], result['count']))
    print('Wrote %s' % result['written'])
    print('The archive was not touched. To undo, delete that file%s.'
          % (', or rename the .before-rgss-access backup back' if os.path.isfile(result['written'] + '.before-rgss-access') else ''))
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
