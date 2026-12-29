"""Separate what can change from each room picture.

Reads the reduced rooms in art/rooms, cuts out the movable pieces, paints over the holes
they leave, and writes clean backgrounds to assets/rooms and the pieces to assets/pieces.

Usage: python tools/make_rooms.py
"""
import random
from pathlib import Path
from PIL import Image, ImageDraw

SRC, ROOMS, PIECES, VIEWS = Path("art/rooms"), Path("assets/rooms"), Path("assets/pieces"), Path("assets/views")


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


def hexes(text):
    return {tuple(bytes.fromhex(h)) for h in text.split()}


def new(name, size, draw):
    """Draw a small piece from scratch on a see-through sheet."""
    p = Image.new("RGBA", size, (0, 0, 0, 0))
    draw(ImageDraw.Draw(p), p)
    p.save(PIECES / f"{name}.png")


def c(text):
    return tuple(bytes.fromhex(text)) + (255,)


SMALL = ["#.#/#.#/.#.", "##./#../##.", ".#./#.#/#.#", "#../#../###", "###/.#./.#.", "##./#.#/##.", ".##/#../.##", "#.#/##./#.#", ".#./.#./.#.", "##./.#./.##"]


def scratches(d, x, y, words, colour, dark="08080d"):
    """Carved writing seen from across a room: words of tiny uneven letters with a dark lower edge."""
    rnd = random.Random(words[0] * 7 + x)
    for n in words:
        for _ in range(n):
            rows, drop = rnd.choice(SMALL).split("/"), rnd.choice((0, 0, 0, 1))
            for edge, tone in ((1, dark), (0, None)):
                for dy, row in enumerate(rows):
                    for dx, mark in enumerate(row):
                        if mark == "#":
                            d.point((x + dx, y + dy + drop + edge), fill=c(tone or rnd.choice((colour, colour, "8b8d95"))))
            x += 4
        x += 2


def patch(im, box, source):
    """Cover a hole with another part of the same wall."""
    im.paste(im.crop((source[0], source[1], source[0] + box[2] - box[0], source[1] + box[3] - box[1])), box[:2])


def landing_extra(im):
    new("labels_carved", (43, 8), lambda d, p: [scratches(d, x, 1, [3], "f4e8c4") for x in (3, 18, 33)])

    def doors(d, p):
        # The two halves slide apart and leave a dark way through.
        door = im.crop((11, 56, 53, 105)).convert("RGBA")
        d.rectangle((0, 0, 41, 48), fill=c("08080d"))
        d.rectangle((12, 40, 29, 48), fill=c("14141c"))
        d.line([(14, 40), (27, 40)], fill=c("22222c"))
        p.paste(door.crop((14, 0, 21, 49)), (0, 0))
        p.paste(door.crop((21, 0, 28, 49)), (35, 0))
    new("doors_open", (42, 49), doors)


def workshop(im):
    piece(im, "pen", (24, 69, 64, 79))
    piece(im, "tape", (82, 65, 107, 81))
    # The wall behind them, then the bench top.
    patch(im, (24, 69, 64, 76), (24, 58))
    patch(im, (82, 65, 107, 76), (82, 53))
    for y in range(76, 82):
        row = [im.getpixel((x, y)) for x in range(66, 80)]
        for x in list(range(24, 64)) + list(range(82, 107)):
            im.putpixel((x, y), row[x % len(row)])


def garden(im):
    pan = im.crop((181, 60, 205, 85)).transpose(Image.FLIP_LEFT_RIGHT).convert("RGBA")
    pan.save(PIECES / "pan_full.png")


