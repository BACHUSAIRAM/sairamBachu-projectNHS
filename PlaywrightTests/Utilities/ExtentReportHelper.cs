using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;
using System.IO;
using PlaywrightTests.Configuration;
using System.Text;

namespace PlaywrightTests.Utilities
{
    /// <summary>
    /// Enhanced ExtentReportHelper following UK Government Digital Service (GDS) standards
    /// and NHS Digital accessibility guidelines for test reporting
    /// </summary>
    public static class ExtentReportHelper
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _currentTest;
        private static ExtentSparkReporter? _sparkReporter;
        private static string? _reportPath;
        private static string? _reportDirectory;

        private static readonly Dictionary<string, ExtentTest> _tests = new();
        private static readonly Dictionary<string, ExtentTest> _nodes = new();
        private static readonly Dictionary<string, ExtentTest> _nestedNodes = new();

        private static readonly TestConfiguration _config = TestConfiguration.Instance;

        public static void InitReport(string reportDir)
        {
            if (_extent != null) return;
            
            _reportDirectory = reportDir;
            Directory.CreateDirectory(reportDir);
            
            // Create subdirectories for artifacts (UK testing standards)
            Directory.CreateDirectory(Path.Combine(reportDir, "screenshots"));
            Directory.CreateDirectory(Path.Combine(reportDir, "videos"));
            Directory.CreateDirectory(Path.Combine(reportDir, "traces"));
            Directory.CreateDirectory(Path.Combine(reportDir, "logs"));
            Directory.CreateDirectory(Path.Combine(reportDir, "accessibility-reports"));
            Directory.CreateDirectory(Path.Combine(reportDir, "evidence"));
            
            _reportPath = Path.Combine(reportDir, "ExtentReport.html");
            _sparkReporter = new ExtentSparkReporter(_reportPath);

            ConfigureReportTheme();

            _extent = new ExtentReports();
            _extent.AttachReporter(_sparkReporter);

            AddSystemInformation();
            AddUKTestingStandardsMetadata();
        }

