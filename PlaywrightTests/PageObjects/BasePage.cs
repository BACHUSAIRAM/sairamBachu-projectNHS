using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.PageObjects
{
    public abstract class BasePage
    {
        protected IPage Page { get; }

        protected BasePage(IPage page)
        {
            Page = page;
        }

        public Task<string> GetContentAsync() => Page.ContentAsync();

        protected ILocator Locator(string selector) => Page.Locator(selector);

        public Task GoToAsync(string url, PageGotoOptions options) => Page.GotoAsync(url, options);

        protected Task WaitForNetworkIdleAsync() => Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Capture full page screenshot
        public async Task CaptureFullPageScreenshotAsync(string filePath)
        {
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = filePath, FullPage = true });
        }

        // Capture element screenshot
        public async Task CaptureElementScreenshotAsync(string selector, string filePath)
        {
            var element = Locator(selector);
            if (await element.CountAsync() > 0)
                await element.First.ScreenshotAsync(new LocatorScreenshotOptions { Path = filePath });
            else
                throw new Exception($"Element '{selector}' not found for screenshot.");
        }

        // Capture page snapshot (HTML)
        public async Task CaptureSnapshotAsync(string filePath)
        {
            var html = await Page.ContentAsync();
            await System.IO.File.WriteAllTextAsync(filePath, html);
        }

        // Capture screenshot to buffer
        public async Task<byte[]> CaptureScreenshotBufferAsync(bool fullPage = false)
        {
            return await Page.ScreenshotAsync(new PageScreenshotOptions { FullPage = fullPage });
        }

        // Emulate pan gesture (drag)
        public async Task PanAsync(string selector, int deltaX, int deltaY)
        {
            var element = Locator(selector);
            var box = await element.First.BoundingBoxAsync();
            if (box == null) throw new Exception($"Element '{selector}' not found for pan gesture.");
            await Page.Mouse.MoveAsync(box.X + box.Width / 2, box.Y + box.Height / 2);
            await Page.Mouse.DownAsync();
            await Page.Mouse.MoveAsync(box.X + box.Width / 2 + deltaX, box.Y + box.Height / 2 + deltaY, new MouseMoveOptions { Steps = 10 });
            await Page.Mouse.UpAsync();
        }

        // Emulate pinch gesture (zoom)
        public async Task PinchAsync(string selector, double scale = 1.5)
        {
            // Playwright does not have direct pinch, but we can use evaluate to simulate zoom
            var escapedSelector = selector.Replace("'", "\\'");
            var script = $"() => {{ const el = document.querySelector('{escapedSelector}'); if (el) {{ el.style.transform = 'scale({scale})'; el.style.transition = 'transform 0.3s'; }} }}";
            await Page.EvaluateAsync(script);
        }
    }
}