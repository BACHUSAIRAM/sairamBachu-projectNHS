using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.PageObjects
{
    public class HomePage : BasePage
    {
        public HomePage(IPage page) : base(page)
        {
        }

        public async Task SearchAsync(string term)
        {
            var selector = "input[type='search'], input[name='s'], input[aria-label*='search'], input.search-field";
            var input = Locator(selector);

            if (await input.CountAsync() == 0)
            {
                var toggle = Locator("button[aria-label*='Search'], .search-toggle, button.search-toggle");
                if (await toggle.CountAsync() > 0)
                {
                    await toggle.First.ClickAsync();
                    await Page.WaitForTimeoutAsync(500);
                }
            }

            var finalInput = Locator(selector);
            if (await finalInput.CountAsync() == 0)
                throw new Exception("Search input not found on page");

            await finalInput.First.FillAsync(term);
            await finalInput.First.PressAsync("Enter");
            await WaitForNetworkIdleAsync();
        }

        // Example usage: capture element screenshot after search
        public async Task CaptureSearchInputScreenshotAsync(string filePath)
        {
            await CaptureElementScreenshotAsync("input[type='search'], input[name='s'], input[aria-label*='search'], input.search-field", filePath);
        }
    }
}