/*
 * ============================================================================
 * Project: Northumbria Healthcare NHS Foundation Trust - Test Automation
 * File: TestConfiguration.cs
 * Purpose: Singleton configuration manager for test environment settings
 * 
 * Description:
 * This class provides centralised configuration management for the test
 * automation framework, following UK GDS (Government Digital Service)
 * standards and NHS Digital guidelines. It implements the Singleton pattern
 * to ensure consistent configuration throughout the test run.
 * 
 * Configuration is loaded from:
 * 1. appsettings.json (base configuration)
 * 2. appsettings.{environment}.json (environment-specific overrides)
 * 3. Environment variables (highest priority overrides)
 * 
 * Standards Compliance:
 * - UK GDS Digital Service Standard
 * - NHS Digital Technology Standards
 * - ISO/IEC 25010:2011 (Software Quality)
 * 
 * Author: SAIRAM BACHU
 * Organisation: Northumbria Healthcare NHS Foundation Trust
 * Last Modified: January 2025
 * Version: 3.0.0
 * ============================================================================
 */

using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace PlaywrightTests.Configuration
{
    /// <summary>
    /// Manages test configuration - singleton pattern
    /// Based on Microsoft.Extensions.Configuration for flexibility
    /// </summary>
    public class TestConfiguration
    {
        private static IConfiguration? _configuration;
        private static TestConfiguration? _instance;
        private static readonly object _lock = new object();

        // Core settings - these are the most commonly used ones
        public string EnvironmentName { get; private set; } = "local";
        public string BaseUrl { get; private set; } = "https://www.northumbria.nhs.uk/";
        public string Browser { get; private set; } = "chrome";
        public bool Headless { get; private set; } = false;
        public int Timeout { get; private set; } = 30000;  // 30 seconds - works for most pages
        public int ImplicitWait { get; private set; } = 10000;
        
        // Playwright specific settings
        public int SlowMo { get; private set; } = 50;  // Slight delay helps with flaky tests
        public bool DevTools { get; private set; } = false;
        public int ViewportWidth { get; private set; } = 1920;
        public int ViewportHeight { get; private set; } = 1080;
        public bool UseFullWindow { get; private set; } = true;
        
        // Reporting options
        public bool ScreenshotOnFailure { get; private set; } = true;
        public List<string> SearchTerms { get; private set; } = new();
        
        // Multi-browser support - added this for cross-browser testing
        public bool MultibrowserEnabled { get; private set; } = false;
        public List<string> Browsers { get; private set; } = new() { "firefox", "chrome", "msedge" };
        
        // Evidence/artifact settings - UK GDS compliance requirements
        public bool AttachArtifactsOnSuccess { get; private set; } = false;  // Only on failure by default to save space
        public bool AttachThumbnails { get; private set; } = true;
        public int ThumbnailMaxWidth { get; private set; } = 400;
        public int ThumbnailMaxHeight { get; private set; } = 300;

        /// <summary>
        /// Singleton instance - thread-safe using double-check locking
        /// </summary>
        public static TestConfiguration Instance
        {
            get
            {
                // Double-check locking for thread safety
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new TestConfiguration();
                            _instance.LoadConfiguration();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Load configuration from appsettings files and environment variables
        /// Priority: env vars > environment-specific json > base json
        /// </summary>
        private void LoadConfiguration()
        {
            // Check environment - supports both DOTNET_ENVIRONMENT and TEST_ENVIRONMENT
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") 
                           ?? Environment.GetEnvironmentVariable("TEST_ENVIRONMENT")
                           ?? "local";

            // Build configuration hierarchy
            var builder = new ConfigurationBuilder()
                .SetBasePath(GetBasePath())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            // Add environment-specific config if not local
            if (!environment.Equals("local", StringComparison.OrdinalIgnoreCase))
            {
                builder.AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true);
            }

            // Environment variables take precedence - prefix with NTEST_ to avoid conflicts
            builder.AddEnvironmentVariables("NTEST_");

            _configuration = builder.Build();

            // Load all values
            LoadConfigurationValues(environment);
            
            // Apply Playwright-specific env var overrides
            ApplyEnvironmentVariableOverrides();
        }

        private void LoadConfigurationValues(string environment)
        {
            EnvironmentName = environment;
            
            // Core test environment settings
            BaseUrl = _configuration["TestEnvironment:BaseUrl"] ?? BaseUrl;
            Browser = _configuration["TestEnvironment:Browser"] ?? Browser;
            Headless = bool.Parse(_configuration["TestEnvironment:Headless"] ?? Headless.ToString());
            Timeout = int.Parse(_configuration["TestEnvironment:Timeout"] ?? Timeout.ToString());
            ImplicitWait = int.Parse(_configuration["TestEnvironment:ImplicitWait"] ?? ImplicitWait.ToString());

            // Playwright settings
            SlowMo = int.Parse(_configuration["Playwright:SlowMo"] ?? SlowMo.ToString());
            DevTools = bool.Parse(_configuration["Playwright:DevTools"] ?? DevTools.ToString());
            ViewportWidth = int.Parse(_configuration["Playwright:ViewportWidth"] ?? ViewportWidth.ToString());
            ViewportHeight = int.Parse(_configuration["Playwright:ViewportHeight"] ?? ViewportHeight.ToString());
            UseFullWindow = bool.Parse(_configuration["Playwright:UseFullWindow"] ?? UseFullWindow.ToString());

            // Reporting
            ScreenshotOnFailure = bool.Parse(_configuration["Reporting:ScreenshotOnFailure"] ?? ScreenshotOnFailure.ToString());

            // Test data - TODO: Consider moving this to a separate data file
            var searchTerms = _configuration.GetSection("TestData:SearchTerms").Get<List<string>>();
            SearchTerms = searchTerms ?? new List<string> { "covid", "appointments" };

            // Load multi-browser settings
            LoadMultiBrowserSettings();
            
            // Load reporting attachment settings
            LoadReportingSettings();
        }

        private void LoadMultiBrowserSettings()
        {
            // Check if multi-browser mode is enabled
            if (bool.TryParse(_configuration["TestEnvironment:MultibrowserEnabled"], out var mbEnabled))
            {
                MultibrowserEnabled = mbEnabled;
            }

            // Get list of browsers to test
            var browsersSection = _configuration.GetSection("TestEnvironment:Browsers").Get<string[]>();
            if (browsersSection != null && browsersSection.Length > 0)
            {
                Browsers = new List<string>(browsersSection);
            }
        }

        private void LoadReportingSettings()
        {
            // Evidence attachment settings - important for audit trail
            if (bool.TryParse(_configuration["Reporting:AttachArtifactsOnSuccess"], out var attachOnSuccess))
            {
                AttachArtifactsOnSuccess = attachOnSuccess;
            }
            
            if (bool.TryParse(_configuration["Reporting:AttachThumbnails"], out var attachThumbs))
            {
                AttachThumbnails = attachThumbs;
            }
            
            // Thumbnail dimensions
            if (int.TryParse(_configuration["Reporting:ThumbnailMaxWidth"], out var tW))
            {
                ThumbnailMaxWidth = tW;
            }
            
            if (int.TryParse(_configuration["Reporting:ThumbnailMaxHeight"], out var tH))
            {
                ThumbnailMaxHeight = tH;
            }
        }

        /// <summary>
        /// Apply environment variable overrides for Playwright settings
        /// These don't use the NTEST_ prefix for convenience
        /// </summary>
        private void ApplyEnvironmentVariableOverrides()
        {
            // Quick browser switch via env var
            var envSingleBrowser = Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSER");
            if (!string.IsNullOrEmpty(envSingleBrowser))
            {
                Browser = envSingleBrowser;
            }

            // Enable multi-browser mode
            var envMultibrowser = Environment.GetEnvironmentVariable("PLAYWRIGHT_MULTIBROWSER");
            if (!string.IsNullOrEmpty(envMultibrowser) && 
                (envMultibrowser == "1" || envMultibrowser.Equals("true", StringComparison.OrdinalIgnoreCase)))
            {
                MultibrowserEnabled = true;
            }

            // Comma-separated browser list
            var envBrowsers = Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSERS");
            if (!string.IsNullOrEmpty(envBrowsers))
            {
                var list = envBrowsers.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (list.Length > 0)
                {
                    Browsers = new List<string>(list);
                }
            }
        }

        private string GetBasePath()
        {
            // Get the directory where the test assembly is located
            var assemblyLocation = Assembly.GetExecutingAssembly().Location;
            return Path.GetDirectoryName(assemblyLocation) ?? AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>
        /// Reset singleton - mainly for testing, don't use in production
        /// </summary>
        public static void Reset()
        {
            lock (_lock)
            {
                _configuration = null;
                _instance = null;
            }
        }

        public static IConfiguration GetConfiguration()
        {
            if (_configuration == null)
            {
                var _ = Instance;  // Force init
            }
            return _configuration!;
        }

        public override string ToString()
        {
            return $"Env: {EnvironmentName}, URL: {BaseUrl}, Browser: {Browser}, Headless: {Headless}";
        }
    }
}
