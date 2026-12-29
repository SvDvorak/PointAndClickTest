"""Separate what can change from each room picture.

Reads the reduced rooms in art/rooms, cuts out the movable pieces, paints over the holes
they leave, and writes clean backgrounds to assets/rooms and the pieces to assets/pieces.

Usage: python tools/make_rooms.py
"""
from pathlib import Path
from PIL import Image

SRC, ROOMS, PIECES = Path("art/rooms"), Path("assets/rooms"), Path("assets/pieces")


def piece(im, name, box, keep=None):
    """Cut a piece out. keep(colour) says which pixels belong to it."""
    p = im.crop(box).convert("RGBA")
    if keep:
        p.putdata([c if keep("%02x%02x%02x" % c[:3]) else (0, 0, 0, 0) for c in p.get_flattened_data()])
    p.save(PIECES / f"{name}.png")


def landing(im):
    piece(im, "battery", (77, 91, 85, 101), lambda c: c in {"b07f22", "7d5518", "4a3214", "62564e", "45442c", "dcae4a"})
    piece(im, "cup", (200, 75, 206, 82), lambda c: c not in {"08080d", "1c1212", "35211b"})
    im.paste((8, 8, 13), (77, 91, 85, 101))
    im.paste((28, 18, 18), (78, 99, 84, 101))
    im.paste(im.crop((208, 75, 214, 83)), (200, 75))


for name, work in {"landing-hall": landing}.items():
    picture = Image.open(SRC / f"{name}.png").convert("RGB")
    work(picture)
    picture.save(ROOMS / f"{name}.png", optimize=True)
    print(name, "done")
