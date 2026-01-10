using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using PlaywrightTests.Configuration;
using PlaywrightTests.Utilities;
using TechTalk.SpecFlow;
using System.IO;
using System.Collections.Generic;
using System.Linq;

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
                    _runResultsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"TestResults/Run-{dt}");
                    Directory.CreateDirectory(_runResultsDir);
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "traces"));
                    Directory.CreateDirectory(Path.Combine(_runResultsDir, "logs"));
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

            // Force headless off for debugging as requested
            bool headless = false;

            try
            {
                ExtentReportHelper.CreateTest(_scenarioContext.ScenarioInfo.Title);
                ExtentReportHelper.LogInfo($"Browsers: {string.Join(',', browsersToRun)}, Environment: {_config.EnvironmentName}");
            }
            catch { }

            _playwright = await Playwright.CreateAsync();

            // Prepare collections to store per-browser objects
            var browsers = new List<IBrowser>();
            var contexts = new List<IBrowserContext>();
            var pages = new List<IPage>();

            foreach (var browserName in browsersToRun)
            {
                IBrowserType browserType = browserName.Equals("firefox", StringComparison.OrdinalIgnoreCase)
                    ? _playwright.Firefox
                    : _playwright.Chromium;

                var launchOptions = new BrowserTypeLaunchOptions
                {
                    Headless = headless,
                    SlowMo = _config.SlowMo,
                    Args = new[] { "--enable-logging=stderr", "--v=1" }
                };
                if (browserName.Equals("chrome", StringComparison.OrdinalIgnoreCase))
                    launchOptions.Channel = "chrome";
                else if (browserName.Equals("msedge", StringComparison.OrdinalIgnoreCase))
                    launchOptions.Channel = "msedge";

                var browser = await browserType.LaunchAsync(launchOptions);
                var contextOptions = new BrowserNewContextOptions
                {
                    RecordVideoDir = Path.Combine(_runResultsDir!, "videos"),
                    RecordVideoSize = new RecordVideoSize { Width = 1280, Height = 720 },
                    ViewportSize = new ViewportSize { Width = 1280, Height = 800 }
                };
                var context = await browser.NewContextAsync(contextOptions);
                var page = await context.NewPageAsync();

                // Start Playwright tracing for every context; use browser name in traces if available
                await context.Tracing.StartAsync(new TracingStartOptions
                {
                    Screenshots = true,
                    Snapshots = true,
                    Sources = true
                });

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

            var pages = _specFlowContext.Pages;
            var contexts = _specFlowContext.BrowserContexts;

            if (pages != null && contexts != null)
            {
                for (int i = 0; i < contexts.Count; i++)
                {
                    var context = contexts[i];
                    var page = pages.Count > i ? pages[i] : null;
                    var browserLabel = i < _specFlowContext.Browsers?.Count ? GetBrowserLabel(_specFlowContext.Browsers![i]) : i.ToString();
                    string tracePath = Path.Combine(_runResultsDir!, "traces", $"{scenarioName}_{browserLabel}.zip");
                    string logPath = Path.Combine(_runResultsDir!, "logs", $"{scenarioName}_{browserLabel}.log");

                    if (page != null && context != null)
                    {
                        try
                        {
                            // Save trace for each context
                            await context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
                            if (failed)
                            {
                                var error = _scenarioContext.TestError?.ToString() ?? "Unknown error";
                                ExtentReportHelper.LogError($"[{browserLabel}] {error}");
                                await ExtentReportHelper.AttachScreenshot(page, $"Final_Page_Screenshot_{browserLabel}");
                                await ExtentReportHelper.AttachPageSource(page, $"PageSource_{browserLabel}");
                                await File.WriteAllTextAsync(logPath, error);
                                if (File.Exists(tracePath))
                                {
                                    ExtentReportHelper.AttachFile(tracePath, $"Playwright Trace ({browserLabel})");
                                }
                                if (File.Exists(logPath))
                                {
                                    ExtentReportHelper.AttachFile(logPath, $"Error Log ({browserLabel})");
                                }
                            }
                        }
                        catch { }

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

        private static string GetBrowserLabel(IBrowser browser)
        {
            // Try to infer a browser label from the Browser.ToString() or other properties; fallback to index-based label
            try
            {
                var s = browser.ToString();
                if (!string.IsNullOrEmpty(s)) return s.Replace(" ", "_");
            }
            catch { }
            return "browser";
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
    }

    [Binding]
    public static class PlaywrightHooksAfterRun
    {
        [AfterTestRun]
        public static void AfterTestRun()
        {
            ExtentReportHelper.FlushReport();
        }
    }
}
