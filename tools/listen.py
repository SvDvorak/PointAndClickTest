"""Have Codex listen to finished sounds without being told what they should be, and print what it hears.

Usage: python tools/listen.py name name ...
"""
import shutil
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CODEX = Path.home() / "AppData/Local/Programs/OpenAI/Codex/bin/codex.exe"


def listen(names):
    folder = Path(tempfile.mkdtemp(prefix="listen-"))
    for i, n in enumerate(names, 1):        # neutral names give nothing away
        shutil.copy(ROOT / f"assets/sounds/{n}.wav", folder / f"clip{i}.wav")
    clips = ", ".join(f"clip{i}.wav" for i in range(1, len(names) + 1))
    brief = f"""Load {clips} from the current directory as audio and listen to each of them. Do not use the internet, generate anything, or change any files. You have not been told what they should be.

Reply with one short paragraph for each clip, starting with its file name: what you hear, in order, with rough timings; what you think it depicts; its mood; and any flaw such as clipping, noise, unwanted music or speech, an abrupt cut-off, or an uneven level. If you could not truly hear a clip, as opposed to only analysing its data, say so and do not guess."""
    subprocess.run([str(CODEX), "exec", "-m", "gpt-6.3-astra", "-c", 'model_reasoning_effort="high"', "-s", "read-only", "--skip-git-repo-check",
                    "--ephemeral", "--color", "never", "-C", str(folder), "-o", str(folder / "last.txt"), "-"],
                   input=brief, text=True, encoding="utf-8", capture_output=True, cwd=folder, timeout=900)
    said = (folder / "last.txt").read_text(encoding="utf-8") if (folder / "last.txt").exists() else "no answer"
    for i, n in enumerate(names, 1):
        said = said.replace(f"clip{i}.wav", f"clip{i}.wav [{n}]")
    return said


if __name__ == "__main__":
    want = sys.argv[1:]
    with ThreadPoolExecutor(3) as pool:
        for said in pool.map(listen, [want[i:i + 4] for i in range(0, len(want), 4)]):
            print(said, "\n")
