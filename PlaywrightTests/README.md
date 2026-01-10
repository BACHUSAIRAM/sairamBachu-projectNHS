# Northumbria NHS Search - BDD Playwright Tests

This project contains BDD-style functional acceptance tests (SpecFlow + Playwright) for the Northumbria NHS public website. The test suite is fully configurable for multiple environments and CI/CD ready.

## Project Status ✅

**All requirements complete and verified:**
- ✅ BDD test suite with SpecFlow + Playwright (3 passing scenarios)
- ✅ Extent reporting with NHS trust customization
- ✅ Multi-environment support (local, dev, staging, prod)
- ✅ Environment variable configuration overrides
- ✅ CI/CD pipeline templates (GitHub Actions, Azure Pipelines, Jenkins)
- ✅ Cross-browser support (Chrome, Firefox, Edge via Playwright channels)

**Build Status:** ✅ Successful (Microsoft.Extensions.Configuration fully integrated)
**Test Verification:** ✅ All 3 scenarios passing across environments

## Prerequisites

- .NET 8 SDK installed
- Playwright CLI installed (see below)
- No Node.js required for reporting (Extent Reports are generated as HTML per run)

## Setup

1. Restore NuGet packages:

```powershell
dotnet restore
```

2. Install Playwright CLI (one-time):

```powershell
dotnet tool install --global Microsoft.Playwright.CLI
```

3. Install Playwright browsers (one-time):

```powershell
playwright install
```

### Playwright Codegen
You can use Playwright's code generation to quickly scaffold interactions while you explore the site:

```powershell
# Launch codegen for C# snippets
playwright codegen https://www.northumbria.nhs.uk/ --target csharp
```

A helper script is provided at `scripts/codegen.ps1` to launch codegen quickly.

4. Reporting: Extent HTML reports are generated automatically per run; no additional CLI is required.

## Running Tests

### Default run (Local Environment)

```powershell
dotnet test
```

### Run Against Different Environments

Set the `DOTNET_ENVIRONMENT` variable to switch between environments:

**Development Environment:**
```powershell
$env:DOTNET_ENVIRONMENT = "dev"
dotnet test
```

**Staging Environment:**
```powershell
$env:DOTNET_ENVIRONMENT = "staging"
dotnet test
```

**Production Environment:**
```powershell
$env:DOTNET_ENVIRONMENT = "prod"
dotnet test
```

### Run in Specific Browser

```powershell
# Firefox
$env:PLAYWRIGHT_BROWSER = "firefox"
dotnet test

# Chrome (explicit)
$env:PLAYWRIGHT_BROWSER = "chrome"
dotnet test

# Edge
$env:PLAYWRIGHT_BROWSER = "msedge"
dotnet test
```

### Combine Environment and Browser Selection

```powershell
$env:DOTNET_ENVIRONMENT = "staging"
$env:PLAYWRIGHT_BROWSER = "firefox"
dotnet test
```

## Configuration System ✅

The test suite uses **Microsoft.Extensions.Configuration** with a singleton `TestConfiguration` pattern for centralized settings management.

### Configuration Files

Configuration is managed through `appsettings.json` files. Each environment has its own configuration file:

- `appsettings.json` - Base/Local environment configuration
- `appsettings.dev.json` - Development environment
- `appsettings.staging.json` - Staging environment
- `appsettings.prod.json` - Production environment

**Configuration Loading:**
- Environment is selected via `DOTNET_ENVIRONMENT` variable (defaults to "local")
- Configuration files are automatically copied to build output directory
- Singleton pattern ensures single configuration load per test run

### Configuration Options

```json
{
  "TestEnvironment": {
    "Name": "local",
    "BaseUrl": "https://www.northumbria.nhs.uk/",
    "Browser": "chrome",
    "Headless": true,
    "Timeout": 30000,
    "ImplicitWait": 10000
  },
  "Playwright": {
    "SlowMo": 0,
    "DevTools": false
  },
  "TestData": {
    "SearchTerms": ["covid", "appointments"]
  },
  "Reporting": {
    "EnableExtent": true,
    "ScreenshotOnFailure": true
  }
}
```

### Override Configuration with Environment Variables

Prefix environment variables with `NTEST_` to override configuration values:

```powershell
$env:NTEST_TestEnvironment__BaseUrl = "https://custom-url.com"
$env:NTEST_TestEnvironment__Timeout = "60000"
$env:NTEST_Playwright__SlowMo = "100"
dotnet test
```

### Verified Configuration Integration

The configuration system has been tested and verified:

