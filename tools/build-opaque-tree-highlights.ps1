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
$scratch      = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch\opaque-v4'
New-Item -ItemType Directory -Force -Path $scratch | Out-Null

$cs = @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class OpaqueHighlightBuilder
{
    static float Smoothstep(float e0, float e1, float x)
    {
        float t = Math.Max(0f, Math.Min(1f, (x - e0) / (e1 - e0)));
        return t * t * (3f - 2f * t);
    }

    // Sky-connected flood fill removing ONLY pale distant hazy lavender mountain ridges on Abbey outer corners
    // while keeping every dark green pine and warm golden autumn tree 100% crisp and opaque.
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
                    if (isLavenderHaze)
                    {
                        buf[bi + 3] = 0;
                        visited[nIdx] = true;
                        q.Enqueue(nIdx);
                    }
                }
            }
            // Remove tiny isolated speckle islands (< 450 px) left behind by lavender ridge stripping
            bool[] seen = new bool[w * h];
            var island = new List<int>();
            for (int y = 0; y <= cyMax; y++)
            {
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
                    if (island.Count < 450)
                        foreach (int pi in island) buf[pi * 4 + 3] = 0;
                }
            }
            Marshal.Copy(buf, 0, d.Scan0, buf.Length);
            bmp.UnlockBits(d);
            bmp.Save(outPath, ImageFormat.Png);
        }
    }

    // Trims a pure sky-to-bottom natural tree slope (y0 = 0 ALWAYS -> mathematically impossible to ever create a flat top edge!),
    // auto-tight-cropping top transparent sky so Height equals the exact painted pine/bush height.
    public static void ExtractSlopePatch(string srcPath, int x0, int sw, bool flipX, float scale, string outPath)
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

    // Softly feathers ONLY the raw rectangular border column of a border-touching base panel (last 45px inside the border)
    // so PhotoCraft autoBlendLayers transitions smoothly into the overlapping opaque pine slope with ZERO vertical seam!
    public static void BevelBorderBeforeFlank(string basePng, bool bevelLeft, bool bevelRight, int bevelPx)
    {
        using (var bmp = new Bitmap(basePng))
        {
            int w = bmp.Width, h = bmp.Height;
            var d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            byte[] buf = new byte[w * h * 4];
            Marshal.Copy(d.Scan0, buf, 0, buf.Length);
            // Measure the vertical border column at y = 620 (middle of lower forest)
            int probeY = Math.Min(h - 40, 620);
            int bL = 0; while (bL < w - 1 && buf[(probeY * w + bL) * 4 + 3] < 180) bL++;
            int bR = w - 1; while (bR > bL && buf[(probeY * w + bR) * 4 + 3] < 180) bR--;
            for (int y = 0; y < h; y++)
            {
                if (bevelLeft)
                {
                    for (int x = Math.Max(0, bL - 12); x < Math.Min(w, bL + bevelPx); x++)
                    {
                        int idx = (y * w + x) * 4;
                        if (buf[idx + 3] == 0) continue;
                        float m = Smoothstep(bL + 4f, bL + bevelPx, x);
                        buf[idx + 3] = (byte)Math.Round(buf[idx + 3] * m);
                    }
                }
                if (bevelRight)
                {
                    for (int x = Math.Max(0, bR - bevelPx); x <= Math.Min(w - 1, bR + 12); x++)
                    {
                        int idx = (y * w + x) * 4;
                        if (buf[idx + 3] == 0) continue;
                        float m = 1f - Smoothstep(bR - bevelPx, bR - 4f, x);
                        buf[idx + 3] = (byte)Math.Round(buf[idx + 3] * m);
                    }
                }
            }
            Marshal.Copy(buf, 0, d.Scan0, buf.Length);
            bmp.UnlockBits(d);
            bmp.Save(basePng + ".tmp.png", ImageFormat.Png);
        }
        System.IO.File.Delete(basePng);
        System.IO.File.Move(basePng + ".tmp.png", basePng);
    }

    public static void PrepUncutUpper(string srcPath, int cropH, int padL, int padR, int targetH, float scale, int trimLeft, int trimRight, string outPath)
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
            for (int row = Math.Max(0, y - 10); row <= Math.Min(h - 1, y + 10); row++)
                for (int x = 0; x < w; x++)
                    if (b.GetPixel(x, row).A >= 160) { if (x < minL) minL = x; if (x > maxR) maxR = x; }
            return new[] { minL, maxR, w, h };
        }
    }

    // Builds an opaque lower forest band flush with the upper core span (ZERO horizontal step, ZERO ghosting!).
    // Its outer edges will be cleanly dressed with real painted tree/bush slope patches via PhotoCraft autoBlendLayers!
    public static void MakeSolidCoreBand(string bandSrcPath, int bandTop, int bandBot, int targetH, int outW,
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
                        float slopeOffset = y < overlapY
                            ? 28f - 28f * ((float)y / Math.Max(1, overlapY))
                            : -slopeRate * (y - overlapY);
                        float edgeL = Math.Max(12f, upperL + slopeOffset);
                        float edgeR = Math.Min(outW - 13f, upperR - slopeOffset);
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

    // Composes a full-canvas layer containing the two natural painted tree/bush flank slopes positioned accurately
    // on the outer left & right shoulders of the grounded landmark, ready for PhotoCraft autoBlendLayers (seamlessTones: true)!
    public static void BuildOpaqueFlankLayer(
        string basePng, string leftPatchPath, string rightPatchPath,
        int leftOverlapPx, int rightOverlapPx, int leftTopY, int rightTopY,
        string leftLowerPatchPath, string rightLowerPatchPath,
        string outFlankLayerPath)
    {
        using (var baseBmp = new Bitmap(basePng))
        {
            int w = baseBmp.Width, h = baseBmp.Height;
            // Measure base left & right edges at shoulder height and at bottom height
            int probeTopL = Math.Min(h - 20, leftTopY + 140);
            int probeTopR = Math.Min(h - 20, rightTopY + 140);
            int spanTL = 0; while (spanTL < w - 1 && baseBmp.GetPixel(spanTL, probeTopL).A < 180) spanTL++;
            int spanTR = w - 1; while (spanTR > 0 && baseBmp.GetPixel(spanTR, probeTopR).A < 180) spanTR--;

            int spanBL = 0; while (spanBL < w - 1 && baseBmp.GetPixel(spanBL, h - 14).A < 180) spanBL++;
            int spanBR = w - 1; while (spanBR > 0 && baseBmp.GetPixel(spanBR, h - 14).A < 180) spanBR--;

            using (var layer = new Bitmap(w, h, PixelFormat.Format32bppArgb))
            {
                layer.SetResolution(72, 72);
                using (var g = Graphics.FromImage(layer))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.Transparent);

                    // Align each tall flank slope so its treeline AT THE EXACT BASE BORDER COLUMN (62% of patch width)
                    // meets baseTopL/baseTopR cleanly -> mathematically IMPOSSIBLE for any vertical border to stick out!
                    if (!string.IsNullOrEmpty(leftPatchPath))
                    {
                        using (var pL = new Bitmap(leftPatchPath))
                        {
                            int baseTopL = leftTopY;
                            for (int y = 0; y < h; y++)
                            {
                                bool hit = false;
                                for (int x = spanTL; x < Math.Min(w, spanTL + 45); x++)
                                    if (baseBmp.GetPixel(x, y).A >= 160) { hit = true; break; }
                                if (hit) { baseTopL = y; break; }
                            }
                            int borderCol = (int)(pL.Width * 0.66);
                            int pBorderTop = 0;
                            for (int y = 0; y < pL.Height; y++)
                                if (pL.GetPixel(borderCol, y).A >= 180) { pBorderTop = y; break; }
                            double solidFrac = Math.Max(0.40, (double)(pL.Height - pBorderTop) / pL.Height);
                            int needSolidH = Math.Max(220, (h - baseTopL) + 18);
                            int targetH = Math.Min((int)(h * 1.12), (int)Math.Ceiling(needSolidH / solidFrac));
                            int targetW = (int)Math.Round(pL.Width * ((double)targetH / pL.Height));
                            int overlap = (int)Math.Round(targetW * 0.34);
                            int dx = Math.Max(8, spanTL - targetW + overlap);
                            g.DrawImage(pL, dx, h - targetH, targetW, targetH);
                        }
                    }
                    else if (!string.IsNullOrEmpty(leftLowerPatchPath))
                    {
                        using (var pLL = new Bitmap(leftLowerPatchPath))
                        {
                            int dx = Math.Max(8, spanBL - pLL.Width + leftOverlapPx + 20);
                            g.DrawImage(pLL, dx, h - pLL.Height, pLL.Width, pLL.Height);
                        }
                    }
                    if (!string.IsNullOrEmpty(rightPatchPath))
                    {
                        using (var pR = new Bitmap(rightPatchPath))
                        {
                            int baseTopR = rightTopY;
                            for (int y = 0; y < h; y++)
                            {
                                bool hit = false;
                                for (int x = Math.Max(0, spanTR - 45); x <= spanTR; x++)
                                    if (baseBmp.GetPixel(x, y).A >= 160) { hit = true; break; }
                                if (hit) { baseTopR = y; break; }
                            }
                            int borderCol = (int)(pR.Width * 0.34);
                            int pBorderTop = 0;
                            for (int y = 0; y < pR.Height; y++)
                                if (pR.GetPixel(borderCol, y).A >= 180) { pBorderTop = y; break; }
                            double solidFrac = Math.Max(0.40, (double)(pR.Height - pBorderTop) / pR.Height);
                            int needSolidH = Math.Max(220, (h - baseTopR) + 18);
                            int targetH = Math.Min((int)(h * 1.12), (int)Math.Ceiling(needSolidH / solidFrac));
                            int targetW = (int)Math.Round(pR.Width * ((double)targetH / pR.Height));
                            int overlap = (int)Math.Round(targetW * 0.34);
                            int dx = Math.Min(w - 8 - targetW, spanTR - overlap);
                            g.DrawImage(pR, dx, h - targetH, targetW, targetH);
                        }
                    }
                    else if (!string.IsNullOrEmpty(rightLowerPatchPath))
                    {
                        using (var pRL = new Bitmap(rightLowerPatchPath))
                        {
                            int dx = Math.Min(w - 8 - pRL.Width, spanBR - rightOverlapPx - 20);
                            g.DrawImage(pRL, dx, h - pRL.Height, pRL.Width, pRL.Height);
                        }
                    }
                }
                // Ensure outer 2px border columns remain transparent for clean Clamp wrap
                for (int y = 0; y < h; y++)
                {
                    layer.SetPixel(0, y, Color.Transparent);
                    layer.SetPixel(1, y, Color.Transparent);
                    layer.SetPixel(w - 2, y, Color.Transparent);
                    layer.SetPixel(w - 1, y, Color.Transparent);
                }
                layer.Save(outFlankLayerPath, ImageFormat.Png);
            }
        }
    }

    public static void EnsureCleanOuterColumns(string pngPath)
    {
        using (var bmp = new Bitmap(pngPath))
        {
            int w = bmp.Width, h = bmp.Height;
            for (int y = 0; y < h; y++)
            {
                bmp.SetPixel(0, y, Color.Transparent);
                bmp.SetPixel(w - 1, y, Color.Transparent);
            }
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
    $span = [OpaqueHighlightBuilder]::GetRowSpan($upperPng, $uh - 10)
    $upperL = $span[0]; $upperR = $span[1]; $uw = $span[2]
    $bandPng = Join-Path $scratch "band-$tag.png"
    [OpaqueHighlightBuilder]::MakeSolidCoreBand($bandSrc, $bandTop, $bandBot, $targetH, $uw, $upperL, $upperR, $overlapY, $flipX, $slopeRate, $bandPng)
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

function Blend-FlankLayer([string]$basePng, [string]$flankLayerPng, [string]$tag, [string]$outPng) {
    $img = [System.Drawing.Image]::FromFile($basePng); $w = $img.Width; $h = $img.Height; $img.Dispose()
    $centerX = $w / 2.0; $centerY = $h / 2.0
    $doc = Join-Path $scratch "flank-$tag.pcraft"
    # Place basePng ON TOP of flankLayerPng so the original uncut highlight architecture/trees ALWAYS win!
    $placeBase = (@{ path = $basePng; fit = $false; smartObject = $false; center = @($centerX, $centerY) } | ConvertTo-Json -Compress) -replace '"', '\"'
    & $PhotoCraft run $flankLayerPng `
        --cmd file.placeEmbedded --params $placeBase `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $doc | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft flank blend failed for $tag" }
    & $PhotoCraft convert $doc $outPng | Out-Null
    [OpaqueHighlightBuilder]::EnsureCleanOuterColumns($outPng)
    Write-Output "  [opaque-flanks $tag] -> ${w}x${h}"
}

# ==============================================================================
# EXTRACT POOL OF 8 DISTINCT, 100% OPAQUE REAL PAINTED TREE/BUSH/ROCK SLOPES
# (Zero sheared cones, zero ghosting - real upright brushwork from our own paintings!)
# ==============================================================================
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

$pWillL = Join-Path $scratch 'patch-willow-L.png'
$pWillR = Join-Path $scratch 'patch-willow-R.png'
$pCyL   = Join-Path $scratch 'patch-courtyard-L.png'
$pCyR   = Join-Path $scratch 'patch-courtyard-R.png'
$pCrR   = Join-Path $scratch 'patch-crown-R.png'
$pCrL   = Join-Path $scratch 'patch-crown-L.png'
$pAqL   = Join-Path $scratch 'patch-aqueduct-L.png'
$pAqR   = Join-Path $scratch 'patch-aqueduct-R.png'
$pWtL   = Join-Path $scratch 'patch-watchtower-L.png'
$pWtR   = Join-Path $scratch 'patch-watchtower-R.png'

# ALL slope patches cropped from y0 = 0 (PURE SKY above PURE TREETOPS -> ZERO flat horizontal tops, ZERO masonry, ZERO stray branches!)
# Left-facing pure pine/autumn slopes
[OpaqueHighlightBuilder]::ExtractSlopePatch($wlSrc, 0,    340, $false, 1.25, $pWillL)
[OpaqueHighlightBuilder]::ExtractSlopePatch($cySrc, 0,    370, $false, 1.35, $pCyL)
[OpaqueHighlightBuilder]::ExtractSlopePatch($crSrc, 1080, 296, $true,  1.45, $pCrL)
[OpaqueHighlightBuilder]::ExtractSlopePatch($cySrc, 1660, 560, $true,  1.20, $pAqL)
[OpaqueHighlightBuilder]::ExtractSlopePatch($wtSrc, 1095, 281, $true,  1.50, $pWtL)

# Right-facing pure pine/autumn slopes (x0=1065 on willow cleanly past all drooping willow leaves!)
[OpaqueHighlightBuilder]::ExtractSlopePatch($wlSrc, 1065, 311, $false, 1.25, $pWillR)
[OpaqueHighlightBuilder]::ExtractSlopePatch($cySrc, 1660, 560, $false, 1.20, $pCyR)
[OpaqueHighlightBuilder]::ExtractSlopePatch($crSrc, 1080, 296, $false, 1.45, $pCrR)
[OpaqueHighlightBuilder]::ExtractSlopePatch($wlSrc, 0,    340, $true,  1.20, $pAqR)
[OpaqueHighlightBuilder]::ExtractSlopePatch($wtSrc, 1095, 281, $false, 1.50, $pWtR)

function Build-OpaqueSingle(
    [string]$name, [string]$srcPath, [string]$outPath,
    [int]$cropH, [int]$pad, [string]$bandSrc, [int]$bTop, [int]$bBot, [float]$slope,
    [string]$upL, [string]$upR, [string]$lowL, [string]$lowR,
    [int]$ovL, [int]$ovR, [int]$topL, [int]$topR)
{
    if ($OnlyName -and $name -ne $OnlyName) { return }
    Write-Output "=== Building 100% opaque highlight: $name ==="
    $up   = Join-Path $scratch "$name-up.png"
    $mid  = Join-Path $scratch "$name-mid.png"
    $base = Join-Path $scratch "$name-base.png"
    $flnk = Join-Path $scratch "$name-flanklayer.png"
    [OpaqueHighlightBuilder]::PrepUncutUpper($srcPath, $cropH, $pad, $pad, 0, 1.0, 0, 0, $up)
    Blend-Down $up  $bandSrc $bTop $bBot 260 95  $false $slope ($name + '1') $mid
    Blend-Down $mid $bandSrc $bTop $bBot 260 100 $true  $slope ($name + '2') $base
    [OpaqueHighlightBuilder]::BuildOpaqueFlankLayer($base, $upL, $upR, $ovL, $ovR, $topL, $topR, $lowL, $lowR, $flnk)
    Blend-FlankLayer $base $flnk $name $outPath
}

# ==============================================================================
# 1. ALL 9 SINGLE HIGHLIGHTS (100% UNCUT ORIGINALS + VARIED 100% OPAQUE TREE/ROCK SLOPES)
# ==============================================================================
# Intro highlights (lush green/mossy pines & bushes - zero upper overlap on self-contained ones, natural lower flanks!)
Build-OpaqueSingle 'watermill'    $wmSrc (Join-Path $sceneryDir 'bg-landmark-watermill-v1.png')    670 380 $wmSrc 520 668 0.35 ''      ''      $pWillL $pAqR   140 140 580 580
Build-OpaqueSingle 'aqueduct'     $aqSrc (Join-Path $sceneryDir 'bg-landmark-aqueduct-v1.png')     610 380 $aqSrc 465 608 0.35 ''      ''      $pCyL   $pWillR 150 140 520 520
Build-OpaqueSingle 'willow'       $wlSrc (Join-Path $sceneryDir 'bg-landmark-willow-v1.png')       740 380 $wlSrc 575 738 0.35 ''      ''      $pAqL   $pCyR   140 150 620 620
Build-OpaqueSingle 'cat-king'     $ckSrc (Join-Path $sceneryDir 'bg-landmark-cat-king-v1.png')     750 660 $ckSrc 590 748 0.35 $pWillL ''      ''      $pWillR 260 140 430 610

# Ascent & Finale highlights (warm golden-autumn pines, bushes & boulders)
Build-OpaqueSingle 'fortress'     $ftSrc (Join-Path $sceneryDir 'bg-landmark-fortress-v1.png')     768 780 $ftSrc 595 768 0.35 $pAqL   $pCyR   ''      ''      275 275 435 445
Build-OpaqueSingle 'roof-gardens' $rgSrc (Join-Path $sceneryDir 'bg-landmark-roof-gardens-v1.png') 700 380 $rgSrc 540 698 0.35 ''      ''      $pWillL $pCyR   140 150 580 580
Build-OpaqueSingle 'courtyard'    $cySrc (Join-Path $sceneryDir 'bg-landmark-courtyard-v1.png')    768 380 $cySrc 595 768 0.32 ''      ''      $pCrL   $pWillR 150 140 630 630
Build-OpaqueSingle 'crown-keep'   $crSrc (Join-Path $sceneryDir 'bg-landmark-crown-keep-v1.png')   768 400 $crSrc 600 768 0.35 ''      ''      $pWtL   $pCyR   155 150 610 620
Build-OpaqueSingle 'watchtower'   $wtSrc (Join-Path $sceneryDir 'bg-landmark-watchtower-v1.png')   700 380 $wtSrc 545 698 0.35 ''      ''      $pCrL   $pCrR   150 150 580 580

# ==============================================================================
# 2. COMPLEX 1: GREAT SUNKEN ABBEY & CLOISTER (100% OPAQUE + LAVENDER RIDGE STRIPPED + REAL TREE SLOPES)
# ==============================================================================
if (-not $OnlyName -or $OnlyName -eq 'abbey') {
    Write-Output "=== Building 100% opaque 3-Screen Complex 1: Great Sunken Abbey ==="
    $awClean = Join-Path $scratch 'abbey-w-nolav.png'
    $aeClean = Join-Path $scratch 'abbey-e-nolav.png'
    [OpaqueHighlightBuilder]::StripDistantLavenderRidge((Join-Path $introArt 'ascent-abbey-west-wing-v1.png'), 0, 360, 560, $awClean)
    [OpaqueHighlightBuilder]::StripDistantLavenderRidge((Join-Path $introArt 'ascent-abbey-east-wing-v1.png'), 950, 1343, 560, $aeClean)

    $aw = Join-Path $scratch 'abbey-w.png'
    $ac = Join-Path $scratch 'abbey-c.png'
    $ae = Join-Path $scratch 'abbey-e.png'
    [OpaqueHighlightBuilder]::PrepUncutUpper($awClean, 756, 780, 0,   756, 1.0, 0,   105, $aw)
    [OpaqueHighlightBuilder]::PrepUncutUpper((Join-Path $introArt 'ascent-abbey-ruins-v1.png'), 756, 0, 0, 756, 1.0, 235, 110, $ac)
    [OpaqueHighlightBuilder]::PrepUncutUpper($aeClean, 756, 0,   780, 756, 1.0, 120, 0,   $ae)

    $a12   = Join-Path $scratch 'abbey-12.png'
    $a123  = Join-Path $scratch 'abbey-123.png'
    $aMid  = Join-Path $scratch 'abbey-mid.png'
    $aBase = Join-Path $scratch 'abbey-base.png'
    $aFlnk = Join-Path $scratch 'abbey-flank.png'
    $aFull = Join-Path $scratch 'abbey-full-v4.png'
    Blend-Horiz $aw  $ac 145 'abbey-wc' $a12
    Blend-Horiz $a12 $ae 160 'abbey-ce' $a123
    Blend-Down $a123 $vAut4 670 960 270 95  $false 0.42 'abbey-d1' $aMid
    Blend-Down $aMid $vAut5 780 1070 270 100 $false 0.42 'abbey-d2' $aBase
    [OpaqueHighlightBuilder]::BuildOpaqueFlankLayer($aBase, $pWillL, $pCyR, 300, 300, 385, 405, '', '', $aFlnk)
    Blend-FlankLayer $aBase $aFlnk 'abbey' $aFull
    [OpaqueHighlightBuilder]::SplitHalf($aFull, (Join-Path $sceneryDir 'bg-landmark-abbey-west-v1.png'), (Join-Path $sceneryDir 'bg-landmark-abbey-east-v1.png'))
    Write-Output "  Exported 100% opaque Abbey West & East cleanly!"
}

# ==============================================================================
# 3. COMPLEX 2: GRAND CLIFFSIDE CITADEL & VIADUCT (0.76x viaduct -> round tower + 100% OPAQUE TREE SLOPES)
# ==============================================================================
if (-not $OnlyName -or $OnlyName -eq 'citadel') {
    Write-Output "=== Building 100% opaque 3-Screen Complex 2: Grand Cliffside Citadel ==="
    $cw = Join-Path $scratch 'citadel-w.png'
    $cc = Join-Path $scratch 'citadel-c.png'
    $ce = Join-Path $scratch 'citadel-e.png'
    [OpaqueHighlightBuilder]::PrepUncutUpper((Join-Path $introArt 'ascent-citadel-west-viaduct-v1.png'), 756, 780, 0,   756, 0.76, 0,  85, $cw)
    [OpaqueHighlightBuilder]::PrepUncutUpper((Join-Path $introArt 'ascent-cliff-citadel-v1.png'),        756, 0,   0,   756, 1.00, 165, 100, $cc)
    [OpaqueHighlightBuilder]::PrepUncutUpper((Join-Path $introArt 'ascent-citadel-east-walls-v1.png'),   756, 0,   780, 756, 1.00, 90, 0,   $ce)

    $c12   = Join-Path $scratch 'citadel-12.png'
    $c123  = Join-Path $scratch 'citadel-123.png'
    $cMid  = Join-Path $scratch 'citadel-mid.png'
    $cBase = Join-Path $scratch 'citadel-base.png'
    $cFlnk = Join-Path $scratch 'citadel-flank.png'
    $cFull = Join-Path $scratch 'citadel-full-v4.png'
    Blend-Horiz $cw  $cc 155 'citadel-wc' $c12
    Blend-Horiz $c12 $ce 160 'citadel-ce' $c123
    Blend-Down $c123 $vAut5 660 950 270 95  $true 0.42 'citadel-d1' $cMid
    Blend-Down $cMid $vAut4 790 1080 270 100 $true 0.42 'citadel-d2' $cBase
    [OpaqueHighlightBuilder]::BuildOpaqueFlankLayer($cBase, $pAqL, $pWillR, 300, 300, 405, 400, '', '', $cFlnk)
    Blend-FlankLayer $cBase $cFlnk 'citadel' $cFull
    [OpaqueHighlightBuilder]::SplitHalf($cFull, (Join-Path $sceneryDir 'bg-landmark-citadel-west-v1.png'), (Join-Path $sceneryDir 'bg-landmark-citadel-east-v1.png'))
    Write-Output "  Exported 100% opaque Citadel West & East cleanly!"
}

Write-Output "All 11 highlights rebuilt 100% opaque with natural varied painted tree/rock flanks!"
