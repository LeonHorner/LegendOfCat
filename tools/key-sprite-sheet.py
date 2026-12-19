#!/usr/bin/env python3
"""Key a generated sprite sheet on flat magenta to alpha and list its sprites.

Prints each separate sprite's pixel rectangle (x, y from the top, width, height) in
reading order, for registering the sheet in code (see CaveTerrainKit.cs).

Usage: key-sprite-sheet.py input.png output.png [--crop top,bottom] [--min-area PX]
"""
import argparse
import importlib.util
import os

import numpy as np
from PIL import Image

spec = importlib.util.spec_from_file_location(
    "seamless", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-seamless-texture.py"))
seamless = importlib.util.module_from_spec(spec)
spec.loader.exec_module(seamless)


def components(mask):
    """Bounding boxes of 8-connected regions of a boolean mask (iterative flood fill)."""
    height, width = mask.shape
    seen = np.zeros_like(mask)
    boxes = []
    for y0, x0 in zip(*np.nonzero(mask)):
        if seen[y0, x0]:
            continue
        stack = [(y0, x0)]
        seen[y0, x0] = True
        top, left, bottom, right, area = y0, x0, y0, x0, 0
        while stack:
            y, x = stack.pop()
            area += 1
            top, bottom, left, right = min(top, y), max(bottom, y), min(left, x), max(right, x)
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1):
                    ny, nx = y + dy, x + dx
                    if 0 <= ny < height and 0 <= nx < width and mask[ny, nx] and not seen[ny, nx]:
                        seen[ny, nx] = True
                        stack.append((ny, nx))
        boxes.append((left, top, right - left + 1, bottom - top + 1, area))
    return boxes


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("source")
    parser.add_argument("target")
    parser.add_argument("--crop")
    parser.add_argument("--min-area", type=int, default=4000)
    args = parser.parse_args()
    rgb = np.asarray(Image.open(args.source).convert("RGB")).astype(np.float64)
    if args.crop:
        top, bottom = (int(v) for v in args.crop.split(","))
        rgb = rgb[top:bottom]
    rgb, alpha = seamless.chroma_alpha(rgb, np.array([255.0, 0, 255]))
    data = np.dstack([rgb, alpha * 255])
    Image.fromarray(np.clip(data + .5, 0, 255).astype(np.uint8), "RGBA").save(args.target, optimize=True)
    # Merge fragments (leaf tips, droplets) into sprites by dilating before labelling.
    solid = alpha > .5
    grown = solid.copy()
    for _ in range(12):
        grown[1:] |= grown[:-1].copy(); grown[:-1] |= grown[1:].copy()
        grown[:, 1:] |= grown[:, :-1].copy(); grown[:, :-1] |= grown[:, 1:].copy()
    boxes = [b for b in components(grown) if b[4] >= args.min_area]
    boxes.sort(key=lambda b: (round(b[1] / 200), b[0]))
    for left, top, width, height, _ in boxes:
        sub = solid[top:top + height, left:left + width]
        ys, xs = np.nonzero(sub)
        print(left + xs.min(), top + ys.min(), xs.max() - xs.min() + 1, ys.max() - ys.min() + 1)


if __name__ == "__main__":
    main()