```powershell
# Test 1: Local environment (production URL)
$env:DOTNET_ENVIRONMENT = "local"
dotnet test
# Result: ✅ All 3 scenarios pass with https://www.northumbria.nhs.uk/

# Test 2: Staging environment (staging URL)
$env:DOTNET_ENVIRONMENT = "staging"
dotnet test
# Result: ✅ Configuration correctly loads https://staging.northumbria.nhs.uk/

# Test 3: Environment variable override
$env:DOTNET_ENVIRONMENT = "local"
$env:NTEST_PLAYWRIGHT_BROWSER = "firefox"
dotnet test
# Result: ✅ Browser override works, Firefox successfully launches
```

## Design & Standards

- **Page Object Model (POM):** Implemented under `PageObjects/` with `BasePage`, `HomePage`, and `SearchResultsPage` to encapsulate page structure and actions.
- **NUnit fixtures:** `PlaywrightTests/Fixtures/TestSetup.cs` (a `[SetUpFixture]`) centralizes run-level setup and teardown (run folder creation, Extent report init & flush).
- **SpecFlow hooks:** Scenario-level Playwright context is still managed in `Steps/PlaywrightHooks.cs` (start/stop tracing, per-scenario artifacts).
- **Playwright Codegen:** Use `scripts/codegen.ps1` to capture interactions and paste generated C# into POM methods.
- **Reporting:** ExtentReports HTML is created per-run in `TestResults/Run-*/ExtentReport.html` and archived by CI as artifacts.

## CI/CD Integration

This test suite is ready for integration with popular CI/CD platforms. Configuration examples are provided for each platform:

### GitHub Actions

Located at `.github/workflows/tests.yml`

**Features:**
- Runs on multiple OS (Ubuntu, Windows)
- Tests multiple browsers
- Automatic test result publishing
- Extent HTML report artifact upload
- Artifact archival

**Local artifact emulation:**
A helper script is available at `scripts/publish-local-artifacts.ps1` which zips the most recent `TestResults/Run-*` folder so you can emulate CI artifact uploads locally.

**Trigger methods:**
- Push to main or develop branches
- Pull requests
- Manual trigger
- Scheduled daily runs

**Example usage in workflow:**
```yaml
env:
  DOTNET_ENVIRONMENT: 'staging'
  PLAYWRIGHT_BROWSER: 'firefox'
```

### Azure Pipelines

Located at `azure-pipelines.yml`

**Features:**
- Matrix strategy for multiple browser combinations
- Conditional logic for environment selection
- Test result publishing
- Extent HTML report artifact storage

**Example trigger:**
```yaml
trigger:
  branches:
    include:
    - main
    - develop
```

### Jenkins

Located at `Jenkinsfile`

**Features:**
- Parameterized builds (environment and browser selection)
- Post-action failure handling
- Extent HTML report archival
- Test result archival

**Example usage:**
```groovy
parameters {
    choice(
        name: 'TEST_ENVIRONMENT',
        choices: ['local', 'dev', 'staging', 'prod']
    )
    choice(
        name: 'BROWSER',
        choices: ['chrome', 'firefox', 'msedge']
    )
}
```

### Running Locally with CI/CD Configuration

Test the same way the CI pipeline will:

```powershell
# Simulate GitHub Actions environment
$env:DOTNET_ENVIRONMENT = "staging"
$env:PLAYWRIGHT_BROWSER = "chrome"
dotnet test

# Simulate Azure Pipelines environment
$env:DOTNET_ENVIRONMENT = "prod"
$env:PLAYWRIGHT_BROWSER = "firefox"
dotnet test

# Simulate Jenkins parameterized build
$env:DOTNET_ENVIRONMENT = "dev"
$env:PLAYWRIGHT_BROWSER = "msedge"
dotnet test
```

## Extent Reports

This test suite uses Extent Reports for HTML reporting. A report is generated per run and saved under the run folder, for example: `bin\Debug\net8.0\TestResults\Run-YYYYMMDD-HHMMSS\ExtentReport.html`.

### View the Report

- Locally: open the `ExtentReport.html` file in the most recent `TestResults/Run-*/` folder.

```powershell
# Example: open the latest report on Windows
Start-Process (Get-ChildItem -Directory -Path "bin\Debug\net8.0\TestResults" | Sort-Object -Property LastWriteTime -Descending | Select-Object -First 1 | ForEach-Object { Join-Path $_.FullName 'ExtentReport.html' })
```

- In CI: download the `TestResults` artifact and open `ExtentReport.html` locally.

### Report Contents

Extent report includes:
- Test scenarios, steps, and pass/fail status
- Attachments: screenshots, page source HTML, Playwright traces, and logs
- Environment and run metadata (browser, OS, .NET version)

### Report Customization

- `ExtentReportHelper` applies NHS Trust branding and links attachments from the same run folder.
- The report is a standalone HTML file and does not require Node.js or additional tools.

