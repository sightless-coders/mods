"""A small Ruby Marshal reader and writer, enough for RPG Maker script lists.

RPG Maker VX Ace keeps its scripts in Data/Scripts.rvdata2 as a Marshal'd array of
[id, name, deflated code]. Reading and writing that needs arrays, strings, symbols and integers, which
is all this module handles. Anything else raises rather than guessing.

Strings carry the encoding marker Ruby writes for them, so a script's text keeps its encoding when the
file is written back.

The tests check this against Ruby itself rather than trusting the format.
"""


class MarshalError(Exception):
    pass


class Symbol:
    def __init__(self, name):
        self.name = bytes(name)

    def __eq__(self, other):
        return isinstance(other, Symbol) and other.name == self.name

    def __hash__(self):
        return hash(self.name)

    def __repr__(self):
        return 'Symbol(%r)' % self.name


class RString:
    """A Ruby string: bytes plus the instance variables Ruby attached (its encoding)."""

    def __init__(self, data, ivars=None):
        self.data = bytes(data)
        self.ivars = list(ivars or [])

    @classmethod
    def utf8(cls, text):
        return cls(text.encode('utf-8') if isinstance(text, str) else text, [(Symbol(b'E'), True)])

    def text(self):
        return self.data.decode('utf-8', 'replace')

    def __eq__(self, other):
        return isinstance(other, RString) and other.data == self.data and other.ivars == self.ivars

    def __repr__(self):
        return 'RString(%r, %r)' % (self.data[:40], self.ivars)


# ------------------------------------------------------------------ reading

class _Reader:
    def __init__(self, data):
        self.data = data
        self.pos = 0
        self.objects = []

    def byte(self):
        if self.pos >= len(self.data):
            raise MarshalError('ran off the end of the data')
        value = self.data[self.pos]
        self.pos += 1
        return value

    def take(self, count):
        if count < 0 or self.pos + count > len(self.data):
            raise MarshalError('ran off the end of the data')
        chunk = self.data[self.pos:self.pos + count]
        self.pos += count
        return chunk

    def long(self):
        first = self.byte()
        if first == 0:
            return 0
        if 5 <= first < 128:
            return first - 5
        if 128 <= first <= 250:
            return first - 256 + 5
        if first < 128:
            count = first
            if count > 4:
                raise MarshalError('integer longer than four bytes')
            value = 0
            for i in range(count):
                value |= self.byte() << (8 * i)
            return value
        count = 256 - first
        if count > 4:
            raise MarshalError('negative integer longer than four bytes')
        value = 0
        for i in range(count):
            value |= self.byte() << (8 * i)
        return value - (1 << (8 * count))

    def value(self):
        tag = chr(self.byte())
        if tag == '0':
            return None
        if tag == 'T':
            return True
        if tag == 'F':
            return False
        if tag == 'i':
            return self.long()
        if tag == ':':
            symbol = Symbol(self.take(self.long()))
            self.objects.append(symbol)
            return symbol
        if tag == ';':
            index = self.long()
            if index >= len(self.objects):
                raise MarshalError('object link to something that was not read')
            return self.objects[index]
        if tag == '"':
            text = self.take(self.long())
            self.objects.append(text)
            return text
        if tag == 'I':
            inner = self.value()
            count = self.long()
            ivars = []
            for _ in range(count):
                name = self.value()
                ivars.append((name, self.value()))
            if isinstance(inner, (bytes, bytearray)):
                wrapped = RString(inner, ivars)
                for i in range(len(self.objects) - 1, -1, -1):
                    if self.objects[i] is inner:
                        self.objects[i] = wrapped
                        break
                return wrapped
            return inner
        if tag == '[':
            count = self.long()
            items = []
            self.objects.append(items)
            for _ in range(count):
                items.append(self.value())
            return items
        if tag == '{':
            count = self.long()
            table = {}
            self.objects.append(table)
            for _ in range(count):
                key = self.value()
                table[key] = self.value()
            return table
        raise MarshalError('unsupported Marshal tag %r' % tag)


def loads(data):
    if not data:
        raise MarshalError('empty data')
    if data[0:2] != b'\x04\x08':
        raise MarshalError('not Marshal data version 4.8')
    reader = _Reader(data)
    reader.pos = 2
    value = reader.value()
    if reader.pos != len(data):
        raise MarshalError('trailing bytes after the Marshal data')
    return value


# ------------------------------------------------------------------ writing

def _long(value):
    if value == 0:
        return b'\x00'
    if 0 < value < 123:
        return bytes([value + 5])
    if -123 < value < 0:
        return bytes([256 + value - 5])
    negative = value < 0
    value = abs(value)
    out = b''
    while value:
        out += bytes([value & 0xFF])
        value >>= 8
    if negative:
        return bytes([256 - len(out)]) + out
    return bytes([len(out)]) + out


def _dump(value, seen):
    if value is None:
        return b'0'
    if value is True:
        return b'T'
    if value is False:
        return b'F'
    if isinstance(value, int):
        return b'i' + _long(value)
    if isinstance(value, Symbol):
        return b':' + _long(len(value.name)) + value.name
    if isinstance(value, RString):
        out = b'I"' + _long(len(value.data)) + value.data
        out += _long(len(value.ivars))
        for name, item in value.ivars:
            out += _dump(name, seen) + _dump(item, seen)
        return out
    if isinstance(value, (bytes, bytearray)):
        return b'"' + _long(len(value)) + bytes(value)
    if isinstance(value, str):
        raw = value.encode('utf-8')
        return b'"' + _long(len(raw)) + raw
    if isinstance(value, (list, tuple)):
        if id(value) in seen:
            raise MarshalError('cannot write a structure that contains itself')
        seen = seen | {id(value)}
        out = b'[' + _long(len(value))
        for item in value:
            out += _dump(item, seen)
        return out
    if isinstance(value, dict):
        if id(value) in seen:
            raise MarshalError('cannot write a structure that contains itself')
        seen = seen | {id(value)}
        out = b'{' + _long(len(value))
        for key, item in value.items():
            out += _dump(key, seen) + _dump(item, seen)
        return out
    raise MarshalError('cannot write %r' % type(value))


def dumps(value):
    return b'\x04\x08' + _dump(value, set())