def crew(im):
    # The jet of vapour: a band rising to the right from the crack, taken by brightness.
    jet, holes = Image.new("RGBA", (66, 44), (0, 0, 0, 0)), set()
    for y in range(jet.height):
        for x in range(jet.width):
            gx, gy = 222 + x, 26 + y
            middle, half = 62 - 0.60 * x, 8 + 0.14 * x
            grille = gx < 256 and gy < 45 or gx > 262 and gy > 43
            if abs(gy - middle) < half and not grille:
                holes.add((gx, gy))
            if (gx, gy) in holes and sum(im.getpixel((gx, gy))) > 250:
                jet.putpixel((x, y), im.getpixel((gx, gy)) + (255,))
    jet.save(PIECES / "vapour.png")
    # Behind it is flat wall panelling, so each hole takes the nearest clean pixel above it, then below.
    wall = hexes("1c1212 35211b 3e3733 45442c 55352a 242416 14141c")
    clean = im.copy()
    for x, y in holes:
        if (x - 220) ** 2 + (y - 63) ** 2 < 15 ** 2:
            clean.putpixel((x, y), (8, 8, 13))
            continue
        if (x - 220) ** 2 + (y - 63) ** 2 < 20 ** 2:        # the window's rim: use its mirror image
            clean.putpixel((x, y), im.getpixel((440 - x, y)))
            continue
        for step in range(1, 40):
            for ny in (y + step, y - step):
                if (x, ny) not in holes and 20 < ny < 66 and im.getpixel((x, ny)) in wall:
                    clean.putpixel((x, y), im.getpixel((x, ny)))
                    break
            else:
                continue
            break
    im.paste(clean)

    def cross(d, p):
        for line in ([(2, 2), (26, 24)], [(26, 3), (3, 25)]):
            d.line(line, fill=c("4a4b55"), width=6)
            d.line(line, fill=c("8b8d95"), width=4)
            d.line([(line[0][0], line[0][1] - 1), (line[1][0], line[1][1] - 1)], fill=c("b9bbbf"))
    new("tape_cross", (29, 28), cross)

    def hatch(d, p):
        d.rectangle((0, 0, 37, 57), fill=c("08080d"))
        d.rectangle((9, 48, 28, 57), fill=c("14141c"))
        d.rectangle((0, 0, 4, 57), fill=c("62564e"))
        d.rectangle((33, 0, 37, 57), fill=c("62564e"))
        d.line([(5, 0), (5, 57)], fill=c("3e3733"))
        d.line([(32, 0), (32, 57)], fill=c("3e3733"))
    new("hatch_open", (38, 58), hatch)
    new("told", (14, 6), lambda d, p: scratches(d, 1, 0, [4], "f4e8c4"))


def chamber(im):
    # The lit blue lamp becomes its own piece. A copy in amber, moved to the other lamp, is the amber one.
    blue = hexes("2c62e0 9cc6ff 12307a b9bbbf d8c896 f4e8c4")
    calm = {"2c62e0": "22222c", "9cc6ff": "34353f", "12307a": "14141c"}
    amber = {"2c62e0": "a85a08", "9cc6ff": "f09a1c", "12307a": "4a3214", "b9bbbf": "ffd98a", "d8c896": "ffd98a", "f4e8c4": "ffd98a"}
    box = (200, 28, 262, 124)
    lit = im.crop(box).convert("RGBA")
    px = lit.load()
    lamp = Image.new("RGBA", lit.size, (0, 0, 0, 0))
    other = Image.new("RGBA", (62, 96), (0, 0, 0, 0))
    for y in range(lit.height):
        for x in range(lit.width):
            h = "%02x%02x%02x" % px[x, y][:3]
            bulb = 18 <= x <= 30 and 8 <= y <= 26
            if h in calm or bulb and px[x, y][:3] in blue:
                lamp.putpixel((x, y), px[x, y])
                if x < 56:
                    other.putpixel((x, y), c(amber.get(h, "f09a1c")))
                im.putpixel((box[0] + x, box[1] + y), tuple(bytes.fromhex(calm.get(h, "4a4b55"))))
    lamp.save(PIECES / "lamp_blue.png")
    other.save(PIECES / "lamp_amber.png")
    # The amber lamp's faint glow on the wall belongs to the lit lamp too.
    for y in range(30, 90):
        for x in range(70, 122):
            h = "%02x%02x%02x" % im.getpixel((x, y))
            if h in ("a85a08", "7d5518", "b07f22", "55352a", "7a4e38") and not 36 < x < 92:
                im.putpixel((x, y), tuple(bytes.fromhex("34353f" if h in ("a85a08", "7d5518", "b07f22") else "22222c")))

    def slot(d, p):
        d.rectangle((0, 0, 10, 16), fill=c("08080d"))
        d.line([(0, 0), (0, 16)], fill=c("22222c"))
        d.line([(10, 0), (10, 16)], fill=c("22222c"))
        d.line([(3, 16), (7, 16)], fill=c("4a4b55"))
    new("slot_empty", (11, 17), slot)
    new("cores_carved", (58, 7), lambda d, p: [scratches(d, x, 1, [4], "f4e8c4") for x in (3, 17, 31, 45)])

    def door(d, p):
        d.polygon([(5, 0), (33, 0), (39, 6), (39, 50), (0, 50), (0, 6)], fill=c("08080d"))
        d.polygon([(10, 44), (29, 44), (33, 50), (6, 50)], fill=c("1d1030"))
        d.line([(10, 44), (29, 44)], fill=c("281c34"))
        d.rectangle((0, 6, 3, 50), fill=c("45442c"))        # the leaf, swung inward, seen edge on
        d.line([(4, 5), (4, 50)], fill=c("22222c"))
        for y in (14, 40):
            d.rectangle((1, y, 3, y + 3), fill=c("676973"))
    new("bridge_door_open", (40, 51), door)


