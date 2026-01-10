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
            var content = await GetContentAsync();

            bool looksLikeResults = content.IndexOf("Search results", StringComparison.OrdinalIgnoreCase) >= 0
                || content.IndexOf("results", StringComparison.OrdinalIgnoreCase) >= 0
                || (await Locator("main a").CountAsync()) > 0;

            return looksLikeResults;
        }
    }
}