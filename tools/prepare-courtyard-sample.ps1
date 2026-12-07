param([string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$checkout = Split-Path $PSScriptRoot -Parent
$art = Join-Path $checkout 'Assets/Game/Editor/BackgroundCourtyardArt'
$sources = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'
New-Item -ItemType Directory -Force $sources | Out-Null

# Compose the Milestone 1 Broken Courtyard landmark from the crisp #FF00FF-extracted hero ruin
# plus a naturally descending right woodland taper (460..1200) and an organic lower-left bush foot
# (extracted from the natural bottom-left bush tips of courtyard-flank-left-v1, no straight diagonal cuts),
# all at 100% native pixel scale (zero resizing).
$ruinPath = Join-Path $art 'courtyard-ruin-magenta-v1.png'
$taperPath = Join-Path $art 'courtyard-taper-right-v1.png'
$leftSrcPath = Join-Path $art 'courtyard-flank-left-v1.png'

$taperTrim = Join-Path $sources 'courtyard-magenta-taper-right-v1.png'
$srcT = [System.Drawing.Bitmap]::new($taperPath)
try {
    $cropT = $srcT.Clone([System.Drawing.Rectangle]::new(460, 0, $srcT.Width - 460, $srcT.Height), $srcT.PixelFormat)
    try { $cropT.Save($taperTrim, [System.Drawing.Imaging.ImageFormat]::Png) }
    finally { $cropT.Dispose() }
} finally { $srcT.Dispose() }

# Extract the natural bottom-left tapering bush cluster from courtyard-flank-left-v1 (x=0..220, y=580..768)
# where the left edge (x=0..80) already descends organically to alpha=0 with warm bush silhouettes.
$leftFootPng = Join-Path $sources 'courtyard-magenta-left-foot-v1.png'
$srcL = [System.Drawing.Bitmap]::new($leftSrcPath)
try {
    $foot = [System.Drawing.Bitmap]::new(240, 768, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    try {
        $g = [System.Drawing.Graphics]::FromImage($foot)
        try {
            $g.Clear([System.Drawing.Color]::Transparent)
            # Place natural lower-left bush silhouette (y=600..768 -> bottom of canvas, shifting down 30px so only organic bushes show)
            $g.DrawImage($srcL, [System.Drawing.Rectangle]::new(0, 628, 240, 140), [System.Drawing.Rectangle]::new(0, 628, 240, 140), [System.Drawing.GraphicsUnit]::Pixel)
        } finally { $g.Dispose() }
        # Remove white background (including below y=660 where legacy archLimit stopped) and soft fringe down to y=768
        for ($y = 628; $y -lt 768; $y++) {
            for ($x = 0; $x -lt 240; $x++) {
                $px = $foot.GetPixel($x, $y)
                if ($px.A -eq 0) { continue }
                $minC = [Math]::Min($px.R, [Math]::Min($px.G, $px.B))
                $maxC = [Math]::Max($px.R, [Math]::Max($px.G, $px.B))
                if (($minC -ge 185 -and ($maxC - $minC) -le 38) -or ($px.B -gt $px.R + 18 -and $px.B -gt 135)) {
                    $foot.SetPixel($x, $y, [System.Drawing.Color]::Transparent)
                }
            }
        }
        $foot.Save($leftFootPng, [System.Drawing.Imaging.ImageFormat]::Png)
    } finally { $foot.Dispose() }
} finally { $srcL.Dispose() }

# Step 1: Join organic lower-left bush foot (0..240) + hero magenta ruin (160..1536, 80px overlap).
$step1Doc = Join-Path $sources 'courtyard-magenta-step1-v1.pcraft'
$step1Png = Join-Path $sources 'courtyard-magenta-step1-v1.png'
$ruinPlace = (@{
    path = $ruinPath; fit = $false; smartObject = $false; center = @(848, 384)
} | ConvertTo-Json -Compress) -replace '"', '\"'

& $PhotoCraft run $leftFootPng `
    --cmd image.canvasSize --params '{\"width\":1536,\"height\":768,\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}' `
    --cmd file.placeEmbedded --params $ruinPlace `
    --cmd layer.select --params '{\"layers\":[2,5]}' `
    --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
    --out $step1Doc
if ($LASTEXITCODE -ne 0) { throw 'PhotoCraft failed on magenta step 1 (left foot + hero ruin).' }
& $PhotoCraft convert $step1Doc $step1Png
if ($LASTEXITCODE -ne 0) { throw 'PhotoCraft failed exporting magenta step 1.' }

# Step 2: Join descending right woodland taper (1480..2220, 56px skyline-matched overlap).
$fullDoc = Join-Path $sources 'courtyard-ruin-panorama-v1.pcraft'
$fullPng = Join-Path $art 'courtyard-ruin-connected-v1.png'
$taperPlace = (@{
    path = $taperTrim; fit = $false; smartObject = $false; center = @(1850, 384)
} | ConvertTo-Json -Compress) -replace '"', '\"'

& $PhotoCraft run $step1Png `
    --cmd image.canvasSize --params '{\"width\":2220,\"height\":768,\"anchor\":\"topLeft\",\"extensionColor\":\"transparent\"}' `
    --cmd file.placeEmbedded --params $taperPlace `
    --cmd layer.select --params '{\"layers\":[2,5]}' `
    --cmd edit.autoBlendLayers --params '{\"method\":\"panorama\",\"seamlessTones\":true,\"haloControl\":1}' `
    --out $fullDoc
if ($LASTEXITCODE -ne 0) { throw 'PhotoCraft failed composing crisp courtyard panorama.' }
& $PhotoCraft convert $fullDoc $fullPng
if ($LASTEXITCODE -ne 0) { throw 'PhotoCraft failed exporting final courtyard panorama.' }

Write-Output "Composed organic-edge magenta-keyed courtyard landmark: $fullPng"