def bridge(im):
    new("message_carved", (80, 8), lambda d, p: scratches(d, 2, 1, [5, 3, 6, 2, 5, 3], "f4e8c4"))
    new("offer_carved", (44, 7), lambda d, p: scratches(d, 1, 0, [4, 3, 5], "f4e8c4"))


def creature():
    """The Lodger, from its approved concept at real size: wrapped round the pipe, and gliding."""
    sheet = Image.open("docs/concepts/lodger.png").convert("RGB")
    sheet = sheet.resize((sheet.width // 4, sheet.height // 4), Image.NEAREST)
    back = sheet.getpixel((0, 0))
    for name, box in {"lodger_wrapped": (9, 11, 29, 50), "lodger_hover": (89, 14, 141, 50)}.items():
        p = sheet.crop(box).convert("RGBA")
        p.putdata([(0, 0, 0, 0) if q[:3] == back else q for q in p.get_flattened_data()])
        p = p.crop(p.getbbox())
        p.save(PIECES / f"{name}.png")
        print(name, p.size)


def views():
    """Placeholder pictures of the station from outside, until its real art is made."""
    VIEWS.mkdir(exist_ok=True)
    rnd = random.Random(73)
    sky = Image.new("RGB", (320, 180), (8, 8, 13))
    d = ImageDraw.Draw(sky)
    for _ in range(170):
        sky.putpixel((rnd.randrange(320), rnd.randrange(180)), rnd.choice([c("34353f"), c("4a4b55"), c("676973"), c("b9bbbf")])[:3])
    d.ellipse((196, 92, 420, 316), fill=c("4a3214")[:3])
    d.ellipse((206, 100, 430, 324), fill=c("35211b")[:3])
    d.ellipse((226, 116, 450, 340), fill=c("1c1212")[:3])
    sky.save(VIEWS / "gone.png")

    station = Image.new("RGBA", (190, 90), (0, 0, 0, 0))
    d = ImageDraw.Draw(station)
    tones = ["22222c", "34353f", "3e3733", "281c34", "242416", "35211b", "45442c", "4a4b55"]
    for i in range(73):     # one hull each
        x, y = min(170, max(20, rnd.gauss(95, 38))), min(75, max(15, rnd.gauss(45, 13)))
        w, h = rnd.randrange(10, 40), rnd.randrange(4, 13)
        if rnd.random() < 0.25:
            w, h = h, w
        box = [int(v) for v in (max(0, x - w / 2), max(0, y - h / 2), min(189, x + w / 2), min(89, y + h / 2))]
        d.rectangle(box, fill=c(rnd.choice(tones)))
        d.line([(box[0], box[1]), (box[2], box[1])], fill=c(rnd.choice(["4a4b55", "62564e", "676973"])))
        d.line([(box[0], box[3]), (box[2], box[3])], fill=c("08080d"))
        if rnd.random() < 0.12:
            d.point(((box[0] + box[2]) // 2, (box[1] + box[3]) // 2), fill=c("dcae4a"))

    def scene(name, body, at, extra=None):
        out = sky.copy()
        out.paste(body, at, body)
        if extra:
            extra(ImageDraw.Draw(out))
        out.save(VIEWS / f"{name}.png")

    def burn(d):
        for y, long in ((82, 34), (95, 44), (108, 30)):
            for i, tone in enumerate(("12307a", "2c62e0", "9cc6ff")):
                d.line([(92 - long + i * 10, y), (92, y)], fill=c(tone)[:3], width=5 - i * 2)
    scene("outside", station, (84, 56))
    scene("outside_burn", station, (84, 56), burn)
    # Folded once down the middle, then again.
    once = Image.new("RGBA", (95, 90), (0, 0, 0, 0))
    left = station.crop((0, 0, 95, 90))
    right = station.crop((95, 0, 190, 90)).transpose(Image.FLIP_LEFT_RIGHT)
    once.paste(left, (0, 0), left)
    once.paste(right, (0, 0), right)
    scene("fold_1", once, (132, 56), lambda d: d.line([(226, 60), (226, 142)], fill=c("c55f2e")[:3]))
    twice = once.crop((0, 0, 95, 45)).resize((48, 45), Image.NEAREST)
    scene("fold_2", twice, (156, 78), lambda d: d.line([(156, 123), (203, 123)], fill=c("c55f2e")[:3]))


for folder in (ROOMS, PIECES):
    folder.mkdir(exist_ok=True)
for name, work in {"landing-hall": landing, "workshop": workshop, "garden": garden, "crew-hall": crew, "chamber": chamber, "bridge": bridge}.items():
    picture = Image.open(SRC / f"{name}.png").convert("RGB")
    if name == "landing-hall":
        landing_extra(picture)
    work(picture)
    picture.save(ROOMS / f"{name}.png", optimize=True)
    print(name, "done")
creature()
views()
