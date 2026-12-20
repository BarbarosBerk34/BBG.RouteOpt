# RouteOpt nihai diyagramlarını yeniden üretir.
# Gereksinimler: Java 11+ (ELK yerleşimi için) ve PlantUML 1.2024.7 jar dosyası (depoya eklenmez).
# Kullanım (depo kök dizininden):
#   powershell -ExecutionPolicy Bypass -File diagrams/final/render.ps1 -PlantUmlJar C:\araclar\plantuml-1.2024.7.jar
#   powershell -ExecutionPolicy Bypass -File diagrams/final/render.ps1 -PlantUmlJar <jar> -Java "C:\jdk-21\bin\java.exe" -Names "uc_routeopt,class_routing"
param(
    [Parameter(Mandatory = $true)][string]$PlantUmlJar,
    [string]$Java = 'java',
    [string]$Names = ''
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$src  = Join-Path $root 'sources'
$svg  = Join-Path $root 'svg'
$png  = Join-Path $root 'png'
$files = Get-ChildItem $src -Filter *.puml
if ($Names) {
    $wanted = $Names.Split(',') | ForEach-Object { $_.Trim() }
    $files = $files | Where-Object { $wanted -contains $_.BaseName }
}
foreach ($f in $files) {
    # SVG: vektörel çıktı (96 DPI temel ölçü)
    & $Java -DPLANTUML_LIMIT_SIZE=16384 -jar $PlantUmlJar -charset UTF-8 -tsvg -o $svg $f.FullName
    if ($LASTEXITCODE -ne 0) { throw "SVG üretilemedi: $($f.Name)" }
    # PNG: 300 DPI raster çıktı
    & $Java -DPLANTUML_LIMIT_SIZE=16384 -jar $PlantUmlJar -charset UTF-8 -tpng -Sdpi=300 -o $png $f.FullName
    if ($LASTEXITCODE -ne 0) { throw "PNG üretilemedi: $($f.Name)" }
    Write-Host "OK $($f.BaseName)"
}
