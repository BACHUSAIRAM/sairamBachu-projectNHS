using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Collections.Generic;
using System;
using System.IO;

namespace PlaywrightTests.Configuration
{
    public class TestConfiguration
    {
        private static IConfiguration? _configuration;
        private static TestConfiguration? _instance;

        public string EnvironmentName { get; private set; } = "local";
        public string BaseUrl { get; private set; } = "https://www.northumbria.nhs.uk/";
        public string Browser { get; private set; } = "chrome";
        public bool Headless { get; private set; } = true;
        public int Timeout { get; private set; } = 30000;
        public int ImplicitWait { get; private set; } = 10000;
        public int SlowMo { get; private set; } = 50;
        public bool DevTools { get; private set; } = false;
        public bool ScreenshotOnFailure { get; private set; } = true;
        public List<string> SearchTerms { get; private set; } = new();

        // Multi-browser support
        public bool MultibrowserEnabled { get; private set; } = false;
        public List<string> Browsers { get; private set; } = new() { "firefox", "chrome", "msedge" };

        /// <summary>
        /// Get singleton instance of TestConfiguration
        /// </summary>
        public static TestConfiguration Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new TestConfiguration();
                    _instance.LoadConfiguration();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Load configuration from appsettings based on environment
        /// </summary>
        private void LoadConfiguration()
        {
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") 
                           ?? Environment.GetEnvironmentVariable("TEST_ENVIRONMENT")
                           ?? "local";

            var builder = new ConfigurationBuilder()
                .SetBasePath(GetBasePath())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            // Add environment-specific config if it exists
            if (!environment.Equals("local", StringComparison.OrdinalIgnoreCase))
            {
                builder.AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true);
            }

            // Add environment variables to override
            builder.AddEnvironmentVariables();

            _configuration = builder.Build();

            // Load values from configuration
            EnvironmentName = environment;
            BaseUrl = _configuration["TestEnvironment:BaseUrl"] ?? BaseUrl;
            Browser = _configuration["TestEnvironment:Browser"] ?? Browser;
            Headless = bool.Parse(_configuration["TestEnvironment:Headless"] ?? Headless.ToString());
            Timeout = int.Parse(_configuration["TestEnvironment:Timeout"] ?? Timeout.ToString());
            ImplicitWait = int.Parse(_configuration["TestEnvironment:ImplicitWait"] ?? ImplicitWait.ToString());
            SlowMo = int.Parse(_configuration["Playwright:SlowMo"] ?? SlowMo.ToString());
            DevTools = bool.Parse(_configuration["Playwright:DevTools"] ?? DevTools.ToString());
            ScreenshotOnFailure = bool.Parse(_configuration["Reporting:ScreenshotOnFailure"] ?? ScreenshotOnFailure.ToString());

            // Load search terms
            var searchTerms = _configuration.GetSection("TestData:SearchTerms").Get<List<string>>();
            SearchTerms = searchTerms ?? new List<string> { "covid", "appointments" };

            // Load multibrowser settings
            if (bool.TryParse(_configuration["TestEnvironment:MultibrowserEnabled"], out var mbEnabled))
            {
                MultibrowserEnabled = mbEnabled;
            }

            var browsersSection = _configuration.GetSection("TestEnvironment:Browsers").Get<string[]>();
            if (browsersSection != null && browsersSection.Length > 0)
            {
                Browsers = new List<string>(browsersSection);
            }

            // Environment variable overrides
            var envSingleBrowser = Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSER");
            if (!string.IsNullOrEmpty(envSingleBrowser)) Browser = envSingleBrowser;

            var envMultibrowser = Environment.GetEnvironmentVariable("PLAYWRIGHT_MULTIBROWSER");
            if (!string.IsNullOrEmpty(envMultibrowser) && (envMultibrowser == "1" || envMultibrowser.Equals("true", StringComparison.OrdinalIgnoreCase)))
            {
                MultibrowserEnabled = true;
            }

            var envBrowsers = Environment.GetEnvironmentVariable("PLAYWRIGHT_BROWSERS");
            if (!string.IsNullOrEmpty(envBrowsers))
            {
                var list = envBrowsers.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (list.Length > 0) Browsers = new List<string>(list);
            }
        }

        /// <summary>
        /// Get the base path for configuration files
        /// </summary>
        private string GetBasePath()
        {
            var assemblyLocation = Assembly.GetExecutingAssembly().Location;
            return Path.GetDirectoryName(assemblyLocation) ?? AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>
        /// Reset configuration (useful for testing)
        /// </summary>
        public static void Reset()
        {
            _configuration = null;
            _instance = null;
        }

        /// <summary>
        /// Get raw configuration for advanced usage
        /// </summary>
        public static IConfiguration GetConfiguration()
        {
            if (_configuration == null)
            {
                Instance.LoadConfiguration();
            }
            return _configuration!;
        }

        public override string ToString()
        {
            return $"Environment: {EnvironmentName}, BaseUrl: {BaseUrl}, Browser: {Browser}, Headless: {Headless}, Multibrowser: {MultibrowserEnabled}";
        }
    }
}
