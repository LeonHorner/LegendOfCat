"""Reproduce the owner-approved PR #89 review audio clips (river, birds, finish).

Outputs live under art/audio/pr89-review-auditions; tools/prepare-level-one-audio.py
installs the approved clips into Assets/Game/Resources/GoldenRiverAudio.
"""
from array import array
import math
from pathlib import Path
import subprocess
import wave

OUT = Path("art/audio/pr89-review-auditions")
SRC = OUT / "sources"
RATE = 44100
CHANNELS = 2


def run_ffmpeg(source: Path, target: Path, start: float, duration: float, af: str):
    subprocess.check_call([
        "ffmpeg", "-v", "error", "-y",
        "-ss", f"{start:.3f}",
        "-i", str(source),
        "-t", f"{duration:.3f}",
        "-af", af,
        "-ar", str(RATE),
        "-ac", str(CHANNELS),
        "-c:a", "pcm_s16le",
        str(target),
    ])


def make_river():
    target = OUT / "river-calm-C-flowing-river.wav"
    tmp = target.with_suffix(".tmp.wav")
    run_ffmpeg(
        SRC / "ultraedward-808370-hq.mp3",
        tmp,
        3.0,
        15.0,
        "highpass=f=110,loudnorm=I=-24:TP=-3:LRA=7",
    )
    with wave.open(str(tmp), "rb") as w:
        samples = array("h", w.readframes(w.getnframes()))
    tmp.unlink()
    overlap = round(0.6 * RATE)
    frames = len(samples) // CHANNELS
    loop = array("h", samples[overlap * CHANNELS:(frames - overlap) * CHANNELS])
    for i in range(overlap):
        phase = i / (overlap - 1) * math.pi / 2
        for ch in range(CHANNELS):
            tail = samples[(frames - overlap + i) * CHANNELS + ch]
            head = samples[i * CHANNELS + ch]
            loop.append(round(max(-32768, min(32767, tail * math.cos(phase) + head * math.sin(phase)))))
    with wave.open(str(target), "wb") as w:
        w.setparams((CHANNELS, 2, RATE, 0, "NONE", "not compressed"))
        w.writeframes(loop.tobytes())


def make_birds():
    src = SRC / "kvgarlic-156826-hq.mp3"
    windows = [
        ("bird-01.wav", 4.80, 10.00),
        ("bird-02.wav", 16.80, 8.70),
        ("bird-03.wav", 27.80, 9.40),
        ("bird-04.wav", 38.80, 9.70),
    ]
    for name, start, dur in windows:
        fade_out_start = max(0.5, dur - 0.65)
        af = (
            f"highpass=f=950,lowpass=f=7800,"
            f"afade=t=in:st=0:d=0.45,afade=t=out:st={fade_out_start:.3f}:d=0.65,"
            f"loudnorm=I=-24:TP=-3:LRA=11"
        )
        run_ffmpeg(src, OUT / name, start, dur, af)


def make_finish():
    duration = 3.0
    total = round(duration * RATE)
    notes = [
        (0.00, 146.83, 0.24, 2.6, 0.0),
        (0.00, 293.66, 0.22, 2.4, -0.15),
        (0.11, 369.99, 0.20, 2.3, 0.12),
        (0.22, 440.00, 0.21, 2.3, -0.10),
        (0.34, 587.33, 0.22, 2.2, 0.16),
        (0.46, 659.25, 0.16, 2.0, -0.18),
        (0.58, 739.99, 0.15, 2.0, 0.14),
        (0.72, 880.00, 0.12, 1.9, 0.0),
    ]
    buf_l = [0.0] * total
    buf_r = [0.0] * total
    for onset, freq, amp, decay, pan in notes:
        start_i = round(onset * RATE)
        gain_l = math.cos((pan + 1.0) * math.pi / 4.0)
        gain_r = math.sin((pan + 1.0) * math.pi / 4.0)
        for i in range(start_i, total):
            t = (i - start_i) / RATE
            env = (1.0 - math.exp(-t / 0.018)) * math.exp(-t / (decay * 0.42))
            val = (
                math.sin(2 * math.pi * freq * t)
                + 0.26 * math.sin(2 * math.pi * freq * 2.0 * t) * math.exp(-t * 2.5)
                + 0.08 * math.sin(2 * math.pi * freq * 3.0 * t) * math.exp(-t * 5.0)
            ) * amp * env
            buf_l[i] += val * gain_l
            buf_r[i] += val * gain_r
    peak = max(max(abs(x) for x in buf_l), max(abs(x) for x in buf_r), 1e-6)
    scale = 0.68 / peak
    fade_len = round(0.45 * RATE)
    out = array("h")
    for i in range(total):
        tail = 1.0 if i < total - fade_len else (total - 1 - i) / fade_len
        out.append(round(max(-32768, min(32767, buf_l[i] * scale * tail * 32767))))
        out.append(round(max(-32768, min(32767, buf_r[i] * scale * tail * 32767))))
    with wave.open(str(OUT / "finish-C-warm-sunlit-chord.wav"), "wb") as w:
        w.setparams((CHANNELS, 2, RATE, 0, "NONE", "not compressed"))
        w.writeframes(out.tobytes())


def main():
    make_river()
    make_birds()
    make_finish()


if __name__ == "__main__":
    main()
