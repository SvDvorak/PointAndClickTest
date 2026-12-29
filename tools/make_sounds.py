"""Make the game's sounds with the Sound plugin in Codex, from the list in tools/sounds.txt.

Codex gets no internet access. It asks the plugin for each clip and leaves the clip's private
link in a file. This script downloads the clip, deletes the link, and then trims, levels and
loops the sound. Raw clips are kept in art/sounds, so changing a level doesn't make a new clip.

Usage: python tools/make_sounds.py name name ...   (only these)
       python tools/make_sounds.py --all           (everything that has no raw clip yet)
       python tools/make_sounds.py --finish        (only redo the trimming and levelling)
"""
import subprocess
import sys
import tempfile
import wave
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np

ROOT = Path(__file__).resolve().parent.parent
RAW, OUT = ROOT / "art/sounds", ROOT / "assets/sounds"
HOME = Path.home()
CODEX = HOME / "AppData/Local/Programs/OpenAI/Codex/bin/codex.exe"
RATE, PER_RUN, AT_ONCE = 32000, 3, 3


def sounds():
    out = {}
    for line in (ROOT / "tools/sounds.txt").read_text(encoding="utf-8").splitlines():
        if line and line[0] != "#":
            name, kind, seconds, level, text = [p.strip() for p in line.split("|", 4)]
            out[name] = dict(kind=kind, seconds=float(seconds), level=float(level), text=text)
    return out


def make(names, listed):
    """One Codex run for a few clips. Returns a line of news for each."""
    saver = max((HOME / ".codex/plugins").rglob("audiogen/*/skills/generate-audio/scripts/save_track.py"), key=lambda p: p.parts)
    folder = Path(tempfile.mkdtemp(prefix="sounds-"))
    clips = "\n".join(f"{i}. File {n}.json, {listed[n]['seconds']} seconds: {listed[n]['text']}" for i, n in enumerate(names, 1))
    brief = f"""Use the Sound plugin (audiogen, generate-audio skill, generate_audio tool) to generate exactly {len(names)} clips, one call for each. Submit each clip once and never make a second version.

{clips}

This run has no internet access, so do NOT download anything. As soon as a clip is finished, use the node_repl js tool to write its WAV's original, complete resource_link object (including its _meta) as single-line JSON to the file named above, in the current working directory. A trusted local script reads those files afterwards and deletes them.

Never print a link, a task ID or the contents of those files. Do not synthesise sound with code, use another model, change any settings or install anything. If a clip is blocked or fails, leave it and go on with the next.

Reply with one line for each clip: its name and "ready", or the reason it failed."""
    done = subprocess.run([str(CODEX), "exec", "-m", "gpt-6.3-astra", "-c", 'model_reasoning_effort="high"', "-s", "workspace-write",
                           "--skip-git-repo-check", "--ephemeral", "--color", "never", "-C", str(folder), "-o", "last.txt", "-"],
                          input=brief, text=True, encoding="utf-8", capture_output=True, cwd=folder, timeout=1500)
    news = []
    for n in names:
        link = folder / f"{n}.json"
        if not link.exists():
            said = (folder / "last.txt").read_text(encoding="utf-8") if (folder / "last.txt").exists() else f"exit {done.returncode}"
            news.append(f"{n}: NOT MADE. {said[:300]}")
            continue
        place = folder / n
        place.mkdir()
        got = subprocess.run([sys.executable, "-I", str(ROOT / "tools/fetch_sound.py"), str(saver), str(link)], cwd=place, capture_output=True, text=True, timeout=300)
        link.unlink()
        files = list(place.rglob("*.wav"))
        if got.returncode or not files:
            news.append(f"{n}: NOT DOWNLOADED. {got.stdout.strip().splitlines()[-1][:200] if got.stdout.strip() else 'no reason given'}")
            continue
        (RAW / f"{n}.wav").write_bytes(files[0].read_bytes())
        news.append(f"{n}: made")
    return news


def read(path):
    with wave.open(str(path)) as w:
        assert w.getsampwidth() == 2, path
        data = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").reshape(-1, w.getnchannels()).astype(np.float64) / 32768
        return data, w.getframerate()


