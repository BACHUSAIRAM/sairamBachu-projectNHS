# Zip the most recent TestResults/Run-* folder for local artifact upload testing
$base = Join-Path $PSScriptRoot "..\PlaywrightTests\bin\Debug\net8.0\TestResults"
if (-not (Test-Path $base)) { Write-Error "TestResults folder not found: $base"; exit 1 }
$latest = Get-ChildItem -Directory -Path $base | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $latest) { Write-Error 'No run folders found'; exit 1 }
$timestamp = Get-Date -Format yyyyMMdd-HHmmss
$dest = Join-Path $PSScriptRoot "artifacts"
New-Item -Path $dest -ItemType Directory -Force | Out-Null
$zipName = Join-Path $dest "test-results-$timestamp.zip"
Write-Host "Zipping $($latest.FullName) -> $zipName"
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($latest.FullName, $zipName)
Write-Host "Created artifact: $zipName"