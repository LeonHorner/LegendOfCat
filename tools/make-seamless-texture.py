#!/usr/bin/env python3
"""Turn a generated painting into a texture that wraps without a visible seam.

The cave terrain kit samples its textures in world space or along a contour, so
every tile must continue into the next one. Image generators only approximate
that, so this tool cuts the wrap seam where the two edges already agree most:

* The last `overlap` columns are overlaid onto the first ones, and a vertical
  path of least colour difference decides, row by row, which side shows.
  A short feather hides the remaining single-pixel step.
* With `--both` the same is done for rows, giving a tile that wraps both ways.

Strips (`--strip`) also get an alpha channel: a chroma-key background (pure
magenta by default) becomes transparent with a soft, defringed edge, so the
painted silhouette is the only edge a strip has.

Usage:
  make-seamless-texture.py input.png output.png [--both] [--strip]
      [--crop top,bottom] [--width W] [--overlap PX]
"""
import argparse

import numpy as np
from PIL import Image


def min_cut_columns(a, b):
    """For each row, the column where overlay b replaces a (a left of cut, b right)."""
    error = ((a - b) ** 2).sum(axis=2)
    height, width = error.shape
    cost = error.copy()
    for y in range(1, height):
        previous = cost[y - 1]
        left = np.r_[np.inf, previous[:-1]]
        right = np.r_[previous[1:], np.inf]
        cost[y] += np.minimum(np.minimum(left, previous), right)
    cut = np.empty(height, dtype=int)
    cut[-1] = int(np.argmin(cost[-1]))
    for y in range(height - 2, -1, -1):
        x = cut[y + 1]
        lo, hi = max(0, x - 1), min(width, x + 2)
        cut[y] = lo + int(np.argmin(cost[y, lo:hi]))
    return cut


def wrap_horizontally(image, overlap, feather=6):
    """Return an image `overlap` columns narrower that tiles left to right."""
    height, width, _ = image.shape
    tail = image[:, width - overlap:]  # continues from the new right edge
    head = image[:, :overlap]  # continues into the rest of the image
    # Avoid cutting near the overlap's ends, where one side would end abruptly.
    margin = overlap // 6
    cut = min_cut_columns(tail[:, margin:-margin], head[:, margin:-margin]) + margin
    columns = np.arange(overlap)[None, :]
    weight = np.clip((columns - cut[:, None] + feather / 2) / feather, 0, 1)[..., None]
    joined = tail * (1 - weight) + head * weight
    result = image[:, :width - overlap].copy()
    result[:, :overlap] = joined
    return result


def chroma_alpha(rgb, key, tolerance=95.0, softness=60.0):
    distance = np.sqrt(((rgb - key) ** 2).sum(axis=2))
    alpha = np.clip((distance - tolerance) / softness, 0, 1)
    # Remove the key colour that was blended into the anti-aliased silhouette.
    keep = np.maximum(alpha, 1e-3)[..., None]
    despilled = (rgb - key * (1 - keep)) / keep
    rgb = np.where(alpha[..., None] > 0, np.clip(despilled, 0, 255), rgb)
    # Opaque magenta-tinted fringes would still read pink: pull them toward grey violet.
    pink = np.clip((rgb[..., 0] + rgb[..., 2]) / 2 - rgb[..., 1] - 70, 0, 120) / 120
    rgb = rgb * (1 - pink[..., None] * .6) + np.array([96, 88, 120]) * pink[..., None] * .6
    return rgb, alpha


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("source")
    parser.add_argument("target")
    parser.add_argument("--both", action="store_true", help="also wrap top to bottom")
    parser.add_argument("--strip", action="store_true", help="key the background to alpha")
    parser.add_argument("--key", default="255,0,255")
    parser.add_argument("--crop", help="keep rows top,bottom of the source (pixels)")
    parser.add_argument("--overlap", type=int, default=192)
    parser.add_argument("--width", type=int, help="final width; height keeps the aspect")
    args = parser.parse_args()

    image = Image.open(args.source).convert("RGB")
    rgb = np.asarray(image).astype(np.float64)
    if args.crop:
        top, bottom = (int(v) for v in args.crop.split(","))
        rgb = rgb[top:bottom]
    channels = [rgb]
    if args.strip:
        key = np.array([float(v) for v in args.key.split(",")])
        rgb, alpha = chroma_alpha(rgb, key)
        # Wrap colour and coverage together, so the cut follows the silhouette too.
        channels = [np.dstack([rgb, alpha * 255])]
    data = channels[0]
    data = wrap_horizontally(data, args.overlap)
    if args.both:
        data = wrap_horizontally(data.transpose(1, 0, 2), args.overlap).transpose(1, 0, 2)
    mode = "RGBA" if data.shape[2] == 4 else "RGB"
    result = Image.fromarray(np.clip(data + .5, 0, 255).astype(np.uint8), mode)
    if args.width:
        # Resample a wrapped copy, so the filter sees the neighbouring tile at each edge.
        height = round(result.height * args.width / result.width)
        reps = (3, 3) if args.both else (1, 3)
        padded = np.tile(np.asarray(result), reps + (1,))
        big = Image.fromarray(padded, mode).resize(
            (args.width * 3, height * reps[0]), Image.LANCZOS)
        top = height if args.both else 0
        result = big.crop((args.width, top, args.width * 2, top + height))
    result.save(args.target, optimize=True)
    print(args.target, result.size, mode)


if __name__ == "__main__":
    main()
