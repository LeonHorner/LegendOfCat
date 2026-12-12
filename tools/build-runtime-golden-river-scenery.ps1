param([string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout  = Split-Path $PSScriptRoot -Parent
$ascentArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundAscentArt'
$finaleArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$introArt  = Join-Path $checkout 'Assets/Game/Editor/BackgroundIntroArt'
$outDir    = Join-Path $checkout 'Assets/Game/Resources/GoldenRiver/Scenery'
$scratch   = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch\rolling-build'
New-Item -ItemType Directory -Force -Path $outDir  | Out-Null
New-Item -ItemType Directory -Force -Path $scratch | Out-Null

# 1. Copy seamless non-mirrored sky and all 9 grounded unique landmarks
Copy-Item (Join-Path $introArt 'golden-river-sky-seamless-v1.png') (Join-Path $outDir 'bg-sky-seamless-v1.png') -Force
$landmarkMap = @{
    (Join-Path $introArt  'intro-watermill-v1-grounded.png')          = 'bg-landmark-watermill-v1.png'
    (Join-Path $introArt  'intro-aqueduct-v1-grounded.png')           = 'bg-landmark-aqueduct-v1.png'
    (Join-Path $introArt  'intro-cat-king-castle-v1-grounded.png')    = 'bg-landmark-cat-king-v1.png'
    (Join-Path $introArt  'intro-willow-v1-grounded.png')             = 'bg-landmark-willow-v1.png'
    (Join-Path $introArt  'ascent-hillside-fortress-v1-grounded.png') = 'bg-landmark-fortress-v1.png'
    (Join-Path $introArt  'ascent-abbey-ruins-v1-grounded.png')       = 'bg-landmark-abbey-ruins-v1.png'
    (Join-Path $introArt  'ascent-cliff-citadel-v1-grounded.png')     = 'bg-landmark-cliff-citadel-v1.png'
    (Join-Path $finaleArt 'finale-roof-gardens-v2-grounded.png')      = 'bg-landmark-roof-gardens-v1.png'
    (Join-Path $finaleArt 'finale-courtyard-grounded.png')            = 'bg-landmark-courtyard-v1.png'
    (Join-Path $finaleArt 'finale-crown-keep-v2-grounded.png')        = 'bg-landmark-crown-keep-v1.png'
    (Join-Path $finaleArt 'finale-watchtower-v1-grounded.png')        = 'bg-landmark-watchtower-v1.png'
}
foreach ($kv in $landmarkMap.GetEnumerator()) {
    Copy-Item $kv.Key (Join-Path $outDir $kv.Value) -Force
}
Write-Output "Copied sky + 9 grounded landmarks into $outDir"

$cs = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public sealed class RollingMaster
{
    public readonly int H = 724;
    public int Width;
    readonly int capacity;
    readonly byte[] buf;

    public RollingMaster(int maxCapacity)
    {
        capacity = maxCapacity;
        buf = new byte[capacity * H * 4];
        Width = 0;
    }

    static float Smoothstep(float e0, float e1, float x)
    {
        float t = Math.Max(0f, Math.Min(1f, (x - e0) / (e1 - e0)));
        return t * t * (3f - 2f * t);
    }

    public void LoadInitial(string pngPath)
    {
        using (var b = new Bitmap(pngPath))
        {
            int w = Math.Min(b.Width, capacity);
            var d = b.LockBits(new Rectangle(0, 0, b.Width, H), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] tmp = new byte[b.Width * H * 4];
            Marshal.Copy(d.Scan0, tmp, 0, tmp.Length);
            b.UnlockBits(d);
            for (int y = 0; y < H; y++)
                Buffer.BlockCopy(tmp, y * b.Width * 4, buf, y * capacity * 4, w * 4);
            Width = w;
        }
    }

    public int ExportTail(int tailW, string outPath)
    {
        int startX = Math.Max(0, Width - tailW);
        int w = Width - startX;
        using (var dst = new Bitmap(w, H, PixelFormat.Format32bppArgb))
        {
            dst.SetResolution(72, 72);
            var d = dst.LockBits(new Rectangle(0, 0, w, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            byte[] tmp = new byte[w * H * 4];
            for (int y = 0; y < H; y++)
                Buffer.BlockCopy(buf, (y * capacity + startX) * 4, tmp, y * w * 4, w * 4);
            Marshal.Copy(tmp, 0, d.Scan0, tmp.Length);
            dst.UnlockBits(d);
            dst.Save(outPath, ImageFormat.Png);
        }
        return startX;
    }

    public void CommitBlended(int tailStartX, string blendedPng, int fadeW)
    {
        using (var b = new Bitmap(blendedPng))
        {
            int bw = b.Width;
            var d = b.LockBits(new Rectangle(0, 0, bw, H), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] tmp = new byte[bw * H * 4];
            Marshal.Copy(d.Scan0, tmp, 0, tmp.Length);
            b.UnlockBits(d);
            int maxW = Math.Min(bw, capacity - tailStartX);
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < maxW; x++)
                {
                    int mx = tailStartX + x;
                    int mi = (y * capacity + mx) * 4;
                    int bi = (y * bw + x) * 4;
                    if (x < fadeW && mx < Width)
                    {
                        float t = Smoothstep(0f, fadeW, x);
                        for (int c = 0; c < 4; c++)
                            buf[mi + c] = (byte)Math.Round(buf[mi + c] * (1f - t) + tmp[bi + c] * t);
                    }
                    else
                    {
                        buf[mi] = tmp[bi]; buf[mi + 1] = tmp[bi + 1]; buf[mi + 2] = tmp[bi + 2]; buf[mi + 3] = tmp[bi + 3];
                    }
                }
            }
            Width = tailStartX + maxW;
        }
    }

    public void SliceAndExtend(int tileIndex, int tileW, int extraH, string outPath, byte deepR, byte deepG, byte deepB)
    {
        int srcH = H, outH = srcH + extraH, mw = Width;
        byte[] outBuf = new byte[tileW * outH * 4];
        int baseX = tileIndex * tileW;
        for (int y = 0; y < srcH; y++)
            for (int x = 0; x < tileW; x++)
            {
                int mx = Math.Min(mw - 1, baseX + x);
                int mi = (y * capacity + mx) * 4, oi = (y * tileW + x) * 4;
                outBuf[oi] = buf[mi]; outBuf[oi + 1] = buf[mi + 1]; outBuf[oi + 2] = buf[mi + 2]; outBuf[oi + 3] = buf[mi + 3];
            }

        int bandTop = 480, bandH = srcH - bandTop, blendStart = srcH - 84, cycle = bandH - 72;
        for (int y = blendStart; y < outH; y++)
        {
            float depth01 = Smoothstep(srcH - 60, outH - 1, y);
            int dy = y - blendStart, rowIdx = dy / cycle, localY = dy % cycle;
            for (int x = 0; x < tileW; x++)
            {
                int shift1 = (baseX + x + (rowIdx + 1) * 1733) % (mw - 1);
                int sy1 = Math.Min(srcH - 1, bandTop + localY);
                int i1 = (sy1 * capacity + shift1) * 4;
                float b = buf[i1], g = buf[i1 + 1], r = buf[i1 + 2];
                if (localY < 72 && rowIdx > 0)
                {
                    float wRow = Smoothstep(0, 72, localY);
                    int shiftPrev = (baseX + x + rowIdx * 1733) % (mw - 1);
                    int syPrev = Math.Min(srcH - 1, bandTop + cycle + localY);
                    int iPrev = (syPrev * capacity + shiftPrev) * 4;
                    b = buf[iPrev] * (1f - wRow) + b * wRow;
                    g = buf[iPrev + 1] * (1f - wRow) + g * wRow;
                    r = buf[iPrev + 2] * (1f - wRow) + r * wRow;
                }
                float mist = depth01 * 0.52f;
                b = b * (1f - mist) + deepB * mist;
                g = g * (1f - mist) + deepG * mist;
                r = r * (1f - mist) + deepR * mist;
                int oi = (y * tileW + x) * 4;
                if (y < srcH)
                {
                    float wave = (float)Math.Sin((baseX + x) * 0.015) * 14f + (float)Math.Sin((baseX + x) * 0.043) * 7f;
                    float wExt = Smoothstep(blendStart + wave, srcH - 1 + wave * 0.3f, y);
                    if (outBuf[oi + 3] > 2)
                    {
                        outBuf[oi] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi] * (1f - wExt) + b * wExt)));
                        outBuf[oi + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi + 1] * (1f - wExt) + g * wExt)));
                        outBuf[oi + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi + 2] * (1f - wExt) + r * wExt)));
                        outBuf[oi + 3] = 255;
                    }
                }
                else
                {
                    outBuf[oi] = (byte)Math.Max(0, Math.Min(255, Math.Round(b)));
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
"@
Add-Type -TypeDefinition $cs -ReferencedAssemblies System.Drawing

function Prep-Piece([string]$srcPath, [string]$dstPath, [int]$shiftY, [int]$cropX = 0, [int]$cropW = 0, [bool]$flipX = $false) {
    $src = [System.Drawing.Bitmap]::new($srcPath)
    try {
        if ($flipX) { $src.RotateFlip([System.Drawing.RotateFlipType]::RotateNoneFlipX) }
        if ($cropW -le 0) { $cropW = $src.Width - $cropX }
        $dst = [System.Drawing.Bitmap]::new($cropW, 724, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        try {
            $dst.SetResolution(72, 72)
            $g = [System.Drawing.Graphics]::FromImage($dst)
            try {
                $g.Clear([System.Drawing.Color]::Transparent)
                if ($shiftY -ge 0) {
                    $drawH = [Math]::Min($src.Height, 724 - $shiftY)
                    $g.DrawImage($src, [System.Drawing.Rectangle]::new(0, $shiftY, $cropW, $drawH), [System.Drawing.Rectangle]::new($cropX, 0, $cropW, $drawH), [System.Drawing.GraphicsUnit]::Pixel)
                } else {
                    $srcY = -$shiftY
                    $drawH = [Math]::Min($src.Height - $srcY, 724)
                    $g.DrawImage($src, [System.Drawing.Rectangle]::new(0, 0, $cropW, $drawH), [System.Drawing.Rectangle]::new($cropX, $srcY, $cropW, $drawH), [System.Drawing.GraphicsUnit]::Pixel)
                }
            } finally { $g.Dispose() }
            $dst.Save($dstPath, [System.Drawing.Imaging.ImageFormat]::Png)
        } finally { $dst.Dispose() }
    } finally { $src.Dispose() }
}

function Find-TuckPlacement([string]$leftPng, [string]$rightSrcPng, [int]$cropX, [int]$cropW, [int]$targetSky, [bool]$flipX, [int]$minOv = 240) {
    $bL = [System.Drawing.Bitmap]::new($leftPng)
    $bR = [System.Drawing.Bitmap]::new($rightSrcPng)
    if ($flipX) { $bR.RotateFlip([System.Drawing.RotateFlipType]::RotateNoneFlipX) }
    try {
        if ($cropW -le 0) { $cropW = $bR.Width - $cropX }
        $wL = $bL.Width
        $scanL = [Math]::Min($wL, 860)
        $sL = @{}
        for ($dx = 1; $dx -le $scanL; $dx++) {
            $x = $wL - $dx
            $top = 724
            for ($y = 0; $y -lt 724; $y++) { if ($bL.GetPixel($x, $y).A -ge 128) { $top = $y; break } }
            $sL[$x] = $top
        }
        $maxScanR = [Math]::Min($cropW, 860)
        $sR = New-Object int[] $maxScanR
        for ($rx = 0; $rx -lt $maxScanR; $rx++) {
            $top = $bR.Height
            for ($y = 0; $y -lt $bR.Height; $y++) { if ($bR.GetPixel($cropX + $rx, $y).A -ge 128) { $top = $y; break } }
            $sR[$rx] = $top
        }
        $sRend = $bR.Height
        for ($y = 0; $y -lt $bR.Height; $y++) { if ($bR.GetPixel($cropX + $cropW - 1, $y).A -ge 128) { $sRend = $y; break } }

        $best = $null
        for ($trimR = 0; $trimR -le 320; $trimR += 40) {
            $effWL = $wL - $trimR
            $yL_at_end = $sL[$effWL - 1]
            for ($trimL = 0; $trimL -le 320; $trimL += 20) {
                for ($ov = $minOv; $ov -le 460; $ov += 10) {
                    if ($trimL + $ov -ge $maxScanR) { continue }
                    $joinX = $effWL - $ov
                    if (-not $sL.ContainsKey($joinX)) { continue }
                    $yL_at_R0 = $sL[$joinX]
                    $minSy = $yL_at_R0 - $sR[$trimL] + 4
                    $maxSy = $yL_at_end - $sR[$trimL + $ov - 1] - 4
                    if ($minSy -gt $maxSy) { continue }
                    for ($sy = $minSy; $sy -le $maxSy; $sy += 2) {
                        $outEndSky = $sRend + $sy
                        $midSky = $sR[$trimL + [int]($ov/2)] + $sy
                        if ($midSky -lt 95 -or $midSky -gt 520) { continue }
                        if ($outEndSky -lt 140 -or $outEndSky -gt 515) { continue }
                        if (($bR.Height + $sy) -lt 724) { continue }
                        $tuckR0 = ($sR[$trimL] + $sy) - $yL_at_R0
                        $tuckLend = $yL_at_end - ($sR[$trimL + $ov - 1] + $sy)
                        $score = [Math]::Abs($outEndSky - $targetSky) * 0.9 + [Math]::Abs($midSky - $targetSky) * 0.5 + ($trimR + $trimL) * 0.10 + [Math]::Abs($tuckR0 - 14) * 0.6 + [Math]::Abs($tuckLend - 14) * 0.6 + [Math]::Abs($ov - 340) * 0.08
                        if ($null -eq $best -or $score -lt $best.Score) {
                            $best = @{ TrimR = $trimR; TrimL = $trimL; Overlap = $ov; ShiftY = $sy; TuckR0 = $tuckR0; TuckLend = $tuckLend; OutEndSky = $outEndSky; Score = $score }
                        }
                    }
                }
            }
        }
        return $best
    } finally {
        $bL.Dispose(); $bR.Dispose()
    }
}

function Append-Rolling([RollingMaster]$master, [string]$pieceSrc, [int]$cropW, [int]$targetSky, [bool]$flipX, [string]$tag) {
    $tailPng = Join-Path $scratch "tail-$tag.png"
    $tailStartX = $master.ExportTail(1800, $tailPng)
    $fit = Find-TuckPlacement $tailPng $pieceSrc 0 $cropW $targetSky $flipX 240
    if ($null -eq $fit) { $fit = Find-TuckPlacement $tailPng $pieceSrc 0 $cropW $targetSky $flipX 180 }
    if ($null -eq $fit) { $fit = Find-TuckPlacement $tailPng $pieceSrc 0 $cropW $targetSky $flipX 140 }
    if ($null -eq $fit) { throw "Could not find tuck-under placement for $tag!" }

    $effCropX = $fit.TrimL
    $effCropW = if ($cropW -gt 0) { $cropW - $fit.TrimL } else { 0 }
    $tmpPiece = Join-Path $scratch "piece-$tag.png"
    Prep-Piece $pieceSrc $tmpPiece $fit.ShiftY $effCropX $effCropW $flipX

    $imgL = [System.Drawing.Image]::FromFile($tailPng); $origWL = $imgL.Width; $imgL.Dispose()
    $useLeft = $tailPng
    $wL = $origWL - $fit.TrimR
    if ($fit.TrimR -gt 0) {
        $useLeft = Join-Path $scratch "left-$tag.png"
        Prep-Piece $tailPng $useLeft 0 0 $wL $false
    }
    $imgR = [System.Drawing.Image]::FromFile($tmpPiece); $wR = $imgR.Width; $imgR.Dispose()
    $rightX = $wL - $fit.Overlap
    $totalW = $rightX + $wR
    $centerX = $rightX + ($wR / 2.0)

    $place = (@{ path = $tmpPiece; fit = $false; smartObject = $false; center = @($centerX, 362) } | ConvertTo-Json -Compress) -replace '"', '\"'
    $canvas = ('{\"width\":' + $totalW + ',\"height\":724,\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}')
    $docOut = Join-Path $scratch "doc-$tag.pcraft"
    $blendedPng = Join-Path $scratch "blend-$tag.png"
    & $PhotoCraft run $useLeft `
        --cmd image.canvasSize --params $canvas `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $docOut | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft failed on $tag" }
    & $PhotoCraft convert $docOut $blendedPng | Out-Null

    $master.CommitBlended($tailStartX, $blendedPng, 240)
    Write-Output ("  [{0}] ov={1} shiftY={2} endSky={3} tuck=+{4}/+{5}px -> masterWidth={6}" -f $tag, $fit.Overlap, $fit.ShiftY, $fit.OutEndSky, $fit.TuckR0, $fit.TuckLend, $master.Width)
}

$wvOrig  = Join-Path $ascentArt 'wooded-valley-v1.png'
$wvCont  = Join-Path $ascentArt 'wooded-valley-continuation-v1.png'
$exitV   = Join-Path $finaleArt 'finale-exit-valley-v1.png'
$autCrag = Join-Path $introArt  'biome-autumn-crags-valley-v1.png'
$drOrig  = Join-Path $ascentArt 'distant-ridges-v1.png'
$drCont  = Join-Path $ascentArt 'distant-ridges-continuation-v1.png'
$alpPeak = Join-Path $introArt  'biome-high-peaks-ridges-v1.png'

# 2. Unified Near Valley (9 x 3960 = 35,640 px) with biome transition:
#    Opening Valley + Lower Ascent -> lush green river valley;
#    Upper Ascent + Overlook + Finale -> golden-autumn granite crags & waterfall bluffs!
Write-Output "=== Rolling-window Near Valley with Autumn Highland Biome (>= 35,640 px) ==="
$nearMaster = [RollingMaster]::new(42000)
$n0 = Join-Path $scratch 'n0.png'
Prep-Piece $exitV $n0 190 0 1376 $false
$nearMaster.LoadInitial($n0)
$nearIntroSeq = @(
    @{ src=$wvOrig; cropW=2172; flip=$false; target=355 },
    @{ src=$wvCont; cropW=2172; flip=$true;  target=355 },
    @{ src=$exitV;  cropW=1376; flip=$false; target=355 }
)
$nearHighlandSeq = @(
    @{ src=$autCrag; cropW=0;    flip=$false; target=325 },
    @{ src=$wvOrig;  cropW=2172; flip=$false; target=340 },
    @{ src=$autCrag; cropW=0;    flip=$true;  target=325 },
    @{ src=$exitV;   cropW=0;    flip=$false; target=340 }
)
$step = 0; $hStep = 0
while ($nearMaster.Width -lt 35800) {
    if ($nearMaster.Width -lt 14500) {
        $spec = $nearIntroSeq[$step % $nearIntroSeq.Count]
    } else {
        $spec = $nearHighlandSeq[$hStep % $nearHighlandSeq.Count]
        $hStep++
    }
    $step++
    Append-Rolling $nearMaster $spec.src $spec.cropW $spec.target $spec.flip ("rn$step")
}
for ($i = 0; $i -lt 9; $i++) {
    $out = Join-Path $outDir ("bg-near-valley-{0:d2}.png" -f $i)
    $nearMaster.SliceAndExtend($i, 3960, 560, $out, 62, 86, 98)
    Write-Output "  Exported $out (3960x1284)"
}

# 3. Unified Far Ridges (6 x 3960 = 23,760 px) with horizon evolution:
#    Opening Valley + Lower Ascent -> soft misty rolling hills;
#    Upper Ascent + Overlook + Finale -> majestic sunlit Alpine Mountain Peaks!
Write-Output "=== Rolling-window Far Ridges with Alpine Peaks Horizon (>= 23,760 px) ==="
$farMaster = [RollingMaster]::new(30000)
$f0 = Join-Path $scratch 'f0.png'
Prep-Piece $drCont $f0 20 0 2172 $false
$farMaster.LoadInitial($f0)
$farIntroSeq = @(
    @{ src=$drOrig; cropW=2172; target=395; flip=$false },
    @{ src=$drCont; cropW=2172; target=390; flip=$true  },
    @{ src=$drOrig; cropW=2172; target=400; flip=$false }
)
$farAlpineSeq = @(
    @{ src=$alpPeak; cropW=0;    target=330; flip=$false },
    @{ src=$drOrig;  cropW=2172; target=370; flip=$false },
    @{ src=$alpPeak; cropW=0;    target=330; flip=$true  },
    @{ src=$alpPeak; cropW=0;    target=340; flip=$false }
)
$stepF = 0; $aStep = 0
while ($farMaster.Width -lt 23900) {
    if ($farMaster.Width -lt 9200) {
        $spec = $farIntroSeq[$stepF % $farIntroSeq.Count]
    } else {
        $spec = $farAlpineSeq[$aStep % $farAlpineSeq.Count]
        $aStep++
    }
    $stepF++
    Append-Rolling $farMaster $spec.src $spec.cropW $spec.target $spec.flip ("rf$stepF")
}
for ($i = 0; $i -lt 6; $i++) {
    $out = Join-Path $outDir ("bg-far-ridges-{0:d2}.png" -f $i)
    $farMaster.SliceAndExtend($i, 3960, 440, $out, 98, 108, 134)
    Write-Output "  Exported $out (3960x1164)"
}

Write-Output "Rolling-window single-master panoramas built cleanly!"
