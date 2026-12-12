param(
    [Parameter(Mandatory)][string]$InputPath,
    [Parameter(Mandatory)][string]$OutputPng,
    [ValidateSet('magenta', 'white')][string]$KeyMode = 'magenta',
    [string]$PreviewDarkPng = ''
)
$ErrorActionPreference = 'Stop'

# Reusable chroma-key alpha extractor for Golden River background art.
# Default mode 'magenta' extracts flat #FF00FF backgrounds with magenta spill suppression
# so dark conifers, arches and warm gold foliage keep clean halo-free edges with zero white specks.
$code = @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class ChromaKeyExtractor
{
    public static void Extract(string inputPath, string outputPng, string keyMode, string previewDarkPng)
    {
        bool magenta = string.Equals(keyMode, "magenta", StringComparison.OrdinalIgnoreCase);
        using (var src = new Bitmap(inputPath))
        using (var bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb))
        {
            using (var g = Graphics.FromImage(bmp)) g.DrawImage(src, 0, 0, src.Width, src.Height);
            int w = bmp.Width, h = bmp.Height;
            var rect = new Rectangle(0, 0, w, h);
            var data = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            byte[] buf = new byte[w * h * 4];
            Marshal.Copy(data.Scan0, buf, 0, buf.Length);

            bool[] isBg = new bool[w * h];
            var queue = new Queue<int>();

            Func<int, bool> isKeySeed = (idx) => {
                int o = idx * 4;
                int b = buf[o], g = buf[o + 1], r = buf[o + 2];
                if (magenta) {
                    int rbMin = Math.Min(r, b);
                    return rbMin >= 180 && g <= 95 && (rbMin - g) >= 110 && Math.Abs(r - b) <= 65;
                }
                int minC = Math.Min(r, Math.Min(g, b));
                int maxC = Math.Max(r, Math.Max(g, b));
                return minC >= 232 && (maxC - minC) <= 20;
            };

            Func<int, bool> isKeyGrow = (idx) => {
                int o = idx * 4;
                int b = buf[o], g = buf[o + 1], r = buf[o + 2];
                if (magenta) {
                    int rbMin = Math.Min(r, b);
                    return rbMin >= 110 && (rbMin - g) >= 42 && Math.Abs(r - b) <= 85;
                }
                int minC = Math.Min(r, Math.Min(g, b));
                int maxC = Math.Max(r, Math.Max(g, b));
                return minC >= 198 && (maxC - minC) <= 28;
            };

            // 1. Seed top and side borders
            for (int x = 0; x < w; x++) {
                if (isKeySeed(x) && !isBg[x]) { isBg[x] = true; queue.Enqueue(x); }
            }
            int sideLimit = magenta ? h : (int)(h * 0.96);
            for (int y = 0; y < sideLimit; y++) {
                foreach (int x in new[] { 0, w - 1 }) {
                    int idx = y * w + x;
                    if (isKeySeed(idx) && !isBg[idx]) { isBg[idx] = true; queue.Enqueue(idx); }
                }
            }

            // 2. Seed interior openings (arches, windows, branch gaps)
            int interiorLimit = magenta ? h : (int)(h * 0.90);
            for (int y = 1; y < interiorLimit; y++) {
                for (int x = 1; x < w - 1; x++) {
                    int idx = y * w + x;
                    if (!isBg[idx] && (isKeySeed(idx) || (magenta && isKeyGrow(idx)))) { isBg[idx] = true; queue.Enqueue(idx); }
                }
            }

            while (queue.Count > 0) {
                int cur = queue.Dequeue();
                int cx = cur % w, cy = cur / w;
                int[] nbs = { cur - 1, cur + 1, cur - w, cur + w };
                foreach (int nb in nbs) {
                    if (nb < 0 || nb >= w * h) continue;
                    int nx = nb % w, ny = nb / w;
                    if (Math.Abs(nx - cx) + Math.Abs(ny - cy) != 1) continue;
                    if (isBg[nb] || ny >= interiorLimit) continue;
                    if (isKeyGrow(nb)) { isBg[nb] = true; queue.Enqueue(nb); }
                }
            }

            // 3. Distance from transparent key (0..4 px) for spill suppression & edge decontamination
            int[] dist = new int[w * h];
            for (int i = 0; i < w * h; i++) dist[i] = isBg[i] ? 0 : 99;
            for (int pass = 1; pass <= 4; pass++) {
                for (int y = 0; y < h; y++) {
                    for (int x = 0; x < w; x++) {
                        int idx = y * w + x;
                        if (dist[idx] != 99) continue;
                        bool adj = (x > 0 && dist[idx - 1] == pass - 1) ||
                                   (x < w - 1 && dist[idx + 1] == pass - 1) ||
                                   (y > 0 && dist[idx - w] == pass - 1) ||
                                   (y < h - 1 && dist[idx + w] == pass - 1);
                        if (adj) dist[idx] = pass;
                    }
                }
            }

            byte[] orig = (byte[])buf.Clone();
            for (int y = 0; y < h; y++) {
                for (int x = 0; x < w; x++) {
                    int idx = y * w + x;
                    int o = idx * 4;
                    if (isBg[idx]) {
                        buf[o] = 0; buf[o + 1] = 0; buf[o + 2] = 0; buf[o + 3] = 0;
                        continue;
                    }
                    if (dist[idx] <= 3) {
                        double sumR = 0, sumG = 0, sumB = 0; int cnt = 0;
                        for (int dy = -3; dy <= 3; dy++) {
                            int ny = y + dy; if (ny < 0 || ny >= h) continue;
                            for (int dx = -3; dx <= 3; dx++) {
                                int nx = x + dx; if (nx < 0 || nx >= w) continue;
                                int nidx = ny * w + nx;
                                if (dist[nidx] >= 3) {
                                    int no = nidx * 4;
                                    sumB += orig[no]; sumG += orig[no + 1]; sumR += orig[no + 2]; cnt++;
                                }
                            }
                        }
                        int ob = orig[o], og = orig[o + 1], orr = orig[o + 2];
                        if (magenta) {
                            // Suppress any magenta chroma spill on 1..3px silhouette edges
                            int rbMin = Math.Min(orr, ob);
                            int spill = rbMin - og;
                            if (spill > 10 && dist[idx] <= 2) {
                                double alpha = Math.Max(0.0, Math.Min(1.0, 1.0 - (spill - 10.0) / 120.0));
                                if (dist[idx] == 2) alpha = Math.Max(alpha, 0.85);
                                if (cnt > 0) {
                                    buf[o + 2] = (byte)Math.Round(sumR / cnt);
                                    buf[o + 1] = (byte)Math.Round(sumG / cnt);
                                    buf[o]     = (byte)Math.Round(sumB / cnt);
                                } else {
                                    int target = Math.Min(255, og + 8);
                                    buf[o + 2] = (byte)Math.Min(orr, target);
                                    buf[o]     = (byte)Math.Min(ob, target);
                                }
                                buf[o + 3] = (byte)Math.Round(alpha * 255);
                            } else if (spill > 16 && cnt > 0) {
                                // Subtle spill cleanup on dist=3
                                double fr = sumR / cnt, fg = sumG / cnt, fb = sumB / cnt;
                                buf[o + 2] = (byte)Math.Round(orr * 0.5 + fr * 0.5);
                                buf[o + 1] = (byte)Math.Round(og * 0.5 + fg * 0.5);
                                buf[o]     = (byte)Math.Round(ob * 0.5 + fb * 0.5);
                                buf[o + 3] = 255;
                            } else {
                                buf[o + 3] = 255;
                            }
                        } else {
                            // Legacy white matte cleanup
                            if (cnt > 0) {
                                double fr = sumR / cnt, fg = sumG / cnt, fb = sumB / cnt;
                                double obsLuma = 0.299 * orr + 0.587 * og + 0.114 * ob;
                                double intLuma = 0.299 * fr + 0.587 * fg + 0.114 * fb;
                                if (obsLuma > intLuma + 8 && dist[idx] <= 2) {
                                    double num = (255 - orr) * (255 - fr) + (255 - og) * (255 - fg) + (255 - ob) * (255 - fb);
                                    double den = (255 - fr) * (255 - fr) + (255 - fg) * (255 - fg) + (255 - fb) * (255 - fb);
                                    double alpha = den > 100 ? Math.Max(0.0, Math.Min(1.0, num / den)) : 1.0;
                                    if (dist[idx] == 2) alpha = Math.Max(alpha, 0.85);
                                    buf[o + 2] = (byte)Math.Round(fr);
                                    buf[o + 1] = (byte)Math.Round(fg);
                                    buf[o]     = (byte)Math.Round(fb);
                                    buf[o + 3] = (byte)Math.Round(alpha * 255);
                                } else {
                                    buf[o + 3] = 255;
                                }
                            } else {
                                buf[o + 3] = Math.Min(orr, Math.Min(og, ob)) > 165 ? (byte)0 : (byte)255;
                            }
                        }
                    } else {
                        buf[o + 3] = 255;
                    }
                }
            }

            // 4. Drop tiny disconnected alpha specks (< 24 px)
            bool[] seen = new bool[w * h];
            for (int i = 0; i < w * h; i++) {
                if (seen[i] || buf[i * 4 + 3] < 96) continue;
                var comp = new List<int>();
                var q = new Queue<int>();
                seen[i] = true; q.Enqueue(i);
                while (q.Count > 0) {
                    int cur = q.Dequeue(); comp.Add(cur);
                    int cx = cur % w, cy = cur / w;
                    int[] nbs = { cur - 1, cur + 1, cur - w, cur + w };
                    foreach (int nb in nbs) {
                        if (nb < 0 || nb >= w * h) continue;
                        int nx = nb % w, ny = nb / w;
                        if (Math.Abs(nx - cx) + Math.Abs(ny - cy) != 1) continue;
                        if (seen[nb] || buf[nb * 4 + 3] < 96) continue;
                        seen[nb] = true; q.Enqueue(nb);
                    }
                }
                if (comp.Count < 24) {
                    foreach (int c in comp) { buf[c*4]=0; buf[c*4+1]=0; buf[c*4+2]=0; buf[c*4+3]=0; }
                }
            }

            Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            bmp.UnlockBits(data);
            bmp.Save(outputPng, ImageFormat.Png);

            if (!string.IsNullOrEmpty(previewDarkPng)) {
                using (var dark = new Bitmap(w, h, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(dark)) {
                    g.Clear(Color.FromArgb(40, 48, 72));
                    g.DrawImage(bmp, 0, 0);
                    dark.Save(previewDarkPng, ImageFormat.Png);
                }
            }
        }
    }
}
"@

Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing
[ChromaKeyExtractor]::Extract($InputPath, $OutputPng, $KeyMode, $PreviewDarkPng)
Write-Output "Extracted $KeyMode chroma-key PNG: $OutputPng"
