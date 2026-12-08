param([string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe', [switch]$SkipNear)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$ascentArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundAscentArt'
$finaleArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$introArt  = Join-Path $checkout 'Assets/Game/Editor/BackgroundIntroArt'
$sources   = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'
$scratch   = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch'
New-Item -ItemType Directory -Force $introArt | Out-Null

# Reuse the proven tuck-under PhotoCraft seamlessTones=true builder + downward canyon forest extender
# to build the continuous First-Half (Intro + Lower Ascent + Fortress Ascent, camX = -17 .. 1198.3)
# Near Valley (5 x 3960 = 19,800 px) and Far Ridges (3 x 3960 = 11,880 px), plus 1:1 seam zoom sheets!

function Get-Skyline([System.Drawing.Bitmap]$bmp) {
    $w = $bmp.Width; $h = $bmp.Height
    $sky = New-Object int[] $w
    for ($x = 0; $x -lt $w; $x++) {
        $top = $h
        for ($y = 0; $y -lt $h; $y++) { if ($bmp.GetPixel($x, $y).A -ge 128) { $top = $y; break } }
        $sky[$x] = $top
    }
    return ,$sky
}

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
                        if ($midSky -lt 190 -or $midSky -gt 520) { continue }
                        if ($outEndSky -lt 210 -or $outEndSky -gt 510) { continue }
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

$nearJoinXs = New-Object System.Collections.Generic.List[int]
$farJoinXs  = New-Object System.Collections.Generic.List[int]

function Append-PhotoCraft([string]$accumPng, [string]$pieceSrc, [int]$cropX, [int]$cropW, [int]$targetSky, [bool]$flipX, [string]$tag, [string]$outPng, [System.Collections.Generic.List[int]]$joinTracker) {
    $fit = Find-TuckPlacement $accumPng $pieceSrc $cropX $cropW $targetSky $flipX 240
    if ($null -eq $fit) { $fit = Find-TuckPlacement $accumPng $pieceSrc $cropX $cropW $targetSky $flipX 180 }
    if ($null -eq $fit) { $fit = Find-TuckPlacement $accumPng $pieceSrc $cropX $cropW $targetSky $flipX 140 }
    if ($null -eq $fit) { throw "Could not find tuck-under placement for $tag!" }
    $effCropX = $cropX + $fit.TrimL
    $effCropW = if ($cropW -gt 0) { $cropW - $fit.TrimL } else { 0 }
    $tmpPiece = Join-Path $sources "tmp-m3-$tag-piece.png"
    Prep-Piece $pieceSrc $tmpPiece $fit.ShiftY $effCropX $effCropW $flipX

    $imgL = [System.Drawing.Image]::FromFile($accumPng); $origWL = $imgL.Width; $imgL.Dispose()
    $useLeft = $accumPng
    $wL = $origWL - $fit.TrimR
    if ($fit.TrimR -gt 0) {
        $useLeft = Join-Path $sources "tmp-m3-$tag-left.png"
        Prep-Piece $accumPng $useLeft 0 0 $wL $false
    }
    $imgR = [System.Drawing.Image]::FromFile($tmpPiece); $wR = $imgR.Width; $imgR.Dispose()
    $rightX = $wL - $fit.Overlap
    $totalW = $rightX + $wR
    $centerX = $rightX + ($wR / 2.0)
    $joinTracker.Add([int]($rightX + $fit.Overlap / 2))

    Write-Output ("  [{0}] wL={1}(-{2}) + wR={3}(-{4}) ov={5} shiftY={6} endSky={7} tuck=+{8}/+{9}px -> totalW={10}" -f $tag, $wL, $fit.TrimR, $wR, $fit.TrimL, $fit.Overlap, $fit.ShiftY, $fit.OutEndSky, $fit.TuckR0, $fit.TuckLend, $totalW)

    $place = (@{ path = $tmpPiece; fit = $false; smartObject = $false; center = @($centerX, 362) } | ConvertTo-Json -Compress) -replace '"', '\"'
    $canvas = ('{\"width\":' + $totalW + ',\"height\":724,\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}')
    $docOut = Join-Path $sources "tmp-m3-$tag.pcraft"
    & $PhotoCraft run $useLeft `
        --cmd image.canvasSize --params $canvas `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
        --out $docOut | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft failed on $tag" }
    & $PhotoCraft convert $docOut $outPng | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft convert failed on $tag" }
}

$extCode = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class M3BottomExtender
{
    static float Smoothstep(float e0, float e1, float x)
    {
        float t = Math.Max(0f, Math.Min(1f, (x - e0) / (e1 - e0)));
        return t * t * (3f - 2f * t);
    }

    public static void SliceAndExtend(string masterPath, int tileIndex, int tileW, int extraH, string outPath, byte deepR, byte deepG, byte deepB)
    {
        using (var master = new Bitmap(masterPath))
        {
            int srcH = master.Height, outH = srcH + extraH, mw = master.Width;
            var mData = master.LockBits(new Rectangle(0, 0, mw, srcH), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte[] mBuf = new byte[mw * srcH * 4];
            Marshal.Copy(mData.Scan0, mBuf, 0, mBuf.Length);
            master.UnlockBits(mData);

            byte[] outBuf = new byte[tileW * outH * 4];
            int baseX = tileIndex * tileW;
            for (int y = 0; y < srcH; y++)
                for (int x = 0; x < tileW; x++)
                {
                    int mx = Math.Min(mw - 1, baseX + x);
                    int mi = (y * mw + mx) * 4, oi = (y * tileW + x) * 4;
                    outBuf[oi] = mBuf[mi]; outBuf[oi+1] = mBuf[mi+1]; outBuf[oi+2] = mBuf[mi+2]; outBuf[oi+3] = mBuf[mi+3];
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
                    int i1 = (sy1 * mw + shift1) * 4;
                    float b = mBuf[i1], g = mBuf[i1+1], r = mBuf[i1+2];
                    if (localY < 72 && rowIdx > 0)
                    {
                        float wRow = Smoothstep(0, 72, localY);
                        int shiftPrev = (baseX + x + rowIdx * 1733) % (mw - 1);
                        int syPrev = Math.Min(srcH - 1, bandTop + cycle + localY);
                        int iPrev = (syPrev * mw + shiftPrev) * 4;
                        b = mBuf[iPrev]*(1f-wRow) + b*wRow; g = mBuf[iPrev+1]*(1f-wRow) + g*wRow; r = mBuf[iPrev+2]*(1f-wRow) + r*wRow;
                    }
                    float mist = depth01 * 0.52f;
                    b = b*(1f-mist) + deepB*mist; g = g*(1f-mist) + deepG*mist; r = r*(1f-mist) + deepR*mist;
                    int oi = (y * tileW + x) * 4;
                    if (y < srcH)
                    {
                        float wave = (float)Math.Sin((baseX+x)*0.015)*14f + (float)Math.Sin((baseX+x)*0.043)*7f;
                        float wExt = Smoothstep(blendStart+wave, srcH-1+wave*0.3f, y);
                        if (outBuf[oi+3] > 2)
                        {
                            outBuf[oi] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi]*(1f-wExt)+b*wExt)));
                            outBuf[oi+1] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi+1]*(1f-wExt)+g*wExt)));
                            outBuf[oi+2] = (byte)Math.Max(0, Math.Min(255, Math.Round(outBuf[oi+2]*(1f-wExt)+r*wExt)));
                            outBuf[oi+3] = 255;
                        }
                    }
                    else
                    {
                        outBuf[oi] = (byte)Math.Max(0, Math.Min(255, Math.Round(b)));
                        outBuf[oi+1] = (byte)Math.Max(0, Math.Min(255, Math.Round(g)));
                        outBuf[oi+2] = (byte)Math.Max(0, Math.Min(255, Math.Round(r)));
                        outBuf[oi+3] = 255;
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
}
"@
Add-Type -TypeDefinition $extCode -ReferencedAssemblies System.Drawing

