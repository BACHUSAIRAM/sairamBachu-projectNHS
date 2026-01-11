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
            
            // Get TestResults directory under the PlaywrightTests project
            var testResultsRoot = GetTestResultsDirectory();
            
            // Create TestResults folder inside the project
            _runResultsDir = Path.Combine(testResultsRoot, $"Run-{dt}");
            Directory.CreateDirectory(_runResultsDir);
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "traces"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "logs"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "screenshots"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "videos"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "evidence"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "accessibility-reports"));
            Directory.CreateDirectory(Path.Combine(_runResultsDir, "performance-reports"));

            Console.WriteLine($"[TestResults] All logs, traces, and reports will be saved to: {_runResultsDir}");
            Console.WriteLine($"[TestResults] TestResults location: {testResultsRoot}");

            // Initialize ExtentReports for the entire run
            ExtentReportHelper.InitReport(_runResultsDir);
        }

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            // Ensure report is flushed at the end of the run
            ExtentReportHelper.FlushReport();
            
            Console.WriteLine($"[TestResults] Final results saved to: {_runResultsDir}");
        }

        public static string? RunResultsDir => _runResultsDir;

        /// <summary>
        /// Gets the TestResults directory inside the PlaywrightTests project
        /// Creates a TestResults folder under PlaywrightTests
        /// Example: C:\Users\bachu\sairamBachu-projectNHS\PlaywrightTests\TestResults\
        /// </summary>
        private string GetTestResultsDirectory()
        {
            // Start from the base directory (typically bin/Debug/net8.0)
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var currentDir = new DirectoryInfo(baseDir);
            
            // Navigate up to PlaywrightTests project root (3 levels up)
            // bin/Debug/net8.0 -> Debug -> bin -> PlaywrightTests
            for (int i = 0; i < 3 && currentDir.Parent != null; i++)
            {
                currentDir = currentDir.Parent;
            }
            
            var projectRoot = currentDir.FullName;
            
            // Create TestResults folder under PlaywrightTests
            // Example: C:\Users\bachu\sairamBachu-projectNHS\PlaywrightTests\TestResults\
            var testResultsFolder = Path.Combine(projectRoot, "TestResults");
            
            // Ensure the TestResults directory exists
            Directory.CreateDirectory(testResultsFolder);
            
            Console.WriteLine($"[TestResults] Project: {projectRoot}");
            Console.WriteLine($"[TestResults] Results:  {testResultsFolder}");
            
            return testResultsFolder;
        }
    }
}
