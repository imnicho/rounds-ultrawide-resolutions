"""Generate a 256x256 PNG icon for UltrawideResolutions mod.

Pure stdlib — no PIL/Pillow needed. Draws a minimal ultrawide monitor
silhouette on a dark background.
"""

import struct
import zlib

W = H = 256

def rgba(r, g, b, a=255):
    return bytes([r, g, b, a])

BG      = rgba(18, 18, 30)      # dark navy
BEZEL   = rgba(200, 200, 210)   # light grey bezel
SCREEN  = rgba(40, 42, 58)      # dark screen interior
ACCENT  = rgba(120, 130, 180)   # muted blue accent line
STAND   = rgba(160, 160, 170)   # stand colour

# Pre-fill canvas with background
pixels = [[BG] * W for _ in range(H)]

def fill_rect(x1, y1, x2, y2, col):
    for y in range(max(0, y1), min(H, y2)):
        for x in range(max(0, x1), min(W, x2)):
            pixels[y][x] = col

def fill_rect_outline(x1, y1, x2, y2, col, thickness=2):
    fill_rect(x1, y1, x2, y1 + thickness, col)           # top
    fill_rect(x1, y2 - thickness, x2, y2, col)            # bottom
    fill_rect(x1, y1, x1 + thickness, y2, col)            # left
    fill_rect(x2 - thickness, y1, x2, y2, col)            # right

# --- Monitor body ---
# Ultrawide aspect ratio ~21:9 → make the monitor wide relative to height
mon_w = 210
mon_h = 90
mon_x = (W - mon_w) // 2
mon_y = 70

# Bezel (outer)
fill_rect(mon_x, mon_y, mon_x + mon_w, mon_y + mon_h, BEZEL)
# Screen (inner, inset by bezel thickness)
bz = 4
fill_rect(mon_x + bz, mon_y + bz, mon_x + mon_w - bz, mon_y + mon_h - bz, SCREEN)

# Accent line across middle of screen (like a resolution indicator)
accent_y = mon_y + mon_h // 2 - 1
fill_rect(mon_x + bz + 8, accent_y, mon_x + mon_w - bz - 8, accent_y + 2, ACCENT)

# Small tick marks at thirds (like resolution grid)
third = (mon_w - 2 * bz - 16) // 3
for i in range(1, 3):
    tx = mon_x + bz + 8 + third * i
    fill_rect(tx, accent_y - 4, tx + 2, accent_y + 6, ACCENT)

# --- Stand ---
stand_w = 16
stand_h = 22
stand_x = (W - stand_w) // 2
stand_y = mon_y + mon_h
fill_rect(stand_x, stand_y, stand_x + stand_w, stand_y + stand_h, STAND)

# Base
base_w = 60
base_h = 6
base_x = (W - base_w) // 2
base_y = stand_y + stand_h
fill_rect(base_x, base_y, base_x + base_w, base_y + base_h, STAND)

# --- "21:9" text (pixel art, 3x5 font) ---
# Each glyph is 3 wide, 5 tall, with 1px spacing
glyphs = {
    '2': [
        [1,1,1],
        [0,0,1],
        [1,1,1],
        [1,0,0],
        [1,1,1],
    ],
    '1': [
        [0,1,0],
        [1,1,0],
        [0,1,0],
        [0,1,0],
        [1,1,1],
    ],
    ':': [
        [0,0,0],
        [0,1,0],
        [0,0,0],
        [0,1,0],
        [0,0,0],
    ],
    '9': [
        [1,1,1],
        [1,0,1],
        [1,1,1],
        [0,0,1],
        [1,1,1],
    ],
}

text = "21:9"
glyph_w = 3
glyph_h = 5
spacing = 1
scale = 3  # scale up each pixel

total_w = (len(text) * (glyph_w + spacing) - spacing) * scale
text_x = (W - total_w) // 2
text_y = base_y + base_h + 18

for ci, ch in enumerate(text):
    glyph = glyphs[ch]
    ox = text_x + ci * (glyph_w + spacing) * scale
    for gy in range(glyph_h):
        for gx in range(glyph_w):
            if glyph[gy][gx]:
                fill_rect(
                    ox + gx * scale, text_y + gy * scale,
                    ox + gx * scale + scale, text_y + gy * scale + scale,
                    BEZEL,
                )

# --- Encode PNG ---
def make_png(width, height, rows):
    """Produce a minimal RGBA PNG from pixel rows."""
    def chunk(ctype, data):
        c = ctype + data
        return struct.pack(">I", len(data)) + c + struct.pack(">I", zlib.crc32(c) & 0xFFFFFFFF)

    raw = b""
    for row in rows:
        raw += b"\x00" + b"".join(row)  # filter byte 0 (None) per row

    ihdr = struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)  # 8-bit RGBA
    return (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", ihdr)
        + chunk(b"IDAT", zlib.compress(raw, 9))
        + chunk(b"IEND", b"")
    )

png_data = make_png(W, H, pixels)
with open("icon.png", "wb") as f:
    f.write(png_data)

print(f"icon.png written ({len(png_data)} bytes)")
