"""Turn concept images into game-sized previews with one shared 48-colour palette.

Usage: python tools/reduce_art.py docs/concepts/source docs/concepts
Rooms become 320x156 and sprites a fixed height. Previews are saved at 4x with hard pixel edges.
"""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

SRC, OUT = Path(sys.argv[1]), Path(sys.argv[2])
ROOMS = ["landing-hall", "garden", "crew-hall", "chamber", "bridge"]
SPRITES = {"teo": 48, "lodger": 44}
COLOURS, ROOM, SCREEN, ZOOM = 48, (320, 156), (320, 180), 4


def room(name):
    im = Image.open(SRC / f"{name}.png").convert("RGB")
    h = round(im.width * ROOM[1] / ROOM[0])
    top = max(0, (im.height - h) // 2)
    return im.crop((0, top, im.width, min(im.height, top + h))).resize(ROOM, Image.BOX)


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
    scale = SPRITES[name] / max(c.height for c in crops)
    out = []
    for c in crops:
        c = c.convert("RGBa").resize((max(1, round(c.width * scale)), max(1, round(c.height * scale))), Image.BOX).convert("RGBA")
        c.putalpha(c.getchannel("A").point(lambda v: 255 if v > 127 else 0))
        out.append(c)
    return out


def shared_palette(images):
    strip = Image.new("RGB", (320, sum(i.height for i in images)))
    y = 0
    for i in images:
        strip.paste(i.convert("RGB").resize((320, i.height), Image.NEAREST), (0, y))
        y += i.height
    return strip.quantize(COLOURS, method=Image.Quantize.MEDIANCUT, kmeans=3, dither=Image.Dither.NONE)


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


rooms = {n: room(n) for n in ROOMS}
sprites = {n: figures(n) for n in SPRITES}
flat = [Image.composite(f, Image.new("RGBA", f.size, (20, 22, 28, 255)), f.getchannel("A")) for fs in sprites.values() for f in fs]
pal = shared_palette(list(rooms.values()) + flat)
rooms = {n: to_palette(i, pal) for n, i in rooms.items()}
sprites = {n: [to_palette(f, pal) for f in fs] for n, fs in sprites.items()}
for n, i in rooms.items():
    save(i, n)
for n, fs in sprites.items():
    save(sheet(fs), n)

# Mock game screen: room, Teo at real size, text line and inventory bar.
scr = Image.new("RGB", SCREEN, (10, 11, 16))
scr.paste(rooms["landing-hall"], (0, 0))
teo = sprites["teo"][min(1, len(sprites["teo"]) - 1)]
scr.paste(teo, (150, 146 - teo.height), teo)
d = ImageDraw.Draw(scr)
font = getattr(ImageFont, "load_default_imagefont", ImageFont.load_default)()
d.line([(0, 156), (319, 156)], fill=(70, 66, 58))
for i in range(8):
    d.rectangle([4 + i * 22, 159, 22 + i * 22, 177], outline=(56, 58, 66))
d.text((186, 162), "Look at the levers", font=font, fill=(232, 216, 176))
save(scr, "mock-screen")

used = set()
for i in rooms.values():
    used |= {c for _, c in i.getcolors(65536)}
print("room colours in use:", len(used), "| figures:", {n: [f.size for f in fs] for n, fs in sprites.items()})
