# PowerShell script to compress the latest TestResults run folder and delete old runs
# Usage: .\ci\cleanup-and-compress.ps1 -root 'PlaywrightTests/bin/Debug/net8.0/TestResults' -keep 5
param(
    [string] $root = "PlaywrightTests/bin/Debug/net8.0/TestResults",
    [int] $keep = 5
)

function Write-Info($m) { Write-Host "[INFO] $m" }

if (-not (Test-Path $root)) {
    Write-Host "TestResults root path not found: $root"
    exit 0
}

$dirs = Get-ChildItem -Path $root -Directory | Sort-Object LastWriteTime -Descending
if ($dirs.Count -eq 0) {
    Write-Info "No run directories found under $root"
    exit 0
}

# Compress latest run
$latest = $dirs | Select-Object -First 1
$zipName = Join-Path $root ($latest.Name + ".zip")
if (-not (Test-Path $zipName)) {
    Write-Info "Compressing latest run: $($latest.FullName) -> $zipName"
    Compress-Archive -Path (Join-Path $latest.FullName '*') -DestinationPath $zipName -Force
} else {
    Write-Info "Zip already exists for latest run: $zipName"
}

# Delete runs older than keep, remove corresponding uncompressed folder
$toDelete = $dirs | Select-Object -Skip $keep
foreach ($d in $toDelete) {
    Write-Info "Removing old run folder: $($d.FullName)"
    try { Remove-Item -Path $d.FullName -Recurse -Force } catch { Write-Info "Failed to remove $($d.FullName): $_" }
    $zipOld = Join-Path $root ($d.Name + ".zip")
    if (-not (Test-Path $zipOld)) {
        Write-Info "Compressing old run before deletion: $($d.FullName)"
        try { Compress-Archive -Path (Join-Path $d.FullName '*') -DestinationPath $zipOld -Force } catch { Write-Info "Compress failed: $_" }
    }
}

Write-Info "Cleanup complete. Kept latest $keep runs (compressed)."
