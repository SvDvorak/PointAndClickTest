"""Turn concept images into game-sized previews with one fixed 48-colour palette.

Usage: python tools/reduce_art.py docs/concepts/source docs/concepts [art/rooms]
Rooms become 320x156 and sprites a fixed height. Previews are saved at 4x with hard pixel edges.
With a third folder, the rooms are also saved there at real size for the game.
"""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter, ImageFont

SRC, OUT = Path(sys.argv[1]), Path(sys.argv[2])
ROOMS = ["landing-hall", "workshop", "garden", "crew-hall", "chamber", "bridge"]
VIEWS = ["outside"]                              # fill the whole screen
SPRITES = {"teo": (48, 99), "lodger": (40, 50)}  # largest height, largest width
ROOM, SCREEN, ZOOM = (320, 156), (320, 180), 4
# Hand lighting before the colours are reduced: (left, top, right, bottom, brightness).
# Raises clues that would sink into the dark, and dims floors that would hide Teo.
LIGHT = {
    "landing-hall": [(284, 8, 320, 108, 1.6), (8, 48, 66, 108, 1.35)],
    "workshop": [(222, 26, 320, 108, 1.7), (0, 108, 200, 156, 0.8)],
    "garden": [(0, 112, 320, 156, 0.85), (238, 74, 278, 112, 1.35), (100, 92, 136, 106, 1.25)],
    "crew-hall": [(0, 114, 320, 156, 0.72)],
    "chamber": [(0, 110, 320, 156, 0.8), (38, 92, 98, 104, 1.2), (136, 42, 184, 82, 1.7)],
    "outside": [(100, 40, 310, 122, 1.35)],
    "bridge": [(188, 18, 318, 88, 1.9), (0, 0, 320, 156, 1.15)],
}

# Chosen by hand. The lamp colours are used only in Tiller's chamber.
LAMPS = "a85a08 f09a1c ffd98a 12307a 2c62e0 9cc6ff"
SHARED = """
08080d 14141c 22222c 34353f 4a4b55 676973 8b8d95 b9bbbf
1c1212 35211b 55352a 7a4e38 a07050
3e3733 62564e
4a3214 7d5518 b07f22 dcae4a
3c1219 6e1f28 a5343a
8a3a20 c55f2e e98b48 c9824e eeb07a
10200f 203a18 3a5e20 5fa377
242416 45442c 4e6438 747d4a
1d1030 281c34 321c4c 4d2e6c
56647c
d8c896 f4e8c4
"""
# Each picture uses only part of the palette, so its own colours survive the reduction.
LEAVE_OUT = {
    "workshop": "45442c 4e6438 747d4a 242416 281c34 1d1030",
    "garden": "1c1212 14141c 22222c 34353f 3e3733 281c34 1d1030 6e1f28 3c1219",
    "crew-hall": "4e6438 203a18 3a5e20 10200f 281c34 1d1030",
    "chamber": "281c34 1d1030 321c4c 4d2e6c",
    "bridge": "14141c 22222c 34353f 3e3733 242416 45442c 4e6438 747d4a 5fa377 10200f 203a18 3a5e20",
    "outside": "14141c 3c1219 6e1f28 a5343a 10200f 203a18 3a5e20 5fa377 e98b48 c55f2e",
    "lodger": "3c1219 6e1f28 a5343a 4a3214 7d5518 55352a 7a4e38 3e3733 45442c 242416",
}


