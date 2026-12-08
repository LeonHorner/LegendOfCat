$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$introArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundIntroArt'
$scratch  = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch'
$skySrc   = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\golden_river_sky_v1_1796738409028.jpg'

$code = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class SeamlessSkyBuilder
{
    static float Smoothstep(float t) { t = Math.Max(0f, Math.Min(1f, t)); return t * t * (3f - 2f * t); }

    // Create a 100% horizontally wrap-seamless, non-mirrored sky tile by crossfading the outer overlapW pixels
    // of the right edge smoothly into the left edge (where gradients match and clouds are soft).
    public static void BuildWrapSky(string srcPath, int overlapW, string outPath, string checkPath)
    {
        using (var src = new Bitmap(srcPath))
        {
            int sw = src.Width, sh = src.Height;
            int outW = sw - overlapW;
            var sData = src.LockBits(new Rectangle(0, 0, sw, sh), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] sBuf = new byte[sw * sh * 4];
            Marshal.Copy(sData.Scan0, sBuf, 0, sBuf.Length);
            src.UnlockBits(sData);

            byte[] outBuf = new byte[outW * sh * 4];
            for (int y = 0; y < sh; y++)
            {
                for (int x = 0; x < outW; x++)
                {
                    int oi = (y * outW + x) * 4;
                    if (x < overlapW)
                    {
                        // Smooth cosine-like crossfade from right tail (x + outW) -> left head (x)
                        float w = Smoothstep((float)x / overlapW);
                        int iHead = (y * sw + x) * 4;
                        int iTail = (y * sw + (x + outW)) * 4;
                        outBuf[oi]     = (byte)Math.Round(sBuf[iTail]     * (1f - w) + sBuf[iHead]     * w);
                        outBuf[oi + 1] = (byte)Math.Round(sBuf[iTail + 1] * (1f - w) + sBuf[iHead + 1] * w);
                        outBuf[oi + 2] = (byte)Math.Round(sBuf[iTail + 2] * (1f - w) + sBuf[iHead + 2] * w);
                        outBuf[oi + 3] = 255;
                    }
                    else
                    {
                        int si = (y * sw + x) * 4;
                        outBuf[oi]     = sBuf[si];
                        outBuf[oi + 1] = sBuf[si + 1];
                        outBuf[oi + 2] = sBuf[si + 2];
                        outBuf[oi + 3] = 255;
                    }
                }
            }

            using (var dst = new Bitmap(outW, sh, PixelFormat.Format32bppArgb))
            {
                dst.SetResolution(72, 72);
                var dData = dst.LockBits(new Rectangle(0, 0, outW, sh), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                Marshal.Copy(outBuf, 0, dData.Scan0, outBuf.Length);
                dst.UnlockBits(dData);
                dst.Save(outPath, ImageFormat.Png);

                // 2x tiled check
                using (var chk = new Bitmap(outW * 2, sh, PixelFormat.Format32bppArgb))
                {
                    using (var g = Graphics.FromImage(chk))
                    {
                        g.DrawImage(dst, 0, 0, outW, sh);
                        g.DrawImage(dst, outW, 0, outW, sh);
                    }
                    chk.Save(checkPath, ImageFormat.Png);
                }
            }
        }
    }
}
"@
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing

$skyOut = Join-Path $introArt 'golden-river-sky-seamless-v1.png'
$chkOut = Join-Path $scratch 'sky-wrap-check.png'
[SeamlessSkyBuilder]::BuildWrapSky($skySrc, 280, $skyOut, $chkOut)
Write-Output "Built 100% seam-free non-mirrored sky: $skyOut (1096x768)"
