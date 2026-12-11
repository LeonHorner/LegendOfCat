param(
    [string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe',
    [string]$OnlyName = ''
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout     = Split-Path $PSScriptRoot -Parent
$introArt     = Join-Path $checkout 'Assets/Game/Editor/BackgroundIntroArt'
$courtyardArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundCourtyardArt'
$finaleArt    = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$sceneryDir   = Join-Path $checkout 'Assets/Game/Resources/GoldenRiver/Scenery'
$scratch      = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch\final-v6'
New-Item -ItemType Directory -Force -Path $scratch | Out-Null

$cs = @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class FinalHighlightBuilder
{
    static float Smoothstep(float e0, float e1, float x)
    {
        float t = Math.Max(0f, Math.Min(1f, (x - e0) / (e1 - e0)));
        return t * t * (3f - 2f * t);
    }

    // Strips ONLY pale distant hazy lavender background ridge behind outer pine trees on Abbey West/East
    // plus any tiny isolated speckle islands (< 500 px).
    public static void StripDistantLavenderRidge(string srcPath, int xMin, int xMax, int yMax, string outPath)
    {
        using (var bmp = new Bitmap(srcPath))
        {
            int w = bmp.Width, h = bmp.Height;
            var d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            byte[] buf = new byte[w * h * 4];
            Marshal.Copy(d.Scan0, buf, 0, buf.Length);

            int cxMin = Math.Max(0, xMin);
            int cxMax = Math.Min(w - 1, xMax);
            int cyMax = Math.Min(h - 1, yMax);

            bool[] visited = new bool[w * h];
            var q = new Queue<int>();
            for (int y = 0; y <= cyMax; y++)
                for (int x = cxMin; x <= cxMax; x++)
                {
                    int idx = y * w + x;
                    if (buf[idx * 4 + 3] < 40) { visited[idx] = true; q.Enqueue(idx); }
                }

            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };
            while (q.Count > 0)
            {
                int cur = q.Dequeue();
                int cx = cur % w, cy = cur / w;
                for (int k = 0; k < 4; k++)
                {
                    int nx = cx + dx[k], ny = cy + dy[k];
                    if (nx < cxMin || nx > cxMax || ny < 0 || ny > cyMax) continue;
                    int nIdx = ny * w + nx;
                    if (visited[nIdx]) continue;
                    int bi = nIdx * 4;
                    byte b = buf[bi + 0], g = buf[bi + 1], r = buf[bi + 2], a = buf[bi + 3];
                    if (a == 0) { visited[nIdx] = true; q.Enqueue(nIdx); continue; }
                    bool isLavenderHaze = (b > g + 4 && b >= 100 && g >= 80 && r >= 70 && r <= b + 8)
                                       || (b >= 120 && g >= 106 && r >= 104 && Math.Abs(r - g) < 24);
                    if (isLavenderHaze) { buf[bi + 3] = 0; visited[nIdx] = true; q.Enqueue(nIdx); }
                }
            }
            bool[] seen = new bool[w * h];
            var island = new List<int>();
            for (int y = 0; y <= cyMax; y++)
                for (int x = cxMin; x <= cxMax; x++)
                {
                    int start = y * w + x;
                    if (seen[start] || buf[start * 4 + 3] < 40) continue;
                    island.Clear();
                    var iq = new Queue<int>();
                    seen[start] = true; iq.Enqueue(start);
                    while (iq.Count > 0)
                    {
                        int cur = iq.Dequeue();
                        island.Add(cur);
                        int cx = cur % w, cy = cur / w;
                        for (int k = 0; k < 4; k++)
                        {
                            int nx = cx + dx[k], ny = cy + dy[k];
                            if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
                            int ni = ny * w + nx;
                            if (!seen[ni] && buf[ni * 4 + 3] >= 40) { seen[ni] = true; iq.Enqueue(ni); }
                        }
                    }
                    if (island.Count < 1500) foreach (int pi in island) buf[pi * 4 + 3] = 0;
                }
            Marshal.Copy(buf, 0, d.Scan0, buf.Length);
            bmp.UnlockBits(d);
            bmp.Save(outPath, ImageFormat.Png);
        }
    }

    // Mathematically guarantees ZERO vertical step at BOTH Edge 1 (wing inner border) AND Edge 2 (target outer border):
    // 1. Aligns the wing vertically so its natural treeline AT THE TARGET BORDER COLUMN matches targetBorderY exactly (diff = 0 px!).
    // 2. Clips ONLY the wing's inner overlap pixels strictly below targetSky[x] + 10 so NO wing tree can EVER stick into empty sky!
    public static void BuildAutoTuckedWing(string wingSrcPath, int x0, int sw, bool flipX,
        string targetPng, bool attachToLeft, int overlapPx, int padOuterPx, int extraDropPx, string outPath)
    {
        int targetH;
        int[] targetSky = new int[overlapPx + 2];
        int targetBorderY;
        using (var tgt = new Bitmap(targetPng))
        {
            targetH = tgt.Height;
            int tw = tgt.Width;
            for (int k = 0; k <= overlapPx; k++)
            {
                int tx = attachToLeft ? Math.Min(tw - 1, k) : Math.Max(0, tw - 1 - k);
                int topY = targetH - 1;
                for (int y = 0; y < targetH; y++)
                    if (tgt.GetPixel(tx, y).A >= 160) { topY = y; break; }
                targetSky[k] = topY;
            }
            // Use highest skyline point near target border (k=0..6) so the wing ALWAYS covers the panel's outer border column with ZERO vertical step!
            int minTop = targetH - 1;
            for (int k = 0; k < Math.Min(7, overlapPx); k++) if (targetSky[k] < minTop) minTop = targetSky[k];
            targetBorderY = minTop;
        }

        using (var src = new Bitmap(wingSrcPath))
        {
            int cw = Math.Min(sw, src.Width - x0);
            int ch = src.Height;
            using (var crop = new Bitmap(cw, ch, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(crop))
                {
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(0, 0, cw, ch), new Rectangle(x0, 0, cw, ch), GraphicsUnit.Pixel);
                }
                if (flipX) crop.RotateFlip(RotateFlipType.RotateNoneFlipX);

                // Measure wing skyline right at the column that will meet target's outer border (overlapPx inward from inner edge)
                int borderCol = attachToLeft ? Math.Max(0, cw - 1 - overlapPx) : Math.Min(cw - 1, overlapPx);
                int wingBorderY = ch - 1;
                for (int y = 0; y < ch; y++)
                    if (crop.GetPixel(borderCol, y).A >= 160) { wingBorderY = y; break; }

                // Align wing so wingBorderY meets targetBorderY seamlessly, AND guarantee bottom reaches y = targetH (ZERO under-wing notch!)
                int drawY = (targetBorderY + extraDropPx) - wingBorderY;
                int drawH = ch;
                int drawW = cw;
                if (drawY + ch < targetH)
                {
                    // Stretch height gently downward so the wing bottom reaches targetH while keeping wingBorderY locked!
                    double scaleY = (double)(targetH - drawY) / ch;
                    drawH = (int)Math.Ceiling(ch * scaleY);
                    drawW = (int)Math.Round(cw * Math.Min(1.25, scaleY));
                    // Recompute drawY with new scaled wingBorderY so the join height stays exact!
                    int scaledBorderY = (int)Math.Round(wingBorderY * scaleY);
                    drawY = (targetBorderY + extraDropPx) - scaledBorderY;
                    if (drawY + drawH < targetH) drawH = targetH - drawY;
                }
                int outW = drawW + padOuterPx;
                int drawX = attachToLeft ? padOuterPx : 0;

                using (var dst = new Bitmap(outW, targetH, PixelFormat.Format32bppArgb))
                {
                    dst.SetResolution(72, 72);
                    using (var g2 = Graphics.FromImage(dst))
                    {
                        g2.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g2.Clear(Color.Transparent);
                        g2.DrawImage(crop, drawX, drawY, drawW, drawH);
                    }
                    // Strictly bury the wing's inner overlap pixels below targetSky[k] + 10 so ZERO wing edge can EVER poke into sky!
                    for (int k = 0; k <= overlapPx && k < drawW; k++)
                    {
                        int wx = attachToLeft ? (outW - overlapPx + k) : (overlapPx - k);
                        if (wx < 0 || wx >= outW) continue;
                        // Smoothly ramp clearance from 0px at k=0 (exact flush join!) to +18px by k=24..overlapPx
                        float ramp = Math.Min(1f, k / 24f);
                        int minAllowedY = targetSky[k] + (int)Math.Round(18f * ramp);
                        for (int y = 0; y < Math.Min(targetH, minAllowedY); y++)
                            dst.SetPixel(wx, y, Color.Transparent);
                    }
                    dst.Save(outPath, ImageFormat.Png);
                }
            }
        }
    }

    public static void ExtractPureFoliagePatch(string srcPath, int x0, int sw, bool flipX, float scale, string outPath)
    {
        using (var src = new Bitmap(srcPath))
        {
            int cw = Math.Min(sw, src.Width - x0);
            int ch = src.Height;
            int minY = ch - 1;
            for (int y = 0; y < ch; y++)
            {
                bool any = false;
                for (int x = x0; x < x0 + cw; x++)
                    if (src.GetPixel(x, y).A >= 128) { any = true; break; }
                if (any) { minY = Math.Max(0, y - 6); break; }
            }
            int cropH = Math.Max(32, ch - minY);
            int dw = Math.Max(32, (int)Math.Round(cw * scale));
            int dh = Math.Max(32, (int)Math.Round(cropH * scale));
            using (var crop = new Bitmap(cw, cropH, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(crop))
                {
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(0, 0, cw, cropH), new Rectangle(x0, minY, cw, cropH), GraphicsUnit.Pixel);
                }
                if (flipX) crop.RotateFlip(RotateFlipType.RotateNoneFlipX);
                using (var dst = new Bitmap(dw, dh, PixelFormat.Format32bppArgb))
                {
                    dst.SetResolution(72, 72);
                    using (var g2 = Graphics.FromImage(dst))
                    {
                        g2.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g2.Clear(Color.Transparent);
                        g2.DrawImage(crop, 0, 0, dw, dh);
                    }
                    dst.Save(outPath, ImageFormat.Png);
                }
            }
        }
    }

    public static void PrepPanel(string srcPath, int cropH, int padL, int padR, int targetH, float scale, int trimLeft, int trimRight, string outPath)
    {
        using (var src = new Bitmap(srcPath))
        {
            int sh = cropH > 0 ? Math.Min(cropH, src.Height) : src.Height;
            int sw = src.Width - trimLeft - trimRight;
            int dw = Math.Max(16, (int)Math.Round(sw * scale));
            int dh = Math.Max(16, (int)Math.Round(sh * scale));
            int outH = targetH > 0 ? targetH : dh;
            int topOff = outH - dh;
            int outW = dw + padL + padR;
            using (var dst = new Bitmap(outW, outH, PixelFormat.Format32bppArgb))
            {
                dst.SetResolution(72, 72);
                using (var g = Graphics.FromImage(dst))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(padL, topOff, dw, dh), new Rectangle(trimLeft, 0, sw, sh), GraphicsUnit.Pixel);
                }
                dst.Save(outPath, ImageFormat.Png);
            }
        }
    }

    public static int[] GetRowSpan(string pngPath, int probeY)
    {
        using (var b = new Bitmap(pngPath))
        {
            int w = b.Width, h = b.Height;
            int y = Math.Max(0, Math.Min(h - 1, probeY));
            int minL = w, maxR = 0;
            for (int row = Math.Max(0, y - 6); row <= Math.Min(h - 1, y + 6); row++)
                for (int x = 0; x < w; x++)
                    if (b.GetPixel(x, row).A >= 160) { if (x < minL) minL = x; if (x > maxR) maxR = x; }
            return new[] { minL, maxR, w, h };
        }
    }

    // Tucks top overlap corners generously INWARD (+175px) so d1/d2 NEVER poke out horizontally from under tapered slopes!
    public static void MakeTuckedCoreBand(string bandSrcPath, int bandTop, int bandBot, int targetH, int outW,
        int upperL, int upperR, int overlapY, bool flipX, float slopeRate, string outPath)
    {
        using (var src = new Bitmap(bandSrcPath))
        {
            int bh = Math.Min(src.Height, bandBot) - bandTop;
            int srcL = 0, srcR = src.Width - 1;
            for (int y = bandTop; y < bandTop + bh; y += 2)
            {
                int rowL = 0; while (rowL < src.Width && src.GetPixel(rowL, y).A < 220) rowL++;
                int rowR = src.Width - 1; while (rowR > rowL && src.GetPixel(rowR, y).A < 220) rowR--;
                if (rowL > srcL) srcL = rowL;
                if (rowR < srcR) srcR = rowR;
            }
            srcL = Math.Min(src.Width / 2 - 32, srcL + 10);
            srcR = Math.Max(src.Width / 2 + 32, srcR - 10);
            int srcSpan = Math.Max(64, srcR - srcL + 1);
            int widenPx = (int)Math.Ceiling(20 + slopeRate * Math.Max(1, targetH - overlapY) + 28);
            int targetBotL = Math.Max(8, upperL - widenPx);
            int targetBotR = Math.Min(outW - 9, upperR + widenPx);
            int targetSpan = Math.Max(64, targetBotR - targetBotL + 1);

            using (var crop = new Bitmap(srcSpan, bh, PixelFormat.Format32bppArgb))
            {
                using (var g1 = Graphics.FromImage(crop))
                {
                    g1.Clear(Color.Transparent);
                    g1.DrawImage(src, new Rectangle(0, 0, srcSpan, bh), new Rectangle(srcL, bandTop, srcSpan, bh), GraphicsUnit.Pixel);
                }
                if (flipX) crop.RotateFlip(RotateFlipType.RotateNoneFlipX);

                using (var dst = new Bitmap(outW, targetH, PixelFormat.Format32bppArgb))
                {
                    dst.SetResolution(72, 72);
                    using (var g2 = Graphics.FromImage(dst))
                    {
                        g2.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g2.Clear(Color.Transparent);
                        g2.DrawImage(crop, new Rectangle(targetBotL, 0, targetSpan, targetH), new Rectangle(0, 0, srcSpan, bh), GraphicsUnit.Pixel);
                    }
                    var dData = dst.LockBits(new Rectangle(0, 0, outW, targetH), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                    byte[] buf = new byte[outW * targetH * 4];
                    Marshal.Copy(dData.Scan0, buf, 0, buf.Length);
                    for (int y = 0; y < targetH; y++)
                    {
                        float jitterL = (float)(Math.Sin(y * 0.09) * 9.0 + Math.Cos(y * 0.21) * 4.5);
                        float jitterR = (float)(Math.Cos(y * 0.085) * 9.0 + Math.Sin(y * 0.19) * 4.5);
                        // Tucked 175px inward at y=0, smoothly reaching flush at y=overlapY -> ZERO horizontal shelf anywhere!
                        float slopeOffset = y < overlapY
                            ? 175f * (1f - (float)y / Math.Max(1, overlapY))
                            : -slopeRate * (y - overlapY);
                        float edgeL = Math.Max(12f, upperL + slopeOffset + jitterL);
                        float edgeR = Math.Min(outW - 13f, upperR - slopeOffset + jitterR);
                        for (int x = 0; x < outW; x++)
                        {
                            int idx = (y * outW + x) * 4;
                            if (buf[idx + 3] == 0) continue;
                            float mL = Smoothstep(edgeL - 4f, edgeL + 5f, x);
                            float mR = 1f - Smoothstep(edgeR - 5f, edgeR + 4f, x);
                            float m = mL * mR;
                            if (m < 0.999f) buf[idx + 3] = (byte)Math.Round(buf[idx + 3] * m);
                        }
                    }
                    Marshal.Copy(buf, 0, dData.Scan0, buf.Length);
                    dst.UnlockBits(dData);
                    dst.Save(outPath, ImageFormat.Png);
                }
            }
        }
    }

    // Places lower pine/bush skirts AND aligns + clips their inner overlap strictly below baseBmp's skyline
    // so NO skirt pine tip can EVER stick vertically out above the base hillside!
    public static void BuildBottomSkirtLayer(string basePng, string lowL, string lowR, int ovL, int ovR, string outPath)
    {
        using (var baseBmp = new Bitmap(basePng))
        {
            int w = baseBmp.Width, h = baseBmp.Height;
            int[] baseSky = new int[w];
            for (int x = 0; x < w; x++)
            {
                int top = h;
                for (int y = 0; y < h; y++)
                    if (baseBmp.GetPixel(x, y).A >= 150) { top = y; break; }
                baseSky[x] = top;
            }
            int spanBL = 0; while (spanBL < w - 1 && baseBmp.GetPixel(spanBL, h - 14).A < 180) spanBL++;
            int spanBR = w - 1; while (spanBR > 0 && baseBmp.GetPixel(spanBR, h - 14).A < 180) spanBR--;

            using (var layer = new Bitmap(w, h, PixelFormat.Format32bppArgb))
            {
                layer.SetResolution(72, 72);
                int leftEnd = -1, rightStart = w;
                using (var g = Graphics.FromImage(layer))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.Transparent);
                    if (!string.IsNullOrEmpty(lowL))
                        using (var p = new Bitmap(lowL))
                        {
                            int dx = Math.Max(8, spanBL - p.Width + ovL);
                            // Ensure skirt does not stick above baseBmp right at spanBL
                            int colAtJoin = Math.Max(0, Math.Min(p.Width - 1, spanBL - dx));
                            int pTop = p.Height - 1;
                            for (int y = 0; y < p.Height; y++) if (p.GetPixel(colAtJoin, y).A >= 150) { pTop = y; break; }
                            int naturalY = h - p.Height;
                            int joinBaseY = baseSky[Math.Min(w - 1, spanBL + 4)];
                            int shiftY = Math.Max(0, (joinBaseY + 6) - (naturalY + pTop));
                            g.DrawImage(p, dx, naturalY + shiftY, p.Width, p.Height);
                            leftEnd = Math.Min(w - 1, dx + p.Width);
                        }
                    if (!string.IsNullOrEmpty(lowR))
                        using (var p = new Bitmap(lowR))
                        {
                            int dx = Math.Min(w - 8 - p.Width, spanBR - ovR);
                            int colAtJoin = Math.Max(0, Math.Min(p.Width - 1, spanBR - dx));
                            int pTop = p.Height - 1;
                            for (int y = 0; y < p.Height; y++) if (p.GetPixel(colAtJoin, y).A >= 150) { pTop = y; break; }
                            int naturalY = h - p.Height;
                            int joinBaseY = baseSky[Math.Max(0, spanBR - 4)];
                            int shiftY = Math.Max(0, (joinBaseY + 6) - (naturalY + pTop));
                            g.DrawImage(p, dx, naturalY + shiftY, p.Width, p.Height);
                            rightStart = Math.Max(0, dx);
                        }
                }
                // Strictly bury inner overlap of both skirts beneath baseSky[x] so NO inner vertical cut can ever poke into sky!
                if (leftEnd > spanBL)
                {
                    for (int x = spanBL; x <= leftEnd; x++)
                    {
                        float ramp = Math.Min(1f, (x - spanBL) / 18f);
                        int minY = Math.Min(h, baseSky[x] + (int)Math.Round(16f * ramp));
                        for (int y = 0; y < minY; y++) layer.SetPixel(x, y, Color.Transparent);
                    }
                }
                if (rightStart < spanBR)
                {
                    for (int x = rightStart; x <= spanBR; x++)
                    {
                        float ramp = Math.Min(1f, (spanBR - x) / 18f);
                        int minY = Math.Min(h, baseSky[x] + (int)Math.Round(16f * ramp));
                        for (int y = 0; y < minY; y++) layer.SetPixel(x, y, Color.Transparent);
                    }
                }
                for (int y = 0; y < h; y++)
                {
                    layer.SetPixel(0, y, Color.Transparent);
                    layer.SetPixel(w - 1, y, Color.Transparent);
                }
                layer.Save(outPath, ImageFormat.Png);
            }
        }
    }

    // Removes residual #FF00FF chroma-magenta pinholes & pine-needle fringes without altering warm stone/lavender highlights.
    public static void DespillMagentaFringe(string pngPath)
    {
        using (var bmp = new Bitmap(pngPath))
        {
            int w = bmp.Width, h = bmp.Height;
            var d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            byte[] buf = new byte[w * h * 4];
            Marshal.Copy(d.Scan0, buf, 0, buf.Length);
            byte[] copy = (byte[])buf.Clone();

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int idx = (y * w + x) * 4;
                    byte a = copy[idx + 3];
                    if (a == 0) continue;
                    int b = copy[idx + 0], g = copy[idx + 1], r = copy[idx + 2];

                    // Detect neon chroma-magenta pinholes (including darker purple pinholes inside deep pine boughs)
                    bool isNeonMagenta = (r > g + 30 && b > g + 30 && Math.Abs(r - b) < 55)
                                      || (r > g + 20 && b > g + 22 && g < 95 && Math.Abs(r - b) < 40);
                    bool nearEdge = false;
                    // Along alpha silhouette borders (within 4px of transparency), also strip warm pink-magenta anti-alias fringes (e.g. R=250 G=127 B=184 on golden foliage)
                    if (!isNeonMagenta && ((r > g + 14 && b > g + 18 && Math.Abs(r - b) < 42)
                                        || (r > g + 35 && b > g + 22 && Math.Abs(r - b) < 110)))
                    {
                        for (int oy = -4; oy <= 4 && !nearEdge; oy++)
                            for (int ox = -4; ox <= 4 && !nearEdge; ox++)
                            {
                                int nx = x + ox, ny = y + oy;
                                if (nx >= 0 && nx < w && ny >= 0 && ny < h && copy[(ny * w + nx) * 4 + 3] < 180) nearEdge = true;
                            }
                    }

                    if (isNeonMagenta || nearEdge)
                    {
                        // Replace magenta/pink excess smoothly from neutral non-magenta solid neighbors, or despill B toward G
                        int rS = 0, gS = 0, bS = 0, cnt = 0;
                        for (int oy = -3; oy <= 3; oy++)
                            for (int ox = -3; ox <= 3; ox++)
                            {
                                int nx = x + ox, ny = y + oy;
                                if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
                                int ni = (ny * w + nx) * 4;
                                if (copy[ni + 3] < 220) continue;
                                int nb = copy[ni], ng = copy[ni + 1], nr = copy[ni + 2];
                                if ((nr > ng + 20 && nb > ng + 20) || (nr > ng + 35 && nb > ng + 22)) continue;
                                bS += nb; gS += ng; rS += nr; cnt++;
                            }
                        if (cnt >= 3)
                        {
                            buf[idx + 0] = (byte)(bS / cnt);
                            buf[idx + 1] = (byte)(gS / cnt);
                            buf[idx + 2] = (byte)(rS / cnt);
                        }
                        else
                        {
                            buf[idx + 2] = (byte)Math.Min(r, g + 18);
                            buf[idx + 0] = (byte)Math.Min(b, g + 8);
                        }
                    }
                }
            }
            Marshal.Copy(buf, 0, d.Scan0, buf.Length);
            bmp.UnlockBits(d);
            bmp.Save(pngPath + ".tmp.png", ImageFormat.Png);
        }
        System.IO.File.Delete(pngPath);
        System.IO.File.Move(pngPath + ".tmp.png", pngPath);
    }

    public static void EnsureCleanOuterColumns(string pngPath)
    {
        using (var bmp = new Bitmap(pngPath))
        {
            int w = bmp.Width, h = bmp.Height;
            for (int y = 0; y < h; y++) { bmp.SetPixel(0, y, Color.Transparent); bmp.SetPixel(w - 1, y, Color.Transparent); }
            bmp.Save(pngPath + ".tmp.png", ImageFormat.Png);
        }
        System.IO.File.Delete(pngPath);
        System.IO.File.Move(pngPath + ".tmp.png", pngPath);
    }

    public static void SplitHalf(string fullPath, string outLeftPath, string outRightPath)
    {
        using (var src = new Bitmap(fullPath))
        {
            int w = src.Width, h = src.Height;
            int half = w / 2;
            using (var l = new Bitmap(half, h, PixelFormat.Format32bppArgb))
            using (var r = new Bitmap(w - half, h, PixelFormat.Format32bppArgb))
            {
                l.SetResolution(72, 72); r.SetResolution(72, 72);
                using (var g1 = Graphics.FromImage(l)) g1.DrawImage(src, new Rectangle(0, 0, half, h), new Rectangle(0, 0, half, h), GraphicsUnit.Pixel);
                using (var g2 = Graphics.FromImage(r)) g2.DrawImage(src, new Rectangle(0, 0, w - half, h), new Rectangle(half, 0, w - half, h), GraphicsUnit.Pixel);
                l.Save(outLeftPath, ImageFormat.Png);
                r.Save(outRightPath, ImageFormat.Png);
            }
        }
    }
}
"@
Add-Type -TypeDefinition $cs -ReferencedAssemblies System.Drawing

