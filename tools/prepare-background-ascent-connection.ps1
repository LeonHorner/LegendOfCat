param([string]$PhotoCraft = 'C:/Program Files/PhotoCraft/photocraft-cli.exe')
$ErrorActionPreference = 'Stop'
$checkout = Split-Path $PSScriptRoot -Parent
$art = Join-Path $checkout 'Assets/Game/Editor/BackgroundAscentArt'
$sources = Join-Path $checkout 'docs/design/golden-river-backgrounds/sources'
foreach ($plane in @('near', 'far')) {
    $name = if ($plane -eq 'near') { 'wooded-valley' } else { 'distant-ridges' }
    $place = @{
        path = (Join-Path $art "$name-continuation-v1.png")
        fit = $false; smartObject = $false; center = @(2874, 362)
    } | ConvertTo-Json -Compress
    $native = Join-Path $sources "$plane-connection-v1.pcraft"
    & $PhotoCraft run (Join-Path $art "$name-v1.png") `
        --cmd image.canvasSize --params '{"width":3960,"height":724,"anchor":"topLeft","extensionColor":"transparent"}' `
        --cmd file.placeEmbedded --params $place `
        --cmd layer.select --params '{"layers":[2,5]}' `
        --cmd edit.autoBlendLayers --params '{"method":"panorama","seamlessTones":true,"haloControl":1}' `
        --out $native
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft could not compose $plane." }
    & $PhotoCraft convert $native (Join-Path $art "$name-connected-v1.png")
    if ($LASTEXITCODE -ne 0) { throw "PhotoCraft could not export $plane." }
}
