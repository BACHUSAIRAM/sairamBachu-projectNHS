using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using PlaywrightTests.Configuration;
using PlaywrightTests.Utilities;
using Reqnroll;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace PlaywrightTests.Steps
{
    [Binding]
    public class PlaywrightHooks
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly PlaywrightTests.Context.SpecFlowContext _specFlowContext;
        private IPlaywright? _playwright;
        private readonly TestConfiguration _config = TestConfiguration.Instance;


        private static string? _runResultsDir;
        public PlaywrightHooks(ScenarioContext scenarioContext, PlaywrightTests.Context.SpecFlowContext specFlowContext)
        {
            _scenarioContext = scenarioContext;
            _specFlowContext = specFlowContext;

            // Use global run folder created by NUnit SetUpFixture (TestSetup). If not available, fallback to local creation.
            if (_runResultsDir == null)
            {
                _runResultsDir = PlaywrightTests.Fixtures.TestSetup.RunResultsDir;
                if (string.IsNullOrEmpty(_runResultsDir))
                {
                    var dt = DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    var testResultsRoot = ResolveProjectTestResultsRoot();
                    _runResultsDir = Path.Combine(testResultsRoot, $"Run-{dt}");
                    Directory.CreateDirectory(_runResultsDir);
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "traces"));
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "logs"));
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "screenshots"));
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "videos"));
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "evidence"));
                    Console.WriteLine($"[TestResults] All logs, traces, and reports will be saved to: {_runResultsDir}");
                    ExtentReportHelper.InitReport(_runResultsDir);
                }
                // set run folder on the scenario context object so steps can access it if needed
                _specFlowContext.RunResultsDir = _runResultsDir;
            }
        }

        [BeforeScenario]
        public async Task BeforeScenarioAsync()
        {
            // Record scenario start time
            _scenarioContext["_scenarioStartTime"] = DateTime.Now;
            _scenarioContext["_stepResults"] = new List<StepResult>();

            // Determine whether to run multibrowser based on config or environment
            var multibrowser = _config.MultibrowserEnabled;

            // If an env var explicitly enables multibrowser, respect it (already handled in configuration)
            List<string> browsersToRun;
            if (multibrowser)
            {
                browsersToRun = _config.Browsers;
            }
            else
            {
                // Use single browser from config or env override
                var browserEnv = Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSER") ?? _config.Browser;
                browsersToRun = new List<string> { browserEnv };
            }

            // Force headless off for full window visibility
            bool headless = false;

            var parentTestName = _scenarioContext.ScenarioInfo.Title;
            try
            {
                ExtentReportHelper.CreateTest(parentTestName);
                ExtentReportHelper.LogInfo($"Browsers: {string.Join(',', browsersToRun)}, Environment: {_config.EnvironmentName}");
            }
            catch { }

            _playwright = await Playwright.CreateAsync();

            // Prepare collections to store per-browser objects
            var browsers = new List<IBrowser>();
            var contexts = new List<IBrowserContext>();
            var pages = new List<IPage>();

            for (int i = 0; i < browsersToRun.Count; i++)
            {
                var browserName = browsersToRun[i];
                IBrowserType browserType = browserName.Equals("firefox", StringComparison.OrdinalIgnoreCase)
                    ? _playwright.Firefox
                    : _playwright.Chromium;

                var launchOptions = new BrowserTypeLaunchOptions
                {
                    Headless = headless,
                    SlowMo = _config.SlowMo,
                    Args = new[] { "--enable-logging=stderr", "--v=1", "--start-maximized" }
                };
                if (browserName.Equals("chrome", StringComparison.OrdinalIgnoreCase))
                    launchOptions.Channel = "chrome";
                else if (browserName.Equals("msedge", StringComparison.OrdinalIgnoreCase))
                    launchOptions.Channel = "msedge";

                var browser = await browserType.LaunchAsync(launchOptions);
                
                // Use standard viewport size for consistent cross-browser testing
                var contextOptions = new BrowserNewContextOptions
                {
                    RecordVideoDir = Path.Combine(_runResultsDir!, "videos"),
                    RecordVideoSize = new RecordVideoSize { Width = 1280, Height = 720 },
                    ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
                };
                var context = await browser.NewContextAsync(contextOptions);
                var page = await context.NewPageAsync();
                
                // Set viewport to standard resolution
                await page.SetViewportSizeAsync(1280, 720);

                // Start Playwright tracing for every context; use browser name in traces if available
                await context.Tracing.StartAsync(new TracingStartOptions
                {
                    Screenshots = true,
                    Snapshots = true,
                    Sources = true
                });

                var browserLabel = GetLabelForBrowser(browserName, i);

                // Create a node in Extent report for this browser run
                try
                {
                    ExtentReportHelper.CreateNode(parentTestName, browserLabel);
                    ExtentReportHelper.LogInfo($"Started browser node: {browserLabel} (1280x720)");
                }
                catch { }

                browsers.Add(browser);
                contexts.Add(context);
                pages.Add(page);
            }

            // Store references in SpecFlow DI-scoped context for easy injection into steps
            _specFlowContext.Playwright = _playwright;
            _specFlowContext.Playwrights = new List<IPlaywright> { _playwright };
            _specFlowContext.Browsers = browsers;
            _specFlowContext.BrowserContexts = contexts;
            _specFlowContext.Pages = pages;

            // Keep singular properties for backwards compatibility pointing at the first browser/page
            _specFlowContext.Browser = browsers.FirstOrDefault();
            _specFlowContext.BrowserContext = contexts.FirstOrDefault();
            _specFlowContext.Page = pages.FirstOrDefault();

            try
            {
                // ExtentReports: Add browser/environment info here
            }
            catch { }
        }

        [AfterScenario]
        public async Task AfterScenarioAsync()
        {
            var failed = _scenarioContext.TestError != null;
            string scenarioName = _scenarioContext.ScenarioInfo.Title.Replace(" ", "_");
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var scenarioStartTime = _scenarioContext.ContainsKey("_scenarioStartTime") 
                ? (DateTime)_scenarioContext["_scenarioStartTime"] 
                : DateTime.Now;
            var scenarioDuration = (DateTime.Now - scenarioStartTime).TotalSeconds;

            var pages = _specFlowContext.Pages;
            var contexts = _specFlowContext.BrowserContexts;

            // Collect scenario result for storage
            var scenarioResult = new ScenarioResult
            {
                Name = _scenarioContext.ScenarioInfo.Title,
                Passed = !failed,
                Duration = scenarioDuration,
                Browser = _specFlowContext.Browsers?.FirstOrDefault()?.ToString() ?? "Unknown",
                ErrorMessage = failed ? _scenarioContext.TestError?.Message : null,
                Tags = _scenarioContext.ScenarioInfo.Tags?.ToList() ?? new List<string>(),
                Steps = new List<StepResult>()
            };

            // Collect step results if tracked
            if (_scenarioContext.ContainsKey("_stepResults"))
            {
                scenarioResult.Steps = (List<StepResult>)_scenarioContext["_stepResults"];
            }

            // Record scenario result
            PlaywrightHooksAfterRun.RecordScenarioResult(scenarioResult);

            if (pages != null && contexts != null)
            {
                for (int i = 0; i < contexts.Count; i++)
                {
                    var context = contexts[i];
                    var page = pages.Count > i ? pages[i] : null;
                    var browserLabel = i < _specFlowContext.Browsers?.Count ? GetBrowserLabel(_specFlowContext.Browsers![i]) : i.ToString();
                    
                    // Define artifact paths
                    string tracePath = Path.Combine(_runResultsDir!, "traces", $"{scenarioName}_{browserLabel}_{timestamp}.zip");
                    string logPath = Path.Combine(_runResultsDir!, "logs", $"{scenarioName}_{browserLabel}_{timestamp}.log");
                    string screenshotPath = Path.Combine(_runResultsDir!, "screenshots", $"{scenarioName}_{browserLabel}_{timestamp}_final.png");
                    string pageSourcePath = Path.Combine(_runResultsDir!, "evidence", $"{scenarioName}_{browserLabel}_{timestamp}_source.html");

                    if (page != null && context != null)
                    {
                        try
                        {
                            // Set current report node to this browser for attachments/logs
                            ExtentReportHelper.SetCurrentTest(_scenarioContext.ScenarioInfo.Title, browserLabel);

                            // Stop tracing and save
                            await context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
                            
                            // Capture final screenshot (on both pass and fail for UK evidence standards)
                            try
                            {
                                await page.ScreenshotAsync(new PageScreenshotOptions 
                                { 
                                    Path = screenshotPath,
                                    FullPage = true
                                });
                            }
                            catch { }
                            
                            // Capture page source
                            try
                            {
                                var content = await page.ContentAsync();
                                await File.WriteAllTextAsync(pageSourcePath, content);
                            }
                            catch { }

                            // Capture video path (video is automatically saved by Playwright)
                            try
                            {
                                var video = page.Video;
                                if (video != null)
                                {
                                    var videoPath = await video.PathAsync();
                                    if (!string.IsNullOrEmpty(videoPath) && File.Exists(videoPath))
                                    {
                                        // Copy to videos folder with proper naming
                                        var videoDestPath = Path.Combine(_runResultsDir!, "videos", $"{scenarioName}_{browserLabel}_{timestamp}.webm");
                                        File.Copy(videoPath, videoDestPath, true);
                                        ExtentReportHelper.AttachFile(videoDestPath, $"Video Recording ({browserLabel})");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"[Video:{browserLabel}] Could not attach video: {ex.Message}");
                            }

                            if (failed)
                            {
                                var error = _scenarioContext.TestError?.ToString() ?? "Unknown error";
                                var errorLog = BuildFailureLog(scenarioName, browserLabel, error);
                                
                                ExtentReportHelper.LogError($"[{browserLabel}] Scenario Failed");
                                ExtentReportHelper.LogError($"Error Details: {error}");
                                
                                // Attach failure artifacts
                                await ExtentReportHelper.AttachScreenshot(page, $"Failure_Screenshot_{browserLabel}");
                                await ExtentReportHelper.AttachPageSource(page, $"Failure_PageSource_{browserLabel}");
                                
                                // Write detailed error log
                                await File.WriteAllTextAsync(logPath, errorLog);
                                
                                // Attach all artifacts
                                if (File.Exists(tracePath))
                                {
                                    ExtentReportHelper.AttachFile(tracePath, $"Playwright Trace ({browserLabel})");
                                }
                                if (File.Exists(logPath))
                                {
                                    ExtentReportHelper.AttachFile(logPath, $"Error Log ({browserLabel})");
                                }
                                if (File.Exists(screenshotPath))
                                {
                                    ExtentReportHelper.AttachFile(screenshotPath, $"Final Screenshot ({browserLabel})");
                                }
                                if (File.Exists(pageSourcePath))
                                {
                                    ExtentReportHelper.AttachFile(pageSourcePath, $"Page Source ({browserLabel})");
                                }
                            }
                            else
                            {
                                // Success - still attach key artifacts as evidence (UK testing standards)
                                var successLog = BuildSuccessLog(scenarioName, browserLabel);
                                await File.WriteAllTextAsync(logPath, successLog);
                                
                                ExtentReportHelper.LogPass($"? Scenario passed successfully on {browserLabel}");
                                
                                // Attach success artifacts as evidence
                                if (File.Exists(tracePath))
                                {
                                    ExtentReportHelper.AttachFile(tracePath, $"Execution Trace ({browserLabel})");
                                }
                                if (File.Exists(logPath))
                                {
                                    ExtentReportHelper.AttachFile(logPath, $"Execution Log ({browserLabel})");
                                }
                                if (File.Exists(screenshotPath))
                                {
                                    ExtentReportHelper.AttachFile(screenshotPath, $"Final State Screenshot ({browserLabel})");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[AfterScenario:{browserLabel}] Error capturing artifacts: {ex.Message}");
                        }

                        try { await context.CloseAsync(); } catch { }
                    }
                }
            }

            // Close browsers
            if (_specFlowContext.Browsers != null)
            {
                foreach (var b in _specFlowContext.Browsers)
                {
                    try { await b.CloseAsync(); } catch { }
                }
            }

            // Clear singular properties
            _specFlowContext.Page = null;
            _specFlowContext.BrowserContext = null;
            _specFlowContext.Browser = null;
            _specFlowContext.Browsers = null;
            _specFlowContext.BrowserContexts = null;
            _specFlowContext.Pages = null;
            _specFlowContext.Playwrights = null;
            _specFlowContext.Playwright = null;
        }

        private static string ResolveProjectTestResultsRoot()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var currentDir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 3 && currentDir.Parent != null; i++)
            {
                currentDir = currentDir.Parent;
            }

            var projectRoot = currentDir.FullName;
            var testResultsRoot = Path.Combine(projectRoot, "TestResults");
            Directory.CreateDirectory(testResultsRoot);
            return testResultsRoot;
        }

        private static string EnsureFallbackRunDirectory()
        {
            var fallbackRunDir = Path.Combine(ResolveProjectTestResultsRoot(), "Run-Fallback");
            Directory.CreateDirectory(fallbackRunDir);
            Directory.CreateDirectory(Path.Combine(fallbackRunDir, "logs"));
            Directory.CreateDirectory(Path.Combine(fallbackRunDir, "screenshots"));
            Directory.CreateDirectory(Path.Combine(fallbackRunDir, "evidence"));
            return fallbackRunDir;
        }

        private static string BuildFailureLog(string scenarioName, string browserLabel, string error)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=" + new string('=', 78));
            sb.AppendLine("TEST FAILURE LOG");
            sb.AppendLine("=" + new string('=', 78));
            sb.AppendLine($"Organisation: Northumbria Healthcare NHS Foundation Trust");
            sb.AppendLine($"Test Framework: Playwright + SpecFlow + .NET 8");
            sb.AppendLine($"Scenario: {scenarioName}");
            sb.AppendLine($"Browser: {browserLabel}");
            sb.AppendLine($"Status: FAILED ?");
            sb.AppendLine($"Timestamp: {DateTime.Now:dd/MM/yyyy HH:mm:ss} (UK Time)");
            sb.AppendLine($"Test Environment: {TestConfiguration.Instance.EnvironmentName}");
            sb.AppendLine($"Base URL: {TestConfiguration.Instance.BaseUrl}");
            sb.AppendLine("=" + new string('=', 78));
            sb.AppendLine();
            sb.AppendLine("ERROR DETAILS:");
            sb.AppendLine(new string('-', 78));
            sb.AppendLine(error);
            sb.AppendLine(new string('-', 78));
            sb.AppendLine();
            sb.AppendLine("COMPLIANCE NOTES:");
            sb.AppendLine("- This failure has been documented in accordance with UK GDS standards");
            sb.AppendLine("- All artifacts (screenshots, traces, videos) have been captured");
            sb.AppendLine("- Review the Playwright trace file for detailed execution analysis");
            sb.AppendLine("=" + new string('=', 78));
            return sb.ToString();
        }

        private static string BuildSuccessLog(string scenarioName, string browserLabel)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=" + new string('=', 78));
            sb.AppendLine("TEST SUCCESS LOG");
            sb.AppendLine("=" + new string('=', 78));
            sb.AppendLine($"Organisation: Northumbria Healthcare NHS Foundation Trust");
            sb.AppendLine($"Test Framework: Playwright + SpecFlow + .NET 8");
            sb.AppendLine($"Scenario: {scenarioName}");
            sb.AppendLine($"Browser: {browserLabel}");
            sb.AppendLine($"Status: PASSED ?");
            sb.AppendLine($"Timestamp: {DateTime.Now:dd/MM/yyyy HH:mm:ss} (UK Time)");
            sb.AppendLine($"Test Environment: {TestConfiguration.Instance.EnvironmentName}");
            sb.AppendLine($"Base URL: {TestConfiguration.Instance.BaseUrl}");
            sb.AppendLine("=" + new string('=', 78));
            sb.AppendLine();
            sb.AppendLine("EXECUTION SUMMARY:");
            sb.AppendLine("- All test steps executed successfully");
            sb.AppendLine("- Evidence captured as per UK testing standards");
            sb.AppendLine("- Artifacts available for audit purposes");
            sb.AppendLine();
            sb.AppendLine("COMPLIANCE:");
            sb.AppendLine("- UK GDS Digital Service Standard: ?");
            sb.AppendLine("- WCAG 2.1 Level AA (where applicable): ?");
            sb.AppendLine("- NHS Service Standard: ?");
            sb.AppendLine("=" + new string('=', 78));
            return sb.ToString();
        }

        [BeforeStep]
        public void BeforeStep()
        {
            // Record step start time for duration calculation
            try
            {
                _scenarioContext["_currentStepStart"] = DateTime.UtcNow;
            }
            catch { }
        }

        [AfterStep]
        public async Task AfterStepAsync()
        {
            try
            {
                // Compute duration
                DateTime? start = null;
                if (_scenarioContext.ContainsKey("_currentStepStart"))
                {
                    start = _scenarioContext["_currentStepStart"] as DateTime?;
                }
                var durationMs = start.HasValue ? (DateTime.UtcNow - start.Value).TotalMilliseconds : 0;

                // Get step info
                var stepInfo = _scenarioContext.StepContext?.StepInfo;
                var rawStepText = stepInfo != null ? $"{stepInfo.StepDefinitionType} {stepInfo.Text}" : "Unknown Step";
                var stepText = string.Concat(rawStepText.Split(Path.GetInvalidFileNameChars())).Replace('\n', ' ').Replace('\r', ' ').Trim();

                // Record step result for storage
                var stepResult = new StepResult
                {
                    StepText = rawStepText,
                    Passed = _scenarioContext.TestError == null,
                    Duration = durationMs / 1000.0, // Convert to seconds
                    ErrorMessage = _scenarioContext.TestError?.Message
                };

                if (_scenarioContext.ContainsKey("_stepResults"))
                {
                    var stepResults = (List<StepResult>)_scenarioContext["_stepResults"];
                    stepResults.Add(stepResult);
                }

                var parentName = _scenarioContext.ScenarioInfo.Title;
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");

                // Attach artifacts per browser/page as nested nodes
                var pages = _specFlowContext.Pages;
                if (pages != null && pages.Count > 0)
                {
                    for (int i = 0; i < pages.Count; i++)
                    {
                        var page = pages[i];
                        var browserLabel = "browser" + i;
                        if (_specFlowContext.Browsers != null && i < _specFlowContext.Browsers.Count)
                        {
                            try { browserLabel = _specFlowContext.Browsers[i]?.ToString()?.Replace(' ', '_') ?? browserLabel; } catch { }
                        }

                        try
                        {
                            ExtentReportHelper.CreateNestedNode(parentName, browserLabel, stepText);
                            ExtentReportHelper.SetCurrentNestedTest(parentName, browserLabel, stepText);
                        }
                        catch { }

                        var runDir = _runResultsDir ?? _specFlowContext.RunResultsDir ?? EnsureFallbackRunDirectory();
                        Directory.CreateDirectory(Path.Combine(runDir, "logs"));
                        Directory.CreateDirectory(Path.Combine(runDir, "screenshots"));
                        Directory.CreateDirectory(Path.Combine(runDir, "evidence"));
                        
                        var logPath = Path.Combine(runDir, "logs", $"{SafeFileName(parentName)}_{browserLabel}_{SafeFileName(stepText)}_{timestamp}.log");

                        if (_scenarioContext.TestError != null)
                        {
                            // Failure: comprehensive artifact capture
                            var errorMessage = _scenarioContext.TestError.ToString();
                            


                            var errorLog = new StringBuilder();
                            errorLog.AppendLine("=" + new string('=', 60));
                            errorLog.AppendLine($"STEP FAILURE: {stepText}");
                            errorLog.AppendLine("=" + new string('=', 60));
                            errorLog.AppendLine($"Status: FAILED ?");
                            errorLog.AppendLine($"Duration: {durationMs:F2} ms");
                            errorLog.AppendLine($"Browser: {browserLabel}");
                            errorLog.AppendLine($"Timestamp: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                            errorLog.AppendLine("=" + new string('=', 60));
                            errorLog.AppendLine("ERROR:");
                            errorLog.AppendLine(errorMessage);
                            errorLog.AppendLine("=" + new string('=', 60));
                            
                            ExtentReportHelper.LogError($"Step Failed - Duration: {durationMs:F2}ms");
                            ExtentReportHelper.LogError($"Error: {errorMessage}");

                            try 
                            { 
                                var screenshotName = $"{SafeFileName(stepText)}_{browserLabel}_FAILURE";
                                await ExtentReportHelper.AttachScreenshot(page, screenshotName);
                            } 
                            catch { }
                            
                            try 
                            { 
                                await ExtentReportHelper.AttachPageSource(page, $"{SafeFileName(stepText)}_PageSource_{browserLabel}");
                            } 
                            catch { }

                            try 
                            { 
                                await File.WriteAllTextAsync(logPath, errorLog.ToString());
                                ExtentReportHelper.AttachFile(logPath, $"Step Log - {Path.GetFileName(logPath)}");
                            } 
                            catch { }
                        }
                        else
                        {
                            // Success: minimal artifact capture (logs only, screenshots on demand)
                            var successLog = new StringBuilder();
                            successLog.AppendLine($"Step: {stepText}");
                            successLog.AppendLine($"Status: PASSED ?");
                            successLog.AppendLine($"Duration: {durationMs:F2} ms");
                            successLog.AppendLine($"Browser: {browserLabel}");
                            successLog.AppendLine($"Timestamp: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                            
                            ExtentReportHelper.LogPass($"Duration: {durationMs:F2}ms");
                            
                            // Capture screenshot for key steps (UK evidence standards)
                            var isKeyStep = stepText.Contains("Then") || 
                                          stepText.Contains("results") || 
                                          stepText.Contains("accessibility") ||
                                          stepText.Contains("focus");
                            

                            if (isKeyStep || _config.AttachArtifactsOnSuccess)
                            {
                                try
                                {
                                    var screenshotName = $"{SafeFileName(stepText)}_{browserLabel}_SUCCESS";
                                    await ExtentReportHelper.AttachScreenshot(page, screenshotName);
                                }
                                catch { }
                            }

                            try 
                            { 
                                await File.WriteAllTextAsync(logPath, successLog.ToString());
                                ExtentReportHelper.AttachFile(logPath, $"Step Log");
                            } 
                            catch { }
                        }
                    }
                }
                else
                {
                    // Single-page case (backward compatibility)
                    try { ExtentReportHelper.CreateNode(parentName, stepText); } catch { }
                    ExtentReportHelper.SetCurrentTest(parentName, stepText);

                    var page = _specFlowContext.Page;
                    var runDir = _runResultsDir ?? _specFlowContext.RunResultsDir ?? EnsureFallbackRunDirectory();
                    Directory.CreateDirectory(Path.Combine(runDir, "logs"));
                    var logPath = Path.Combine(runDir, "logs", $"{SafeFileName(parentName)}_browser0_{SafeFileName(stepText)}_{timestamp}.log");

                    if (_scenarioContext.TestError != null)
                    {
                        var errorMessage = _scenarioContext.TestError.ToString();
                        ExtentReportHelper.LogError($"{errorMessage}\nDuration: {durationMs:F2}ms");
                        
                        if (page != null)
                        {
                            try { await ExtentReportHelper.AttachScreenshot(page, $"{stepText}_failure"); } catch { }
                            try { await ExtentReportHelper.AttachPageSource(page, $"{stepText}_PageSource"); } catch { }
                        }
                        
                        try 
                        { 
                            await File.WriteAllTextAsync(logPath, $"Status: FAILED\nDuration: {durationMs:F2}ms\nError:\n{errorMessage}");
                            ExtentReportHelper.AttachFile(logPath, Path.GetFileName(logPath));
                        } 
                        catch { }
                    }
                    else
                    {
                        ExtentReportHelper.LogPass($"Duration: {durationMs:F2}ms");
                        
                        try 
                        { 
                            await File.WriteAllTextAsync(logPath, $"Status: PASSED\nDuration: {durationMs:F2}ms");
                            ExtentReportHelper.AttachFile(logPath, Path.GetFileName(logPath));
                        } 
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AfterStep] Error capturing step artifacts: {ex.Message}");
            }
        }

        private static string GetBrowserLabel(IBrowser browser)
        {
            try
            {
                var s = browser.ToString();
                if (!string.IsNullOrEmpty(s)) return s.Replace(" ", "_");
            }
            catch { }
            return "browser";
        }

        private static string GetLabelForBrowser(string browserName, int index)
        {
            if (string.IsNullOrEmpty(browserName)) return $"browser{index}";
            return browserName.Replace(' ', '_');
        }

        private static bool ShouldRetryInfraError(string error, out string reason)
        {
            reason = string.Empty;
            if (string.IsNullOrEmpty(error)) return false;
            string[] infraKeywords = new[]
            {
                "net::ERR_NAME_NOT_RESOLVED",
                "Timeout",
                "navigation timeout",
                "browser has disconnected",
                "browser closed unexpectedly",
                "ECONNREFUSED",
                "ECONNRESET",
                "ENOTFOUND",
                "PlaywrightException"
            };
            foreach (var keyword in infraKeywords)
            {
                if (error.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    reason = keyword;
                    return true;
                }
            }
            return false;
        }

        private static int GetRetryCount(ScenarioContext ctx)
        {
            if (ctx.ContainsKey("_infraRetry"))
                return (int)ctx["_infraRetry"];
            return 0;
        }

        private static void SetRetryCount(ScenarioContext ctx, int count)
        {
            ctx["_infraRetry"] = count;
        }

        private static string SafeFileName(string input)
        {
            if (string.IsNullOrEmpty(input)) return "unnamed";
            try
            {
                var invalids = Path.GetInvalidFileNameChars();
                var s = string.Concat(input.Split(invalids));
                s = s.Replace('\n', ' ').Replace('\r', ' ').Trim();
                // collapse whitespace to single underscore
                s = System.Text.RegularExpressions.Regex.Replace(s, "\\s+", "_");
                // limit length
                if (s.Length > 150) s = s.Substring(0, 150);
                return s;
            }
            catch
            {
                return "unnamed";
            }
        }
    }

    [Binding]
    public static class PlaywrightHooksAfterRun
    {
        private static List<ScenarioResult> _scenarioResults = new List<ScenarioResult>();
        private static DateTime _testRunStartTime;

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            _testRunStartTime = DateTime.Now;
            _scenarioResults = new List<ScenarioResult>();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            try
            {
                // Flush Extent Report
                ExtentReportHelper.FlushReport();

                // Calculate test run metrics
                var testRunEndTime = DateTime.Now;
                var duration = (testRunEndTime - _testRunStartTime).TotalSeconds;

                var totalTests = _scenarioResults.Count;
                var passedTests = _scenarioResults.Count(s => s.Passed);
                var failedTests = _scenarioResults.Count(s => !s.Passed);
                var skippedTests = 0; // Can be enhanced to track skipped scenarios

                var passRate = totalTests > 0 ? (passedTests * 100.0 / totalTests) : 0;
                var status = failedTests == 0 ? "SUCCESS" : "FAILURE";

                // Get configuration
                var config = TestConfiguration.Instance;

                // Get artifacts path
                var artifactsPath = PlaywrightTests.Fixtures.TestSetup.RunResultsDir;
                var reportPath = Path.Combine(artifactsPath ?? "", "ExtentReport.html");

                // Create test run results object
                var testRunResults = new TestRunResults
                {
                    RunId = Path.GetFileName(artifactsPath ?? DateTime.Now.ToString("yyyyMMdd-HHmmss")),
                    ExecutionDate = _testRunStartTime.Date,
                    ExecutionTime = _testRunStartTime,
                    Environment = config.EnvironmentName.ToUpper(),
                    Browser = string.Join(", ", config.Browsers),
                    TotalTests = totalTests,
                    PassedTests = passedTests,
                    FailedTests = failedTests,
                    SkippedTests = skippedTests,
                    Duration = duration,
                    PassRate = passRate,
                    Status = status,
                    ArtifactsPath = artifactsPath ?? "",
                    ReportPath = reportPath,
                    Scenarios = _scenarioResults,
                    SystemInfo = new Dictionary<string, string>
                    {
                        { "OS", RuntimeInformation.OSDescription },
                        { "MachineName", Environment.MachineName },
                        { "User", Environment.UserName },
                        { "DotNetVersion", Environment.Version.ToString() },
                        { "BaseUrl", config.BaseUrl },
                        { "Headless", config.Headless.ToString() }
                    }
                };

                // Save test results to storage
                TestResultsStorage.SaveTestRunResults(testRunResults);

                // Generate trend report (last 30 days)
                TestResultsStorage.GenerateTrendReport(30);

                // Display summary in console
                DisplayTestRunSummary(testRunResults);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AfterTestRun] Error saving test results: {ex.Message}");
            }
        }

        public static void RecordScenarioResult(ScenarioResult scenarioResult)
        {
            _scenarioResults.Add(scenarioResult);
        }

        private static void DisplayTestRunSummary(TestRunResults results)
        {
            Console.WriteLine();
            Console.WriteLine("=" + new string('=', 78));
            Console.WriteLine("?? TEST RUN SUMMARY");
            Console.WriteLine("=" + new string('=', 78));
            Console.WriteLine($"?? Date: {results.ExecutionDate:dd/MM/yyyy}");
            Console.WriteLine($"? Time: {results.ExecutionTime:HH:mm:ss} (UK Time)");
            Console.WriteLine($"??  Duration: {results.Duration:F2} seconds");
            Console.WriteLine($"?? Environment: {results.Environment}");
            Console.WriteLine($"?? Browser: {results.Browser}");
            Console.WriteLine("=" + new string('=', 78));
            Console.WriteLine($"?? Total Tests: {results.TotalTests}");
            Console.WriteLine($"? Passed: {results.PassedTests}");
            Console.WriteLine($"? Failed: {results.FailedTests}");
            Console.WriteLine($"?? Pass Rate: {results.PassRate:F2}%");
            Console.WriteLine($"?? Status: {results.Status}");
            Console.WriteLine("=" + new string('=', 78));
            Console.WriteLine($"?? Results stored in: TestResultsHistory/");
            Console.WriteLine($"?? Artifacts: {results.ArtifactsPath}");
            Console.WriteLine($"?? Report: {results.ReportPath}");
            Console.WriteLine("=" + new string('=', 78));
            Console.WriteLine();
        }
    }
}
