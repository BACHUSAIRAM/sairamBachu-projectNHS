# Sairambachu-NorthumbriaFoundationTrust

BDD (Cucumber-style) functional acceptance automation for validating the **public website search** on:

- `https://www.northumbria.nhs.uk/`

Implemented using `.NET 8`, `C#`, `Microsoft.Playwright`, `Reqnroll` (SpecFlow successor) and `NUnit`.

---

## Command-line quick start (prerequisite)

Run these commands from a terminal.

### Windows

#### Option 1: PowerShell

```powershell
# from repository root
cd PlaywrightTests

dotnet restore

dotnet build

# install Playwright browser binaries (Chromium/Firefox/WebKit)
pwsh ./bin/Debug/net8.0/playwright.ps1 install

# run the tests
$env:PLAYWRIGHT_BROWSER = "chrome"   # or: firefox | msedge
# $env:PLAYWRIGHT_MULTIBROWSER = "1" # enable multi-browser execution

dotnet test
```

#### Option 2: Windows Terminal / Command Prompt (cmd)

```bat
REM from repository root
cd PlaywrightTests

dotnet restore

dotnet build

REM install Playwright browser binaries (requires PowerShell 7 installed as `pwsh`)
pwsh .\bin\Debug\net8.0\playwright.ps1 install

REM run the tests
set PLAYWRIGHT_BROWSER=chrome
REM set PLAYWRIGHT_MULTIBROWSER=1

dotnet test
```

### macOS / Linux (bash)

```bash
# from repository root
cd PlaywrightTests

dotnet restore

dotnet build

# install Playwright browser binaries (requires pwsh installed)
pwsh ./bin/Debug/net8.0/playwright.ps1 install

# run the tests
export PLAYWRIGHT_BROWSER=chrome   # or: firefox | msedge
# export PLAYWRIGHT_MULTIBROWSER=1 # enable multi-browser execution

dotnet test
```

---

## Table of contents

