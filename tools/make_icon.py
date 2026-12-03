#!/usr/bin/env python3
"""Erzeugt das App-Symbol (Burgturm auf Braun) als PNG, ohne Zusatzpakete."""
import struct, sys, zlib
N = 180
BG, GOLD, DARK = (61, 38, 20), (232, 179, 58), (90, 56, 28)
def color(x, y):
    tower = 50 <= x < 130 and 60 <= y < 150
    cren = 50 <= x < 130 and 38 <= y < 60 and ((x - 50) // 16) % 2 == 0
    door = 76 <= x < 104 and 110 <= y < 150 and not (y < 124 and ((x - 90) ** 2 + (y - 124) ** 2) > 196)
    if door: return DARK
    if tower or cren: return GOLD
    if 30 <= x < 150 and 150 <= y < 160: return GOLD
    return BG
raw = b"".join(b"\x00" + bytes(c for x in range(N) for c in color(x, y)) for y in range(N))
def chunk(t, d): return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", N, N, 8, 2, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
open(sys.argv[1], "wb").write(png)
