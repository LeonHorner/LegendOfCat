param([Parameter(Mandatory)][string]$PackageDirectory, [Parameter(Mandatory)][ValidateSet('win','linux')][string]$Platform)
$ErrorActionPreference = 'Stop'
$native = if ($Platform -eq 'win') { 'SDL2.dll' } else { 'libSDL2.so' }
$expected = (Get-FileHash (Join-Path $PSScriptRoot '../Launcher/splash.bgra.gz')).Hash
function Test-Artwork([Reflection.Assembly]$code) {
    $landscape = $code.GetManifestResourceStream('StartupLandscape')
    if ($null -eq $landscape) { throw 'Missing original-resolution splash landscape' }
    try {
        $gzip = [IO.Compression.GZipStream]::new($landscape,[IO.Compression.CompressionMode]::Decompress)
        try {
            $pixels = [IO.MemoryStream]::new()
            try {
                $gzip.CopyTo($pixels)
                if ($pixels.Length -ne 1536*1024*4) { throw 'Incorrect splash landscape dimensions' }
            } finally { $pixels.Dispose() }
        } finally { $gzip.Dispose() }
    } finally { $landscape.Dispose() }
    $art = $code.GetManifestResourceStream('StartupArtwork')
    if ($null -eq $art) { throw 'Missing embedded splash artwork' }
    try {
        if ((Get-FileHash -InputStream $art).Hash -ne $expected) { throw 'Incorrect splash artwork' }
    } finally { $art.Dispose() }
}
if ($Platform -eq 'linux') {
    $image = @(Get-ChildItem $PackageDirectory -Filter '*.AppImage')
    if ($image.Count -ne 1) { throw 'Expected one AppImage' }
    $inspection = [IO.Directory]::CreateTempSubdirectory('LegendOfCat-splash-')
    Push-Location $inspection.FullName
    try {
        chmod +x $image[0].FullName
        & $image[0].FullName --appimage-extract | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'AppImage extraction failed' }
        $launcher = @(Get-ChildItem squashfs-root -Recurse -Filter 'LegendOfCat.dll')
        if ($launcher.Count -ne 1) { throw 'Missing AppImage launcher' }
        foreach ($name in @($native,'SDL2-CS.dll','SDL-NOTICES.txt')) {
            if (!(Test-Path (Join-Path $launcher[0].DirectoryName $name))) { throw "Missing $name in AppImage" }
        }
        Test-Artwork ([Reflection.Assembly]::Load([IO.File]::ReadAllBytes($launcher[0].FullName)))
    } finally { Pop-Location }
    Write-Output 'Verified AppImage splash artwork, SDL runtime and notices.'
    return
}
$packages = @(Get-ChildItem $PackageDirectory -Filter '*-full.nupkg')
$packages += @(Get-ChildItem $PackageDirectory -Filter '*Portable.zip')
if ($packages.Count -ne 2) { throw 'Missing launcher package' }
foreach ($package in $packages) {
    $zip = [IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $assembly = @($zip.Entries | Where-Object { $_.Name -eq 'LegendOfCat.dll' })
        if ($assembly.Count -ne 1) { throw "Missing launcher in $package" }
        $directory = $assembly[0].FullName.Substring(0,$assembly[0].FullName.LastIndexOf('/')+1)
        foreach ($name in @($native,'SDL2-CS.dll','SDL-NOTICES.txt')) {
            if ($null -eq $zip.GetEntry($directory+$name)) { throw "Missing $name in $package" }
        }
        $stream = $assembly[0].Open()
        $bytes = [IO.MemoryStream]::new()
        try { $stream.CopyTo($bytes) } finally { $stream.Dispose() }
        $code = [Reflection.Assembly]::Load($bytes.ToArray())
        $bytes.Dispose()
        Test-Artwork $code
    } finally { $zip.Dispose() }
}
Write-Output "Verified $Platform launcher artwork, SDL runtime and notices."