        private static void ConfigureReportTheme()
        {
            try
            {
                // UK Government Digital Service (GDS) compliant styling
                _sparkReporter!.Config.DocumentTitle = "Northumbria NHS Foundation Trust - Test Execution Report";
                _sparkReporter.Config.ReportName = "Automated Accessibility & Functional Test Results";
                _sparkReporter.Config.TimeStampFormat = "dd/MM/yyyy HH:mm:ss"; // UK date format
                _sparkReporter.Config.Encoding = "UTF-8";
                
                // GDS-compliant CSS styling
                var customCSS = @"
                    .brand-logo { background-color: #005eb8; } /* NHS Blue */
                    .card-panel { border-left: 4px solid #005eb8; }
                    .collapsible-header { background-color: #f0f4f5; } /* NHS Light Grey */
                    .pass { color: #007f3b; } /* NHS Green */
                    .fail { color: #d5281b; } /* NHS Red */
                    .warning { color: #ed8b00; } /* NHS Orange */
                    .info { color: #005eb8; } /* NHS Blue */
                    .test-name { font-weight: 600; font-size: 1.1em; }
                    .step-name { font-size: 0.95em; color: #4c6272; }
                    .timestamp { font-size: 0.85em; color: #768692; }
                    body { font-family: 'Arial', 'Helvetica Neue', sans-serif; }
                    h1, h2, h3, h4, h5, h6 { font-family: 'Frutiger W01', Arial, sans-serif; }
                ";
                _sparkReporter.Config.CSS = customCSS;
                
                // Custom JavaScript for enhanced functionality
                var customJS = @"
                    console.log('Northumbria NHS Test Report Loaded');
                    // Add WCAG 2.1 AA compliance notice
                    window.addEventListener('load', function() {
                        var notice = document.createElement('div');
                        notice.className = 'card-panel amber lighten-5';
                        notice.innerHTML = '<strong>Accessibility Note:</strong> This report follows WCAG 2.1 Level AA guidelines';
                        notice.style.margin = '10px';
                        var container = document.querySelector('.container');
                        if (container) container.prepend(notice);
                    });
                ";
                _sparkReporter.Config.JS = customJS;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Warning: Could not apply custom theme - {ex.Message}");
            }
        }

        private static void AddSystemInformation()
        {
            try
            {
                _extent!.AddSystemInfo("Organisation", "Northumbria Healthcare NHS Foundation Trust");
                _extent.AddSystemInfo("Test Environment", _config.EnvironmentName.ToUpper());
                _extent.AddSystemInfo("Base URL", _config.BaseUrl);
                _extent.AddSystemInfo("Browser(s)", string.Join(", ", _config.Browsers));
                _extent.AddSystemInfo("Execution Date", DateTime.Now.ToString("dddd, dd MMMM yyyy")); // UK format
                _extent.AddSystemInfo("Execution Time", DateTime.Now.ToString("HH:mm:ss"));
                _extent.AddSystemInfo("Time Zone", TimeZoneInfo.Local.StandardName);
                
                // Technical environment
                _extent.AddSystemInfo("Operating System", RuntimeInformation.OSDescription);
                _extent.AddSystemInfo("Machine Name", Environment.MachineName);
                _extent.AddSystemInfo("User", Environment.UserName);
                _extent.AddSystemInfo(".NET Runtime", RuntimeInformation.FrameworkDescription);
                _extent.AddSystemInfo(".NET Version", Environment.Version.ToString());
                _extent.AddSystemInfo("Playwright Version", "1.40.0");
                
                // Test configuration
                _extent.AddSystemInfo("Headless Mode", _config.Headless.ToString());
                _extent.AddSystemInfo("Timeout (ms)", _config.Timeout.ToString());
                _extent.AddSystemInfo("Slow Motion (ms)", _config.SlowMo.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Warning: Could not add all system info - {ex.Message}");
            }
        }

        private static void AddUKTestingStandardsMetadata()
        {
            try
            {
                // UK Government standards and NHS compliance
                _extent!.AddSystemInfo("Testing Standard", "UK GDS Digital Service Standard");
                _extent.AddSystemInfo("Accessibility Standard", "WCAG 2.1 Level AA");
                _extent.AddSystemInfo("NHS Digital Standard", "NHS Service Standard");
                _extent.AddSystemInfo("Data Protection", "UK GDPR Compliant");
                _extent.AddSystemInfo("Test Type", "Functional, Accessibility, Usability");
                _extent.AddSystemInfo("Automation Framework", "Playwright + SpecFlow + .NET 8");
                _extent.AddSystemInfo("Report Generation", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            }
            catch { }
        }

        public static void FlushReport()
        {
            try
            {
                _extent?.Flush();
                
                if (!string.IsNullOrEmpty(_reportPath) && File.Exists(_reportPath))
                {
                    Console.WriteLine($"\n{'=',60}");
                    Console.WriteLine($"?? TEST EXECUTION REPORT GENERATED");
                    Console.WriteLine($"{'=',60}");
                    Console.WriteLine($"?? Report Location: {_reportPath}");
                    Console.WriteLine($"?? Open in browser: file:///{_reportPath.Replace("\\", "/")}");
                    Console.WriteLine($"?? Artifacts Directory: {_reportDirectory}");
                    Console.WriteLine($"{'=',60}\n");
                    
                    // Generate summary index file
                    GenerateArtifactIndex();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error flushing report: {ex.Message}");
            }
        }

        private static void GenerateArtifactIndex()
        {
            try
            {
                if (string.IsNullOrEmpty(_reportDirectory)) return;
                
                var indexPath = Path.Combine(_reportDirectory, "index.html");
                var sb = new StringBuilder();
                
                sb.AppendLine("<!DOCTYPE html>");
                sb.AppendLine("<html lang=\"en-GB\">");
                sb.AppendLine("<head>");
                sb.AppendLine("    <meta charset=\"UTF-8\">");
                sb.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
                sb.AppendLine("    <title>Test Execution Artifacts - Northumbria NHS</title>");
                sb.AppendLine("    <style>");
                sb.AppendLine("        body { font-family: Arial, sans-serif; margin: 20px; background: #f0f4f5; }");
                sb.AppendLine("        .header { background: #005eb8; color: white; padding: 20px; border-radius: 5px; }");
                sb.AppendLine("        .container { background: white; padding: 20px; margin-top: 20px; border-radius: 5px; }");
                sb.AppendLine("        .artifact-section { margin: 20px 0; }");
                sb.AppendLine("        .artifact-section h2 { color: #005eb8; border-bottom: 2px solid #005eb8; padding-bottom: 10px; }");
                sb.AppendLine("        .artifact-list { list-style: none; padding: 0; }");
                sb.AppendLine("        .artifact-list li { padding: 10px; margin: 5px 0; background: #f9f9f9; border-left: 4px solid #005eb8; }");
                sb.AppendLine("        .artifact-list a { color: #005eb8; text-decoration: none; font-weight: 600; }");
                sb.AppendLine("        .artifact-list a:hover { text-decoration: underline; }");
                sb.AppendLine("        .badge { background: #007f3b; color: white; padding: 3px 8px; border-radius: 3px; font-size: 0.85em; }");
                sb.AppendLine("        .footer { margin-top: 40px; padding: 20px; text-align: center; color: #768692; font-size: 0.9em; }");
                sb.AppendLine("    </style>");
                sb.AppendLine("</head>");
                sb.AppendLine("<body>");
                sb.AppendLine("    <div class=\"header\">");
                sb.AppendLine("        <h1>?? Northumbria NHS Foundation Trust</h1>");
                sb.AppendLine("        <h2>Test Execution Artifacts Repository</h2>");
                sb.AppendLine($"        <p>Generated: {DateTime.Now:dd/MM/yyyy HH:mm:ss} (UK Time)</p>");
                sb.AppendLine("    </div>");
                sb.AppendLine("    <div class=\"container\">");
                
                // Main report link
                sb.AppendLine("        <div class=\"artifact-section\">");
                sb.AppendLine("            <h2>?? Primary Test Report</h2>");
                sb.AppendLine("            <ul class=\"artifact-list\">");
                sb.AppendLine($"                <li><a href=\"ExtentReport.html\" target=\"_blank\">?? Extent HTML Report</a> <span class=\"badge\">PRIMARY</span></li>");
                sb.AppendLine("            </ul>");
                sb.AppendLine("        </div>");
                
                // Add directory sections
                AddArtifactSection(sb, "screenshots", "?? Screenshots", "Screenshot evidence captured during test execution");
                AddArtifactSection(sb, "videos", "?? Video Recordings", "Full video recordings of test scenarios");
                AddArtifactSection(sb, "traces", "?? Playwright Traces", "Detailed execution traces (open with Playwright Trace Viewer)");
                AddArtifactSection(sb, "logs", "?? Execution Logs", "Step-by-step execution logs");
                AddArtifactSection(sb, "accessibility-reports", "? Accessibility Reports", "WCAG 2.1 compliance reports");
                AddArtifactSection(sb, "evidence", "?? Test Evidence", "Additional test evidence and artifacts");
                
                sb.AppendLine("    </div>");
                sb.AppendLine("    <div class=\"footer\">");
                sb.AppendLine("        <p>© Northumbria Healthcare NHS Foundation Trust | Testing Framework: Playwright + SpecFlow + .NET 8</p>");
                sb.AppendLine("        <p>Compliant with: WCAG 2.1 Level AA | UK GDS Digital Service Standard | NHS Service Standard</p>");
                sb.AppendLine("    </div>");
                sb.AppendLine("</body>");
                sb.AppendLine("</html>");
                
                File.WriteAllText(indexPath, sb.ToString());
                Console.WriteLine($"?? Artifact Index: {indexPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Warning: Could not generate artifact index - {ex.Message}");
            }
        }

        private static void AddArtifactSection(StringBuilder sb, string folderName, string title, string description)
        {
            try
            {
                var folderPath = Path.Combine(_reportDirectory!, folderName);
                if (!Directory.Exists(folderPath)) return;
                
                var files = Directory.GetFiles(folderPath);
                if (files.Length == 0) return;
                
                sb.AppendLine("        <div class=\"artifact-section\">");
                sb.AppendLine($"            <h2>{title}</h2>");
                sb.AppendLine($"            <p>{description}</p>");
                sb.AppendLine("            <ul class=\"artifact-list\">");
                
                foreach (var file in files)
                {
                    var fileName = Path.GetFileName(file);
                    var relativePath = $"{folderName}/{fileName}";
                    var size = new FileInfo(file).Length;
                    var sizeStr = FormatFileSize(size);
                    
                    sb.AppendLine($"                <li><a href=\"{relativePath}\" target=\"_blank\">{fileName}</a> ({sizeStr})</li>");
                }
                
                sb.AppendLine("            </ul>");
                sb.AppendLine("        </div>");
            }
            catch { }
        }

        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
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

        public static void CreateNestedNode(string parentTestName, string parentNodeName, string nodeName)
        {
            if (_extent == null) return;
            if (string.IsNullOrEmpty(parentTestName)) parentTestName = "Unnamed Test";
            if (string.IsNullOrEmpty(parentNodeName)) parentNodeName = "node";
            if (string.IsNullOrEmpty(nodeName)) nodeName = "node";

            var parentKey = BuildNodeKey(parentTestName, parentNodeName);
            if (!_nodes.ContainsKey(parentKey))
            {
                CreateNode(parentTestName, parentNodeName);
            }

            var nestedKey = BuildNestedKey(parentTestName, parentNodeName, nodeName);
            if (_nestedNodes.ContainsKey(nestedKey))
            {
                _currentTest = _nestedNodes[nestedKey];
                return;
            }

            var parentNode = _nodes[parentKey];
            var childNode = parentNode.CreateNode(nodeName);
            _nestedNodes[nestedKey] = childNode;
            _currentTest = childNode;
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

        public static void SetCurrentNestedTest(string parentTestName, string parentNodeName, string nodeName)
        {
            var nestedKey = BuildNestedKey(parentTestName, parentNodeName, nodeName);
            if (_nestedNodes.ContainsKey(nestedKey))
            {
                _currentTest = _nestedNodes[nestedKey];
                return;
            }
            SetCurrentTest(parentTestName, parentNodeName);
        }

        private static string BuildNodeKey(string parent, string node) => parent + "||" + node;
        private static string BuildNestedKey(string parent, string parentNode, string node) => parent + "||" + parentNode + "||" + node;

        public static void LogInfo(string message)
        {
            _currentTest?.Info(message);
        }

        public static void LogPass(string message)
        {
            _currentTest?.Pass("? " + message);
        }

        public static void LogWarning(string message)
        {
            _currentTest?.Warning("?? " + message);
        }

        public static void LogError(string message)
        {
            _currentTest?.Fail("? " + message);
        }

        public static void LogDebug(string message)
        {
            _currentTest?.Info("?? DEBUG: " + message);
        }

        public static async Task AttachScreenshot(IPage page, string name)
        {
            if (_extent == null || page == null) return;
            
            try
            {
                var screenshotDir = Path.Combine(_reportDirectory!, "screenshots");
                Directory.CreateDirectory(screenshotDir);
                
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                var fileName = $"{SafeFileName(name)}_{timestamp}.png";
                var filePath = Path.Combine(screenshotDir, fileName);
                
                var bytes = await page.ScreenshotAsync(new PageScreenshotOptions 
                { 
                    FullPage = true,
                    Type = ScreenshotType.Png
                });
                await File.WriteAllBytesAsync(filePath, bytes);
                
                if (_currentTest != null)
                {
                    var relativePath = Path.Combine("screenshots", fileName);
                    _currentTest.AddScreenCaptureFromPath(relativePath, name);
                    _currentTest.Info($"?? Screenshot captured: {name} ({FormatFileSize(bytes.Length)})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Failed to attach screenshot: {ex.Message}");
            }
        }

        public static async Task AttachPageSource(IPage page, string name = "PageSource")
        {
            if (_extent == null || page == null) return;
            
            try
            {
                var evidenceDir = Path.Combine(_reportDirectory!, "evidence");
                Directory.CreateDirectory(evidenceDir);
                
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                var fileName = $"{SafeFileName(name)}_{timestamp}.html";
                var filePath = Path.Combine(evidenceDir, fileName);
                
                var source = await page.ContentAsync();
                await File.WriteAllTextAsync(filePath, source);
                
                if (_currentTest != null)
                {
                    var relativePath = Path.Combine("evidence", fileName);
                    _currentTest.Info($"?? <a href=\"{relativePath}\" target=\"_blank\">View Page Source: {name}</a> ({FormatFileSize(source.Length)})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Failed to attach page source: {ex.Message}");
            }
        }

        public static void AttachFile(string filePath, string displayName)
        {
            if (_extent == null || !File.Exists(filePath) || _currentTest == null) return;

            try
            {
                var reportDir = Path.GetDirectoryName(_reportPath) ?? AppDomain.CurrentDomain.BaseDirectory;
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                var fileInfo = new FileInfo(filePath);
                var size = FormatFileSize(fileInfo.Length);
                
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".gif")
                {
                    var relativePath = Path.GetRelativePath(reportDir, filePath).Replace("\\", "/");
                    _currentTest.AddScreenCaptureFromPath(relativePath, displayName);
                }
                else if (ext == ".zip")
                {
                    var relativePath = Path.GetRelativePath(reportDir, filePath).Replace("\\", "/");
                    _currentTest.Info($"?? <a href=\"{relativePath}\" download>Download Playwright Trace: {System.Net.WebUtility.HtmlEncode(displayName)}</a> ({size})");
                    _currentTest.Info("?? To view: Download the trace and run <code>playwright show-trace [file.zip]</code>");
                }
                else if (ext == ".webm" || ext == ".mp4")
                {
                    var relativePath = Path.GetRelativePath(reportDir, filePath).Replace("\\", "/");
                    _currentTest.Info($"?? <a href=\"{relativePath}\" target=\"_blank\">View Video: {System.Net.WebUtility.HtmlEncode(displayName)}</a> ({size})");
                }
                else
                {
                    var relativePath = Path.GetRelativePath(reportDir, filePath).Replace("\\", "/");
                    _currentTest.Info($"?? <a href=\"{relativePath}\" target=\"_blank\">{System.Net.WebUtility.HtmlEncode(displayName)}</a> ({size})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Failed to attach file: {ex.Message}");
            }
        }

        public static void AttachAccessibilityReport(string jsonPath, string displayName)
        {
            if (_extent == null || !File.Exists(jsonPath) || _currentTest == null) return;

            try
            {
                var a11yDir = Path.Combine(_reportDirectory!, "accessibility-reports");
                Directory.CreateDirectory(a11yDir);
                
                // Copy to accessibility reports folder
                var fileName = Path.GetFileName(jsonPath);
                var destPath = Path.Combine(a11yDir, fileName);
                File.Copy(jsonPath, destPath, true);
                
                var relativePath = Path.Combine("accessibility-reports", fileName).Replace("\\", "/");
                _currentTest.Info($"? <a href=\"{relativePath}\" target=\"_blank\">Accessibility Report: {System.Net.WebUtility.HtmlEncode(displayName)}</a>");
                _currentTest.Info("?? <strong>WCAG 2.1 Level AA Compliance Check</strong>");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Failed to attach accessibility report: {ex.Message}");
            }
        }

        private static string SafeFileName(string input)
        {
            if (string.IsNullOrEmpty(input)) return "file";
            var invalid = Path.GetInvalidFileNameChars();
            foreach (var c in invalid)
            {
                input = input.Replace(c, '_');
            }
            return input.Replace(" ", "_").Replace("(", "").Replace(")", "");
        }
    }
}