$wvOrig = Join-Path $ascentArt 'wooded-valley-v1.png'
$wvCont = Join-Path $ascentArt 'wooded-valley-continuation-v1.png'
$exitV  = Join-Path $finaleArt 'finale-exit-valley-v1.png'
$drOrig = Join-Path $ascentArt 'distant-ridges-v1.png'
$drCont = Join-Path $ascentArt 'distant-ridges-continuation-v1.png'

if (-not $SkipNear) {
    Write-Output "=== Building Milestone 3 First-Half Near Valley master (target >= 19800 px = 5 tiles) ==="
    $n0 = Join-Path $sources 'm3-near-step0.png'
    Prep-Piece $exitV $n0 190 0 1376 $false
    $stepsNear = @(
        @{ tag='n1';  src=$wvOrig; cropX=0; cropW=2172; target=355; flip=$false },
        @{ tag='n2';  src=$wvCont; cropX=0; cropW=2172; target=355; flip=$true  },
        @{ tag='n3';  src=$exitV;  cropX=0; cropW=1376; target=355; flip=$false },
        @{ tag='n4';  src=$wvOrig; cropX=0; cropW=2172; target=355; flip=$false },
        @{ tag='n5';  src=$wvCont; cropX=0; cropW=2172; target=355; flip=$true  },
        @{ tag='n6';  src=$exitV;  cropX=0; cropW=1376; target=355; flip=$false },
        @{ tag='n7';  src=$wvOrig; cropX=0; cropW=2172; target=355; flip=$false },
        @{ tag='n8';  src=$wvCont; cropX=0; cropW=2172; target=355; flip=$true  },
        @{ tag='n9';  src=$exitV;  cropX=0; cropW=1376; target=355; flip=$false },
        @{ tag='n10'; src=$wvOrig; cropX=0; cropW=2172; target=355; flip=$false },
        @{ tag='n11'; src=$wvCont; cropX=0; cropW=2172; target=355; flip=$true  },
        @{ tag='n12'; src=$wvOrig; cropX=0; cropW=2172; target=355; flip=$false }
    )
    $cur = $n0
    foreach ($st in $stepsNear) {
        $nxt = Join-Path $sources ("m3-near-{0}.png" -f $st.tag)
        Append-PhotoCraft $cur $st.src $st.cropX $st.cropW $st.target $st.flip $st.tag $nxt $nearJoinXs
        $cur = $nxt
    }
    $nearMaster = Join-Path $sources 'm3-near-master.png'
    Copy-Item -Force $cur $nearMaster
    $names = @('a','b','c','d','e')
    for ($i = 0; $i -lt 5; $i++) {
        $out = Join-Path $introArt ("intro-near-valley-{0}-v1.png" -f $names[$i])
        [M3BottomExtender]::SliceAndExtend($nearMaster, $i, 3960, 560, $out, 62, 86, 98)
        Write-Output "  Exported $out (3960x1284)"
    }
}