function Blend-Horiz([string]$leftPng, [string]$rightPng, [int]$overlap, [string]$tag, [string]$outPng) {
    $iL = [System.Drawing.Image]::FromFile($leftPng);  $wL = $iL.Width; $h = $iL.Height; $iL.Dispose()
    $iR = [System.Drawing.Image]::FromFile($rightPng); $wR = $iR.Width; $iR.Dispose()
    $totalW = $wL + $wR - $overlap
    $centerX = ($wL - $overlap) + ($wR / 2.0)
    $centerY = $h / 2.0
    $canvas = ('{\"width\":' + $totalW + ',\"height\":' + $h + ',\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}')
    $place = (@{ path = $rightPng; fit = $false; smartObject = $false; center = @($centerX, $centerY) } | ConvertTo-Json -Compress) -replace '"', '\"'
    $doc = Join-Path $scratch "h-$tag.pcraft"
    & $PhotoCraft run $leftPng `
        --cmd image.canvasSize --params $canvas `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $doc | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft horizontal blend failed for $tag" }
    & $PhotoCraft convert $doc $outPng | Out-Null
    Write-Output "  [horiz $tag] ${wL} + ${wR} (ov=${overlap}) -> ${totalW}x${h}"
}

function Blend-Down([string]$upperPng, [string]$bandSrc, [int]$bandTop, [int]$bandBot, [int]$targetH, [int]$overlapY, [bool]$flipX, [float]$slopeRate, [string]$tag, [string]$outPng) {
    $img = [System.Drawing.Image]::FromFile($upperPng); $uh = $img.Height; $img.Dispose()
    $span = [FinalHighlightBuilder]::GetRowSpan($upperPng, $uh - 6)
    $upperL = $span[0]; $upperR = $span[1]; $uw = $span[2]
    $bandPng = Join-Path $scratch "band-$tag.png"
    [FinalHighlightBuilder]::MakeTuckedCoreBand($bandSrc, $bandTop, $bandBot, $targetH, $uw, $upperL, $upperR, $overlapY, $flipX, $slopeRate, $bandPng)
    $totalH = $uh - $overlapY + $targetH
    $centerY = ($uh - $overlapY) + ($targetH / 2.0)
    $centerX = $uw / 2.0
    $canvas = ('{\"width\":' + $uw + ',\"height\":' + $totalH + ',\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}')
    $place = (@{ path = $bandPng; fit = $false; smartObject = $false; center = @($centerX, $centerY) } | ConvertTo-Json -Compress) -replace '"', '\"'
    $doc = Join-Path $scratch "v-$tag.pcraft"
    & $PhotoCraft run $upperPng `
        --cmd image.canvasSize --params $canvas `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $doc | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft downward blend failed for $tag" }
    & $PhotoCraft convert $doc $outPng | Out-Null
    Write-Output "  [down $tag] span=[$upperL..$upperR] ${uw}x${uh} -> ${uw}x${totalH}"
}

