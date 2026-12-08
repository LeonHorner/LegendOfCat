param(
    [string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe',
    [string]$OnlyName = ''
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$introArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundIntroArt'
$courtyardArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundCourtyardArt'
$finaleArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$sources = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'
$scratch = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch'

$code = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class M3MountainBuilder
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

    public static void PrepUpper(string srcPath, int cropH, int cleanLeftX, int cleanRightFromEnd, int padEachSide, string outPath)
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

                if (cleanLeftX > 0 || cleanRightFromEnd > 0)
                {
                    var sData = crop.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                    byte[] buf = new byte[w * h * 4];
                    Marshal.Copy(sData.Scan0, buf, 0, buf.Length);
                    int slopeStartY = Math.Max(0, h - 360);
                    for (int y = 0; y < h; y++)
                    {
                        float t = y <= slopeStartY ? 0f : (y - slopeStartY) / Math.Max(1f, (float)(h - slopeStartY));
                        float wave = (float)(Math.Sin(y * 0.035) * 9.0 + Math.Cos(y * 0.08) * 4.0);
                        if (cleanLeftX > 0)
                        {
                            float cutL = cleanLeftX - t * 115f + wave;
                            for (int x = 0; x < cleanLeftX + 35 && x < w; x++)
                            {
                                int idx = (y * w + x) * 4;
                                if (buf[idx + 3] == 0) continue;
                                if (x < cutL - 3f) buf[idx + 3] = 0;
                                else if (x < cutL + 3f) buf[idx + 3] = (byte)Math.Round(buf[idx + 3] * Smoothstep(cutL - 3f, cutL + 3f, x));
                            }
                        }
                        if (cleanRightFromEnd > 0)
                        {
                            float cutR = (w - cleanRightFromEnd) + t * 115f - wave;
                            for (int x = Math.Max(0, w - cleanRightFromEnd - 35); x < w; x++)
                            {
                                int idx = (y * w + x) * 4;
                                if (buf[idx + 3] == 0) continue;
                                if (x > cutR + 3f) buf[idx + 3] = 0;
                                else if (x > cutR - 3f) buf[idx + 3] = (byte)Math.Round(buf[idx + 3] * (1f - Smoothstep(cutR - 3f, cutR + 3f, x)));
                            }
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

    public static void MakeSolidWideningBand(string srcPath, int bandTop, int bandBot, int targetH, int outW,
        int upperL, int upperR, int overlapY, bool flipX, float slopeRate, string outPath)
    {
        using (var src = new Bitmap(srcPath))
        {
            int bh = bandBot - bandTop;
            int srcL = 0, srcR = src.Width - 1;
            for (int y = bandTop; y < bandBot; y += 2)
            {
                int rowL = 0; while (rowL < src.Width && src.GetPixel(rowL, y).A < 220) rowL++;
                int rowR = src.Width - 1; while (rowR > rowL && src.GetPixel(rowR, y).A < 220) rowR--;
                if (rowL > srcL) srcL = rowL;
                if (rowR < srcR) srcR = rowR;
            }
            srcL = Math.Min(src.Width / 2 - 32, srcL + 12);
            srcR = Math.Max(src.Width / 2 + 32, srcR - 12);
            int srcSpan = Math.Max(64, srcR - srcL + 1);
            int widenPx = (int)Math.Ceiling(24 + slopeRate * Math.Max(1, targetH - overlapY) + 32);
            int targetBotL = Math.Max(10, upperL - widenPx);
            int targetBotR = Math.Min(outW - 11, upperR + widenPx);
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
                        float jitterL = (float)(Math.Sin(y * 0.028) * 10.0 + Math.Cos(y * 0.065) * 5.0 + Math.Sin(y * 0.11) * 2.5);
                        float jitterR = (float)(Math.Cos(y * 0.026) * 10.0 + Math.Sin(y * 0.061) * 5.0 + Math.Cos(y * 0.10) * 2.5);
                        float slopeOffset = y < overlapY
                            ? 45f - 57f * ((float)y / Math.Max(1, overlapY))
                            : -12f - slopeRate * (y - overlapY);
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

function Blend-Down([string]$upperPng, [string]$bandSrc, [int]$bandTop, [int]$bandBot, [int]$targetH, [int]$overlapY, [bool]$flipX, [float]$slopeRate, [string]$tag, [string]$outPng) {
    $span = [M3MountainBuilder]::GetBottomSpan($upperPng)
    $upperL = $span[0]; $upperR = $span[1]; $uw = $span[2]; $uh = $span[3]
    $bandPng = Join-Path $sources "tmp-m3m-$tag-band.png"
    [M3MountainBuilder]::MakeSolidWideningBand($bandSrc, $bandTop, $bandBot, $targetH, $uw, $upperL, $upperR, $overlapY, $flipX, $slopeRate, $bandPng)
    $totalH = $uh - $overlapY + $targetH
    $centerY = ($uh - $overlapY) + ($targetH / 2.0)
    $centerX = $uw / 2.0
    $canvas = ('{\"width\":' + $uw + ',\"height\":' + $totalH + ',\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}')
    $place = (@{ path = $bandPng; fit = $false; smartObject = $false; center = @($centerX, $centerY) } | ConvertTo-Json -Compress) -replace '"', '\"'
    $docOut = Join-Path $sources "tmp-m3m-$tag.pcraft"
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

$cySrc = Join-Path $courtyardArt 'courtyard-ruin-connected-v1.png'
$crownSrc = Join-Path $finaleArt 'finale-crown-keep-v2.png'

$targets = @(
    @{ name='intro-watermill-v1';        cropH=675; cleanL=0;   cleanR=0;   pad=260; slope=0.58; bandSrc=$cySrc;    bTop=585; bBot=768 },
    @{ name='intro-aqueduct-v1';         cropH=600; cleanL=0;   cleanR=0;   pad=260; slope=0.58; bandSrc=$cySrc;    bTop=585; bBot=768 },
    @{ name='intro-willow-v1';           cropH=740; cleanL=50;  cleanR=50;  pad=260; slope=0.58; bandSrc=$cySrc;    bTop=585; bBot=768 },
    @{ name='intro-cat-king-castle-v1';  cropH=750; cleanL=90;  cleanR=50;  pad=260; slope=0.58; bandSrc=$cySrc;    bTop=585; bBot=768 },
    @{ name='ascent-hillside-fortress-v1'; cropH=768; cleanL=85; cleanR=85; pad=440; slope=1.12; bandSrc=$crownSrc; bTop=595; bBot=768 },
    @{ name='ascent-abbey-ruins-v1';       cropH=768; cleanL=145; cleanR=145; pad=440; slope=1.08; bandSrc=$crownSrc; bTop=595; bBot=768 },
    @{ name='ascent-cliff-citadel-v1';     cropH=768; cleanL=110; cleanR=110; pad=440; slope=1.08; bandSrc=$crownSrc; bTop=595; bBot=768 }
)

foreach ($t in $targets) {
    if ($OnlyName -and $t.name -ne $OnlyName) { continue }
    $srcPath = Join-Path $introArt ($t.name + '.png')
    if (-not (Test-Path $srcPath)) { Write-Output "Skipping missing $srcPath"; continue }
    Write-Output "=== Grounding $($t.name) ==="
    $pad = Join-Path $sources ("m3m-$($t.name)-pad.png")
    [M3MountainBuilder]::PrepUpper($srcPath, $t.cropH, $t.cleanL, $t.cleanR, $t.pad, $pad)
    $mid = Join-Path $sources ("m3m-$($t.name)-mid.png")
    $out = Join-Path $introArt ($t.name + '-grounded.png')
    Blend-Down $pad $t.bandSrc $t.bTop $t.bBot 260 95  $false $t.slope ($t.name + '1') $mid
    Blend-Down $mid $t.bandSrc $t.bTop $t.bBot 260 100 $true  $t.slope ($t.name + '2') $out
}
Write-Output "Milestone 3 landmark bases built!"
