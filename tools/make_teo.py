"""Build Teo's animation frames from her approved concept sheet.

Head and body are kept exactly as drawn. Arms and legs are posed from joints and painted
in the same palette, so frames match each other. Feet are placed first and the knees
follow, which keeps a planted foot still on the floor.

Usage: python tools/make_teo.py docs/concepts/teo.png assets/sprites
Writes teo.png (one row of frames) and teo.txt (name, first frame, number of frames).
"""
import math
import sys
from pathlib import Path
from PIL import Image

SHEET, OUT = Path(sys.argv[1]), Path(sys.argv[2])
W, H, FLOOR, MID = 40, 54, 52, 20        # frame size, row under the soles, centre column
THIGH, SHIN, HIP = 8.2, 8.2, 16.4        # leg lengths, and hip height above the ankle
STRIDE = 8                               # a planted foot travels this far each way: 32 px per cycle
BACK = (58, 62, 72)                      # the sheet's background


def rgb(h):
    return tuple(bytes.fromhex(h)) + (255,)


INK = rgb("1c1212")
NEAR = dict(lit=rgb("676973"), main=rgb("56647c"), dark=rgb("4a4b55"))
FAR = dict(lit=rgb("4a4b55"), main=rgb("34353f"), dark=rgb("34353f"))
BOOT = dict(lit=rgb("7a4e38"), main=rgb("55352a"), dark=rgb("35211b"))
BOOT_FAR = dict(lit=rgb("35211b"), main=rgb("35211b"), dark=rgb("35211b"))
SLEEVE = dict(lit=rgb("b07f22"), main=rgb("b07f22"), dark=rgb("7d5518"))
SLEEVE_FAR = dict(lit=rgb("7d5518"), main=rgb("4a3214"), dark=rgb("4a3214"))
CUFF = dict(lit=rgb("55352a"), main=rgb("55352a"), dark=rgb("35211b"))
SKIN = dict(lit=rgb("eeb07a"), main=rgb("c9824e"), dark=rgb("a07050"))
SKIN_FAR = dict(lit=rgb("7a4e38"), main=rgb("7a4e38"), dark=rgb("7a4e38"))


