using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;

namespace PlaywrightTests.Utilities
{
    public static class ExtentReportHelper
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _currentTest;
        private static ExtentSparkReporter? _sparkReporter;
        private static string? _reportPath;

        public static void InitReport(string reportDir)
        {
            if (_extent != null) return;
            _reportPath = Path.Combine(reportDir, "ExtentReport.html");
            _sparkReporter = new ExtentSparkReporter(_reportPath);
            _extent = new ExtentReports();
            _extent.AttachReporter(_sparkReporter);
        }

        public static void FlushReport()
        {
            _extent?.Flush();
        }

        public static void CreateTest(string testName)
        {
            _currentTest = _extent?.CreateTest(testName);
        }

        public static void LogInfo(string message)
        {
            _currentTest?.Info(message);
        }

        public static void LogError(string message)
        {
            _currentTest?.Fail(message);
        }

        public static async Task AttachScreenshot(IPage page, string name)
        {
            if (_currentTest == null) return;
            var screenshot = await page.ScreenshotAsync();
            var filePath = Path.Combine(Path.GetDirectoryName(_reportPath)!, $"{name.Replace(' ', '_')}.png");
            await File.WriteAllBytesAsync(filePath, screenshot);
            _currentTest.AddScreenCaptureFromPath(filePath, name);
        }

        public static async Task AttachPageSource(IPage page, string name = "PageSource")
        {
            if (_currentTest == null) return;
            var source = await page.ContentAsync();
            var filePath = Path.Combine(Path.GetDirectoryName(_reportPath)!, $"{name.Replace(' ', '_')}.html");
            await File.WriteAllTextAsync(filePath, source);
            _currentTest.AddScreenCaptureFromPath(filePath, name);
        }

        public static void AttachFile(string filePath, string displayName)
        {
            if (_currentTest == null) return;
            _currentTest.AddScreenCaptureFromPath(filePath, displayName);
        }
    }
}
