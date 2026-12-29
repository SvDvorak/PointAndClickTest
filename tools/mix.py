"""Mix what a player would hear during a walkthrough into one WAV file.

The headless run writes sounds-*.txt, a list of everything that starts, stops or changes level.
Usage: python tools/mix.py sounds-message-home.txt out.wav [from-second to-second]
"""
import sys
import wave
from pathlib import Path

import numpy as np

RATE, FOLDER = 32000, Path(__file__).resolve().parent.parent / "assets/sounds"
events = [l.split() for l in Path(sys.argv[1]).read_text(encoding="utf-8").splitlines()]
start, end = (float(v) for v in sys.argv[3:5]) if len(sys.argv) > 4 else (0, float(events[-1][0]) + 8)
total = int((float(events[-1][0]) + 80) * RATE)
mix, kept = np.zeros((total, 2), np.float32), {}


def sound(name):
    if name not in kept:
        with wave.open(str(FOLDER / f"{name}.wav")) as w:
            data = np.frombuffer(w.readframes(w.getnframes()), "<i2").reshape(-1, w.getnchannels()).astype(np.float32) / 32768
            rate = w.getframerate()
        data = np.repeat(data, 2, axis=1) if data.shape[1] == 1 else data
        if rate != RATE:
            at = np.arange(0, len(data) - 1, rate / RATE)
            data = np.stack([np.interp(at, np.arange(len(data)), data[:, c]) for c in (0, 1)], axis=1).astype(np.float32)
        kept[name] = data
    return kept[name]


def curve(changes):
    """Level at every sample, from (second, new level, seconds to get there)."""
    out, level = np.zeros(total, np.float32), 0.0
    for i, (at, to, fade) in enumerate(changes):
        a, b = int(at * RATE), int(changes[i + 1][0] * RATE) if i + 1 < len(changes) else total
        ramp = level + (to - level) * np.minimum(1, np.arange(b - a) / max(1, fade * RATE))
        out[a:b] = ramp
        level = float(ramp[-1]) if len(ramp) else level
    return out


loops, tune = {}, None
for at, what, *rest in events:
    at = float(at)
    if what == "play":
        s, a = sound(rest[0]), int(at * RATE)
        mix[a:a + len(s)] += s[:total - a] * float(rest[1])
    elif what == "loop":
        loops.setdefault(rest[0], []).append((at, float(rest[1]), float(rest[2])))
    else:
        if tune:
            name, since = tune
            s, a = sound(name), int(since * RATE)
            fade = curve([(since, 1, 0), (at, 0, float(rest[1]))])[a:a + len(s)]
            mix[a:a + len(fade)] += s[:len(fade)] * fade[:, None]
        tune = (rest[0], at) if rest[0] != "none" else None
if tune:
    s, a = sound(tune[0]), int(tune[1] * RATE)
    mix[a:a + len(s)] += s[:total - a]
for name, changes in loops.items():
    s, level = sound(name), curve(changes)
    since = int(changes[0][0] * RATE)
    mix[since:] += np.resize(s, (total - since, 2)) * level[since:, None]
cut = mix[int(start * RATE): int(end * RATE)]
with wave.open(sys.argv[2], "wb") as w:
    w.setnchannels(2)
    w.setsampwidth(2)
    w.setframerate(RATE)
    w.writeframes((np.clip(cut, -1, 1) * 32767).astype("<i2").tobytes())
loud = [20 * np.log10(max(1e-6, float(np.sqrt((p ** 2).mean())))) for p in np.array_split(cut, max(1, len(cut) // (2 * RATE)))]
print(f"{len(cut) / RATE:.0f} s, highest peak {np.abs(cut).max():.2f}, dB every 2 s: " + " ".join(f"{v:.0f}" for v in loud))
