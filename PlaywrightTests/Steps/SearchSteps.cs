using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightTests.Configuration;
using TechTalk.SpecFlow;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace PlaywrightTests.Steps
{
    [Binding]
    public class SearchSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly PlaywrightTests.Context.SpecFlowContext _specFlowContext;
        private readonly TestConfiguration _config = TestConfiguration.Instance;

        public SearchSteps(ScenarioContext scenarioContext, PlaywrightTests.Context.SpecFlowContext specFlowContext)
        {
            _scenarioContext = scenarioContext;
            _specFlowContext = specFlowContext;
        }

        // Helper: get pages and labels to run against
        private List<(IPage page, string label, int index)> GetTargets()
        {
            var targets = new List<(IPage, string, int)>();
            if (_specFlowContext.Pages != null && _specFlowContext.Pages.Count > 0)
            {
                for (int i = 0; i < _specFlowContext.Pages.Count; i++)
                {
                    var p = _specFlowContext.Pages[i];
                    var label = "browser" + i;
                    if (_specFlowContext.Browsers != null && i < _specFlowContext.Browsers.Count)
                    {
                        try { label = _specFlowContext.Browsers[i]?.ToString()?.Replace(' ', '_') ?? label; } catch { }
                    }
                    targets.Add((p, label, i));
                }
            }
            else if (_specFlowContext.Page != null)
            {
                targets.Add((_specFlowContext.Page, "browser0", 0));
            }
            return targets;
        }

        // Helper: execute action on all pages and aggregate failures
        private async Task ExecutePerPageAsync(Func<IPage, string, int, Task> action)
        {
            var targets = GetTargets();
            var errors = new List<string>();
            if (!targets.Any()) Assert.Fail("No pages initialized for this scenario");
            foreach (var (page, label, idx) in targets)
            {
                try
                {
                    await action(page, label, idx);
                }
                catch (Exception ex)
                {
                    errors.Add($"[{label}] {ex.GetType().Name}: {ex.Message}");
                }
            }
            if (errors.Any()) Assert.Fail("One or more browsers failed:\n" + string.Join("\n", errors));
        }

        // Capture full page screenshot after search
        [Then("I capture a full page screenshot")]
        public async Task ThenICaptureFullPageScreenshot()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var runResultsDir = _specFlowContext.RunResultsDir ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestResults");
                var screenshotDir = Path.Combine(runResultsDir, "screenshots");
                Directory.CreateDirectory(screenshotDir);
                var filePath = Path.Combine(screenshotDir, $"FullPage_{label}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                await home.CaptureFullPageScreenshotAsync(filePath);
                Assert.IsTrue(File.Exists(filePath), $"Full page screenshot should be saved at {filePath} ({label})");
                Assert.Greater(new FileInfo(filePath).Length, 0, "Screenshot file should not be empty");
                _scenarioContext[$"FullPageScreenshotPath_{label}"] = filePath;
                Console.WriteLine($"[FullPageScreenshot:{label}] Verified saved to: {filePath}");
            });
        }

        // Capture element screenshot
        [Then("I capture the search input screenshot")]
        public async Task AndICaptureSearchInputScreenshot()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var runResultsDir = _specFlowContext.RunResultsDir ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestResults");
                var screenshotDir = Path.Combine(runResultsDir, "screenshots");
                Directory.CreateDirectory(screenshotDir);
                var filePath = Path.Combine(screenshotDir, $"SearchInput_{label}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                await home.CaptureSearchInputScreenshotAsync(filePath);
                Assert.IsTrue(File.Exists(filePath), $"Element screenshot should be saved at {filePath} ({label})");
                Assert.Greater(new FileInfo(filePath).Length, 0, "Screenshot file should not be empty");
                _scenarioContext[$"ElementScreenshotPath_{label}"] = filePath;
                Console.WriteLine($"[ElementScreenshot:{label}] Verified saved to: {filePath}");
            });
        }

        // Capture snapshot (HTML)
        [Then("I capture a page snapshot")]
        public async Task AndICapturePageSnapshot()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var runResultsDir = _specFlowContext.RunResultsDir ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestResults");
                var snapshotDir = Path.Combine(runResultsDir, "snapshots");
                Directory.CreateDirectory(snapshotDir);
                var filePath = Path.Combine(snapshotDir, $"Snapshot_{label}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                await home.CaptureSnapshotAsync(filePath);
                Assert.IsTrue(File.Exists(filePath), $"Page snapshot should be saved at {filePath} ({label})");
                var content = await File.ReadAllTextAsync(filePath);
                Assert.IsNotEmpty(content, "Snapshot file should contain HTML content");
                Assert.IsTrue(content.Contains("<html", StringComparison.OrdinalIgnoreCase), "Snapshot should contain valid HTML");
                _scenarioContext[$"SnapshotPath_{label}"] = filePath;
                Console.WriteLine($"[Snapshot:{label}] Verified saved to: {filePath}");
            });
        }

        // Capture screenshot to buffer
        [Then("I capture a screenshot buffer")]
        public async Task AndICaptureScreenshotBuffer()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                var buffer = await home.CaptureScreenshotBufferAsync();
                Assert.IsNotNull(buffer, $"Screenshot buffer should not be null ({label})");
                Assert.Greater(buffer.Length, 0, $"Screenshot buffer should contain data ({label})");
                Assert.Greater(buffer.Length, 1000, $"Screenshot buffer should be at least 1KB ({label})");
                _scenarioContext[$"ScreenshotBuffer_{label}"] = buffer;
                Console.WriteLine($"[ScreenshotBuffer:{label}] Verified captured {buffer.Length} bytes");
            });
        }

        // Validate page title
        [Then("the page title should contain \"(.*)\"")]
        public async Task ThenThePageTitleShouldContain(string expectedText)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var title = await page.TitleAsync();
                Assert.IsNotNull(title, $"Page title should not be null ({label})");
                Assert.IsTrue(title.Contains(expectedText, StringComparison.OrdinalIgnoreCase), 
                    $"Page title should contain '{expectedText}' for {label}, but was '{title}'");
                Console.WriteLine($"[PageTitle:{label}] Verified title contains: {expectedText}");
            });
        }

        // Validate page URL
        [Then("the page URL should contain \"(.*)\"")]
        public async Task ThenThePageUrlShouldContain(string expectedUrl)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var currentUrl = page.Url;
                Assert.IsNotNull(currentUrl, $"Page URL should not be null ({label})");
                Assert.IsTrue(currentUrl.Contains(expectedUrl, StringComparison.OrdinalIgnoreCase), 
                    $"Page URL should contain '{expectedUrl}' for {label}, but was '{currentUrl}'");
                Console.WriteLine($"[PageURL:{label}] Verified URL contains: {expectedUrl}");
            });
        }

        // Emulate pan gesture
        [When("I pan the search input by (.*) (.*)")]
        public async Task WhenIPanTheSearchInputBy(int dx, int dy)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                const string searchSelector = "input[type='search'], input[name='s'], input[aria-label*='search'], input.search-field";
                var elementExists = await page.Locator(searchSelector).CountAsync() > 0;
                Assert.IsTrue(elementExists, $"Search input element should exist for pan gesture ({label})");
                await home.PanAsync(searchSelector, dx, dy);
                _scenarioContext[$"PanGestureApplied_{label}"] = true;
                _scenarioContext[$"PanDeltaX_{label}"] = dx;
                _scenarioContext[$"PanDeltaY_{label}"] = dy;
                Console.WriteLine($"[PanGesture:{label}] Verified pan applied: dx={dx}, dy={dy}");
            });
        }

        // Validate pan gesture was applied
        [Then("the pan gesture should have been applied")]
        public void ThenThePanGestureApplied()
        {
            var targets = GetTargets();
            var errors = new List<string>();
            foreach (var (_, label, _) in targets)
            {
                if (!_scenarioContext.ContainsKey($"PanGestureApplied_{label}")) errors.Add($"[{label}] Pan gesture not applied");
                else if (!((bool)_scenarioContext[$"PanGestureApplied_{label}"])) errors.Add($"[{label}] Pan gesture flag false");
            }
            if (errors.Any()) Assert.Fail("Pan gesture verification failed:\n" + string.Join("\n", errors));
        }

        // Emulate pinch gesture
        [When("I pinch the search input")]
        public async Task WhenIPinchTheSearchInput()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                const string searchSelector = "input[type='search'], input[name='s'], input[aria-label*='search'], input.search-field";
                var elementExists = await page.Locator(searchSelector).CountAsync() > 0;
                Assert.IsTrue(elementExists, $"Search input element should exist for pinch gesture ({label})");
                await home.PinchAsync(searchSelector, 1.5);
                _scenarioContext[$"PinchGestureApplied_{label}"] = true;
                _scenarioContext[$"PinchScale_{label}"] = 1.5;
                Console.WriteLine($"[PinchGesture:{label}] Verified pinch applied with scale 1.5");
            });
        }

        // Validate pinch gesture was applied
        [Then("the pinch gesture should have been applied")]
        public void ThenThePinchGestureApplied()
        {
            var targets = GetTargets();
            var errors = new List<string>();
            foreach (var (_, label, _) in targets)
            {
                if (!_scenarioContext.ContainsKey($"PinchGestureApplied_{label}")) errors.Add($"[{label}] Pinch gesture not applied");
                else if (!((bool)_scenarioContext[$"PinchGestureApplied_{label}"])) errors.Add($"[{label}] Pinch gesture flag false");
            }
            if (errors.Any()) Assert.Fail("Pinch gesture verification failed:\n" + string.Join("\n", errors));
        }

        [Given("I am on the Northumbria homepage")]
        public async Task GivenIAmOnTheNorthumbriaHomepage()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var timeout = _config.Timeout;
                await page.GotoAsync(_config.BaseUrl, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle,
                    Timeout = timeout
                });
                Assert.AreEqual(_config.BaseUrl, page.Url, $"Current URL should match the base URL ({label})");
                _scenarioContext[$"HomePage_Loaded_{label}"] = true;
                Console.WriteLine($"[Navigation:{label}] Verified page loaded at: {page.Url}");
            });
        }

        [When("I search for \"(.*)\"")]
        public async Task WhenISearchFor(string term)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                Assert.IsTrue(_scenarioContext.ContainsKey($"HomePage_Loaded_{label}"), $"Home page should be loaded before searching ({label})");
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                await home.SearchAsync(term);
                _scenarioContext[$"SearchTerm_{label}"] = term;
                _scenarioContext[$"Search_Executed_{label}"] = true;
                Console.WriteLine($"[Search:{label}] Verified search executed for term: {term}");
            });
        }

        [Then("results are returned")]
        public async Task ThenResultsAreReturned()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                Assert.IsTrue(_scenarioContext.ContainsKey($"Search_Executed_{label}"), $"Search should be executed before checking results ({label})");
                var results = new PlaywrightTests.PageObjects.SearchResultsPage(page);
                bool hasResults = await results.HasResultsAsync();
                Assert.IsTrue(hasResults, $"No search results were detected on the page ({label}).");
                var searchTerm = _scenarioContext.ContainsKey($"SearchTerm_{label}") ? _scenarioContext[$"SearchTerm_{label}"].ToString() : "unknown";
                _scenarioContext[$"Results_Verified_{label}"] = true;
                Console.WriteLine($"[Results:{label}] Verified results are present for search term: {searchTerm}");
            });
        }
    }
}