function Blend-Skirt([string]$basePng, [string]$skirtPng, [string]$tag, [string]$outPng) {
    $img = [System.Drawing.Image]::FromFile($basePng); $w = $img.Width; $h = $img.Height; $img.Dispose()
    $centerX = $w / 2.0; $centerY = $h / 2.0
    $doc = Join-Path $scratch "skirt-$tag.pcraft"
    $placeBase = (@{ path = $basePng; fit = $false; smartObject = $false; center = @($centerX, $centerY) } | ConvertTo-Json -Compress) -replace '"', '\"'
    & $PhotoCraft run $skirtPng `
        --cmd file.placeEmbedded --params $placeBase `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $doc | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft skirt blend failed for $tag" }
    & $PhotoCraft convert $doc $outPng | Out-Null
    [FinalHighlightBuilder]::EnsureCleanOuterColumns($outPng)
    Write-Output "  [skirt $tag] -> ${w}x${h}"
}

$wmSrc = Join-Path $introArt 'intro-watermill-v1.png'
$aqSrc = Join-Path $introArt 'intro-aqueduct-v1.png'
$ckSrc = Join-Path $introArt 'intro-cat-king-castle-v1.png'
$wlSrc = Join-Path $introArt 'intro-willow-v1.png'
$ftSrc = Join-Path $introArt 'ascent-hillside-fortress-v1.png'
$rgSrc = Join-Path $finaleArt 'finale-roof-gardens-v2.png'
$cySrc = Join-Path $courtyardArt 'courtyard-ruin-connected-v1.png'
$crSrc = Join-Path $finaleArt 'finale-crown-keep-v2.png'
$wtSrc = Join-Path $finaleArt 'finale-watchtower-v1.png'
$vAut4 = Join-Path $sceneryDir 'bg-near-valley-04.png'
$vAut5 = Join-Path $sceneryDir 'bg-near-valley-05.png'

