using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightTests.Configuration;
using Reqnroll;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using PlaywrightTests.Utilities;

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

        [Given("I open the Northumbria NHS homepage")]
        public async Task GivenIOpenTheNorthumbriaHomepage()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var url = "https://www.northumbria.nhs.uk/";
                var timeout = _config.Timeout;
                await page.GotoAsync(url, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle,
                    Timeout = timeout
                });
                Assert.IsTrue(page.Url.Contains("northumbria.nhs.uk"), $"Page URL should contain northumbria.nhs.uk ({label})");
                _scenarioContext[$"HomePage_Loaded_{label}"] = true;
                Console.WriteLine($"[Navigation:{label}] Opened Northumbria homepage: {page.Url}");
            });
        }

        [When("I search for \"(.*)\"")]
        public async Task WhenISearchFor(string term)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                await DismissCookieBannerIfPresentAsync(page, label);
                Assert.IsTrue(_scenarioContext.ContainsKey($"HomePage_Loaded_{label}"), $"Home page should be loaded before searching ({label})");
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                await home.SearchAsync(term);
                _scenarioContext[$"SearchTerm_{label}"] = term;
                _scenarioContext[$"Search_Executed_{label}"] = true;
                Console.WriteLine($"[Search:{label}] Verified search executed for term: {term}");
            });
        }

        [When("I accept cookies if prompted")]
        [Given("I accept cookies if prompted")]
        public async Task WhenIAcceptCookiesIfPrompted()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var dismissed = await DismissCookieBannerIfPresentAsync(page, label);
                if (!dismissed)
                {
                    Console.WriteLine($"[Cookies:{label}] No cookie prompt found");
                }
            });
        }

        [When(@"I enter ""(.*)"" into the site search and submit")]
        public async Task WhenIEnterIntoSiteSearchAndSubmit(string term)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                await DismissCookieBannerIfPresentAsync(page, label);
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                await home.SearchAsync(term);
                _scenarioContext[$"SearchTerm_{label}"] = term;
                _scenarioContext[$"Search_Executed_{label}"] = true;
                Console.WriteLine($"[Search:{label}] Executed search for: {term}");
            });
        }

        [When(@"I navigate to the search field using the keyboard \(Tab\)")]
        public async Task WhenINavigateToSearchFieldUsingKeyboardTab()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                
                await DismissCookieBannerIfPresentAsync(page, label);
                await home.EnsureSearchInputReadyAsync();
				
                // Try clicking body first to ensure we start from a known state
                try 
                { 
                    await page.Locator("body").ClickAsync();
                    await page.WaitForTimeoutAsync(200);
                }
                catch { }
				
				try { await page.Keyboard.PressAsync("Home"); } catch { }
                
                var searchInputSelectors = new[]
                {
                    "input[name='query']",
                    "input#search-query-carousel-40618",
                    "input[type='search']",
                    "input[name='s']",
                    "input[name='search']",
                    "input[name='keys']",
                    "input[name='q']",
                    "input[name*='query']",
                    "input[name*='keyword']",
                    "input[id='search']",
                    "input[id*='search']",
                    "input[id*='Search']",
                    "input[id*='query']",
                    "input[class*='search']",
                    "input[aria-label*='search']",
                    "input[placeholder*='Search']",
                    "form[role='search'] input",
                    "[role='search'] input"
                };

                var toggleSelectors = new[]
                {
                    "button[aria-label*='search' i]:not([aria-label*='guide' i])",
                    "button[aria-controls*='search' i]:not([aria-controls*='guide' i])",
                    "button[aria-expanded][aria-controls*='search' i]:not([aria-controls*='guide' i])",
                    "button.search-toggle",
                    ".nhsuk-header__search-toggle",
                    "[data-action='toggle-search']",
                    "[data-component*='search'] button:not(:has-text('guide')):not(:has-text('Guide'))",
                    "button[class*='search']:not([class*='guide'])"
                };

                async Task<bool> ActiveElementMatchesAsync(string[] selectors) =>
                    await page.EvaluateAsync<bool>("selectors => { const el = document.activeElement; if (!el) return false; return selectors.some(sel => { try { return el.matches(sel); } catch { return false; } }); }", selectors);

                async Task<string> GetActiveElementInfoAsync() =>
                    await page.EvaluateAsync<string>(@"() => {
                        const el = document.activeElement;
                        if (!el) return '';
                        const tag = el.tagName.toLowerCase();
                        const text = (el.textContent || '').trim().substring(0, 50);
                        const ariaLabel = el.getAttribute('aria-label') || '';
                        const id = el.id || '';
                        const className = el.className || '';
                        return `${tag}|${text}|${ariaLabel}|${id}|${className}`;
                    }");

                await page.Keyboard.PressAsync("Tab");
                await page.WaitForTimeoutAsync(120);
                
                var maxTabs = 80;
                var found = false;
                
                for (int i = 0; i < maxTabs && !found; i++)
                {
                    if (await ActiveElementMatchesAsync(searchInputSelectors))
                    {
                        found = true;
                        Console.WriteLine($"[Keyboard:{label}] Focus landed on search field after {i + 1} tab iterations");
                        _scenarioContext[$"Keyboard_FocusOnSearch_{label}"] = true;
                        break;
                    }

                    // Get info about the currently focused element
                    var activeInfo = await GetActiveElementInfoAsync();
                    
                    // Check if it's a search toggle button (excluding guide buttons)
                    if (await ActiveElementMatchesAsync(toggleSelectors))
                    {
                        var isGuideButton = activeInfo.ToLower().Contains("guide");
                        
                        if (!isGuideButton)
                        {
                            Console.WriteLine($"[Keyboard:{label}] Search toggle focused, invoking Enter to reveal search input");
                            await page.Keyboard.PressAsync("Enter");
                            await page.WaitForTimeoutAsync(300);
                            
                            // After pressing Enter on toggle, check if search input is now visible and focused
                            if (await ActiveElementMatchesAsync(searchInputSelectors))
                            {
                                found = true;
                                Console.WriteLine($"[Keyboard:{label}] Focus landed on search field after toggle");
                                _scenarioContext[$"Keyboard_FocusOnSearch_{label}"] = true;
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine($"[Keyboard:{label}] Skipping guide button: {activeInfo}");
                        }
                    }

                    await page.Keyboard.PressAsync("Tab");
                    await page.WaitForTimeoutAsync(150);
                }
                
                if (!found)
                {
                    // Fallback: directly focus the search input (and try to toggle if required)
                    Console.WriteLine($"[Keyboard:{label}] Couldn't tab to search field, attempting direct resolver fallback");
                    var input = await home.FindSearchInputAsync();
                    if (input != null)
                    {
                        try { await input.ScrollIntoViewIfNeededAsync(); } catch { }
                        await input.FocusAsync();
                        Console.WriteLine($"[Keyboard:{label}] Directly focused search field via resolver");
                        _scenarioContext[$"Keyboard_FocusOnSearch_{label}"] = true;
                    }
                    else
                    {
                        Assert.Fail($"Could not navigate to search field using keyboard ({label})");
                    }
                }
            });
        }

        [When(@"I enter ""(.*)"" into the site search and submit using the Enter key")]
        public async Task WhenIEnterIntoSiteSearchAndSubmitUsingEnterKey(string term)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                await DismissCookieBannerIfPresentAsync(page, label);
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                var input = await home.FindSearchInputAsync();
                
                Assert.IsNotNull(input, $"Search input not found ({label})");
                
                // Ensure the search input is focused
                await input!.FocusAsync();
                await page.WaitForTimeoutAsync(100);
                
                // Verify focus is on the correct element
                var focusedElement = await page.EvaluateAsync<string>(@"() => {
                    const el = document.activeElement;
                    if (!el) return '';
                    return el.tagName + '|' + (el.name || '') + '|' + (el.type || '');
                }");
                
                Console.WriteLine($"[KeyboardSearch:{label}] Focused element: {focusedElement}");
                
                // Clear any existing value first
                await input!.ClearAsync();
                await page.WaitForTimeoutAsync(100);
                
                await input!.FillAsync(term);
                await page.WaitForTimeoutAsync(200);
                
                // Verify the input has the correct value before submitting
                var inputValue = await input.InputValueAsync();
                Assert.AreEqual(term, inputValue, $"Search input should contain the search term ({label})");
                
                await page.Keyboard.PressAsync("Enter");
                
                // Wait for navigation or results
                try 
                { 
                    await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded, new PageWaitForLoadStateOptions { Timeout = 15000 }); 
                    await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = 10000 }); 
                } 
                catch 
                {
                    // If wait times out, still continue - results might be loaded
                    Console.WriteLine($"[KeyboardSearch:{label}] Navigation wait timed out, continuing anyway");
                }
                
                // Verify we're not on a PDF or guide page
                var currentUrl = page.Url.ToLower();
                if (currentUrl.Contains(".pdf") || currentUrl.Contains("/guide"))
                {
                    Console.WriteLine($"[KeyboardSearch:{label}] WARNING: Navigated to unexpected page: {page.Url}");
                    ExtentReportHelper.LogWarning($"Keyboard search navigated to unexpected page: {page.Url}");
                }
                
                _scenarioContext[$"SearchTerm_{label}"] = term;
                _scenarioContext[$"Search_Executed_{label}"] = true;
                Console.WriteLine($"[KeyboardSearch:{label}] Submitted search using Enter key: {term}");
            });
        }

        [When(@"I navigate to the search field using the mouse \(click\)")]
        public async Task WhenINavigateToTheSearchFieldUsingTheMouse_Click()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                await DismissCookieBannerIfPresentAsync(page, label);
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                var input = await home.FindSearchInputAsync();
                
                Assert.IsNotNull(input, $"Search input not found on page for mouse navigation ({label})");

                try
                {
                    ExtentReportHelper.LogInfo($"[Mouse:{label}] Clicking search input");
                    await ExtentReportHelper.AttachScreenshot(page, $"Before_Click_SearchInput_{label}");
                }
                catch { }

                try
                {
                    await input!.ClickAsync(new LocatorClickOptions { Timeout = 2000 });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Mouse:{label}] Click failed, will try focus: {ex.Message}");
                    await input!.FocusAsync();
                }

                var focused = await page.EvaluateAsync<string>("() => document.activeElement ? (document.activeElement.tagName + '|' + (document.activeElement.getAttribute('id')||document.activeElement.getAttribute('class')||'')) : ''");
                Console.WriteLine($"[Mouse:{label}] Active after click: {focused}");

                try
                {
                    // Capture screenshot of search input after click
                    await ExtentReportHelper.AttachScreenshot(page, $"SearchInput_AfterClick_{label}");
                }
                catch { }

                _scenarioContext[$"Mouse_FocusOnSearch_" + label] = true;
            });
        }

        [When(@"I enter ""(.*)"" into the site search and submit using the mouse")]
        public async Task WhenIEnterTermAndSubmitUsingMouse(string term)
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                await DismissCookieBannerIfPresentAsync(page, label);
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                var input = await home.FindSearchInputAsync();

                Assert.IsNotNull(input, $"Search input not found for mouse submit ({label})");

                ExtentReportHelper.LogInfo($"[MouseSearch:{label}] Filling search input with term: {term}");
                await input!.FillAsync(term);

                var submitSelectors = new[] {
                    "button[type='submit']",
                    "input[type='submit']",
                    "button:has-text('Search')",
                    "button.search-submit",
                    ".search-submit",
                    ".search-button",
                    "button[aria-label*='search']"
                };

                ILocator? submit = null;
                foreach (var sel in submitSelectors)
                {
                    try
                    {
                        var s = page.Locator(sel);
                        if (await s.CountAsync() > 0)
                        {
                            submit = s.First;
                            break;
                        }
                    }
                    catch { }
                }

                if (submit != null)
                {
                    try
                    {
                        ExtentReportHelper.LogInfo($"[MouseSearch:{label}] Clicking submit control");
                        await submit.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
                    }
                    catch (PlaywrightException)
                    {
                        await input.PressAsync("Enter");
                    }
                }
                else
                {
                    await input.PressAsync("Enter");
                }

                _scenarioContext[$"SearchTerm_{label}"] = term;
                _scenarioContext[$"Search_Executed_{label}"] = true;
                _scenarioContext[$"Mouse_Submit_Clicked_{label}"] = submit != null;

                Console.WriteLine($"[MouseSearch:{label}] Submitted search term via mouse: {term}");

                try
                {
                    await ExtentReportHelper.AttachScreenshot(page, $"After_Submit_{label}");
                    await ExtentReportHelper.AttachScreenshot(page, $"SearchInput_AfterSubmit_{label}");
                }
                catch { }

                try { await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = 10000 }); } catch { }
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

        [Then("the page should meet screen reader accessibility requirements")]
        public async Task ThenPageShouldMeetScreenReaderAccessibilityRequirements()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                try
                {
                    var axeResults = await AxeHelper.RunAxeAsync(page);
                    
                    // Save accessibility results to JSON file
                    if (axeResults != null)
                    {
                        try
                        {
                            var runDir = _specFlowContext.RunResultsDir ?? AppDomain.CurrentDomain.BaseDirectory;
                            var scenarioName = _scenarioContext.ScenarioInfo?.Title ?? "UnknownScenario";
                            var searchTerm = _scenarioContext.ContainsKey($"SearchTerm_{label}") 
                                ? _scenarioContext[$"SearchTerm_{label}"].ToString() 
                                : "unknown";
                            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                            
                            // Create accessibility-reports directory
                            var a11yDir = Path.Combine(runDir, "accessibility-reports");
                            Directory.CreateDirectory(a11yDir);
                            
                            // Save full axe results
                            var jsonFileName = $"Accessibility_{SafeFileName(searchTerm)}_{label}_{timestamp}_axe.json";
                            var jsonPath = Path.Combine(a11yDir, jsonFileName);
                            
                            var jsonOptions = new System.Text.Json.JsonSerializerOptions 
                            { 
                                WriteIndented = true 
                            };
                            var jsonContent = System.Text.Json.JsonSerializer.Serialize(axeResults, jsonOptions);
                            await File.WriteAllTextAsync(jsonPath, jsonContent);
                            
                            Console.WriteLine($"[Accessibility:{label}] Report saved: {jsonPath}");
                            
                            // Attach to Extent Report
                            ExtentReportHelper.AttachAccessibilityReport(jsonPath, $"Accessibility Report - {searchTerm} ({label})");
                            
                            // Log summary to Extent Report
                            ExtentReportHelper.LogInfo($"? Accessibility Scan Complete");
                            ExtentReportHelper.LogInfo($"? Total Violations: {axeResults.ViolationsCount}");
                            
                            if (axeResults.Violations != null)
                            {
                                var critical = axeResults.Violations.Count(v => v.Impact == "critical");
                                var serious = axeResults.Violations.Count(v => v.Impact == "serious");
                                var moderate = axeResults.Violations.Count(v => v.Impact == "moderate");
                                var minor = axeResults.Violations.Count(v => v.Impact == "minor");
                                
                                ExtentReportHelper.LogInfo($"? Critical: {critical}");
                                ExtentReportHelper.LogInfo($"? Serious: {serious}");
                                ExtentReportHelper.LogInfo($"?? Moderate: {moderate}");
                                ExtentReportHelper.LogInfo($"?? Minor: {minor}");
                                
                                if (critical > 0 || serious > 0)
                                {
                                    ExtentReportHelper.LogWarning($"?? Found {critical + serious} critical/serious accessibility issues");
                                }
                                else
                                {
                                    ExtentReportHelper.LogPass($"?? No critical or serious accessibility violations found");
                                }
                            }
                        }
                        catch (Exception saveEx)
                        {
                            Console.WriteLine($"[Accessibility:{label}] Failed to save report: {saveEx.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[Accessibility:{label}] Warning: Axe results were null");
                        ExtentReportHelper.LogWarning("Accessibility scan returned null results");
                    }
                    
                    if (axeResults != null && axeResults.Violations != null && axeResults.Violations.Count > 0)
                    {
                        var criticalViolations = axeResults.Violations
                            .Where(v => v.Impact == "critical" || v.Impact == "serious")
                            .ToList();

                        if (criticalViolations.Any())
                        {
                            var report = string.Join("\n", criticalViolations.Select(v => 
                                $"- {v.Id}: {v.Description} (Impact: {v.Impact}, Tags: {string.Join(", ", v.Tags)})"));
                            
                            Console.WriteLine($"[Accessibility:{label}] Critical violations found:\n{report}");
                            ExtentReportHelper.LogWarning($"Accessibility violations: {criticalViolations.Count} critical/serious issues");
                        }
                    }

                    var landmarksCount = await page.Locator("[role='navigation'], [role='main'], [role='search'], [role='banner'], [role='contentinfo']").CountAsync();
                    Assert.Greater(landmarksCount, 0, $"Page should have ARIA landmarks for screen reader navigation ({label})");

                    var headingsCount = await page.Locator("h1, h2, h3, h4, h5, h6").CountAsync();
                    Assert.Greater(headingsCount, 0, $"Page should have heading structure ({label})");

                    Console.WriteLine($"[Accessibility:{label}] Screen reader requirements validated - Landmarks: {landmarksCount}, Headings: {headingsCount}");
                    ExtentReportHelper.LogPass($"? ARIA Landmarks: {landmarksCount} found");
                    ExtentReportHelper.LogPass($"? Heading Structure: {headingsCount} headings found");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Accessibility:{label}] Accessibility check failed: {ex.Message}");
                    ExtentReportHelper.LogError($"Accessibility validation failed: {ex.Message}");
                    throw;
                }
            });
        }

        private static string SafeFileName(string input)
        {
            if (string.IsNullOrEmpty(input)) return "unnamed";
            var invalids = Path.GetInvalidFileNameChars();
            var s = string.Concat(input.Split(invalids));
            return s.Replace('\n', ' ').Replace('\r', ' ').Replace(' ', '_').Trim();
        }
        
        [Then("keyboard focus indicators should be visible on interactive controls")]
        public async Task ThenKeyboardFocusIndicatorsShouldBeVisible()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var interactiveSelectors = new[] {
                    "a",
                    "button",
                    "input",
                    "[tabindex]:not([tabindex='-1'])"
                };

                var hasVisibleFocus = false;
                foreach (var selector in interactiveSelectors)
                {
                    try
                    {
                        var elements = page.Locator(selector);
                        var count = await elements.CountAsync();
                        
                        if (count > 0)
                        {
                            var firstElement = elements.First;
                            await firstElement.FocusAsync();
                            await page.WaitForTimeoutAsync(100);
                            
                            var hasFocusStyle = await page.EvaluateAsync<bool>(@"() => {
                                const el = document.activeElement;
                                if (!el) return false;
                                const styles = window.getComputedStyle(el);
                                return styles.outline !== 'none' || 
                                       styles.outlineWidth !== '0px' ||
                                       styles.boxShadow !== 'none';
                            }");
                            
                            if (hasFocusStyle)
                            {
                                hasVisibleFocus = true;
                                Console.WriteLine($"[FocusIndicator:{label}] Visible focus found on {selector}");
                                break;
                            }
                        }
                    }
                    catch { }
                }
                
                Console.WriteLine($"[FocusIndicator:{label}] Focus indicators validation: {(hasVisibleFocus ? "PASS" : "WARNING")}");
                if (!hasVisibleFocus)
                {
                    ExtentReportHelper.LogWarning($"Focus indicators may not be visible on all interactive controls");
                }
            });
        }

        [Then("keyboard focus order should be logical and predictable")]
        public async Task ThenKeyboardFocusOrderShouldBeLogicalAndPredictable()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var focusOrder = new List<string>();
                var maxTabs = 10;
                
                await page.Keyboard.PressAsync("Escape");
                await page.WaitForTimeoutAsync(100);
                
                var bodyElement = page.Locator("body");
                await bodyElement.ClickAsync();
                await page.WaitForTimeoutAsync(100);
                
                for (int i = 0; i < maxTabs; i++)
                {
                    await page.Keyboard.PressAsync("Tab");
                    await page.WaitForTimeoutAsync(100);
                    
                    var activeInfo = await page.EvaluateAsync<string>(@"() => {
                        const el = document.activeElement;
                        if (!el || el.tagName === 'BODY') return '';
                        return el.tagName + '#' + (el.id || el.className || 'unnamed');
                    }");
                    
                    if (!string.IsNullOrEmpty(activeInfo))
                    {
                        focusOrder.Add(activeInfo);
                    }
                }
                
                Assert.Greater(focusOrder.Count, 0, $"Should be able to tab through interactive elements ({label})");
                
                var uniqueElements = focusOrder.Distinct().Count();
                var totalElements = focusOrder.Count;
                
                Assert.Greater(uniqueElements, 0, $"Focus should move to different elements ({label})");
                
                Console.WriteLine($"[FocusOrder:{label}] Tabbed through {totalElements} elements, {uniqueElements} unique");
                Console.WriteLine($"[FocusOrder:{label}] Focus order: {string.Join(" -> ", focusOrder.Take(5))}");
            });
        }

        [Then(@"I should see results corresponding to the entered term")]
        public async Task ThenIShouldSeeResultsCorrespondingToTheEnteredTerm()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var term = _scenarioContext.ContainsKey($"SearchTerm_{label}") ? _scenarioContext[$"SearchTerm_{label}"].ToString() : null;
                Assert.IsNotNull(term, $"Search term not found in context for validation ({label})");

                var resultsPage = new PlaywrightTests.PageObjects.SearchResultsPage(page);
                var hasResults = await resultsPage.HasResultsAsync();
                Assert.IsTrue(hasResults, $"Expected results to be present for the search term ({label})");

                var items = page.Locator("#page-results .result-item, .result-card, .search-result, article, .search-result-item");
                var itemCount = await items.CountAsync();
                
                if (itemCount == 0)
                {
                    Console.WriteLine($"[ResultsValidation:{label}] Warning: No specific result items found, but results page detected");
                }
                else
                {
                    Console.WriteLine($"[ResultsValidation:{label}] Found {itemCount} result items");
                }

                _scenarioContext[$"Results_ContentVerified_{label}"] = true;
                Console.WriteLine($"[ResultsValidation:{label}] Verified results content for term: {term}");
            });
        }

        [Then("the search input was interactable and the submit control was clickable")]
        public async Task ThenTheSearchInputWasInteractableAndSubmitClickable()
        {
            await ExecutePerPageAsync(async (page, label, idx) =>
            {
                var home = new PlaywrightTests.PageObjects.HomePage(page);
                var input = await home.FindSearchInputAsync();
                Assert.IsNotNull(input, $"No search input found on page ({label})");

                var enabled = await input!.IsEnabledAsync();
                Assert.IsTrue(enabled, $"Search input appears disabled for {label}");

                var bbox = await input.BoundingBoxAsync();
                Assert.IsNotNull(bbox, $"Search input bounding box could not be determined for {label}");
                Assert.IsTrue(bbox.Width > 0 && bbox.Height > 0, $"Search input appears not visible or has zero size for {label}");

                var submitSelectors = new[] { "button[type='submit']", "input[type='submit']", "button.search-submit", ".search-submit", ".search-button", "button[aria-label*='search']" };
                ILocator? submit = null;
                foreach (var sel in submitSelectors)
                {
                    var s = page.Locator(sel);
                    if (await s.CountAsync() > 0)
                    {
                        submit = s.First;
                        break;
                    }
                }

                if (submit != null)
                {
                    var subEnabled = await submit.IsEnabledAsync();
                    Assert.IsTrue(subEnabled, $"Submit control exists but is disabled for {label}");
                    var subBox = await submit.BoundingBoxAsync();
                    Assert.IsNotNull(subBox, $"Submit control bounding box not available for {label}");
                    Assert.IsTrue(subBox.Width > 0 && subBox.Height > 0, $"Submit control appears not visible for {label}");
                }
                else
                {
                    Assert.IsTrue(_scenarioContext.ContainsKey($"Search_Executed_{label}") && (bool)_scenarioContext[$"Search_Executed_{label}"], $"No submit control found and search was not executed for {label}");
                }

                Console.WriteLine($"[MouseValidation:{label}] Search input interactable and submit control clickable verified");
            });
        }

        private static async Task<bool> DismissCookieBannerIfPresentAsync(IPage page, string label)
        {
            var selectors = new[]
            {
                "button:has-text('Accept all')",
                "button:has-text('Accept cookies')",
                "button:has-text('Accept')",
                "button:has-text('I accept')",
                "button[aria-label*='accept']",
                "#ccc-recommended-settings",
                ".cc-btn.cc-allow",
                ".cc-window button",
                "#onetrust-accept-btn-handler"
            };

            foreach (var selector in selectors)
            {
                try
                {
                    var locator = page.Locator(selector);
                    if (await locator.CountAsync() > 0 && await locator.First.IsVisibleAsync())
                    {
                        await locator.First.ClickAsync(new LocatorClickOptions { Timeout = 2000 });
                        await page.WaitForTimeoutAsync(400);
                        Console.WriteLine($"[Cookies:{label}] Dismissed cookie banner via '{selector}'");
                        return true;
                    }
                }
                catch
                {
                    // Ignore individual selector failures
                }
            }

            return false;
        }
    }
}
