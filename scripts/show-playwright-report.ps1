# PowerShell helper to show Playwright HTML report (uses Playwright CLI or npx)
# Usage: .\scripts\show-playwright-report.ps1

param(
    [string] $TestResultsPath = "PlaywrightTests/bin/Debug/net8.0/TestResults"
)

function Write-Info($m) { Write-Host "[INFO] $m" }
function Write-ErrorMsg($m) { Write-Host "[ERROR] $m" -ForegroundColor Red }

if (-not (Test-Path $TestResultsPath)) {
    Write-ErrorMsg "Test results path not found: $TestResultsPath"
    exit 1
}

$latestRun = Get-ChildItem -Path $TestResultsPath -Directory -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $latestRun) {
    Write-ErrorMsg "No Run-* folders found under $TestResultsPath"
    exit 1
}

$runPath = $latestRun.FullName
Write-Info "Latest run folder: $runPath"

# Preferred: use npx playwright show-report if @playwright/test report exists
# Many teams install @playwright/test (node) to produce Playwright Test HTML reports.
# Try to run `npx playwright show-report <runPath>` and fall back to local playwright binary in .playwright if available.

# Try npx
$useNpx = $false
try {
    $npxPath = (Get-Command npx -ErrorAction SilentlyContinue).Source
    if ($npxPath) { $useNpx = $true }
} catch { }

if ($useNpx) {
    Write-Info "Attempting: npx playwright show-report $runPath"
    $res = & npx playwright show-report $runPath 2>&1
    if ($LASTEXITCODE -eq 0) { exit 0 }
    Write-Info "npx invocation failed (exit $LASTEXITCODE). Output:"
    Write-Host $res
}

# Try bundled playwright command shipped under Playwright C# package output
$possiblePlaywrightCmd = "PlaywrightTests/bin/Debug/net8.0/.playwright/playwright.cmd"
$possiblePlaywrightPs = "PlaywrightTests/bin/Debug/net8.0/playwright.ps1"
if (Test-Path $possiblePlaywrightCmd) {
    Write-Info "Attempting bundled playwright: $possiblePlaywrightCmd show-report $runPath"
    & $possiblePlaywrightCmd show-report $runPath
    if ($LASTEXITCODE -eq 0) { exit 0 }
}
elseif (Test-Path $possiblePlaywrightPs) {
    Write-Info "Attempting bundled playwright PowerShell script: $possiblePlaywrightPs show-report $runPath"
    & pwsh $possiblePlaywrightPs show-report $runPath
    if ($LASTEXITCODE -eq 0) { exit 0 }
}

Write-ErrorMsg "Could not run Playwright 'show-report'."
Write-Host "Options to view Playwright HTML report:"
Write-Host "1) If you use @playwright/test (node) to generate HTML reports, install it and run:"
Write-Host "   npm install -D @playwright/test@latest"
Write-Host "   npx playwright show-report <path-to-report-folder>  # typically 'playwright-report'"
Write-Host "2) If you only have Playwright traces, use Playwright trace viewer in the .playwright package or open ExtentReport.html in the run folder."
Write-Host "   Start-Process (Join-Path $runPath 'ExtentReport.html')"

exit 1