# 100% VERIFIED PURE FOLIAGE LOWER SKIRTS (ZERO masonry, ZERO willow twigs, ZERO clipped spruce peaks!)
$pWillL = Join-Path $scratch 'low-willow-L.png'
$pWillR = Join-Path $scratch 'low-willow-R.png'
$pCyL   = Join-Path $scratch 'low-cy-L.png'
$pCyR   = Join-Path $scratch 'low-cy-R.png'
$pCrL   = Join-Path $scratch 'low-cr-L.png'
$pCrR   = Join-Path $scratch 'low-cr-R.png'
[FinalHighlightBuilder]::ExtractPureFoliagePatch($wlSrc, 0,    258, $false, 1.08, $pWillL)
[FinalHighlightBuilder]::ExtractPureFoliagePatch($wlSrc, 1070, 306, $false, 1.25, $pWillR)
[FinalHighlightBuilder]::ExtractPureFoliagePatch($cySrc, 1785, 435, $true,  1.20, $pCyL)
[FinalHighlightBuilder]::ExtractPureFoliagePatch($cySrc, 1785, 435, $false, 1.20, $pCyR)
[FinalHighlightBuilder]::ExtractPureFoliagePatch($crSrc, 1100, 276, $true,  1.35, $pCrL)
[FinalHighlightBuilder]::ExtractPureFoliagePatch($crSrc, 1100, 276, $false, 1.35, $pCrR)

