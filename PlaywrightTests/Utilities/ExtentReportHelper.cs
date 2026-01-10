using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;
using System.IO;

namespace PlaywrightTests.Utilities
{
    public static class ExtentReportHelper
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _currentTest;
        private static ExtentSparkReporter? _sparkReporter;
        private static string? _reportPath;

        // Maps to hold parent tests and child nodes for quick lookup
        private static readonly Dictionary<string, ExtentTest> _tests = new();
        private static readonly Dictionary<string, ExtentTest> _nodes = new();

        public static void InitReport(string reportDir)
        {
            if (_extent != null) return;
            Directory.CreateDirectory(reportDir);
            _reportPath = Path.Combine(reportDir, "ExtentReport.html");
            _sparkReporter = new ExtentSparkReporter(_reportPath);

            // Industry-standard visual options
            // Note: avoid using Theme enum to keep compatibility with ExtentReports package versions
            try
            {
                _sparkReporter.Config.DocumentTitle = "Playwright Test Report";
                _sparkReporter.Config.ReportName = "Automated Test Results";
                _sparkReporter.Config.TimeStampFormat = "yyyy-MM-dd HH:mm:ss";
            }
            catch { }

            _extent = new ExtentReports();
            _extent.AttachReporter(_sparkReporter);

            // Add system/environment information
            try
            {
                _extent.AddSystemInfo("OS", RuntimeInformation.OSDescription);
                _extent.AddSystemInfo("Machine", Environment.MachineName);
                _extent.AddSystemInfo("User", Environment.UserName);
                _extent.AddSystemInfo("Framework", RuntimeInformation.FrameworkDescription);
                _extent.AddSystemInfo("DotNetVersion", Environment.Version.ToString());
            }
            catch { }
        }

        public static void FlushReport()
        {
            try
            {
                _extent?.Flush();
            }
            catch { }
        }

        public static void CreateTest(string testName)
        {
            if (_extent == null) return;
            if (string.IsNullOrEmpty(testName)) testName = "Unnamed Test";
            if (_tests.ContainsKey(testName))
            {
                _currentTest = _tests[testName];
                return;
            }
            var test = _extent.CreateTest(testName);
            _tests[testName] = test;
            _currentTest = test;
        }

        public static void CreateNode(string parentTestName, string nodeName)
        {
            if (_extent == null) return;
            if (string.IsNullOrEmpty(parentTestName)) parentTestName = "Unnamed Test";
            if (string.IsNullOrEmpty(nodeName)) nodeName = "node";
            if (!_tests.ContainsKey(parentTestName))
            {
                // create parent if missing
                CreateTest(parentTestName);
            }
            var key = BuildNodeKey(parentTestName, nodeName);
            if (_nodes.ContainsKey(key))
            {
                _currentTest = _nodes[key];
                return;
            }
            var parent = _tests[parentTestName];
            var node = parent.CreateNode(nodeName);
            _nodes[key] = node;
            _currentTest = node;
        }

        public static void SetCurrentTest(string parentTestName, string? nodeName = null)
        {
            if (string.IsNullOrEmpty(parentTestName)) parentTestName = "Unnamed Test";
            if (!string.IsNullOrEmpty(nodeName))
            {
                var key = BuildNodeKey(parentTestName, nodeName);
                if (_nodes.ContainsKey(key))
                {
                    _currentTest = _nodes[key];
                    return;
                }
            }
            if (_tests.ContainsKey(parentTestName))
            {
                _currentTest = _tests[parentTestName];
                return;
            }
            _currentTest = null;
        }

        private static string BuildNodeKey(string parent, string node) => parent + "||" + node;

        public static void LogInfo(string message)
        {
            _currentTest?.Info(message);
        }

        public static void LogPass(string message)
        {
            _currentTest?.Pass(message);
        }

        public static void LogWarning(string message)
        {
            _currentTest?.Warning(message);
        }

        public static void LogError(string message)
        {
            _currentTest?.Fail(message);
        }

        public static async Task AttachScreenshot(IPage page, string name)
        {
            if (_extent == null) return;
            if (page == null) return;
            var dir = Path.GetDirectoryName(_reportPath) ?? AppDomain.CurrentDomain.BaseDirectory;
            var filePath = Path.Combine(dir, name.Replace(' ', '_') + ".png");
            var bytes = await page.ScreenshotAsync();
            await File.WriteAllBytesAsync(filePath, bytes);
            if (_currentTest != null)
            {
                _currentTest.AddScreenCaptureFromPath(filePath, name);
            }
        }

        public static async Task AttachPageSource(IPage page, string name = "PageSource")
        {
            if (_extent == null) return;
            if (page == null) return;
            var dir = Path.GetDirectoryName(_reportPath) ?? AppDomain.CurrentDomain.BaseDirectory;
            var filePath = Path.Combine(dir, name.Replace(' ', '_') + ".html");
            var source = await page.ContentAsync();
            await File.WriteAllTextAsync(filePath, source);
            if (_currentTest != null)
            {
                // Add page source as attachment link
                _currentTest.AddScreenCaptureFromPath(filePath, name);
            }
        }

        public static void AttachFile(string filePath, string displayName)
        {
            if (_extent == null) return;
            if (!File.Exists(filePath)) return;
            if (_currentTest != null)
            {
                _currentTest.AddScreenCaptureFromPath(filePath, displayName);
            }
        }
    }
}
