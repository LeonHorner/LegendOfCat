# Regenerate the launcher's small BGRA atlas on Windows. Only the atlas ships.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot
function Load-Image($path) { [Drawing.Bitmap]::new((Join-Path $root $path)) }
function Brush($r, $g, $b) { [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb($r,$g,$b)) }
$valley = Load-Image 'Assets/Game/Resources/Menu/painted-valley.png'
$mika = Load-Image 'Assets/Game/Art/Mika/mika-movement-candidate.png'
$river = Load-Image 'Assets/Game/Resources/LevelProgress/golden-river-fill.png'
$atlas = [Drawing.Bitmap]::new(480,832,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [Drawing.Graphics]::FromImage($atlas)
$g.InterpolationMode = 'HighQualityBicubic'
$g.SmoothingMode = 'AntiAlias'
$g.TextRenderingHint = 'AntiAliasGridFit'
$cream = Brush 255 239 201
$gold = Brush 213 175 105
$teal = Brush 16 38 39
$title = [Drawing.Font]::new('Georgia',36,[Drawing.FontStyle]::Regular,[Drawing.GraphicsUnit]::Pixel)
$small = [Drawing.Font]::new('Segoe UI',13,[Drawing.FontStyle]::Regular,[Drawing.GraphicsUnit]::Pixel)
$g.DrawImage($valley,[Drawing.Rectangle]::new(0,576,480,256),[Drawing.Rectangle]::new(0,120,1536,820),[Drawing.GraphicsUnit]::Pixel)
for ($y = 125; $y -lt 256; $y++) {
    $shade = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb([int](242 * (($y - 125) / 130)),12,32,34))
    $g.FillRectangle($shade,0,576+$y,480,1)
    $shade.Dispose()
}
$g.DrawString('Legend of Cat',$title,$cream,21,75)
# Brass lips, dark inset and engraved chapter marks around the painted river.
$g.FillRectangle($gold,24,207,432,9)
$g.FillRectangle($teal,25,208,430,7)
foreach ($x in @(53,151,303,427)) {
    $g.FillEllipse($gold,$x-3,215,6,6)
    $g.FillEllipse($teal,$x-1,217,2,2)
}
# Register each original run drawing against its in-game sole pivot.
$scale = 0.18
for ($i=0; $i -lt 4; $i++) {
    $frame = Get-Content (Join-Path $root ("Assets/Game/Art/Mika/Original/original-frame-0{0}.asset" -f ($i+4))) -Raw
    $pivot = [double]::Parse([regex]::Match($frame,'m_Pivot: \{x: [\d.]+, y: ([\d.]+)').Groups[1].Value,[cultureinfo]::InvariantCulture)
    $h = 271.5*$scale
    $src = [Drawing.RectangleF]::new($i*362,271.5,362,271.5)
    $dst = [Drawing.RectangleF]::new($i*72+3,256+46-(1-$pivot)*$h,362*$scale,$h)
    $g.SetClip([Drawing.Rectangle]::new($i*72,256,72,56))
    $g.DrawImage($mika,$dst,$src,[Drawing.GraphicsUnit]::Pixel)
    $g.ResetClip()
}
$g.DrawImage($river,[Drawing.Rectangle]::new(25,313,430,7))
$labels = @('Five more minutes. Just kidding.','Did someone say fish?','Practising a perfectly casual entrance.','I meant to land like that.')
for ($i=0; $i -lt 4; $i++) { $g.DrawString($labels[$i],$small,$cream,0,(322+$i*19)) }
# This panel replaces the track only after a prolonged start.
$g.FillRectangle($gold,0,400,360,136)
$g.FillRectangle($teal,1,401,358,134)
$heading = [Drawing.Font]::new('Georgia',23,[Drawing.FontStyle]::Regular,[Drawing.GraphicsUnit]::Pixel)
$g.DrawString('The game is still starting',$heading,$cream,16,408)
$g.DrawString('Wait for the menu or open the game window now.',$small,$cream,16,443)
$g.DrawString('Keep waiting',$small,$cream,18,493)
$g.DrawString('Show game',$small,$cream,151,493)
$g.DrawString('Cancel',$small,$cream,285,493)
$g.Dispose()
$bits = $atlas.LockBits([Drawing.Rectangle]::new(0,0,480,832),'ReadOnly','Format32bppArgb')
$pixels = [byte[]]::new(480*832*4)
[Runtime.InteropServices.Marshal]::Copy($bits.Scan0,$pixels,0,$pixels.Length)
$atlas.UnlockBits($bits)
$file = [IO.File]::Create((Join-Path $root 'Launcher/splash.bgra.gz'))
try {
    $gzip = [IO.Compression.GZipStream]::new($file,[IO.Compression.CompressionLevel]::Optimal)
    try { $gzip.Write($pixels,0,$pixels.Length) } finally { $gzip.Dispose() }
} finally { $file.Dispose() }
$landscape = [Drawing.Bitmap]::new($valley.Width,$valley.Height,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
$landscapeGraphics = [Drawing.Graphics]::FromImage($landscape)
$landscapeGraphics.DrawImageUnscaled($valley,0,0)
$landscapeGraphics.Dispose()
$bits = $landscape.LockBits([Drawing.Rectangle]::new(0,0,1536,1024),'ReadOnly','Format32bppArgb')
$pixels = [byte[]]::new(1536*1024*4)
[Runtime.InteropServices.Marshal]::Copy($bits.Scan0,$pixels,0,$pixels.Length)
$landscape.UnlockBits($bits)
$file = [IO.File]::Create((Join-Path $root 'Launcher/splash-landscape.bgra.gz'))
try {
    $gzip = [IO.Compression.GZipStream]::new($file,[IO.Compression.CompressionLevel]::Optimal)
    try { $gzip.Write($pixels,0,$pixels.Length) } finally { $gzip.Dispose() }
} finally { $file.Dispose() }