def resample(data, rate):
    if rate == RATE:
        return data
    n = round(len(data) * RATE / rate)
    spectrum = np.fft.rfft(data, axis=0)[: n // 2 + 1]
    spectrum[int(len(spectrum) * 0.95):] = 0
    return np.fft.irfft(spectrum, n, axis=0) * n / len(data)


db = lambda v: 20 * np.log10(max(v, 1e-9))


SOFTER = {"hiss": 4000, "engrave": 4500, "sign": 4500}        # too sharp next to everything else: the highest pitch to keep


def fade_out(data, fade):
    data[-fade:] *= (np.cos(np.linspace(0, np.pi, fade)) / 2 + 0.5)[:, None]


def tame(data, above):
    """Turns a loop down for the moment a spike lasts, so that no single drip or clank stands out each time round."""
    n, x = RATE // 100, np.abs(data).max(axis=1)
    x = np.resize(x, -(-len(x) // n) * n).reshape(-1, n).max(axis=1)                      # loudest value in each hundredth of a second
    x = np.max([np.roll(x, i) for i in range(-2, 5)], axis=0)
    limit = np.sqrt((data ** 2).mean()) * 10 ** (above / 20)
    gain = np.minimum(1, limit / np.maximum(x, 1e-9))
    gain = np.mean([np.roll(gain, i) for i in range(-1, 2)], axis=0)
    return data * np.interp(np.arange(len(data)) / n - 0.5, np.arange(len(gain)), gain)[:, None]


def finish(name, s):
    data, rate = read(RAW / f"{name}.wav")
    data = resample(data, rate)
    if s["kind"] != "music":
        data = data.mean(axis=1, keepdims=True)
    if name in SOFTER:
        data = filtered(data[:, 0], 40, SOFTER[name])[:, None]
    loud = np.abs(data).max(axis=1)
    if s["kind"] in ("effect", "impact"):
        on = np.flatnonzero(loud > loud.max() * 0.01)                  # 40 dB below the peak counts as silence
        if s["kind"] == "impact":
            on = on[on >= np.flatnonzero(loud > loud.max() * 0.15)[0]]
        end = on[-1] + 1600
        if name == "sign":                                              # a loud tap follows the last stroke
            end = min(end, on[0] + int(1.02 * RATE))
        data = data[max(0, on[0] - 160): end]
        data = data * 10 ** (s["level"] / 20) / np.abs(data).max()
        tail = np.abs(data[-RATE // 10:]).max() / np.abs(data).max()     # a clip that is still going when it ends needs a longer goodbye
        fade_out(data, int(len(data) * 0.4) if tail > 0.1 and len(data) > RATE else min(len(data) // 4, RATE // 12))
        data[:64] *= np.linspace(0, 1, 64)[:, None]
    else:
        if s["kind"] == "loop":
            edge, n = int(0.4 * RATE), int(1.5 * RATE)                  # drop the ends, then blend the tail into the start
            data = data[edge:-edge]
            up = np.sin(np.linspace(0, np.pi / 2, n))[:, None]
            head = data[:n] * up + data[-n:] * up[::-1]
            data = tame(np.concatenate([head, data[n:-n]]), 15)
        else:
            fade_out(data, 6 * RATE)
        level = 10 ** (s["level"] / 20) / np.sqrt((data ** 2).mean())
        data = data * min(level, 0.9 / np.abs(data).max())
    with wave.open(str(OUT / f"{name}.wav"), "wb") as w:
        w.setnchannels(data.shape[1])
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes((np.clip(data, -1, 1) * 32767).astype("<i2").tobytes())
    jump = np.abs(data[0] - data[-1]).max() if s["kind"] == "loop" else 0
    return f"{name:12} {s['kind']:6} {len(data) / RATE:5.1f} s  peak {db(np.abs(data).max()):6.1f} dB  average {db(np.sqrt((data ** 2).mean())):6.1f} dB" + (f"  step at the join {jump:.4f}" if s["kind"] == "loop" else "")


def wave_file(path, data):
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes((np.clip(data, -1, 1) * 32767).astype("<i2").tobytes())


def filtered(data, low, high):
    """Only what lies between two pitches, with soft edges."""
    f = np.fft.rfftfreq(len(data), 1 / RATE)
    keep = 1 / (1 + (f / high) ** 6) * (1 - 1 / (1 + (f / low) ** 6))
    return np.fft.irfft(np.fft.rfft(data) * keep, len(data))


def slower(data, speed):
    at = np.arange(0, len(data) - 1, speed)
    low = at.astype(int)
    return data[low] * (1 - at % 1) + data[np.minimum(low + 1, len(data) - 1)] * (at % 1)


def pump_hum():
    """A big motor running evenly: a few steady tones, a little air, and one soft turn every three seconds."""
    t, rnd = np.arange(12 * RATE) / RATE, np.random.default_rng(1)
    hum = sum(a * np.sin(2 * np.pi * 60 * k * t + k) for k, a in ((1, 1), (2, 0.7), (3, 0.3), (4, 0.22), (6, 0.08)))
    air = filtered(rnd.normal(size=len(t)), 150, 700)
    return hum * (1 + 0.16 * np.sin(2 * np.pi * t / 3)) * 0.2 + air / np.abs(air).max() * 0.12 * (1 + 0.5 * np.sin(2 * np.pi * t / 3 + 1))


def lodger_hum():
    """Three soft voices of one warm chord, breathing at their own pace, with a purr running through them."""
    t = np.arange(24 * RATE) / RATE
    out = np.zeros(len(t))
    for pitch, loud, breaths, start in ((110, 1, 5, 0), (165, 0.55, 4, 2), (220, 0.35, 6, 4), (277.25, 0.16, 3, 1)):
        phase = 2 * np.pi * pitch * t + 1.2 * np.sin(2 * np.pi * 0.25 * t * (1 + start % 3))      # a slow waver
        voice = np.sin(phase) + 0.35 * np.sin(2 * phase) + 0.12 * np.sin(3 * phase)
        out += loud * voice * (0.6 + 0.4 * np.sin(2 * np.pi * breaths * t / 24 + start))
    return 0.15 * out * (1 + 0.22 * np.sin(2 * np.pi * 23 * t))


def alarm():
    """Three flat buzzes from a small worn-out speaker. The last one runs out of strength."""
    out, rnd = np.zeros(int(2.3 * RATE)), np.random.default_rng(2)
    for i, (at, long) in enumerate(((0, 0.38), (0.68, 0.38), (1.36, 0.3))):
        t = np.arange(int(long * RATE)) / RATE
        phase = 2 * np.pi * (311 * t - (40 * t ** 2 if i == 2 else 0))
        buzz = np.sign(np.sin(phase)) + 0.6 * np.sign(np.sin(phase * 1.013))
        edge = np.minimum(1, np.minimum(t, long - t) / 0.012)
        out[int(at * RATE):][:len(t)] += buzz * edge * (1 if i < 2 else np.linspace(0.9, 0.25, len(t)))
    out = filtered(out, 350, 1900)
    room = rnd.normal(size=int(0.35 * RATE)) * np.exp(-np.arange(int(0.35 * RATE)) / RATE * 14)
    return 0.3 * (out + 0.035 * np.convolve(out, room)[:len(out)])


def tear():
    """The squeal and slam of the hatch, slowed until a hinge sounds like a hull."""
    data, rate = read(RAW / "hatch.wav")
    data = resample(data, rate).mean(axis=1)
    return filtered(slower(data[int(0.45 * RATE):], 0.36), 45, 1500)


def page():
    """The unfolding of the paper, slower and duller: something larger and thicker."""
    data, rate = read(RAW / "paper.wav")
    data = slower(resample(data, rate).mean(axis=1), 0.68)
    return filtered(data, 120, 3500) * np.minimum(1, np.linspace(5, 0, len(data)))


HERE = {"pump_hum": pump_hum, "lodger_hum": lodger_hum, "alarm": alarm, "tear": tear, "page": page}


def run_down(seconds):
    """The drone the player has been hearing, slower and slower until the engines stand still."""
    drone = read(OUT / "drone.wav")[0][:, 0]
    t = np.linspace(0, 1, int(seconds * RATE))
    speed = np.where(t < 0.08, 1, np.maximum(0.12, (1 - (t - 0.08) / 0.92) ** 1.5))
    at = np.cumsum(speed) % (len(drone) - 1)
    low = at.astype(int)
    data = drone[low] * (1 - at % 1) + drone[low + 1] * (at % 1)
    data *= np.minimum(1, (1 - t) * 1.9) ** 1.2
    data[:64] *= np.linspace(0, 1, 64)
    wave_file(OUT / "stop.wav", data)
    half = [db(np.sqrt((p ** 2).mean())) for p in np.array_split(data, 7)]
    return "stop         made here, dB each second: " + " ".join(f"{v:.0f}" for v in half)


if __name__ == "__main__":
    RAW.mkdir(parents=True, exist_ok=True)
    listed = sounds()
    ask = [n for n in listed if n != "stop"]
    for n, build in HERE.items():
        data = build()
        wave_file(RAW / f"{n}.wav", data * 0.9 / np.abs(data).max())
    want = [] if "--finish" in sys.argv else [n for n in ask if not (RAW / f"{n}.wav").exists()] if "--all" in sys.argv else [n for n in sys.argv[1:] if n not in HERE and n != "stop"]
    groups = [want[i:i + PER_RUN] for i in range(0, len(want), PER_RUN)]
    with ThreadPoolExecutor(AT_ONCE) as pool:
        for news in pool.map(lambda g: make(g, listed), groups):
            print("\n".join(news), flush=True)
    for n in ask if "--finish" in sys.argv or "--all" in sys.argv else want + list(HERE):
        if (RAW / f"{n}.wav").exists():
            print(finish(n, listed[n]))
    if "drone" in (ask if "--finish" in sys.argv or "--all" in sys.argv else want):
        print(run_down(listed["stop"]["seconds"]))
