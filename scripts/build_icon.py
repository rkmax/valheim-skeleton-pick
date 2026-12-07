"""Draws package/thunderstore/icon.png (256x256, the size Thunderstore asks for)."""
from pathlib import Path

from PIL import Image, ImageDraw

S, K = 256, 4  # drawn at 4x and scaled down, for smooth edges
INK = (10, 12, 16, 255)
img = Image.new("RGBA", (S * K, S * K), (38, 44, 52, 255))
d = ImageDraw.Draw(img)


def xy(pts):
    return [(x * K, y * K) for x, y in pts]


def shape(pts, color):
    d.polygon(xy(pts), fill=color, outline=INK, width=5 * K)


def disc(cx, cy, rx, color, ry=None):
    ry = rx if ry is None else ry
    d.ellipse(xy([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=color, outline=INK, width=5 * K)


# map grid
for i in range(0, S, 32):
    d.line(xy([(i, 0), (i, S)]), fill=(52, 60, 70, 255), width=2 * K)
    d.line(xy([(0, i), (S, i)]), fill=(52, 60, 70, 255), width=2 * K)

BONE = (232, 226, 206, 255)
WHITE = (236, 239, 244, 255)

# skull
d.rounded_rectangle(xy([(100, 140), (156, 198)]), radius=14 * K, fill=BONE, outline=INK, width=5 * K)
disc(128, 112, 56, BONE, ry=52)
d.rectangle(xy([(104, 136), (152, 154)]), fill=BONE)
disc(106, 114, 15, INK, ry=17)
disc(150, 114, 15, INK, ry=17)
shape([(128, 136), (121, 150), (135, 150)], INK)
for x in (115, 128, 141):
    d.line(xy([(x, 166), (x, 196)]), fill=INK, width=5 * K)

# pick one: selector arrows either side
for side in (-1, 1):
    shape([(128 + side * 112, 128), (128 + side * 80, 96), (128 + side * 80, 160)], WHITE)

out = Path(__file__).resolve().parent.parent / "package" / "thunderstore" / "icon.png"
out.parent.mkdir(parents=True, exist_ok=True)
img.resize((S, S), Image.LANCZOS).save(out)
print(out)