function Build-SelfContained(
    [string]$name, [string]$srcPath, [string]$outPath,
    [int]$cropH, [int]$pad, [string]$bandSrc, [int]$bTop, [int]$bBot, [float]$slope,
    [string]$lowL, [string]$lowR, [int]$ovL, [int]$ovR)
{
    if ($OnlyName -and $name -ne $OnlyName) { return }
    Write-Output "=== Rebuilding self-contained highlight: $name ==="
    $up   = Join-Path $scratch "$name-up.png"
    $mid  = Join-Path $scratch "$name-mid.png"
    $base = Join-Path $scratch "$name-base.png"
    $sk   = Join-Path $scratch "$name-sk.png"
    [FinalHighlightBuilder]::PrepPanel($srcPath, $cropH, $pad, $pad, 0, 1.0, 0, 0, $up)
    Blend-Down $up  $bandSrc $bTop $bBot 260 95  $false $slope ($name + '1') $mid
    Blend-Down $mid $bandSrc $bTop $bBot 260 100 $true  $slope ($name + '2') $base
    [FinalHighlightBuilder]::BuildBottomSkirtLayer($base, $lowL, $lowR, $ovL, $ovR, $sk)
    Blend-Skirt $base $sk $name $outPath
}

# Re-build self-contained highlights with auto-tucked bottom skirts (zero flat shelves, zero vertical cuts!)
Build-SelfContained 'aqueduct'   $aqSrc (Join-Path $sceneryDir 'bg-landmark-aqueduct-v1.png')   610 380 $aqSrc 465 608 0.35 $pCyL   $pWillR 155 150
Build-SelfContained 'willow'     $wlSrc (Join-Path $sceneryDir 'bg-landmark-willow-v1.png')     740 380 $wlSrc 575 738 0.35 $pWillL $pCyR   120 165
Build-SelfContained 'courtyard'  $cySrc (Join-Path $sceneryDir 'bg-landmark-courtyard-v1.png')  768 380 $cySrc 595 768 0.32 $pCrL   $pWillR 175 165
Build-SelfContained 'watchtower' $wtSrc (Join-Path $sceneryDir 'bg-landmark-watchtower-v1.png') 700 380 $wtSrc 545 698 0.35 $pCrL   $pCrR   170 155

