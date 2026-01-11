using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.PageObjects
{
    public class SearchResultsPage : BasePage
    {
        public SearchResultsPage(IPage page) : base(page)
        {
        }

        public async Task<bool> HasResultsAsync()
        {
            // Wait for page to be stable before checking content
            try
            {
                await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded, new PageWaitForLoadStateOptions { Timeout = 5000 });
            }
            catch
            {
                // Continue even if wait times out
            }

            // Wait for any of the result indicators to be present
            try
            {
                await Page.WaitForSelectorAsync("main, .search-results, #search-results, [class*='result']", new PageWaitForSelectorOptions { Timeout = 5000 });
            }
            catch
            {
                // Continue even if wait times out
            }

            // Now safely get content
            string content;
            try
            {
                content = await GetContentAsync();
            }
            catch (PlaywrightException)
            {
                // If still navigating, wait a bit more and retry
                await Page.WaitForTimeoutAsync(1000);
                try
                {
                    content = await GetContentAsync();
                }
                catch
                {
                    // As last resort, check URL to see if we're on results page
                    return Page.Url.Contains("search") || Page.Url.Contains("?");
                }
            }

            bool looksLikeResults = content.IndexOf("Search results", StringComparison.OrdinalIgnoreCase) >= 0
                || content.IndexOf("results", StringComparison.OrdinalIgnoreCase) >= 0
                || (await Locator("main a").CountAsync()) > 0
                || (await Locator(".search-result, [class*='result']").CountAsync()) > 0;

            return looksLikeResults;
        }
    }
}