def room(name, size=ROOM):
    im = Image.open(SRC / f"{name}.png").convert("RGB")
    h = round(im.width * size[1] / size[0])
    top = max(0, (im.height - h) // 2)
    im = im.crop((0, top, im.width, min(im.height, top + h))).resize(size, Image.BOX)
    for *box, level in LIGHT.get(name, []):
        soft = Image.new("L", size, 0)
        soft.paste(255, box)
        soft = soft.filter(ImageFilter.GaussianBlur(3))  # no hard edge around the light
        im = Image.composite(ImageEnhance.Brightness(im).enhance(level), im, soft)
    return im


def figures(name):
    """Split a sheet into its separate figures by finding empty columns."""
    im = Image.open(SRC / f"{name}.png").convert("RGBA")
    solid = im.getchannel("A").point(lambda v: 255 if v > 127 else 0)
    im.putalpha(solid)
    cols = [solid.crop((x, 0, x + 1, im.height)).getbbox() is not None for x in range(im.width)]
    runs, start = [], None
    for x, on in enumerate(cols + [False]):
        if on and start is None:
            start = x
        elif not on and start is not None:
            if x - start > im.width // 40:
                runs.append((start, x))
            start = None
    crops = [im.crop((a, 0, b, im.height)) for a, b in runs]
    crops = [c.crop(c.getchannel("A").getbbox()) for c in crops]
    tall, wide = SPRITES[name]
    scale = min(tall / max(c.height for c in crops), wide / max(c.width for c in crops))
    out = []
    for c in crops:
        c = c.convert("RGBa").resize((max(1, round(c.width * scale)), max(1, round(c.height * scale))), Image.BOX).convert("RGBA")
        c.putalpha(c.getchannel("A").point(lambda v: 255 if v > 127 else 0))
        out.append(c)
    return out


def make_palette(text):
    rgb = [tuple(bytes.fromhex(h)) for h in text.split()]
    pal = Image.new("P", (1, 1))
    pal.putpalette([v for c in (rgb + [rgb[0]] * (256 - len(rgb))) for v in c])
    return pal


def to_palette(im, pal):
    flat = im.convert("RGB").quantize(palette=pal, dither=Image.Dither.NONE).convert("RGB")
    if im.mode == "RGBA":
        flat.putalpha(im.getchannel("A"))
    return flat


def save(im, name):
    im.resize((im.width * ZOOM, im.height * ZOOM), Image.NEAREST).save(OUT / f"{name}.png", optimize=True)


def sheet(frames, pad=10):
    w, h = sum(f.width + pad for f in frames) + pad, max(f.height for f in frames) + 2 * pad
    im, x = Image.new("RGB", (w, h), (58, 62, 72)), pad
    for f in frames:
        im.paste(f, (x, h - pad - f.height), f)
        x += f.width + pad
    return im


rooms = {n: room(n) for n in ROOMS} | {n: room(n, SCREEN) for n in VIEWS}
sprites = {n: figures(n) for n in SPRITES}
assert len(set((SHARED + LAMPS).split())) == 48


def palette_for(name):
    colours = (SHARED + (LAMPS if name == "chamber" else "")).split()
    return make_palette(" ".join(c for c in colours if c not in LEAVE_OUT.get(name, "").split()))


rooms = {n: to_palette(i, palette_for(n)) for n, i in rooms.items()}
sprites = {n: [to_palette(f, palette_for(n)) for f in fs] for n, fs in sprites.items()}
for n, i in rooms.items():
    save(i, n)
    if len(sys.argv) > 3:
        i.save(Path(sys.argv[3]) / f"{n}.png", optimize=True)
for n, fs in sprites.items():
    save(sheet(fs), n)

# Mock game screen: room, Teo at real size, text line and inventory bar.
scr = Image.new("RGB", SCREEN, (10, 11, 16))
scr.paste(rooms["landing-hall"], (0, 0))
teo = sprites["teo"][min(1, len(sprites["teo"]) - 1)]
scr.paste(teo, (150, 138 - teo.height), teo)
d = ImageDraw.Draw(scr)
font = getattr(ImageFont, "load_default_imagefont", ImageFont.load_default)()
d.line([(0, 156), (319, 156)], fill=(70, 66, 58))
for i in range(8):
    d.rectangle([4 + i * 22, 159, 22 + i * 22, 177], outline=(56, 58, 66))
line = "Use engraving pen on lever labels"
x = (320 - len(line) * 6) // 2
for dx, dy in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
    d.text((x + dx, 144 + dy), line, font=font, fill=(8, 8, 13))
d.text((x, 144), line, font=font, fill=(185, 187, 191))
save(scr, "mock-screen")

used = set()
for i in rooms.values():
    used |= {c for _, c in i.getcolors(65536)}
spare = [c for c in (SHARED + LAMPS).split() if tuple(bytes.fromhex(c)) not in used]
print("unused in rooms:", " ".join(spare))
print("room colours in use:", len(used), "| figures:", {n: [f.size for f in fs] for n, fs in sprites.items()})
