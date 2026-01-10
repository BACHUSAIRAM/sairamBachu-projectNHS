using System;
using System.IO;
using NUnit.Framework;
using PlaywrightTests.Utilities;

namespace PlaywrightTests.Fixtures
{
    [SetUpFixture]
    public class TestSetup
    {
        private static string? _runResultsDir;

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            var dt = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            _runResultsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"TestResults/Run-{dt}");
            Directory.CreateDirectory(_runResultsDir);
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "traces"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "logs"));

            Console.WriteLine($"[TestResults] All logs, traces, and reports will be saved to: {_runResultsDir}");

            // Initialize ExtentReports for the entire run
            ExtentReportHelper.InitReport(_runResultsDir);
        }

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            // Ensure report is flushed at the end of the run
            ExtentReportHelper.FlushReport();
        }

        public static string? RunResultsDir => _runResultsDir;
    }
}