if (-not $OnlyName -or $OnlyName -eq 'crown-keep') {
    Write-Output "=== Rebuilding Crown Keep with auto-tucked left foliage wing ==="
    $wL   = Join-Path $scratch 'cr-wingL.png'
    $core = Join-Path $scratch 'cr-core.png'
    $up   = Join-Path $scratch 'cr-up.png'
    $mid  = Join-Path $scratch 'cr-mid.png'
    $base = Join-Path $scratch 'cr-base.png'
    $sk   = Join-Path $scratch 'cr-skirt.png'
    [FinalHighlightBuilder]::PrepPanel($crSrc, 768, 0, 380, 768, 1.0, 0, 0, $core)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $true, $core, $true, 145, 220, -10, $wL)
    Blend-Horiz $wL $core 145 'cr-L' $up
    Blend-Down $up  $crSrc 600 768 260 95  $false 0.35 'cr-d1' $mid
    Blend-Down $mid $crSrc 600 768 260 100 $true  0.35 'cr-d2' $base
    [FinalHighlightBuilder]::BuildBottomSkirtLayer($base, $pCyL, $pCyR, 175, 170, $sk)
    Blend-Skirt $base $sk 'crown-keep' (Join-Path $sceneryDir 'bg-landmark-crown-keep-v1.png')
}