Write-Output "=== Building Milestone 3 First-Half Far Ridges master (target >= 11880 px = 3 tiles) ==="
$f0 = Join-Path $sources 'm3-far-step0.png'
Prep-Piece $drCont $f0 20 0 2172 $false
$stepsFar = @(
    @{ tag='f1'; src=$drOrig; cropX=0; cropW=2172; target=395; flip=$false },
    @{ tag='f2'; src=$drCont; cropX=0; cropW=2172; target=390; flip=$true  },
    @{ tag='f3'; src=$drOrig; cropX=0; cropW=2172; target=395; flip=$false },
    @{ tag='f4'; src=$drOrig; cropX=0; cropW=2172; target=405; flip=$false },
    @{ tag='f5'; src=$drCont; cropX=0; cropW=2172; target=405; flip=$false },
    @{ tag='f6'; src=$drOrig; cropX=0; cropW=2172; target=405; flip=$false }
)
$curF = $f0
foreach ($st in $stepsFar) {
    $nxt = Join-Path $sources ("m3-far-{0}.png" -f $st.tag)
    Append-PhotoCraft $curF $st.src $st.cropX $st.cropW $st.target $st.flip $st.tag $nxt $farJoinXs
    $curF = $nxt
}
$farMaster = Join-Path $sources 'm3-far-master.png'
Copy-Item -Force $curF $farMaster
$names = @('a','b','c','d','e')
for ($i = 0; $i -lt 3; $i++) {
    $out = Join-Path $introArt ("intro-far-ridges-{0}-v1.png" -f $names[$i])
    [M3BottomExtender]::SliceAndExtend($farMaster, $i, 3960, 440, $out, 98, 108, 134)
    Write-Output "  Exported $out (3960x1164)"
}

Write-Output "Milestone 3 first-half seamless panoramas built cleanly!"