- [Overview](#overview)
- [Exercise requirements mapping](#exercise-requirements-mapping)
- [Functional scope](#functional-scope)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Running tests](#running-tests)
- [Test reports](#test-reports)
- [CI/CD integration](#cicd-integration)
- [Project structure](#project-structure)
- [Non-functional scope (accessibility/performance/contrast)](#non-functional-scope-accessibilityperformancecontrast)
- [Xray integration](#xray-integration)
- [Browser binaries (avoid repeated downloads)](#browser-binaries-avoid-repeated-downloads)

---

## Overview

This repository contains the automated test automation framework for the Northumbria Healthcare NHS Foundation Trust public website. The framework implements Behaviour-Driven Development (BDD) using Reqnroll (SpecFlow successor) with Microsoft Playwright for browser automation.

### Key features

- BDD testing (human-readable Gherkin scenarios)
- Multi-browser support (Chrome, Firefox, Edge)
- Reporting and evidence (logs / screenshots / traces / videos depending on configuration)
- CI-friendly execution (`dotnet test`)

### Project information

| Property | Value |
|---|---|
| Organisation | Northumbria Healthcare NHS Foundation Trust |
| Framework | Playwright + Reqnroll + NUnit + .NET 8 |
| Language | C# |
| Target framework | .NET 8 |

---

## Exercise requirements mapping

### User story
As a Northumbria foundation user, I want to search for a variety of information on the public website.

### Acceptance criteria
- Access the Northumbria NHS website via `https://www.northumbria.nhs.uk/`.
- Enter a search term in the search field on the homepage.
- Results are returned based on the entered search term.

**Implemented in**
- Feature: `PlaywrightTests/Features/Suites/FunctionalSearch.feature`
- Steps: `PlaywrightTests/Steps/FunctionalSearchSteps.cs`

---

## Functional scope

Core functional coverage (as requested in the exercise) is in:

- `PlaywrightTests/Features/Suites/FunctionalSearch.feature`

This includes:

- search returns results (scenario outline)
- a basic negative path for invalid/empty inputs (where applicable)

---

## Architecture

### Design patterns

- Page Object Model (POM): `PlaywrightTests/PageObjects/`
- BDD: `PlaywrightTests/Features/` + bindings in `PlaywrightTests/Steps/`
- Scenario-scoped context: `PlaywrightTests/Context/SpecFlowContext.cs`

### Framework layers

- Feature files (`.feature`)
- Step definitions (`Steps/`)
- Page Objects (`PageObjects/`)
- Playwright browser automation
- Utilities (e.g., cookie handling, axe helper)

---

## Prerequisites

- .NET SDK `8.x`
- PowerShell `pwsh`

---

## Installation

From repository root:

```powershell
cd PlaywrightTests

dotnet restore

dotnet build

pwsh ./bin/Debug/net8.0/playwright.ps1 install
```

---

## Configuration

Configuration is loaded by `TestConfiguration` from:

1. `PlaywrightTests/appsettings.json`
2. `PlaywrightTests/appsettings.{environment}.json` (optional)
3. Environment variables (highest priority)

### appsettings files

The following configuration files exist in this project:

- `PlaywrightTests/appsettings.json`
- `PlaywrightTests/appsettings.dev.json`
- `PlaywrightTests/appsettings.staging.json`
- `PlaywrightTests/appsettings.prod.json`
- `PlaywrightTests/appsettings.xray.json`

### Key settings (appsettings.json)

- `TestEnvironment:BaseUrl` – target website URL
- `TestEnvironment:Browser` – default browser (`chrome`, `firefox`, `msedge`)
- `TestEnvironment:Headless` – run headless or headed
- `TestEnvironment:Timeout` – default operation timeout (ms)
- `TestEnvironment:ImplicitWait` – implicit wait duration (ms)
- `TestEnvironment:MultibrowserEnabled` – enable multi-browser execution
- `TestEnvironment:Browsers` – list of browsers used in multi-browser runs

- `Playwright:SlowMo`, `Playwright:DevTools`, `Playwright:ViewportWidth`, `Playwright:ViewportHeight`, `Playwright:UseFullWindow`

- `Reporting:ScreenshotOnFailure`, `Reporting:AttachArtifactsOnSuccess`, `Reporting:AttachThumbnails`, `Reporting:ThumbnailMaxWidth`, `Reporting:ThumbnailMaxHeight`

### Environment selection

Set the environment using either:

- `DOTNET_ENVIRONMENT` (preferred)
- `TEST_ENVIRONMENT`

Example:

```powershell
$env:DOTNET_ENVIRONMENT = "staging"
dotnet test
```

### Environment variable overrides

`TestConfiguration` supports both prefixed and convenience environment variables:

#### Prefixed variables (highest priority)

The configuration builder reads environment variables with prefix `NTEST_` (maps to configuration keys).

Examples:

```powershell
$env:NTEST_TestEnvironment__BaseUrl = "https://www.northumbria.nhs.uk/"
$env:NTEST_TestEnvironment__Timeout = "60000"

dotnet test
```

#### Convenience variables

These are checked explicitly by the framework:

- `PLAYWRIGHT_BROWSER=chrome|firefox|msedge` (single browser)
- `PLAYWRIGHT_MULTIBROWSER=1|true` (enables multi-browser)
- `PLAYWRIGHT_BROWSERS=chrome,firefox,msedge` (override browser list)

Example:

```powershell
$env:PLAYWRIGHT_BROWSER = "firefox"
$env:PLAYWRIGHT_MULTIBROWSER = "1"
$env:PLAYWRIGHT_BROWSERS = "chrome,firefox,msedge"

dotnet test
```

---

## Running tests

From `PlaywrightTests/`:

### Run all tests

```powershell
dotnet test
```

### Single-browser execution

```powershell
# Chrome
$env:PLAYWRIGHT_BROWSER = "chrome"
dotnet test

# Firefox
$env:PLAYWRIGHT_BROWSER = "firefox"
dotnet test

# Edge
$env:PLAYWRIGHT_BROWSER = "msedge"
dotnet test
```

### Multi-browser execution (Chrome + Firefox + Edge)

```powershell
$env:PLAYWRIGHT_MULTIBROWSER = "1"
dotnet test
```

### List tests

```powershell
dotnet test --list-tests
```

---

## Test reports

### Output location

Each test run creates a timestamped output folder under:

- `PlaywrightTests/TestResults/Run-YYYYMMDD-HHMMSS/`

### Report types

#### 1) Extent HTML report

- Primary report: `PlaywrightTests/TestResults/Run-*/ExtentReport.html`

Open the latest report:

**Windows (PowerShell)**

```powershell
$report = Get-ChildItem -Path .\TestResults -Recurse -Filter "ExtentReport.html" |
  Sort-Object LastWriteTime -Descending |
  Select-Object -First 1

Start-Process $report.FullName
```

**macOS/Linux (bash)**

```bash
open $(find ./TestResults -name "ExtentReport.html" | sort | tail -1)
```

#### 2) TRX (dotnet test) report

When running with a TRX logger, a `*.trx` file is produced. Example:

```powershell
dotnet test --logger "trx;LogFileName=test-results.trx"
```

#### 3) Playwright trace files

Traces are stored under the run folder:

- `PlaywrightTests/TestResults/Run-*/traces/*.zip`

View a trace:

```powershell
# from PlaywrightTests/
pwsh ./bin/Debug/net8.0/playwright.ps1 show-trace .\TestResults\Run-*\traces\*.zip
```

### Evidence / artifacts

Depending on configuration and test outcome, the run folder may contain:

- `screenshots/` – final-state screenshots and/or step screenshots
- `videos/` – Playwright video recordings (`.webm`)
- `traces/` – Playwright traces (`.zip`)
- `logs/` – text logs per scenario/step
- `evidence/` – captured HTML page source and supporting evidence
- `accessibility-reports/` – axe results (`*.json`) when accessibility checks run
- `performance-reports/` – JSON summaries when performance steps run

---

## CI/CD integration

This solution is designed to be executed in CI using command-line `dotnet` commands.

### Jenkins

A pipeline definition is provided in the repository root as `Jenkinsfile`.

The pipeline is expected to archive/publish:

- `PlaywrightTests/TestResults/**`
- `*.trx`

---

## Project structure

Key locations:

- `PlaywrightTests/Features/` – BDD scenarios
- `PlaywrightTests/Steps/` – step bindings
- `PlaywrightTests/Hooks/` – test lifecycle hooks (Playwright setup/teardown, integrations)
- `PlaywrightTests/PageObjects/` – UI interaction layer
- `PlaywrightTests/Utilities/` – helpers (cookie dismissal, axe helper, etc.)
- `PlaywrightTests/TestResults/` – run outputs

---

## Non-functional scope (accessibility/performance/contrast)

Non-functional and usability coverage is grouped in:

- `PlaywrightTests/Features/Suites/NonFunctionalAndUsabilitySearch.feature`

This includes:

- accessibility (axe checks)
- keyboard-only and mouse interactions
- performance checks
- contrast analysis (where implemented)

---

## Xray integration

This repository contains an Xray integration model layer:

- `PlaywrightTests/Integrations/Xray/XrayModels.cs`

---

## Browser binaries (avoid repeated downloads)

Playwright normally downloads browser binaries per machine/user cache.

**Important:** Browser binaries are large and are **not committed** to the GitHub repository by default.

Recommended options:

- Use your CI cache (recommended for Jenkins/GitHub Actions)
- Or set `PLAYWRIGHT_BROWSERS_PATH` to a shared folder on your machine/agent

### Example: repo-local cache folder (not committed)

You can still use a folder like `PlaywrightTests/.playwright-browsers/` locally, but keep it out of git.

### Windows

#### PowerShell

```powershell
cd PlaywrightTests

$env:PLAYWRIGHT_BROWSERS_PATH = "$PWD\.playwright-browsers"

dotnet build
pwsh ./bin/Debug/net8.0/playwright.ps1 install

dotnet test
```

#### Windows Terminal / Command Prompt (cmd)

```bat
cd PlaywrightTests

set PLAYWRIGHT_BROWSERS_PATH=%CD%\.playwright-browsers

dotnet build
pwsh .\bin\Debug\net8.0\playwright.ps1 install

dotnet test
```

### macOS/Linux (bash)

```bash
cd PlaywrightTests

export PLAYWRIGHT_BROWSERS_PATH="$PWD/.playwright-browsers"

dotnet build
pwsh ./bin/Debug/net8.0/playwright.ps1 install

dotnet test
```

> Note: even if you use a non-PowerShell terminal on Windows (e.g., cmd), Playwright’s installer script here is a PowerShell script, so PowerShell 7 (`pwsh`) must be available.
