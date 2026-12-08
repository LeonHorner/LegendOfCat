param([string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe', [switch]$SkipNear)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$ascentArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundAscentArt'
$finaleArt = Join-Path $checkout 'Assets/Game/Editor/BackgroundFinaleArt'
$sources = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'
$scratch = 'C:\Users\Leon\.gemini\antigravity\brain\5423681a-11d6-4f71-91f7-1568ae8eb62b\scratch'
New-Item -ItemType Directory -Force $finaleArt | Out-Null
New-Item -ItemType Directory -Force $sources | Out-Null
New-Item -ItemType Directory -Force $scratch | Out-Null

# 1. Finalize Roof Gardens V2 (trim bottom 48px curved empty strip so hill sits completely solid on bottom edge)
$roofRaw = Join-Path $finaleArt 'finale-roof-gardens-v2-raw.png'
$roofOut = Join-Path $finaleArt 'finale-roof-gardens-v2.png'
if (Test-Path $roofRaw) {
    $src = [System.Drawing.Bitmap]::new($roofRaw)
    $dst = [System.Drawing.Bitmap]::new($src.Width, 720, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $dst.SetResolution(72, 72)
    $g = [System.Drawing.Graphics]::FromImage($dst)
    $g.Clear([System.Drawing.Color]::Transparent)
    $g.DrawImage($src, [System.Drawing.Rectangle]::new(0, 0, $src.Width, 720), [System.Drawing.Rectangle]::new(0, 0, $src.Width, 720), [System.Drawing.GraphicsUnit]::Pixel)
    $g.Dispose(); $src.Dispose()
    $dst.Save($roofOut, [System.Drawing.Imaging.ImageFormat]::Png)
    $dst.Dispose()
    Write-Output "Finalized Roof Gardens V2: $roofOut (1376x720)"
}

function Get-Skyline([System.Drawing.Bitmap]$bmp) {
    $w = $bmp.Width; $h = $bmp.Height
    $sky = New-Object int[] $w
    for ($x = 0; $x -lt $w; $x++) {
        $top = $h
        for ($y = 0; $y -lt $h; $y++) {
            if ($bmp.GetPixel($x, $y).A -ge 128) { $top = $y; break }
        }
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

function Append-PhotoCraft([string]$accumPng, [string]$pieceSrc, [int]$cropX, [int]$cropW, [int]$targetSky, [bool]$flipX, [bool]$seamlessTones, [string]$tag, [string]$outPng, [System.Collections.Generic.List[int]]$joinTracker) {
    $fit = Find-TuckPlacement $accumPng $pieceSrc $cropX $cropW $targetSky $flipX 240
    if ($null -eq $fit) {
        $fit = Find-TuckPlacement $accumPng $pieceSrc $cropX $cropW $targetSky $flipX 180
    }
    if ($null -eq $fit) {
        $fit = Find-TuckPlacement $accumPng $pieceSrc $cropX $cropW $targetSky $flipX 140
    }
    if ($null -eq $fit) {
        throw "Could not find tuck-under placement for $tag!"
    }
    $effCropX = $cropX + $fit.TrimL
    $effCropW = if ($cropW -gt 0) { $cropW - $fit.TrimL } else { 0 }
    $tmpPiece = Join-Path $sources "tmp-$tag-piece.png"
    Prep-Piece $pieceSrc $tmpPiece $fit.ShiftY $effCropX $effCropW $flipX

    $imgL = [System.Drawing.Image]::FromFile($accumPng); $origWL = $imgL.Width; $imgL.Dispose()
    $useLeft = $accumPng
    $wL = $origWL - $fit.TrimR
    if ($fit.TrimR -gt 0) {
        $useLeft = Join-Path $sources "tmp-$tag-left.png"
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
    $tones = if ($seamlessTones) { 'true' } else { 'false' }
    $blend = ('{\"method\":\"panorama\",\"seamlessTones\":' + $tones + ',\"haloControl\":1}')
    $docOut = Join-Path $sources "tmp-$tag.pcraft"
    & $PhotoCraft run $useLeft `
        --cmd image.canvasSize --params $canvas `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{\"layers\":[2,5]}' `
        --cmd edit.autoBlendLayers --params $blend `
        --out $docOut | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft failed on $tag" }
    & $PhotoCraft convert $docOut $outPng | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft convert failed on $tag" }
}

function Slice-And-Check([string]$masterPng, [string]$prefix, [int]$tileW, [int]$tileCount, [System.Collections.Generic.List[int]]$joinXs, [string]$zoomSheetOut) {
    $src = [System.Drawing.Bitmap]::new($masterPng)
    try {
        $sky = Get-Skyline $src
        $maxJump = 0; $maxJumpX = 0
        for ($x = 1; $x -lt $src.Width; $x++) {
            $j = [Math]::Abs($sky[$x] - $sky[$x-1])
            if ($j -gt $maxJump) { $maxJump = $j; $maxJumpX = $x }
        }
        Write-Output ("Master {0} ({1}x{2}): max 1px skyline jump = {3}px at x={4}" -f (Split-Path $masterPng -Leaf), $src.Width, $src.Height, $maxJump, $maxJumpX)
        $names = @('a','b','c','d','e')
        for ($i = 0; $i -lt $tileCount; $i++) {
            $dst = [System.Drawing.Bitmap]::new($tileW, 724, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
            $dst.SetResolution(72, 72)
            $g = [System.Drawing.Graphics]::FromImage($dst)
            $g.Clear([System.Drawing.Color]::Transparent)
            $g.DrawImage($src, [System.Drawing.Rectangle]::new(0, 0, $tileW, 724), [System.Drawing.Rectangle]::new($i * $tileW, 0, $tileW, 724), [System.Drawing.GraphicsUnit]::Pixel)
            $g.Dispose()
            $outTile = Join-Path $finaleArt ("{0}-{1}-v1.png" -f $prefix, $names[$i])
            $dst.Save($outTile, [System.Drawing.Imaging.ImageFormat]::Png)
            $dst.Dispose()
        }
        # Render 1:1 full-resolution zoom crops (480x560) centered on every join for strict visual inspection!
        $cols = [Math]::Min(4, $joinXs.Count)
        $rows = [int][Math]::Ceiling($joinXs.Count / [double]$cols)
        $sheet = [System.Drawing.Bitmap]::new($cols * 480, $rows * 560, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $sg = [System.Drawing.Graphics]::FromImage($sheet)
        $sg.Clear([System.Drawing.Color]::FromArgb(255, 252, 224, 168))
        for ($k = 0; $k -lt $joinXs.Count; $k++) {
            $cx = $joinXs[$k]
            $sx = [Math]::Max(0, [Math]::Min($src.Width - 480, $cx - 240))
            $col = $k % $cols; $row = [int][Math]::Floor($k / $cols)
            $sg.DrawImage($src, [System.Drawing.Rectangle]::new($col * 480, $row * 560, 480, 560), [System.Drawing.Rectangle]::new($sx, 164, 480, 560), [System.Drawing.GraphicsUnit]::Pixel)
        }
        $sg.Dispose()
        $sheet.Save($zoomSheetOut, [System.Drawing.Imaging.ImageFormat]::Png)
        $sheet.Dispose()
    } finally { $src.Dispose() }
}

$wvConn = Join-Path $ascentArt 'wooded-valley-connected-v1.png'
$wvOrig = Join-Path $ascentArt 'wooded-valley-v1.png'
$wvCont = Join-Path $ascentArt 'wooded-valley-continuation-v1.png'
$exitV  = Join-Path $finaleArt 'finale-exit-valley-v1.png'

$drConn = Join-Path $ascentArt 'distant-ridges-connected-v1.png'
$drOrig = Join-Path $ascentArt 'distant-ridges-v1.png'
$drCont = Join-Path $ascentArt 'distant-ridges-continuation-v1.png'

if (-not $SkipNear) {
    Write-Output "=== Building crisp continuous Near Valley master (seamlessTones=true, NO hazy mid-valley!) ==="
    $n0 = Join-Path $sources 'm2v2-near-step0.png'
    Copy-Item -Force $wvConn $n0 # 3960 px
    $stepsNear = @(
        @{ tag='n1'; src=$exitV;  cropX=0; cropW=1376; target=355; flip=$false },
        @{ tag='n2'; src=$wvOrig; cropX=0; cropW=2172; target=365; flip=$false },
        @{ tag='n3'; src=$wvCont; cropX=0; cropW=2172; target=355; flip=$true  },
        @{ tag='n4'; src=$exitV;  cropX=0; cropW=1376; target=355; flip=$false },
        @{ tag='n5'; src=$wvOrig; cropX=0; cropW=2172; target=365; flip=$false },
        @{ tag='n6'; src=$wvCont; cropX=0; cropW=2172; target=355; flip=$true  },
        @{ tag='n7'; src=$exitV;  cropX=0; cropW=1376; target=355; flip=$false },
        @{ tag='n8'; src=$wvOrig; cropX=0; cropW=2172; target=365; flip=$false },
        @{ tag='n9'; src=$wvCont; cropX=0; cropW=2172; target=365; flip=$false }
    )
    $cur = $n0
    foreach ($st in $stepsNear) {
        $nxt = Join-Path $sources ("m2v2-near-{0}.png" -f $st.tag)
        Append-PhotoCraft $cur $st.src $st.cropX $st.cropW $st.target $st.flip $true $st.tag $nxt $nearJoinXs
        $cur = $nxt
    }
    $nearMaster = Join-Path $sources 'm2v2-near-master.png'
    Copy-Item -Force $cur $nearMaster
    Slice-And-Check $nearMaster 'finale-near-valley' 3960 4 $nearJoinXs (Join-Path $scratch 'm2v2-near-seams-zoom.png')
}

Write-Output "=== Building continuous Far Ridges master (seamlessTones=true, wide overlap) ==="
$f0 = Join-Path $sources 'm2v2-far-step0.png'
Copy-Item -Force $drConn $f0 # 3960 px
$stepsFar = @(
    @{ tag='f1'; src=$drOrig; cropX=0; cropW=2172; target=390; flip=$false },
    @{ tag='f2'; src=$drCont; cropX=0; cropW=2172; target=390; flip=$true  },
    @{ tag='f3'; src=$drOrig; cropX=0; cropW=2172; target=390; flip=$false },
    @{ tag='f4'; src=$drOrig; cropX=0; cropW=2172; target=400; flip=$false },
    @{ tag='f5'; src=$drCont; cropX=0; cropW=2172; target=400; flip=$false }
)
$curF = $f0
foreach ($st in $stepsFar) {
    $nxt = Join-Path $sources ("m2v2-far-{0}.png" -f $st.tag)
    Append-PhotoCraft $curF $st.src $st.cropX $st.cropW $st.target $st.flip $true $st.tag $nxt $farJoinXs
    $curF = $nxt
}
$farMaster = Join-Path $sources 'm2v2-far-master.png'
Copy-Item -Force $curF $farMaster
Slice-And-Check $farMaster 'finale-far-ridges' 3960 3 $farJoinXs (Join-Path $scratch 'm2v2-far-seams-zoom.png')

Write-Output "All V2 Milestone 2 seamless masters, tiles, and 1:1 seam zoom sheets ready!"
