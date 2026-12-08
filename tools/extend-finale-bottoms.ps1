$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$finaleArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$courtyardArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundCourtyardArt'
$sources = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'

$code = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class BottomExtender
{
    static float Smoothstep(float e0, float e1, float x)
    {
        float t = Math.Max(0f, Math.Min(1f, (x - e0) / (e1 - e0)));
        return t * t * (3f - 2f * t);
    }

    // Extend a 3960x724 seamless valley/ridge tile downward by extraH pixels using staggered,
    // deeper-shaded painted forest rows from the master strip so falling to water level never shows a bottom edge.
    public static void ExtendStripTile(string masterPath, int tileIndex, int tileW, int extraH, string outPath,
        byte deepR, byte deepG, byte deepB)
    {
        using (var master = new Bitmap(masterPath))
        {
            int srcH = master.Height;
            int outH = srcH + extraH;
            int mw = master.Width;

            var mData = master.LockBits(new Rectangle(0, 0, mw, srcH), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] mBuf = new byte[mw * srcH * 4];
            Marshal.Copy(mData.Scan0, mBuf, 0, mBuf.Length);
            master.UnlockBits(mData);

            // Find opaque bottom forest band (y in [470..srcH-1]) for natural staggered canopy continuation
            byte[] outBuf = new byte[tileW * outH * 4];
            int baseX = tileIndex * tileW;

            // 1. Copy original top 724px verbatim
            for (int y = 0; y < srcH; y++)
            {
                for (int x = 0; x < tileW; x++)
                {
                    int mx = Math.Min(mw - 1, baseX + x);
                    int mi = (y * mw + mx) * 4;
                    int oi = (y * tileW + x) * 4;
                    outBuf[oi]     = mBuf[mi];
                    outBuf[oi + 1] = mBuf[mi + 1];
                    outBuf[oi + 2] = mBuf[mi + 2];
                    outBuf[oi + 3] = mBuf[mi + 3];
                }
            }

            // 2. Seamlessly blend staggered deeper forest rows below y = srcH - 90 down to outH
            // Row band uses [480 .. srcH - 1] (244px tall dense tree canopy!) shifted horizontally by +1730px and +3460px
            int bandTop = 480;
            int bandH = srcH - bandTop; // 244px
            int blendStart = srcH - 84; // smooth 84px vertical crossfade into first lower row

            for (int y = blendStart; y < outH; y++)
            {
                float depth01 = Smoothstep(srcH - 60, outH - 1, y);
                // Two staggered tiled bands vertically overlapping so there is no horizontal seam in the extension either
                int dy = y - blendStart;
                int cycle = bandH - 72; // 172px step
                int rowIdx = dy / cycle;
                int localY = dy % cycle;

                for (int x = 0; x < tileW; x++)
                {
                    // Sample current row
                    int shift1 = (baseX + x + (rowIdx + 1) * 1733) % (mw - 1);
                    int sy1 = Math.Min(srcH - 1, bandTop + localY);
                    int i1 = (sy1 * mw + shift1) * 4;
                    float b = mBuf[i1], g = mBuf[i1 + 1], r = mBuf[i1 + 2];

                    // Blend top 72px of each subsequent row smoothly with the tail of the previous row
                    if (localY < 72 && rowIdx > 0)
                    {
                        float wRow = Smoothstep(0, 72, localY);
                        int shiftPrev = (baseX + x + rowIdx * 1733) % (mw - 1);
                        int syPrev = Math.Min(srcH - 1, bandTop + cycle + localY);
                        int iPrev = (syPrev * mw + shiftPrev) * 4;
                        b = mBuf[iPrev]     * (1f - wRow) + b * wRow;
                        g = mBuf[iPrev + 1] * (1f - wRow) + g * wRow;
                        r = mBuf[iPrev + 2] * (1f - wRow) + r * wRow;
                    }

                    // Gentle depth shading toward cool canyon pine mist as you descend deep below the valley
                    float mist = depth01 * 0.52f;
                    b = b * (1f - mist) + deepB * mist;
                    g = g * (1f - mist) + deepG * mist;
                    r = r * (1f - mist) + deepR * mist;

                    int oi = (y * tileW + x) * 4;
                    if (y < srcH)
                    {
                        float wExt = Smoothstep(blendStart, srcH - 1, y);
                        // Also add subtle wavy offset along x so the blend line isn't ruler-horizontal
                        float wave = (float)Math.Sin((baseX + x) * 0.015) * 14f + (float)Math.Sin((baseX + x) * 0.043) * 7f;
                        wExt = Smoothstep(blendStart + wave, srcH - 1 + wave * 0.3f, y);
                        float origA = outBuf[oi + 3] / 255f;
                        if (origA > 0.01f)
                        {
                            outBuf[oi]     = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi]     * (1f - wExt) + b * wExt)));
                            outBuf[oi + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi + 1] * (1f - wExt) + g * wExt)));
                            outBuf[oi + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi + 2] * (1f - wExt) + r * wExt)));
                            outBuf[oi + 3] = 255;
                        }
                    }
                    else
                    {
                        outBuf[oi]     = (byte)Math.Max(0, Math.Min(255, Math.Round(b)));
                        outBuf[oi + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(g)));
                        outBuf[oi + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(r)));
                        outBuf[oi + 3] = 255;
                    }
                }
            }

            using (var dst = new Bitmap(tileW, outH, PixelFormat.Format32bppArgb))
            {
                dst.SetResolution(72, 72);
                var dData = dst.LockBits(new Rectangle(0, 0, tileW, outH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                Marshal.Copy(outBuf, 0, dData.Scan0, outBuf.Length);
                dst.UnlockBits(dData);
                dst.Save(outPath, ImageFormat.Png);
            }
        }
    }

    // Extend a landmark downward by extraH pixels with an organically continuing dark forested hill skirt
    // that softly feathers out at its bottom so even a full fall to the river shows ZERO hard bottom edge.
    public static void ExtendLandmarkBase(string srcPath, string forestRefPath, int extraH, int leftFadePx, string outPath)
    {
        using (var src = new Bitmap(srcPath))
        using (var fRef = new Bitmap(forestRefPath))
        {
            int w = src.Width;
            int srcH = src.Height;
            int outH = srcH + extraH;
            int fw = fRef.Width, fh = fRef.Height;

            var sData = src.LockBits(new Rectangle(0, 0, w, srcH), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] sBuf = new byte[w * srcH * 4];
            Marshal.Copy(sData.Scan0, sBuf, 0, sBuf.Length);
            src.UnlockBits(sData);

            var fData = fRef.LockBits(new Rectangle(0, 0, fw, fh), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] fBuf = new byte[fw * fh * 4];
            Marshal.Copy(fData.Scan0, fBuf, 0, fBuf.Length);
            fRef.UnlockBits(fData);

            // Measure horizontal footprint of opaque pixels near bottom of landmark (rows srcH-70 .. srcH-15)
            int footL = w, footR = 0;
            int[] colBottomA = new int[w];
            for (int x = 0; x < w; x++)
            {
                int maxA = 0;
                for (int y = Math.Max(0, srcH - 70); y < srcH; y++)
                {
                    int a = sBuf[(y * w + x) * 4 + 3];
                    if (a > maxA) maxA = a;
                }
                colBottomA[x] = maxA;
                if (maxA >= 128)
                {
                    if (x < footL) footL = x;
                    if (x > footR) footR = x;
                }
            }

            byte[] outBuf = new byte[w * outH * 4];
            // Copy original top
            Array.Copy(sBuf, outBuf, sBuf.Length);

            int blendStart = srcH - 80;
            int bandTop = 480;
            int bandH = fh - bandTop;

            for (int y = blendStart; y < outH; y++)
            {
                float dy = y - blendStart;
                // Smooth vertical fade-out over the lower 170px of the extended skirt (wavy contour!)
                for (int x = 0; x < w; x++)
                {
                    // Horizontal envelope: match the hill's own organic width and softly taper at the outer left/right edges
                    float envL = Smoothstep(footL - 10, footL + 130, x);
                    float envR = 1f - Smoothstep(footR - 130, footR + 10, x);
                    float horizEnv = envL * envR;

                    // Sample lush painted pine/foliage texture from forest reference
                    int fx = (x + 620) % fw;
                    int fy = bandTop + ((int)(y - blendStart) % Math.Max(1, bandH - 1));
                    int fi = (fy * fw + fx) * 4;
                    float fb = fBuf[fi] * 0.90f;
                    float fg = fBuf[fi + 1] * 0.90f;
                    float fr = fBuf[fi + 2] * 0.90f;

                    float wave = (float)Math.Sin(x * 0.017) * 18f + (float)Math.Sin(x * 0.049) * 9f;
                    // Bottom alpha fade-out across the last 180px of the extended skirt
                    float fadeOut = 1f - Smoothstep(outH - 190 + wave, outH - 12 + wave * 0.4f, y);
                    // Also softly taper the bottom-left edge if requested (e.g. Crown Keep's bottom-left 88px spruce tip)
                    if (leftFadePx > 0 && x < leftFadePx)
                    {
                        float lf = Smoothstep(0, leftFadePx, x);
                        int oi0 = (y * w + x) * 4;
                        if (y < srcH) outBuf[oi0 + 3] = (byte)Math.Round(outBuf[oi0 + 3] * lf);
                        horizEnv *= lf;
                    }

                    int oi = (y * w + x) * 4;
                    if (y < srcH)
                    {
                        // Only softly blend into existing opaque bottom pixels of the landmark (never paint over sky!)
                        float origA = outBuf[oi + 3] / 255f;
                        if (origA > 0.01f && horizEnv > 0.01f)
                        {
                            float wExt = Smoothstep(blendStart + wave * 0.4f, srcH - 4, y) * horizEnv;
                            outBuf[oi]     = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi]     * (1f - wExt) + fb * wExt)));
                            outBuf[oi + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi + 1] * (1f - wExt) + fg * wExt)));
                            outBuf[oi + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi + 2] * (1f - wExt) + fr * wExt)));
                        }
                        // If the original landmark curved up transparently near bottom (e.g. Watchtower corners),
                        // smoothly fade any thin remaining bottom edge
                        if (y > srcH - 40 && origA > 0.01f && horizEnv < 0.99f)
                        {
                            float cornerFade = Smoothstep(srcH - 1, srcH - 40, y);
                            float keepA = origA * (horizEnv + (1f - horizEnv) * cornerFade);
                            outBuf[oi + 3] = (byte)Math.Max(0, Math.Min(255, Math.Round(keepA * 255f)));
                        }
                    }
                    else
                    {
                        // Below original bottom: smooth forest hill skirt fading cleanly to 0 alpha
                        float skirtA = horizEnv * fadeOut;
                        // Slightly narrow the hill footprint as it descends/fades into the valley mist
                        float lowerTaper = Smoothstep(footL + (y - srcH) * 0.25f, footL + 160 + (y - srcH) * 0.25f, x)
                                         * (1f - Smoothstep(footR - 160 - (y - srcH) * 0.25f, footR - (y - srcH) * 0.25f, x));
                        skirtA *= lowerTaper;
                        outBuf[oi]     = (byte)Math.Max(0, Math.Min(255, Math.Round(fb)));
                        outBuf[oi + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(fg)));
                        outBuf[oi + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(fr)));
                        outBuf[oi + 3] = (byte)Math.Max(0, Math.Min(255, Math.Round(skirtA * 255f)));
                    }
                }
            }

            // Also apply left-edge soft taper on Crown Keep above blendStart (rows srcH-100 .. blendStart) if leftFadePx > 0
            if (leftFadePx > 0)
            {
                for (int y = Math.Max(0, srcH - 110); y < blendStart; y++)
                {
                    for (int x = 0; x < leftFadePx; x++)
                    {
                        int oi = (y * w + x) * 4;
                        float lf = Smoothstep(0, leftFadePx, x);
                        outBuf[oi + 3] = (byte)Math.Round(outBuf[oi + 3] * lf);
                    }
                }
            }

            using (var dst = new Bitmap(w, outH, PixelFormat.Format32bppArgb))
            {
                dst.SetResolution(72, 72);
                var dData = dst.LockBits(new Rectangle(0, 0, w, outH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                Marshal.Copy(outBuf, 0, dData.Scan0, outBuf.Length);
                dst.UnlockBits(dData);
                dst.Save(outPath, ImageFormat.Png);
            }
        }
    }
}
"@
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing

$nearMaster = Join-Path $sources 'm2v2-near-master.png'
$farMaster  = Join-Path $sources 'm2v2-far-master.png'
$forestRef  = Join-Path $checkout 'Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png'

$names = @('a','b','c','d')
for ($i = 0; $i -lt 4; $i++) {
    $out = Join-Path $finaleArt ("finale-near-valley-{0}-v1.png" -f $names[$i])
    [BottomExtender]::ExtendStripTile($nearMaster, $i, 3960, 560, $out, 62, 86, 98)
    Write-Output "Extended near tile $($names[$i]) -> 3960x1284"
}
for ($i = 0; $i -lt 3; $i++) {
    $out = Join-Path $finaleArt ("finale-far-ridges-{0}-v1.png" -f $names[$i])
    [BottomExtender]::ExtendStripTile($farMaster, $i, 3960, 440, $out, 98, 108, 134)
    Write-Output "Extended far tile $($names[$i]) -> 3960x1164"
}

# Extend all 4 landmarks with soft wooded hill base skirts (keeping originals intact, writing *-grounded.png for preview!)
[BottomExtender]::ExtendLandmarkBase((Join-Path $finaleArt 'finale-roof-gardens-v2.png'), $forestRef, 260, 0, (Join-Path $finaleArt 'finale-roof-gardens-v2-grounded.png'))
[BottomExtender]::ExtendLandmarkBase((Join-Path $courtyardArt 'courtyard-ruin-connected-v1.png'), $forestRef, 260, 0, (Join-Path $finaleArt 'finale-courtyard-grounded.png'))
[BottomExtender]::ExtendLandmarkBase((Join-Path $finaleArt 'finale-crown-keep-v2.png'), $forestRef, 280, 40, (Join-Path $finaleArt 'finale-crown-keep-v2-grounded.png'))
[BottomExtender]::ExtendLandmarkBase((Join-Path $finaleArt 'finale-watchtower-v1.png'), $forestRef, 280, 0, (Join-Path $finaleArt 'finale-watchtower-v1-grounded.png'))
Write-Output "All Milestone 2 strips and landmarks extended cleanly for full-depth falling!"