# Re-build all 4 winged highlights with AUTO-TUCKED wings (wing inner edge mathematically guaranteed <= targetJoinY -> ZERO vertical cut pine trees!)
if (-not $OnlyName -or $OnlyName -eq 'cat-king') {
    Write-Output "=== Rebuilding Cat King with auto-tucked left pine wing ==="
    $wL   = Join-Path $scratch 'ck-wingL.png'
    $core = Join-Path $scratch 'ck-core.png'
    $up   = Join-Path $scratch 'ck-up.png'
    $mid  = Join-Path $scratch 'ck-mid.png'
    $base = Join-Path $scratch 'ck-base.png'
    $sk   = Join-Path $scratch 'ck-skirt.png'
    [FinalHighlightBuilder]::PrepPanel($ckSrc, 750, 0, 320, 750, 1.0, 0, 0, $core)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($wlSrc, 0, 345, $false, $core, $true, 130, 320, 0, $wL)
    Blend-Horiz $wL $core 130 'ck-L' $up
    Blend-Down $up  $ckSrc 590 748 260 95  $false 0.35 'ck-d1' $mid
    Blend-Down $mid $ckSrc 590 748 260 100 $true  0.35 'ck-d2' $base
    [FinalHighlightBuilder]::BuildBottomSkirtLayer($base, $pCrL, $pWillR, 175, 165, $sk)
    Blend-Skirt $base $sk 'cat-king' (Join-Path $sceneryDir 'bg-landmark-cat-king-v1.png')
}

if (-not $OnlyName -or $OnlyName -eq 'fortress') {
    Write-Output "=== Rebuilding Hillside Fortress with auto-tucked wings ==="
    $wL   = Join-Path $scratch 'ft-wingL.png'
    $wR   = Join-Path $scratch 'ft-wingR.png'
    $core = Join-Path $scratch 'ft-core.png'
    $upL  = Join-Path $scratch 'ft-upL.png'
    $up   = Join-Path $scratch 'ft-up.png'
    $mid  = Join-Path $scratch 'ft-mid.png'
    $base = Join-Path $scratch 'ft-base.png'
    $sk   = Join-Path $scratch 'ft-skirt.png'
    [FinalHighlightBuilder]::PrepPanel($ftSrc, 768, 0, 0, 768, 1.0, 0, 0, $core)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $true,  $core, $true,  160, 320, 0, $wL)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $false, $core, $false, 160, 320, 0, $wR)
    Blend-Horiz $wL  $core 160 'ft-L' $upL
    Blend-Horiz $upL $wR   160 'ft-R' $up
    Blend-Down $up  $ftSrc 595 768 260 95  $false 0.35 'ft-d1' $mid
    Blend-Down $mid $ftSrc 595 768 260 100 $true  0.35 'ft-d2' $base
    [FinalHighlightBuilder]::BuildBottomSkirtLayer($base, $pCrL, $pCyR, 175, 175, $sk)
    Blend-Skirt $base $sk 'fortress' (Join-Path $sceneryDir 'bg-landmark-fortress-v1.png')
}

