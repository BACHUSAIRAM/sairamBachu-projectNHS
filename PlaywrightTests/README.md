# Northumbria Healthcare NHS Foundation Trust
## Automated Test Suite - BDD Playwright Framework

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![Playwright](https://img.shields.io/badge/Playwright-1.48.0-45ba4b)](https://playwright.dev/)
[![Reqnroll](https://img.shields.io/badge/Reqnroll-2.2.0-green)](https://reqnroll.net/)
[![License](https://img.shields.io/badge/License-Proprietary-red)](LICENSE)
[![UK GDS](https://img.shields.io/badge/UK_GDS-Compliant-0b0c0c)](https://www.gov.uk/service-manual)
[![WCAG 2.1](https://img.shields.io/badge/WCAG-2.1_AA-blue)](https://www.w3.org/WAI/WCAG21/quickref/)
[![NHS Standards](https://img.shields.io/badge/NHS-Service_Standard-005eb8)](https://service-manual.nhs.uk/)

---

## ?? Table of Contents

- [Overview](#overview)
- [UK Standards Compliance](#uk-standards-compliance)
- [NHS Digital Guidelines](#nhs-digital-guidelines)
- [Test Coverage](#test-coverage)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Running Tests](#running-tests)
- [Test Reports](#test-reports)
- [CI/CD Integration](#cicd-integration)
- [Project Structure](#project-structure)
- [Contributing](#contributing)
- [Support](#support)
- [License](#license)

---

## ?? Overview

This repository contains the **automated test automation framework** for the Northumbria Healthcare NHS Foundation Trust public website. The framework implements **Behaviour-Driven Development (BDD)** using Reqnroll (SpecFlow successor) with Microsoft Playwright for browser automation.

### Key Features

? **BDD Testing** - Human-readable Gherkin scenarios  
? **Multi-Browser Support** - Chrome, Firefox, Edge  
? **Accessibility Testing** - WCAG 2.1 Level AA compliance  
? **Performance Testing** - NHS Digital performance standards  
? **Contrast Analysis** - Color contrast ratio validation  
? **Comprehensive Reporting** - ExtentReports with NHS branding  
? **Video Recording** - Full test execution capture  
? **Playwright Traces** - Detailed debugging artifacts  
? **Xray Integration** - Jira test management integration  
? **Multi-Environment** - Local, Dev, Staging, Production  

### Project Information

| Property | Value |
|----------|-------|
| **Organisation** | Northumbria Healthcare NHS Foundation Trust |
| **Framework** | Playwright + Reqnroll + NUnit + .NET 8 |
| **Language** | C# 12.0 |
| **Target Framework** | .NET 8.0 |
| **Test Runner** | NUnit 3.14.0 |
| **BDD Framework** | Reqnroll 2.2.0 |
| **Browser Automation** | Microsoft Playwright 1.48.0 |
| **Reporting** | ExtentReports 5.0.5 |
| **Version** | 3.0.0 |
| **Last Updated** | January 2025 |

---

## ???? UK Standards Compliance

This test framework is designed to comply with UK Government and NHS standards:

### 1. UK Government Digital Service (GDS) Standards

? **Digital Service Standard** - 14-point service standard compliance  
? **Technology Code of Practice** - Point 4: Make use of open standards  
? **Security** - Following NCSC guidance for automated testing  
? **Accessibility** - WCAG 2.1 Level AA as minimum requirement  
? **Performance** - Meeting Government Performance Standard  

**Reference:** [UK Government Service Manual](https://www.gov.uk/service-manual)

### 2. NHS Digital Technology Standards

? **NHS Service Standard** - 17-point standard for digital health services  
? **DCB0129** - Clinical Risk Management (where applicable)  
? **DCB0160** - Clinical Safety through Design and Development  
? **NHS Identity Guidelines** - Branding and styling compliance  
? **Data Security** - NHS Data Security and Protection Toolkit alignment  

**Reference:** [NHS Service Manual](https://service-manual.nhs.uk/)

### 3. Web Content Accessibility Guidelines (WCAG)

? **WCAG 2.1 Level AA** - Minimum standard for all NHS digital services  
? **Automated Accessibility Testing** - Using Axe-core engine  
? **Keyboard Navigation** - Complete keyboard accessibility testing  
? **Screen Reader Compatibility** - ARIA landmarks and semantic HTML validation  
? **Color Contrast** - 4.5:1 ratio for normal text, 3:1 for large text  

**Reference:** [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)

### 4. UK GDPR and Data Protection

? **Data Minimisation** - Only necessary test data captured  
? **Secure Storage** - Test artifacts stored securely  
? **Retention Policy** - Automated cleanup of old test results  
? **Audit Trail** - Complete traceability of test executions  

**Reference:** [ICO GDPR Guidance](https://ico.org.uk/for-organisations/guide-to-data-protection/)

---

## ?? NHS Digital Guidelines

### NHS Service Standard Alignment

This framework supports the following NHS Service Standard points:

| Point | Standard | Implementation |
|-------|----------|----------------|
| **1** | Understand users and their needs | User journey testing with BDD scenarios |
| **2** | Work towards solving a whole problem | End-to-end functional testing |
| **3** | Provide a joined up experience | Cross-browser and cross-device testing |
| **4** | Make the service simple to use | Usability testing (keyboard, mouse) |
| **5** | Make sure everyone can use the service | Accessibility testing (WCAG 2.1 AA) |
| **6** | Have a multidisciplinary team | Collaborative BDD with stakeholders |
| **7** | Use agile ways of working | Continuous integration and deployment |
| **8** | Iterate and improve frequently | Regular test execution and monitoring |
| **9** | Create a secure service | Security scanning and safe data handling |
| **10** | Define what success looks like | Performance metrics and KPIs |
| **12** | Make new source code open | Reusable, maintainable test framework |
| **13** | Use and contribute to open standards | W3C, WCAG, NHS Identity standards |
| **14** | Operate a reliable service | Continuous monitoring and alerting |
| **15** | Support a culture of care | Evidence-based testing approach |
| **16** | Be agile and user-centred | BDD for shared understanding |
| **17** | Make your service clinically safe | Clinical safety validation (where applicable) |

### NHS Performance Standards

The framework validates the following performance requirements:

? **Page Load Time** - < 3 seconds (NHS Digital recommendation)  
? **Search Response Time** - < 2 seconds  
? **Time to Interactive (TTI)** - < 5 seconds  
? **Largest Contentful Paint (LCP)** - < 2.5 seconds  
? **First Input Delay (FID)** - < 100ms  
? **Cumulative Layout Shift (CLS)** - < 0.1  

**Reference:** [NHS Digital Performance Standards](https://service-manual.nhs.uk/design-system/performance)

---

## ?? Test Coverage

### Test Scenarios

The framework includes comprehensive test coverage across multiple categories:

#### 1. Functional Testing (`@NHS-101`)

**Purpose:** Validate core search functionality  
**Test Count:** 3 scenarios × 3 examples = 9 tests  
**Scenarios:**
- Search returns results
- Page URL validation
- Cookie banner handling

#### 2. Accessibility Testing (`@NHS-102`)

**Purpose:** Ensure compliance with WCAG 2.1 Level AA  
**Test Count:** 3 scenarios × 3 examples = 9 tests  
**Scenarios:**
- Screen reader accessibility
- ARIA landmarks validation
- Heading structure validation
- Axe-core automated scanning

#### 3. Keyboard Navigation Testing (`@NHS-103`)

**Purpose:** Validate keyboard-only navigation  
**Test Count:** 3 scenarios × 3 examples = 9 tests  
**Scenarios:**
- Tab navigation to search field
- Enter key submission
- Focus indicators visibility

#### 4. Mouse Interaction Testing (`@NHS-104`)

**Purpose:** Validate mouse-based usability  
**Test Count:** 3 scenarios × 3 examples = 9 tests  
**Scenarios:**
- Click navigation
- Mouse submit
- Interactive element validation

#### 5. Performance Testing (`@NHS-105`)

**Purpose:** Validate NHS performance standards  
**Test Count:** 5 scenarios × 5 examples = 25 tests  
**Metrics:**
- Page load time
- Search response time
- Resource loading optimization
- Performance monitoring

#### 6. Contrast Testing (`@NHS-106`)

**Purpose:** Validate WCAG color contrast requirements  
**Test Count:** 3 scenarios × 3 examples = 9 tests  
**Standards:**
- Normal text: 4.5:1 ratio minimum
- Large text: 3:1 ratio minimum
- Interactive elements: Sufficient contrast
- Link contrast validation

### Total Test Coverage

| Category | Scenarios | Examples | Total Tests |
|----------|-----------|----------|-------------|
| Functional | 1 | 3 | 3 |
| Accessibility | 1 | 3 | 3 |
| Keyboard Navigation | 1 | 3 | 3 |
| Mouse Interaction | 1 | 3 | 3 |
| Performance | 1 | 5 | 5 |
| Contrast Analysis | 1 | 3 | 3 |
| **TOTAL** | **6** | **20** | **20** |

---

## ??? Architecture

### Design Patterns

The framework follows industry best practices and design patterns:

#### 1. Page Object Model (POM)

**Purpose:** Encapsulate page structure and interactions  
**Location:** `PlaywrightTests/PageObjects/`  
**Benefits:**
- Maintainability
- Reusability
- Separation of concerns

**Classes:**
- `BasePage` - Common page functionality
- `HomePage` - Homepage-specific actions
- `SearchResultsPage` - Search results page interactions

#### 2. Singleton Configuration Pattern

**Purpose:** Centralized configuration management  
**Location:** `PlaywrightTests/Configuration/TestConfiguration.cs`  
**Benefits:**
- Single source of truth
- Thread-safe configuration
- Environment-specific overrides

#### 3. Behavior-Driven Development (BDD)

**Purpose:** Collaboration between technical and non-technical stakeholders  
**Location:** `PlaywrightTests/Features/`  
**Benefits:**
- Living documentation
- Shared understanding
- Business-readable tests

#### 4. Dependency Injection

**Purpose:** Loose coupling and testability  
**Implementation:** Reqnroll built-in DI container  
**Benefits:**
- Flexible component composition
- Easier testing
- Better maintainability

### Framework Layers

```
???????????????????????????????????????????????????????????
?                   Feature Files (.feature)               ?
?              Gherkin Scenarios (BDD Layer)              ?
???????????????????????????????????????????????????????????
                           ?
???????????????????????????????????????????????????????????
?                  Step Definitions (Steps/)               ?
?         Test Logic and Orchestration Layer             ?
???????????????????????????????????????????????????????????
                           ?
???????????????????????????????????????????????????????????
?              Page Objects (PageObjects/)                 ?
?          UI Interaction Abstraction Layer              ?
???????????????????????????????????????????????????????????
                           ?
???????????????????????????????????????????????????????????
?            Browser Automation (Playwright)               ?
?              Cross-Browser Testing Layer               ?
???????????????????????????????????????????????????????????
                           ?
???????????????????????????????????????????????????????????
?              Utilities & Helpers (Utilities/)            ?
?        Reporting, Evidence, Accessibility Tools        ?
???????????????????????????????????????????????????????????
```

---

## ?? Prerequisites

### Required Software

| Software | Version | Purpose | Download |
|----------|---------|---------|----------|
| **.NET SDK** | 8.0+ | Runtime and build tools | [Download](https://dotnet.microsoft.com/download/dotnet/8.0) |
| **Visual Studio 2022** | 17.8+ | IDE (optional) | [Download](https://visualstudio.microsoft.com/) |
| **Playwright CLI** | 1.48.0+ | Browser automation | Auto-installed |
| **Git** | 2.40+ | Version control | [Download](https://git-scm.com/) |

### System Requirements

- **Operating System:** Windows 10/11, macOS 11+, Linux (Ubuntu 20.04+)
- **RAM:** Minimum 8GB, Recommended 16GB
- **Disk Space:** Minimum 10GB free space
- **Processor:** Multi-core processor recommended
- **Internet Connection:** Required for browser downloads and test execution

### Browser Support

The framework supports the following browsers:

? **Google Chrome** - Latest stable version  
? **Mozilla Firefox** - Latest stable version  
? **Microsoft Edge** - Latest stable version  

**Note:** Browsers are automatically downloaded by Playwright during setup.

---

## ?? Installation

### 1. Clone the Repository

```bash
git clone https://github.com/BACHUSAIRAM/sairamBachu-projectNHS.git
cd sairamBachu-projectNHS
```

### 2. Restore NuGet Packages

```bash
cd PlaywrightTests
dotnet restore
```

**Expected Output:**
```
Determining projects to restore...
Restored C:\...\PlaywrightTests.csproj (in X.X s).
```

### 3. Build the Project

```bash
dotnet build
```

**Expected Output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### 4. Install Playwright Browsers

```powershell
# PowerShell
pwsh bin/Debug/net8.0/playwright.ps1 install
```

```bash
# Bash/Linux/macOS
pwsh bin/Debug/net8.0/playwright.ps1 install
```

**Expected Output:**
```
Downloading Chromium 132.0.6834.15 (playwright build v1153)
Downloading Firefox 132.0 (playwright build v1466)
Downloading Webkit 18.0 (playwright build v2083)
Downloading ffmpeg...
```

### 5. Verify Installation

```bash
dotnet test --list-tests
```

**Expected Output:**
```
The following Tests are available:
    Functional_SearchReturnsResultsAndCaptureArtifacts("covid",null)
    Functional_SearchReturnsResultsAndCaptureArtifacts("appointments",null)
    ...
```

---

## ?? Configuration

### Configuration Hierarchy

The framework uses a hierarchical configuration system:

```
1. appsettings.json              (Base configuration)
2. appsettings.{environment}.json (Environment overrides)
3. Environment Variables          (Runtime overrides)
```

### Configuration Files

#### Base Configuration (`appsettings.json`)

```json
{
  "TestEnvironment": {
    "Name": "local",
    "BaseUrl": "https://www.northumbria.nhs.uk/",
    "Browser": "chrome",
    "Headless": false,
    "Timeout": 30000,
    "ImplicitWait": 10000
  },
  "Playwright": {
    "SlowMo": 0,
    "DevTools": false,
    "ViewportWidth": 1920,
    "ViewportHeight": 1080
  },
  "Reporting": {
    "ScreenshotOnFailure": true,
    "AttachArtifactsOnSuccess": false
  }
}
```

#### Environment-Specific Configuration

**Development** (`appsettings.dev.json`)
```json
{
  "TestEnvironment": {
    "Name": "dev",
    "BaseUrl": "https://dev.northumbria.nhs.uk/"
  }
}
```

**Staging** (`appsettings.staging.json`)
```json
{
  "TestEnvironment": {
    "Name": "staging",
    "BaseUrl": "https://staging.northumbria.nhs.uk/"
  }
}
```

**Production** (`appsettings.prod.json`)
```json
{
  "TestEnvironment": {
    "Name": "prod",
    "BaseUrl": "https://www.northumbria.nhs.uk/"
  }
}
```

### Environment Variables

Override configuration using environment variables with `NTEST_` prefix:

```powershell
# PowerShell
$env:NTEST_TestEnvironment__BaseUrl = "https://custom-url.com"
$env:NTEST_TestEnvironment__Timeout = "60000"
$env:PLAYWRIGHT_BROWSER = "firefox"

dotnet test
```

```bash
# Bash
export NTEST_TestEnvironment__BaseUrl="https://custom-url.com"
export NTEST_TestEnvironment__Timeout="60000"
export PLAYWRIGHT_BROWSER="firefox"

dotnet test
```

### Configuration Options

| Setting | Default | Description |
|---------|---------|-------------|
| `TestEnvironment:Name` | `local` | Environment name |
| `TestEnvironment:BaseUrl` | NHS URL | Base URL for tests |
| `TestEnvironment:Browser` | `chrome` | Default browser |
| `TestEnvironment:Headless` | `false` | Headless mode |
| `TestEnvironment:Timeout` | `30000` | Page timeout (ms) |
| `TestEnvironment:ImplicitWait` | `10000` | Implicit wait (ms) |
| `Playwright:SlowMo` | `0` | Slow motion delay (ms) |
| `Playwright:ViewportWidth` | `1920` | Viewport width (px) |
| `Playwright:ViewportHeight` | `1080` | Viewport height (px) |
| `Reporting:ScreenshotOnFailure` | `true` | Capture screenshots on failure |
| `Reporting:AttachArtifactsOnSuccess` | `false` | Capture artifacts on success |

---

## ?? Running Tests

### Basic Test Execution

#### Run All Tests

```bash
dotnet test
```

#### Run Specific Test Category

```bash
# Functional tests only
dotnet test --filter "TestCategory=Functional"

# Accessibility tests only
dotnet test --filter "TestCategory=Accessibility"

# Performance tests only
dotnet test --filter "TestCategory=Performance"

# Keyboard navigation tests
dotnet test --filter "TestCategory=Keyboard"
```

#### Run Tests by Tag

```bash
# Run by NHS tag
dotnet test --filter "TestCategory=NHS-101"

# Run WCAG tests
dotnet test --filter "TestCategory=WCAG"

# Run non-functional tests
dotnet test --filter "TestCategory=NonFunctional"
```

### Environment-Specific Execution

#### Local Environment (Default)

```powershell
dotnet test
```

#### Development Environment

```powershell
$env:DOTNET_ENVIRONMENT = "dev"
dotnet test
```

#### Staging Environment

```powershell
$env:DOTNET_ENVIRONMENT = "staging"
dotnet test
```

#### Production Environment

```powershell
$env:DOTNET_ENVIRONMENT = "prod"
dotnet test
```

### Browser-Specific Execution

#### Chrome (Default)

```powershell
dotnet test
```

#### Firefox

```powershell
$env:PLAYWRIGHT_BROWSER = "firefox"
dotnet test
```

#### Microsoft Edge

```powershell
$env:PLAYWRIGHT_BROWSER = "msedge"
dotnet test
```

### Advanced Test Execution

#### Run with Verbose Output

```bash
dotnet test --logger "console;verbosity=detailed"
```

#### Run in Parallel

```bash
dotnet test --parallel
```

#### Generate TRX Report

```bash
dotnet test --logger "trx;LogFileName=test-results.trx"
```

#### Combine Multiple Options

```powershell
# Run accessibility tests on Firefox in staging environment
$env:DOTNET_ENVIRONMENT = "staging"
$env:PLAYWRIGHT_BROWSER = "firefox"
dotnet test --filter "TestCategory=Accessibility" --logger "trx"
```

### Test Execution Examples

```powershell
# Example 1: Quick smoke test
dotnet test --filter "TestCategory=Functional"

# Example 2: Full accessibility audit
dotnet test --filter "TestCategory=Accessibility|TestCategory=Contrast"

# Example 3: Performance validation
dotnet test --filter "TestCategory=Performance"

# Example 4: Cross-browser functional testing
$env:PLAYWRIGHT_MULTIBROWSER = "true"
dotnet test --filter "TestCategory=Functional"

# Example 5: Production readiness check
$env:DOTNET_ENVIRONMENT = "prod"
dotnet test
```

---

## ?? Test Reports

### ExtentReports

The framework generates comprehensive HTML reports using ExtentReports with NHS branding.

#### Report Location

```
PlaywrightTests/TestResults/Run-{timestamp}/ExtentReport.html
```

#### Report Features

? **NHS Branding** - NHS Blue color scheme and styling  
? **Test Summary** - Pass/Fail statistics and trends  
? **Scenario Details** - Step-by-step execution logs  
? **Screenshots** - Automatic capture on failure and key steps  
? **Video Recordings** - Full scenario execution videos  
? **Playwright Traces** - Detailed debugging information  
? **Accessibility Reports** - Axe-core scan results  
? **Performance Metrics** - Page load and response times  
? **System Information** - Environment and configuration details  

#### Opening Reports

**Windows:**
```powershell
Start-Process (Get-ChildItem -Path "PlaywrightTests\TestResults" -Recurse -Filter "ExtentReport.html" | Sort-Object LastWriteTime -Descending | Select-Object -First 1).FullName
```

**macOS/Linux:**
```bash
open $(find PlaywrightTests/TestResults -name "ExtentReport.html" | head -1)
```

### Test Artifacts

All test artifacts are organized in the TestResults directory:

```
PlaywrightTests/TestResults/Run-{timestamp}/
??? ExtentReport.html              # Main HTML report
??? index.html                     # Artifact index
??? screenshots/                   # Test screenshots
?   ??? Failure_Screenshot_*.png
?   ??? Success_Screenshot_*.png
??? videos/                        # Video recordings
?   ??? scenario_*.webm
??? traces/                        # Playwright traces
?   ??? scenario_*.zip
??? logs/                          # Execution logs
?   ??? scenario_*.log
??? accessibility-reports/         # Axe scan results
?   ??? Accessibility_*.json
??? performance-reports/           # Performance metrics
?   ??? Performance_*.json
??? evidence/                      # Page source and misc
    ??? PageSource_*.html
```

### Viewing Playwright Traces

Playwright traces provide detailed execution information:

```bash
# View a trace file
playwright show-trace PlaywrightTests/TestResults/Run-*/traces/scenario_*.zip
```

**Trace Features:**
- Timeline view of all actions
- Network requests and responses
- Console logs and errors
- Screenshots at each step
- Source code snippets

---

## ?? CI/CD Integration

### GitHub Actions

#### Workflow Configuration

Create `.github/workflows/playwright-tests.yml`:

```yaml
name: Playwright Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]
  schedule:
    - cron: '0 2 * * 1-5'  # Run Mon-Fri at 2 AM

jobs:
  test:
    runs-on: ${{ matrix.os }}
    strategy:
      matrix:
        os: [ubuntu-latest, windows-latest]
        browser: [chrome, firefox, msedge]
        
    steps:
    - uses: actions/checkout@v4
    
    - name: Setup .NET 8
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore PlaywrightTests
    
    - name: Build
      run: dotnet build PlaywrightTests --no-restore
    
    - name: Install Playwright browsers
      run: pwsh PlaywrightTests/bin/Debug/net8.0/playwright.ps1 install
    
    - name: Run tests
      env:
        PLAYWRIGHT_BROWSER: ${{ matrix.browser }}
        DOTNET_ENVIRONMENT: staging
      run: dotnet test PlaywrightTests --no-build --logger "trx"
    
    - name: Upload test results
      if: always()
      uses: actions/upload-artifact@v4
      with:
        name: test-results-${{ matrix.os }}-${{ matrix.browser }}
        path: PlaywrightTests/TestResults/**
    
    - name: Publish test results
      if: always()
      uses: dorny/test-reporter@v1
      with:
        name: Test Results (${{ matrix.os }}, ${{ matrix.browser }})
        path: '**/*.trx'
        reporter: dotnet-trx
```

### Jenkins Pipeline

#### Jenkinsfile

```groovy
pipeline {
    agent any
    
    parameters {
        choice(
            name: 'TEST_ENVIRONMENT',
            choices: ['local', 'dev', 'staging', 'prod'],
            description: 'Environment to test against'
        )
        choice(
            name: 'BROWSER',
            choices: ['chrome', 'firefox', 'msedge'],
            description: 'Browser to run tests in'
        )
    }
    
    environment {
        DOTNET_VERSION = '8.0'
        DOTNET_ENVIRONMENT = "${params.TEST_ENVIRONMENT}"
        PLAYWRIGHT_BROWSER = "${params.BROWSER}"
    }
    
    stages {
        stage('Setup') {
            steps {
                echo "Setting up environment for ${params.TEST_ENVIRONMENT}..."
                sh 'dotnet --version'
            }
        }
        
        stage('Restore') {
            steps {
                dir('PlaywrightTests') {
                    sh 'dotnet restore'
                }
            }
        }
        
        stage('Build') {
            steps {
                dir('PlaywrightTests') {
                    sh 'dotnet build --no-restore'
                }
            }
        }
        
        stage('Install Playwright') {
            steps {
                dir('PlaywrightTests') {
                    sh 'pwsh bin/Debug/net8.0/playwright.ps1 install'
                }
            }
        }
        
        stage('Run Tests') {
            steps {
                dir('PlaywrightTests') {
                    sh '''
                        dotnet test --no-build \
                          --logger "trx;LogFileName=test-results.trx" \
                          --logger "console;verbosity=detailed"
                    '''
                }
            }
        }
    }
    
    post {
        always {
            junit 'PlaywrightTests/**/*.trx'
            archiveArtifacts artifacts: 'PlaywrightTests/TestResults/**', allowEmptyArchive: true
            publishHTML([
                allowMissing: false,
                alwaysLinkToLastBuild: true,
                keepAll: true,
                reportDir: 'PlaywrightTests/TestResults',
                reportFiles: '**/ExtentReport.html',
                reportName: 'Test Report'
            ])
        }
    }
}
```

### Azure Pipelines

#### azure-pipelines.yml

```yaml
trigger:
  branches:
    include:
    - main
    - develop

pool:
  vmImage: 'windows-latest'

variables:
  buildConfiguration: 'Release'

stages:
- stage: Test
  jobs:
  - job: PlaywrightTests
    strategy:
      matrix:
        Chrome:
          browser: 'chrome'
        Firefox:
          browser: 'firefox'
        Edge:
          browser: 'msedge'
    
    steps:
    - task: UseDotNet@2
      inputs:
        version: '8.0.x'
    
    - task: DotNetCoreCLI@2
      displayName: 'Restore packages'
      inputs:
        command: 'restore'
        projects: 'PlaywrightTests/PlaywrightTests.csproj'
    
    - task: DotNetCoreCLI@2
      displayName: 'Build project'
      inputs:
        command: 'build'
        projects: 'PlaywrightTests/PlaywrightTests.csproj'
        arguments: '--no-restore'
    
    - task: PowerShell@2
      displayName: 'Install Playwright browsers'
      inputs:
        targetType: 'inline'
        script: |
          pwsh PlaywrightTests/bin/Debug/net8.0/playwright.ps1 install
    
    - task: DotNetCoreCLI@2
      displayName: 'Run tests'
      inputs:
        command: 'test'
        projects: 'PlaywrightTests/PlaywrightTests.csproj'
        arguments: '--no-build --logger trx'
      env:
        PLAYWRIGHT_BROWSER: $(browser)
        DOTNET_ENVIRONMENT: 'staging'
    
    - task: PublishTestResults@2
      condition: always()
      inputs:
        testResultsFormat: 'VSTest'
        testResultsFiles: '**/*.trx'
    
    - task: PublishBuildArtifacts@1
      condition: always()
      inputs:
        pathToPublish: 'PlaywrightTests/TestResults'
        artifactName: 'TestResults-$(browser)'
```

---

## ?? Project Structure

```
sairamBachu-projectNHS/
?
??? PlaywrightTests/                      # Main test project
?   ?
?   ??? Configuration/                    # Configuration management
?   ?   ??? TestConfiguration.cs          # Singleton configuration class
?   ?
?   ??? Context/                          # Dependency injection contexts
?   ?   ??? SpecFlowContext.cs            # Scenario-scoped context
?   ?
?   ??? Features/                         # BDD feature files
?   ?   ??? Search.feature                # Search functionality scenarios
?   ?
?   ??? Fixtures/                         # Test setup/teardown
?   ?   ??? TestSetup.cs                  # Global test setup
?   ?
?   ??? Hooks/                            # Test lifecycle hooks
?   ?   ??? XrayIntegrationHooks.cs       # Xray integration
?   ?
?   ??? Integrations/                     # External integrations
?   ?   ??? Xray/                         # Jira Xray integration
?   ?       ??? XrayClient.cs             # Xray API client
?   ?       ??? XrayModels.cs             # Xray data models
?   ?
?   ??? PageObjects/                      # Page Object Model classes
?   ?   ??? BasePage.cs                   # Base page functionality
?   ?   ??? HomePage.cs                   # Homepage interactions
?   ?   ??? SearchResultsPage.cs          # Search results interactions
?   ?
?   ??? Steps/                            # Step definitions
?   ?   ??? ContrastSteps.cs              # Contrast testing steps
?   ?   ??? PerformanceSteps.cs           # Performance testing steps
?   ?   ??? PlaywrightHooks.cs            # Playwright lifecycle hooks
?   ?   ??? SearchSteps.cs                # Search functionality steps
?   ?
?   ??? Utilities/                        # Helper utilities
?   ?   ??? AxeHelper.cs                  # Accessibility testing helper
?   ?   ??? ExtentReportHelper.cs         # Reporting helper
?   ?   ??? TestResultsStorage.cs         # Test results storage
?   ?
?   ??? TestResults/                      # Test execution artifacts (gitignored)
?   ?   ??? Run-{timestamp}/              # Individual test run
?   ?       ??? ExtentReport.html         # Main HTML report
?   ?       ??? screenshots/              # Test screenshots
?   ?       ??? videos/                   # Video recordings
?   ?       ??? traces/                   # Playwright traces
?   ?       ??? logs/                     # Execution logs
?   ?       ??? accessibility-reports/    # Accessibility scan results
?   ?
?   ??? Config/                           # Configuration templates
?   ?   ??? appsettings.template.json     # Configuration template
?   ?
?   ??? appsettings.json                  # Base configuration
?   ??? appsettings.dev.json              # Development configuration
?   ??? appsettings.staging.json          # Staging configuration
?   ??? appsettings.prod.json             # Production configuration
?   ??? appsettings.xray.json             # Xray integration config
?   ?
?   ??? PlaywrightTests.csproj            # Project file
?
??? .github/                              # GitHub Actions workflows
?   ??? workflows/
?       ??? playwright-tests.yml          # CI/CD workflow
?
??? ci/                                   # CI/CD scripts
?   ??? cleanup-and-compress.ps1          # Artifact cleanup script
?   ??? jenkinsfile-example.groovy        # Jenkins pipeline example
?
??? scripts/                              # Utility scripts
?   ??? (future scripts)
?
??? .gitignore                            # Git ignore rules
??? Jenkinsfile                           # Jenkins pipeline
??? azure-pipelines.yml                   # Azure Pipelines config
??? LICENSE                               # License file
??? README.md                             # This file
```

---

## ?? Contributing

### Contribution Guidelines

We welcome contributions from the team! Please follow these guidelines:

#### 1. Branching Strategy

```
main           # Production-ready code
  ??? develop  # Integration branch
  ?   ??? feature/NHS-XXX-feature-name
  ?   ??? bugfix/NHS-XXX-bug-description
  ?   ??? hotfix/NHS-XXX-critical-fix
```

#### 2. Commit Message Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:**
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting)
- `refactor`: Code refactoring
- `test`: Adding or updating tests
- `chore`: Maintenance tasks

**Example:**
```
feat(search): add keyboard navigation testing

- Implemented Tab navigation to search field
- Added Enter key submission test
- Validated focus indicators

NHS-103
```

#### 3. Pull Request Process

1. Create a feature branch from `develop`
2. Write clear, maintainable code following C# conventions
3. Add or update tests as needed
4. Update documentation if required
5. Ensure all tests pass locally
6. Create a pull request to `develop`
7. Wait for code review approval
8. Merge after approval

#### 4. Code Review Checklist

- [ ] Code follows C# coding standards
- [ ] All tests pass
- [ ] New tests added for new functionality
- [ ] Documentation updated
- [ ] No hardcoded values (use configuration)
- [ ] Accessibility considerations addressed
- [ ] Performance impact considered
- [ ] Security reviewed

#### 5. Testing Requirements

Before submitting a PR:

```powershell
# Run all tests
dotnet test

# Run specific test category
dotnet test --filter "TestCategory=YourCategory"

# Verify no compilation warnings
dotnet build /warnaserror
```

---

## ?? Support

### Getting Help

For support and questions, please use the following channels:

#### Internal Support

**Test Automation Team**
- **Email:** test-automation@northumbria-healthcare.nhs.uk
- **Teams:** Northumbria Digital Testing Team
- **Response Time:** 1-2 business days

**Technical Lead**
- **Name:** Sairam Bachu
- **Email:** sairam.bachu@northumbria-healthcare.nhs.uk
- **Teams:** Available Mon-Fri 9am-5pm

#### Documentation

- **Framework Documentation:** This README
- **Playwright Documentation:** [playwright.dev](https://playwright.dev/)
- **Reqnroll Documentation:** [reqnroll.net](https://reqnroll.net/)
- **NHS Service Manual:** [service-manual.nhs.uk](https://service-manual.nhs.uk/)

### Reporting Issues

#### Bug Reports

When reporting a bug, please include:

1. **Description:** Clear description of the issue
2. **Steps to Reproduce:** Detailed steps
3. **Expected Behavior:** What should happen
4. **Actual Behavior:** What actually happened
5. **Environment:** OS, Browser, .NET version
6. **Screenshots/Logs:** Relevant artifacts
7. **Test Results:** ExtentReport or console output

**Template:**

```markdown
**Bug Description:**
Brief description of the issue

**Steps to Reproduce:**
1. Run command: dotnet test --filter "..."
2. Observe behavior at step X
3. See error

**Expected Behavior:**
Test should pass and show...

**Actual Behavior:**
Test fails with error...

**Environment:**
- OS: Windows 11
- Browser: Chrome 120.0
- .NET: 8.0.1
- Framework Version: 3.0.0

**Logs:**
```
Error log here
```

**Screenshots:**
Attach screenshot or trace file
```

#### Feature Requests

For new features or enhancements:

1. **Description:** Clear description of the feature
2. **Justification:** Why this feature is needed
3. **Use Case:** How it will be used
4. **Acceptance Criteria:** Definition of done
5. **Priority:** High/Medium/Low

---

## ?? License

### Copyright

```
Copyright © 2025 Northumbria Healthcare NHS Foundation Trust
All rights reserved.
```

### Proprietary License

This software is **proprietary and confidential**. Unauthorized copying, distribution, modification, or use of this software is strictly prohibited.

#### Permitted Use

- Internal testing and quality assurance
- Development and maintenance by authorized personnel
- Documentation and training purposes
- Backup and disaster recovery

#### Prohibited Use

- External distribution or sharing
- Commercial use outside of NHS
- Reverse engineering or decompilation
- Removal of copyright notices

#### Third-Party Licenses

This project uses open-source libraries with their respective licenses:

| Library | License | Link |
|---------|---------|------|
| Playwright | Apache 2.0 | [License](https://github.com/microsoft/playwright/blob/main/LICENSE) |
| Reqnroll | BSD-3-Clause | [License](https://github.com/reqnroll/Reqnroll/blob/main/LICENSE.txt) |
| NUnit | MIT | [License](https://github.com/nunit/nunit/blob/master/LICENSE.txt) |
| ExtentReports | Apache 2.0 | [License](https://github.com/extent-framework/extentreports-csharp/blob/master/LICENSE) |

---

## ?? Additional Resources

### UK Government Resources

- [GOV.UK Service Manual](https://www.gov.uk/service-manual)
- [UK Government Design System](https://design-system.service.gov.uk/)
- [Technology Code of Practice](https://www.gov.uk/government/publications/technology-code-of-practice)
- [NCSC Guidance](https://www.ncsc.gov.uk/)

### NHS Resources

- [NHS Service Manual](https://service-manual.nhs.uk/)
- [NHS Digital Service Standard](https://service-manual.nhs.uk/standards-and-technology)
- [NHS Design System](https://service-manual.nhs.uk/design-system)
- [NHS Identity Guidelines](https://www.england.nhs.uk/nhsidentity/)

### Accessibility Resources

- [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)
- [WebAIM Resources](https://webaim.org/)
- [Axe Accessibility Testing](https://www.deque.com/axe/)
- [NHS Accessibility Guide](https://service-manual.nhs.uk/accessibility)

### Testing Resources

- [Microsoft Playwright Documentation](https://playwright.dev/)
- [Reqnroll Documentation](https://reqnroll.net/docs/)
- [NUnit Documentation](https://docs.nunit.org/)
- [Test Automation Patterns](https://martinfowler.com/testing/)

---

## ?? Appendices

### Appendix A: NHS Tag Reference

| Tag | Category | Purpose |
|-----|----------|---------|
| `@NHS-101` | Functional | Core search functionality |
| `@NHS-102` | Accessibility | Screen reader accessibility |
| `@NHS-103` | Accessibility | Keyboard navigation |
| `@NHS-104` | Usability | Mouse interaction |
| `@NHS-105` | Performance | Performance standards |
| `@NHS-106` | Accessibility | Color contrast |

### Appendix B: Environment URLs

| Environment | URL | Purpose |
|-------------|-----|---------|
| Local | `https://www.northumbria.nhs.uk/` | Local development |
| Development | `https://dev.northumbria.nhs.uk/` | Development testing |
| Staging | `https://staging.northumbria.nhs.uk/` | Pre-production validation |
| Production | `https://www.northumbria.nhs.uk/` | Production monitoring |

### Appendix C: Glossary

| Term | Definition |
|------|------------|
| **BDD** | Behavior-Driven Development - collaborative approach to software development |
| **Gherkin** | Plain language syntax for BDD scenarios |
| **Page Object Model** | Design pattern for test automation |
| **Playwright** | Cross-browser automation library |
| **Reqnroll** | .NET BDD framework (SpecFlow successor) |
| **ExtentReports** | HTML reporting library |
| **WCAG** | Web Content Accessibility Guidelines |
| **NHS** | National Health Service |
| **GDS** | Government Digital Service |
| **Xray** | Test management tool for Jira |

### Appendix D: Keyboard Shortcuts

| Action | Windows/Linux | macOS |
|--------|---------------|-------|
| Run All Tests | `dotnet test` | `dotnet test` |
| Run Single Test | `dotnet test --filter "Name=TestName"` | `dotnet test --filter "Name=TestName"` |
| Build Project | `dotnet build` | `dotnet build` |
| Clean Project | `dotnet clean` | `dotnet clean` |
| Restore Packages | `dotnet restore` | `dotnet restore` |

---

## ?? Quick Start Checklist

- [ ] **.NET 8 SDK installed**
- [ ] **Repository cloned**
- [ ] **NuGet packages restored** (`dotnet restore`)
- [ ] **Project built** (`dotnet build`)
- [ ] **Playwright browsers installed** (`pwsh bin/Debug/net8.0/playwright.ps1 install`)
- [ ] **Configuration reviewed** (`appsettings.json`)
- [ ] **Test execution verified** (`dotnet test`)
- [ ] **Reports generated** (check `TestResults/`)
- [ ] **Documentation read** (this README)

---

## ?? Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 3.0.0 | January 2025 | Sairam Bachu | Complete framework with .NET 8, Reqnroll 2.2.0, NHS compliance |
| 2.0.0 | December 2024 | Sairam Bachu | Migration to Reqnroll from SpecFlow |
| 1.0.0 | November 2024 | Sairam Bachu | Initial framework with SpecFlow |

---

## ?? Acknowledgements

**Development Team:**
- Sairam Bachu - Framework Architecture & Development
- Northumbria Digital Team - Requirements & Collaboration

**Special Thanks:**
- NHS Digital - Service Standard Guidance
- UK GDS - Digital Service Standard
- Playwright Team - Excellent automation framework
- Reqnroll Community - BDD framework support

---

<div align="center">

**Northumbria Healthcare NHS Foundation Trust**  
*Delivering Quality Healthcare Through Quality Software*

[![NHS](https://img.shields.io/badge/NHS-Foundation_Trust-005eb8?style=for-the-badge)](https://www.northumbria.nhs.uk/)
[![UK GDS](https://img.shields.io/badge/UK_GDS-Compliant-0b0c0c?style=for-the-badge)](https://www.gov.uk/service-manual)
[![WCAG 2.1](https://img.shields.io/badge/WCAG-2.1_AA-blue?style=for-the-badge)](https://www.w3.org/WAI/WCAG21/quickref/)

---

**For support, contact: test-automation@northumbria-healthcare.nhs.uk**

</div>
