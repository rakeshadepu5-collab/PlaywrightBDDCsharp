using AventStack.ExtentReports;
using System;
using System.Collections.Generic;

namespace PlaywrightTests.Reporting
{
    /// <summary>
    /// Factory for creating and managing reporters
    /// Centralizes reporter configuration and creation
    /// </summary>
    public static class ReporterFactory
    {
        private static readonly Dictionary<string, IReporter> _reporters = new();
        private static ReporterConfiguration _configuration = new();

        public static void Configure(Action<ReporterConfiguration> configure)
        {
            configure?.Invoke(_configuration);
        }

        /// <summary>
        /// Creates a composite reporter with Console + ExtentReports (default setup)
        /// </summary>
        public static IReporter CreateDefaultReporter(ExtentTest extentTest)
        {
            var reporters = new List<IReporter>();

            if (_configuration.EnableConsoleReporter)
            {
                reporters.Add(new ConsoleReporter(
                    useColors: _configuration.ConsoleUseColors,
                    includeTimestamp: _configuration.ConsoleIncludeTimestamp));
            }

            if (_configuration.EnableExtentReporter && extentTest != null)
            {
                reporters.Add(new ExtentReporter(
                    extentTest,
                    attachScreenshotsAsBase64: _configuration.ExtentAttachScreenshotsAsBase64));
            }

            return new CompositeReporter(reporters);
        }

        /// <summary>
        /// Creates a console-only reporter
        /// </summary>
        public static IReporter CreateConsoleReporter()
        {
            return new ConsoleReporter(
                useColors: _configuration.ConsoleUseColors,
                includeTimestamp: _configuration.ConsoleIncludeTimestamp);
        }

        /// <summary>
        /// Creates an ExtentReports-only reporter
        /// </summary>
        public static IReporter CreateExtentReporter(ExtentTest extentTest)
        {
            if (extentTest == null)
                throw new ArgumentNullException(nameof(extentTest));

            return new ExtentReporter(
                extentTest,
                attachScreenshotsAsBase64: _configuration.ExtentAttachScreenshotsAsBase64);
        }

        /// <summary>
        /// Creates a composite reporter with specific reporters
        /// </summary>
        public static IReporter CreateCompositeReporter(params IReporter[] reporters)
        {
            return new CompositeReporter(reporters);
        }

        /// <summary>
        /// Stores a reporter with a key for later retrieval
        /// </summary>
        public static void RegisterReporter(string key, IReporter reporter)
        {
            _reporters[key] = reporter;
        }

        /// <summary>
        /// Retrieves a stored reporter by key
        /// </summary>
        public static IReporter? GetReporter(string key)
        {
            return _reporters.ContainsKey(key) ? _reporters[key] : null;
        }

        /// <summary>
        /// Clears all stored reporters
        /// </summary>
        public static void ClearReporters()
        {
            _reporters.Clear();
        }

        /// <summary>
        /// Resets configuration to defaults
        /// </summary>
        public static void ResetConfiguration()
        {
            _configuration = new ReporterConfiguration();
        }
    }

    /// <summary>
    /// Configuration options for reporters
    /// </summary>
    public class ReporterConfiguration
    {
        // Console Reporter Settings
        public bool EnableConsoleReporter { get; set; } = true;
        public bool ConsoleUseColors { get; set; } = true;
        public bool ConsoleIncludeTimestamp { get; set; } = true;

        // ExtentReports Settings
        public bool EnableExtentReporter { get; set; } = true;
        public bool ExtentAttachScreenshotsAsBase64 { get; set; } = false;

        // General Settings
        public bool EnableDebugLogging { get; set; } = false;
        public bool EnableVideoRecording { get; set; } = true;
        public bool EnableScreenshotOnEveryStep { get; set; } = true;
    }
}