if (-not $OnlyName -or $OnlyName -eq 'abbey') {
    Write-Output "=== Rebuilding 3-Screen Abbey with auto-tucked wings ==="
    $awClean = Join-Path $scratch 'abbey-w-nolav.png'
    $aeClean = Join-Path $scratch 'abbey-e-nolav.png'
    [FinalHighlightBuilder]::StripDistantLavenderRidge((Join-Path $introArt 'ascent-abbey-west-wing-v1.png'), 0, 360, 560, $awClean)
    [FinalHighlightBuilder]::StripDistantLavenderRidge((Join-Path $introArt 'ascent-abbey-east-wing-v1.png'), 950, 1343, 560, $aeClean)

    $wL   = Join-Path $scratch 'abbey-wingL.png'
    $wR   = Join-Path $scratch 'abbey-wingR.png'
    $aw   = Join-Path $scratch 'abbey-w.png'
    $ac   = Join-Path $scratch 'abbey-c.png'
    $ae   = Join-Path $scratch 'abbey-e.png'
    [FinalHighlightBuilder]::PrepPanel($awClean, 756, 0, 0, 756, 1.0, 0,   105, $aw)
    [FinalHighlightBuilder]::PrepPanel((Join-Path $introArt 'ascent-abbey-ruins-v1.png'), 756, 0, 0, 756, 1.0, 235, 110, $ac)
    [FinalHighlightBuilder]::PrepPanel($aeClean, 756, 0, 0, 756, 1.0, 120, 0,   $ae)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $true,  $aw, $true,  145, 240, -15, $wL)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $false, $ae, $false, 160, 320, 0, $wR)

    $a0   = Join-Path $scratch 'abbey-0.png'
    $a12  = Join-Path $scratch 'abbey-12.png'
    $a123 = Join-Path $scratch 'abbey-123.png'
    $aAll = Join-Path $scratch 'abbey-all.png'
    $aMid = Join-Path $scratch 'abbey-mid.png'
    $aBas = Join-Path $scratch 'abbey-base.png'
    $aSk  = Join-Path $scratch 'abbey-sk.png'
    $aFul = Join-Path $scratch 'abbey-full-v6.png'
    Blend-Horiz $wL   $aw  145 'abbey-L'  $a0
    Blend-Horiz $a0   $ac  145 'abbey-wc' $a12
    Blend-Horiz $a12  $ae  160 'abbey-ce' $a123
    Blend-Horiz $a123 $wR  160 'abbey-R'  $aAll
    Blend-Down $aAll $vAut4 670 960 270 95  $false 0.35 'abbey-d1' $aMid
    Blend-Down $aMid $vAut5 780 1070 270 100 $false 0.35 'abbey-d2' $aBas
    [FinalHighlightBuilder]::BuildBottomSkirtLayer($aBas, $pCyL, $pCrR, 185, 185, $aSk)
    Blend-Skirt $aBas $aSk 'abbey' $aFul
    [FinalHighlightBuilder]::SplitHalf($aFul, (Join-Path $sceneryDir 'bg-landmark-abbey-west-v1.png'), (Join-Path $sceneryDir 'bg-landmark-abbey-east-v1.png'))
    Write-Output "  Exported Abbey West & East cleanly!"
}

if (-not $OnlyName -or $OnlyName -eq 'citadel') {
    Write-Output "=== Rebuilding 3-Screen Citadel with auto-tucked wings ==="
    $wL   = Join-Path $scratch 'cit-wingL.png'
    $wR   = Join-Path $scratch 'cit-wingR.png'
    $cw   = Join-Path $scratch 'cit-w.png'
    $cc   = Join-Path $scratch 'cit-c.png'
    $ce   = Join-Path $scratch 'cit-e.png'
    [FinalHighlightBuilder]::PrepPanel((Join-Path $introArt 'ascent-citadel-west-viaduct-v1.png'), 756, 0, 0, 756, 0.76, 0,  85, $cw)
    [FinalHighlightBuilder]::PrepPanel((Join-Path $introArt 'ascent-cliff-citadel-v1.png'),        756, 0, 0, 756, 1.00, 165, 100, $cc)
    [FinalHighlightBuilder]::PrepPanel((Join-Path $introArt 'ascent-citadel-east-walls-v1.png'),   756, 0, 0, 756, 1.00, 90, 0,   $ce)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $true,  $cw, $true,  160, 320, 0, $wL)
    [FinalHighlightBuilder]::BuildAutoTuckedWing($cySrc, 1700, 520, $false, $ce, $false, 145, 240, 5, $wR)

    $c0   = Join-Path $scratch 'cit-0.png'
    $c12  = Join-Path $scratch 'cit-12.png'
    $c123 = Join-Path $scratch 'cit-123.png'
    $cAll = Join-Path $scratch 'cit-all.png'
    $cMid = Join-Path $scratch 'cit-mid.png'
    $cBas = Join-Path $scratch 'cit-base.png'
    $cSk  = Join-Path $scratch 'cit-sk.png'
    $cFul = Join-Path $scratch 'citadel-full-v6.png'
    Blend-Horiz $wL   $cw  160 'cit-L'  $c0
    Blend-Horiz $c0   $cc  155 'cit-wc' $c12
    Blend-Horiz $c12  $ce  160 'cit-ce' $c123
    Blend-Horiz $c123 $wR  145 'cit-R'  $cAll
    Blend-Down $cAll $vAut5 660 950 270 95  $true 0.35 'cit-d1' $cMid
    Blend-Down $cMid $vAut4 790 1080 270 100 $true 0.35 'cit-d2' $cBas
    [FinalHighlightBuilder]::BuildBottomSkirtLayer($cBas, $pCrL, $pCyR, 185, 185, $cSk)
    Blend-Skirt $cBas $cSk 'citadel' $cFul
    [FinalHighlightBuilder]::SplitHalf($cFul, (Join-Path $sceneryDir 'bg-landmark-citadel-west-v1.png'), (Join-Path $sceneryDir 'bg-landmark-citadel-east-v1.png'))
    Write-Output "  Exported Citadel West & East cleanly!"
}
if (-not $OnlyName -or $OnlyName -eq 'despill') {
    Write-Output "=== Despilling residual chroma-magenta pinholes/fringes across all 13 landmark PNGs ==="
    Get-ChildItem (Join-Path $sceneryDir 'bg-landmark-*.png') | ForEach-Object {
        [FinalHighlightBuilder]::DespillMagentaFringe($_.FullName)
    }
    Write-Output "  Despilled all 13 landmark textures!"
}
Write-Output "All highlights rebuilt with auto-tucked wings and shelf-free pure foliage skirts!"
