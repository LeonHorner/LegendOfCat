param([string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$finaleArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$courtyardArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundCourtyardArt'
$sources = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'
$scratch = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch'

$code = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class SolidMountainBuilder
{
    static float Smoothstep(float e0, float e1, float x)
    {
        float t = Math.Max(0f, Math.Min(1f, (x - e0) / (e1 - e0)));
        return t * t * (3f - 2f * t);
    }

    public static int[] GetBottomSpan(string pngPath)
    {
        using (var b = new Bitmap(pngPath))
        {
            int w = b.Width, h = b.Height;
            int minL = w, maxR = 0;
            for (int y = Math.Max(0, h - 18); y < h; y++)
                for (int x = 0; x < w; x++)
                    if (b.GetPixel(x, y).A >= 128) { if (x < minL) minL = x; if (x > maxR) maxR = x; }
            return new[] { minL, maxR, w, h };
        }
    }

    // Pad horizontally and optionally remove a clipped left-border spruce fragment (Crown Keep)
    // or crop above a bottom corner curve (Watchtower) so every upper piece starts 100% clean.
    public static void PrepUpper(string srcPath, int cropH, int cleanLeftCutStartX, int padEachSide, string outPath)
    {
        using (var src = new Bitmap(srcPath))
        {
            int w = src.Width;
            int h = cropH > 0 ? Math.Min(cropH, src.Height) : src.Height;
            using (var crop = new Bitmap(w, h, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(crop))
                {
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(0, 0, w, h), new Rectangle(0, 0, w, h), GraphicsUnit.Pixel);
                }

                if (cleanLeftCutStartX > 0)
                {
                    var sData = crop.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                    byte[] buf = new byte[w * h * 4];
                    Marshal.Copy(sData.Scan0, buf, 0, buf.Length);
                    for (int y = 550; y < h; y++)
                    {
                        float t = (y - 550f) / Math.Max(1f, h - 550f);
                        float boughWave = (float)(Math.Sin(y * 0.16) * 8.0 + Math.Cos(y * 0.31) * 5.0 + Math.Sin(y * 0.07) * 6.0);
                        float cutX = cleanLeftCutStartX - t * 45f + boughWave;
                        for (int x = 0; x < cleanLeftCutStartX + 40 && x < w; x++)
                        {
                            int idx = (y * w + x) * 4;
                            if (buf[idx + 3] == 0) continue;
                            if (x < cutX - 3f) buf[idx + 3] = 0;
                            else if (x < cutX + 3f)
                                buf[idx + 3] = (byte)Math.Round(buf[idx + 3] * Smoothstep(cutX - 3f, cutX + 3f, x));
                        }
                    }
                    Marshal.Copy(buf, 0, sData.Scan0, buf.Length);
                    crop.UnlockBits(sData);
                }

                int nw = w + padEachSide * 2;
                using (var dst = new Bitmap(nw, h, PixelFormat.Format32bppArgb))
                {
                    dst.SetResolution(72, 72);
                    using (var g2 = Graphics.FromImage(dst))
                    {
                        g2.Clear(Color.Transparent);
                        g2.DrawImage(crop, padEachSide, 0, w, h);
                    }
                    dst.Save(outPath, ImageFormat.Png);
                }
            }
        }
    }

    // Crop ONLY a 100% opaque solid core [srcL..srcR, bandTop..bandBot] (ZERO sky corners!)
    // and shape its left/right edges into a smooth widening pine/rock slope starting wider than [upperL..upperR] at y=overlapY.
    public static void MakeSolidWideningBand(string srcPath, int bandTop, int bandBot, int targetH, int outW,
        int upperL, int upperR, int overlapY, bool flipX, string outPath)
    {
        using (var src = new Bitmap(srcPath))
        {
            int bh = bandBot - bandTop;
            // Find the widest horizontal range [srcL..srcR] that is 100% opaque across ALL rows [bandTop..bandBot-1]!
            int srcL = 0, srcR = src.Width - 1;
            for (int y = bandTop; y < bandBot; y += 2)
            {
                int rowL = 0;
                while (rowL < src.Width && src.GetPixel(rowL, y).A < 220) rowL++;
                int rowR = src.Width - 1;
                while (rowR > rowL && src.GetPixel(rowR, y).A < 220) rowR--;
                if (rowL > srcL) srcL = rowL;
                if (rowR < srcR) srcR = rowR;
            }
            // Inset 12px for total safety against any anti-aliased edge pixel
            srcL = Math.Min(src.Width / 2 - 32, srcL + 12);
            srcR = Math.Max(src.Width / 2 + 32, srcR - 12);
            int srcSpan = Math.Max(64, srcR - srcL + 1);

            int targetBotL = Math.Max(14, upperL - 170);
            int targetBotR = Math.Min(outW - 15, upperR + 170);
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
                        g2.DrawImage(crop, new Rectangle(targetBotL, 0, targetSpan, targetH));
                    }

                    var dData = dst.LockBits(new Rectangle(0, 0, outW, targetH), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                    byte[] buf = new byte[outW * targetH * 4];
                    Marshal.Copy(dData.Scan0, buf, 0, buf.Length);

                    for (int y = 0; y < targetH; y++)
                    {
                        float jitterL = (float)(Math.Sin(y * 0.14) * 10.0 + Math.Cos(y * 0.29) * 6.0 + Math.Sin(y * 0.06) * 8.0);
                        float jitterR = (float)(Math.Cos(y * 0.13) * 10.0 + Math.Sin(y * 0.27) * 6.0 + Math.Cos(y * 0.06) * 8.0);
                        // Smooth widening curve: tucked inside at y=0, ALREADY slightly wider (-12px) at y=overlapY so ZERO horizontal underside step!
                        float slopeOffset = y < overlapY
                            ? 45f - 57f * ((float)y / Math.Max(1, overlapY))
                            : -12f - 0.46f * (y - overlapY);
                        float edgeL = Math.Max(16f, upperL + slopeOffset + jitterL);
                        float edgeR = Math.Min(outW - 17f, upperR - slopeOffset + jitterR);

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
}
"@
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing

function Blend-Down([string]$upperPng, [string]$bandSrc, [int]$bandTop, [int]$bandBot, [int]$targetH, [int]$overlapY, [bool]$flipX, [string]$tag, [string]$outPng) {
    $span = [SolidMountainBuilder]::GetBottomSpan($upperPng)
    $upperL = $span[0]; $upperR = $span[1]; $uw = $span[2]; $uh = $span[3]
    $bandPng = Join-Path $sources "tmp-sm-$tag-band.png"
    [SolidMountainBuilder]::MakeSolidWideningBand($bandSrc, $bandTop, $bandBot, $targetH, $uw, $upperL, $upperR, $overlapY, $flipX, $bandPng)
    $totalH = $uh - $overlapY + $targetH
    $centerY = ($uh - $overlapY) + ($targetH / 2.0)
    $centerX = $uw / 2.0
    $canvas = ('{\"width\":' + $uw + ',\"height\":' + $totalH + ',\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}')
    $place = (@{ path = $bandPng; fit = $false; smartObject = $false; center = @($centerX, $centerY) } | ConvertTo-Json -Compress) -replace '"', '\"'
    $docOut = Join-Path $sources "tmp-sm-$tag.pcraft"
    & $PhotoCraft run $upperPng `
        --cmd image.canvasSize --params $canvas `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $docOut | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft failed for $tag" }
    & $PhotoCraft convert $docOut $outPng | Out-Null
    Write-Output "  [$tag] span=[$upperL..$upperR] ${uw}x${uh} -> ${uw}x${totalH}"
}

$crownSrc = Join-Path $finaleArt 'finale-crown-keep-v2.png'
$wtSrc    = Join-Path $finaleArt 'finale-watchtower-v1.png'
$cySrc    = Join-Path $courtyardArt 'courtyard-ruin-connected-v1.png'
$rgSrc    = Join-Path $finaleArt 'finale-roof-gardens-v2.png'

Write-Output "=== 1. Roof Gardens (solid-core mountain -> 1896x1071) ==="
$rgPad = Join-Path $sources 'sm-rg-pad.png'
[SolidMountainBuilder]::PrepUpper($rgSrc, 720, 0, 260, $rgPad)
$rgMid = Join-Path $sources 'sm-rg-mid.png'
$rgOut = Join-Path $finaleArt 'finale-roof-gardens-v2-grounded.png'
Blend-Down $rgPad $cySrc 585 768 275 95  $false 'rg1' $rgMid
Blend-Down $rgMid $cySrc 585 768 276 105 $true  'rg2' $rgOut

Write-Output "=== 2. Broken Courtyard (solid-core mountain -> 2740x1124) ==="
$cyPad = Join-Path $sources 'sm-cy-pad.png'
[SolidMountainBuilder]::PrepUpper($cySrc, 768, 0, 260, $cyPad)
$cyMid = Join-Path $sources 'sm-cy-mid.png'
$cyOut = Join-Path $finaleArt 'finale-courtyard-grounded.png'
Blend-Down $cyPad $cySrc 585 768 286 110 $true  'cy1' $cyMid
Blend-Down $cyMid $cySrc 585 768 285 105 $false 'cy2' $cyOut

Write-Output "=== 3. Crown Keep (solid-core mountain -> 1896x1134) ==="
$crownPad = Join-Path $sources 'sm-crown-pad.png'
[SolidMountainBuilder]::PrepUpper($crownSrc, 768, 160, 260, $crownPad)
$cMid = Join-Path $sources 'sm-crown-mid.png'
$crownOut = Join-Path $finaleArt 'finale-crown-keep-v2-grounded.png'
Blend-Down $crownPad $crownSrc 595 768 290 105 $true  'c1' $cMid
Blend-Down $cMid     $crownSrc 595 768 286 105 $false 'c2' $crownOut

Write-Output "=== 4. Watchtower (solid-core mountain -> 1896x1023) ==="
$wtPad = Join-Path $sources 'sm-wt-pad.png'
[SolidMountainBuilder]::PrepUpper($wtSrc, 700, 0, 260, $wtPad)
$wMid = Join-Path $sources 'sm-wt-mid.png'
$wtOut = Join-Path $finaleArt 'finale-watchtower-v1-grounded.png'
Blend-Down $wtPad $wtSrc    545 698 265 105 $true  'wt1' $wMid
Blend-Down $wMid  $crownSrc 595 768 268 105 $false 'wt2' $wtOut

# Render dark-background verification sheet of ALL 4 solid-core mountains
$sheet = [System.Drawing.Bitmap]::new(1800, 1200, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($sheet)
$g.Clear([System.Drawing.Color]::FromArgb(255, 36, 44, 68))
$items = @($rgOut, $cyOut, $crownOut, $wtOut)
for ($i = 0; $i -lt 4; $i++) {
    $im = [System.Drawing.Bitmap]::new($items[$i])
    $col = $i % 2; $row = [int][Math]::Floor($i / 2)
    $g.DrawImage($im, $col * 900 + 20, $row * 600 + 10, 860, 580)
    $im.Dispose()
}
$g.Dispose()
$sheet.Save((Join-Path $scratch 'deep-landmarks-check.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$sheet.Dispose()
Write-Output "All 4 solid-core notch-free deep-mountain landmarks built cleanly!"
