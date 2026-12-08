"""Prepare owner-approved runtime audio clips for Golden River."""
from pathlib import Path
import runpy
import shutil

OUT = Path("Assets/Game/Resources/GoldenRiverAudio")
OUT.mkdir(parents=True, exist_ok=True)
REVIEW = Path("art/audio/pr89-review-auditions")

# Approved calm flowing river loop (Ultra-Edward CC0, replacing the earlier rain/thunder-like loop).
shutil.copyfile(REVIEW / "river-calm-C-flowing-river.wav", OUT / "river-loop.wav")

# Approved four original continuous-air wind gusts.
runpy.run_path("tools/prepare-runtime-wind.py")

# Approved four isolated woodland songbird calls (kvgarlic Wood Thrush CC0).
for i in range(1, 5):
    shutil.copyfile(REVIEW / f"bird-0{i}.wav", OUT / f"bird-0{i}.wav")

# Preserve the approved warm-body checkpoint cue with longer entrance shimmer byte-for-byte.
shutil.copyfile("art/audio/checkpoint-achievement-reference/checkpoint-achievement-long-shimmer.wav",
                OUT / "checkpoint.wav")

# Preserve the approved quieter water-entry splash byte-for-byte.
shutil.copyfile("art/audio/water-entry-review/water-entry-splash-quiet.wav", OUT / "water-entry.wav")

# Approved warm sunlit D-major-add9 finish chord (original project audio).
shutil.copyfile(REVIEW / "finish-C-warm-sunlit-chord.wav", OUT / "finish.wav")