def cut(x0, x1):
    """One figure from the 4x sheet, at real size, with the background removed."""
    im = Image.open(SHEET).convert("RGBA")
    im = im.resize((im.width // 4, im.height // 4), Image.NEAREST).crop((x0, 10, x1, 58))
    im.putdata([(0, 0, 0, 0) if p[:3] == BACK else p for p in im.get_flattened_data()])
    return im


def limb(im, points, radius, tone, ink=True):
    """A bent tube through the points, lit from the front (right), with a dark outline."""
    for y in range(H):
        for x in range(W):
            best = None
            for (ax, ay), (bx, by) in zip(points, points[1:]):
                dx, dy = bx - ax, by - ay
                n = dx * dx + dy * dy or 1e-9
                t = max(0, min(1, ((x - ax) * dx + (y - ay) * dy) / n))
                px, py = x - ax - t * dx, y - ay - t * dy
                d = math.hypot(px, py)
                if best is None or d < best[0]:
                    best = (d, px)
            if best[0] <= radius:
                side = best[1] / radius
                im.putpixel((x, y), tone["lit"] if side > 0.45 else tone["dark"] if side < -0.4 else tone["main"])
            elif ink and best[0] <= radius + 1 and im.getpixel((x, y))[3] == 0:
                im.putpixel((x, y), INK)


def outline_first(im, draw):
    """Draw a part on its own layer so its outline separates it from what is behind."""
    layer = Image.new("RGBA", im.size)
    draw(layer)
    im.alpha_composite(layer)


def knee(hip, ankle):
    dx, dy = ankle[0] - hip[0], ankle[1] - hip[1]
    d = min(math.hypot(dx, dy), THIGH + SHIN - 0.01)
    a = math.acos((THIGH ** 2 + d * d - SHIN ** 2) / (2 * THIGH * d))
    base = math.atan2(dy, dx) - a        # minus: the knee bends towards the front
    return hip[0] + THIGH * math.cos(base), hip[1] + THIGH * math.sin(base)


def leg(im, hip, foot, pitch, tone, boot):
    ankle = (MID + foot[0], FLOOR - 5 - foot[1])
    c, s = math.cos(pitch), math.sin(pitch)
    turn = lambda x, y: (ankle[0] + x * c - y * s, ankle[1] + x * s + y * c)
    outline_first(im, lambda l: (limb(l, [turn(-1.2, 2.6), turn(3.8, 2.8)], 1.5, boot), limb(l, [ankle, turn(0, 1.8)], 2.2, boot)))
    bend = knee(hip, ankle)
    outline_first(im, lambda l: limb(l, [hip, bend, ankle], 2.3, tone))
    shaft = tuple(a + (k - a) * 0.3 for a, k in zip(ankle, bend))
    outline_first(im, lambda l: limb(l, [ankle, shaft], 2.3, boot))


def arm(im, shoulder, upper, fore, far=False):
    """Angles are in degrees from hanging straight down, positive to the front."""
    p = lambda o, a, n: (o[0] + n * math.sin(math.radians(a)), o[1] + n * math.cos(math.radians(a)))
    elbow = p(shoulder, upper, 7)
    wrist, tip = p(elbow, fore, 4), p(elbow, fore, 7.5)
    outline_first(im, lambda l: limb(l, [wrist, tip], 1.3, SKIN_FAR if far else SKIN))
    outline_first(im, lambda l: limb(l, [elbow, wrist], 1.9, BOOT_FAR if far else CUFF))
    outline_first(im, lambda l: limb(l, [shoulder, elbow], 2.0, SLEEVE_FAR if far else SLEEVE))


def side_body():
    """Head and torso from the sheet, without the painted arm and legs."""
    im = cut(41, 60)
    px = im.load()
    for y in range(48):
        for x in range(19):
            if y >= 27 or (y >= 26 and x > 12):
                px[x, y] = (0, 0, 0, 0)
    rows = ["1c1212", "4a3214", "7d5518", "7d5518", "b07f22", "b07f22", "7d5518", "1c1212"]
    for y in range(12, 27):
        for x in range(5, 11):           # the painted sleeve becomes plain jacket
            if y >= 14:
                px[x, y] = rgb("7d5518" if x > 6 else "4a3214")
    for y in range(20, 27):
        for i, h in enumerate(rows):
            px[4 + i, y] = rgb(h if y < 24 else ("35211b" if h not in ("1c1212",) else h))
    for i in range(8):
        px[4 + i, 27] = INK
    # One dark pixel for the eye and a tired shadow under it.
    for x, y, h in [(14, 7, "7a4e38"), (15, 7, "a07050"), (16, 7, "1c1212"), (14, 8, "a07050"), (15, 8, "7a4e38"), (16, 8, "7a4e38"), (14, 6, "55352a"), (15, 6, "35211b")]:
        px[x, y] = rgb(h)
    return im


POUCH = cut(41, 60).crop((1, 26, 5, 32))
BODY = side_body()


def side(near, far, near_arm, far_arm, drop=0.0, lean=0.0):
    """near/far: (forward, lift, pitch) of each foot. drop lowers the hips, lean tips the body forward."""
    im = Image.new("RGBA", (W, H))
    hip_y = FLOOR - 5 - HIP + 0.4 + drop
    hip = (MID, hip_y)
    top = round(hip_y) - 28               # where the body picture starts
    slide = lambda y: round(lean * (28 - y) / 28)
    shoulder = (MID + slide(14), top + 15)
    arm(im, (shoulder[0] + 1, shoulder[1]), *far_arm, far=True)
    leg(im, (hip[0] + 0.6, hip[1]), far[:2], far[2], FAR, BOOT_FAR)
    leg(im, hip, near[:2], near[2], NEAR, BOOT)
    for y in range(BODY.height):
        row = BODY.crop((0, y, BODY.width, y + 1))
        im.alpha_composite(row, (MID - 8 + slide(y), max(0, top + y))) if 0 <= top + y < H else None
    im.alpha_composite(POUCH, (MID - 6, top + 26))
    arm(im, shoulder, *near_arm)
    return im


def step(p):
    """Foot position at phase p: planted for the first half, swinging forward in the second."""
    p %= 1
    if p < 0.5:
        x = STRIDE * (1 - 4 * p)
        pitch = -0.35 if p < 0.06 else 0.45 * max(0, (p - 0.36) / 0.14)
        lift = 1.6 * max(0, (p - 0.36) / 0.14)
        return x, lift, pitch
    q = (p - 0.5) * 2
    x = -STRIDE * math.cos(math.pi * q)
    return x, 1.6 * (1 - q) + 3.2 * math.sin(math.pi * q), 0.55 * (1 - q) - 0.35 * q


def walk(i, n=8):
    p = i / n
    swing = math.cos(2 * math.pi * p)
    bob = 1.0 * abs(math.cos(2 * math.pi * p))     # lowest when the legs are apart
    return side(step(p), step(p + 0.5), (-24 * swing, -24 * swing + 16), (24 * swing, 24 * swing + 16), drop=bob + 0.6, lean=1.5)


STAND = ((1.5, 0, 0), (-2.5, 0, 0))
FRAMES = [
    ("walk", [walk(i) for i in range(8)]),
    ("stand", [side(*STAND, (2, 8), (-4, 4)), side(*STAND, (3, 10), (-3, 5), lean=0.6)]),
    ("reach", [side(*STAND, (35, 70), (-6, 4), lean=1.5), side((3, 0, 0), (-3, 0, 0), (62, 82), (-10, 0), lean=3)]),
    ("crouch", [side((3, 0, 0), (-3, 0, 0), (30, 40), (0, 20), drop=3, lean=4), side((4, 0, 0), (-4, 1, 0.3), (40, 25), (10, 30), drop=6, lean=7)]),
    ("stagger", [side((8, 0, 0), (-7, 0, 0), (70, 95), (-60, -40), drop=3, lean=-3), side((7, 0, 0), (-8, 0, 0), (-40, -10), (75, 100), drop=3.5, lean=5)]),
]


def still(x0, x1, shift=0):
    """The front and back views, with the trousers in the same tones as the walk."""
    im = cut(x0, x1)
    swap = {rgb("4a4b55"): NEAR["main"], rgb("62564e"): NEAR["dark"]}
    for y in range(26, 42):
        for x in range(im.width):
            p = im.getpixel((x, y))
            if p in swap:
                im.putpixel((x, y), swap[p])
    out = Image.new("RGBA", (W, H))
    if shift:                                       # breathing: everything above the belt sinks one row
        top = im.crop((0, 0, im.width, 24))
        im.paste((0, 0, 0, 0), (0, 0, im.width, 1))
        im.paste(top, (0, 1))
    out.alpha_composite(im, (MID - im.width // 2, FLOOR - 48))
    return out


def climb(i):
    """Seen from behind, one hand and the opposite foot higher than the other."""
    im, up = Image.new("RGBA", (W, H)), (-1 if i else 1)
    back = cut(70, 91)
    for s in (-1, 1):
        high = s == up
        foot = 7 if high else 0
        outline_first(im, lambda l: limb(l, [(MID + 3 * s, FLOOR - 21), (MID + 4.5 * s, FLOOR - 13 - foot / 2), (MID + 3.5 * s, FLOOR - 5 - foot)], 2.4, NEAR))
        outline_first(im, lambda l: limb(l, [(MID + 3.5 * s, FLOOR - 4 - foot), (MID + 3.5 * s, FLOOR - 2 - foot)], 2.2, BOOT))
        lift = 9 if not high else 3
        outline_first(im, lambda l: limb(l, [(MID + 6 * s, FLOOR - 26 - lift), (MID + 5 * s, FLOOR - 32 - lift)], 1.4, SKIN))
        outline_first(im, lambda l: limb(l, [(MID + 6 * s, FLOOR - 33), (MID + 8 * s, FLOOR - 28), (MID + 6.5 * s, FLOOR - 26 - lift)], 2.0, SLEEVE))
    body = back.crop((4, 0, 17, 28))
    im.alpha_composite(body, (MID - 6, FLOOR - 48))
    return im


FRAMES += [("front", [still(10, 31), still(10, 31, 1)]), ("back", [still(70, 91), still(70, 91, 1)]), ("climb", [climb(0), climb(1)])]


def carve(i, pen=True):
    """From behind, with the pen hand up against the wall. The hand travels a little between frames."""
    im = still(70, 91)
    for y in range(17, 32):                         # take the hanging right arm away
        for x in range(MID + 6, W):
            im.putpixel((x, y), (0, 0, 0, 0))
    for y in range(31, 40):                         # and its hand, but not the pouch
        for x in range(MID + 7, W):
            im.putpixel((x, y), (0, 0, 0, 0))
    for y in range(17, 31):
        if im.getpixel((MID + 5, y))[3]:
            im.putpixel((MID + 5, y), INK)
    hand = (MID + 8 + i, FLOOR - 41 + (i % 2))
    outline_first(im, lambda l: limb(l, [hand, (hand[0], hand[1] + 1)], 1.4, SKIN))
    outline_first(im, lambda l: limb(l, [(MID + 6, FLOOR - 34), (MID + 11, FLOOR - 33), (hand[0], hand[1] + 3)], 2.0, SLEEVE))
    for n, h in enumerate(("b07f22", "9cc6ff") if pen else ()):
        im.putpixel((hand[0] - 1 - n, hand[1] - 1 - n), rgb(h))
    return im


def cube(i):
    """The return cube held in front of her, lit."""
    im = side(*STAND, (22, 88), (16, 84), lean=0.8 + 0.4 * i)
    for y in range(5):
        for x in range(5):
            im.putpixel((MID + 11 + x, FLOOR - 32 + y), rgb("9cc6ff" if y == 0 or x == 0 else "12307a" if x == 4 or y == 4 else "2c62e0"))
    return im


FRAMES += [
    ("talk", [side(*STAND, (6, 40), (-4, 4)), side(*STAND, (10, 58), (-3, 5), lean=0.6), side(*STAND, (4, 28), (-3, 5), lean=0.6)]),
    ("sit", [side((9, 0, 0), (7, 0, 0), (22, 62), (16, 56), drop=8.5, lean=-0.6), side((9, 0, 0), (7, 0, 0), (23, 63), (17, 57), drop=8.8, lean=-0.2)]),
    ("carve", [carve(0), carve(1), carve(2), carve(1)]),
    ("press", [carve(0, False), carve(3, False)]),
    ("cube", [cube(0), cube(1)]),
    ("fall", [side((8, 1, 0.2), (3, 0, 0), (-50, -20), (60, 80), drop=7, lean=-5), side((11, 0, -0.4), (8, 0, -0.3), (-40, -12), (-24, 0), drop=13.5, lean=-5)]),
    ("rise", [side((4, 0, 0), (-4, 1, 0.3), (40, 25), (10, 30), drop=8, lean=7), side((3, 0, 0), (-3, 0, 0), (30, 40), (0, 20), drop=3, lean=4)]),
]

every = [f for _, fs in FRAMES for f in fs]
strip = Image.new("RGBA", (W * len(every), H))
for i, f in enumerate(every):
    strip.paste(f, (i * W, 0))
strip.save(OUT / "teo.png", optimize=True)
lines, at = [f"size {W} {H} anchor {MID} {FLOOR}"], 0
for name, fs in FRAMES:
    lines.append(f"{name} {at} {len(fs)}")
    at += len(fs)
(OUT / "teo.txt").write_text("\n".join(lines) + "\n", encoding="utf-8", newline="\n")
print(len(every), "frames,", len(set(strip.get_flattened_data())) - 1, "colours")
