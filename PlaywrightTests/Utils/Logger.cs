using PlaywrightTests.Reporting;
using Microsoft.Playwright;

namespace PlaywrightTests.Utils
{
    /// <summary>
    /// Static logger that uses the new IReporter interface
    /// Provides convenient logging methods for tests
    /// </summary>
    public static class Logger
    {
        private static AsyncLocal<IReporter?> _reporter = new AsyncLocal<IReporter?>();

        public static void SetReporter(IReporter reporter)
        {
            _reporter.Value = reporter;
        }

        public static void Clear()
        {
            _reporter.Value = null;
        }

        public static void Info(string message)
        {
            _reporter.Value?.LogInfo(message);
        }

        public static void Debug(string message)
        {
            _reporter.Value?.LogDebug(message);
        }

        public static void Warn(string message)
        {
            _reporter.Value?.LogWarning(message);
        }

        public static void Error(string message)
        {
            _reporter.Value?.LogFail(message);
        }

        public static void Pass(string message)
        {
            _reporter.Value?.LogPass(message);
        }

        public static void Fail(string message, string? stackTrace = null)
        {
            _reporter.Value?.LogFail(message, stackTrace);
        }

        public static void Skip(string message)
        {
            _reporter.Value?.LogSkip(message);
        }

        public static async Task InfoWithScreenshotAsync(IPage page, string message)
        {
            try
            {
                var bytes = await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
                _reporter.Value?.LogStepWithScreenshot(message, bytes, LogLevel.Info);
            }
            catch (Exception ex)
            {
                _reporter.Value?.LogWarning($"Failed to capture screenshot for '{message}': {ex.Message}");
            }
        }

        public static async Task PassWithScreenshotAsync(IPage page, string message)
        {
            try
            {
                var bytes = await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
                _reporter.Value?.LogStepWithScreenshot(message, bytes, LogLevel.Pass);
            }
            catch (Exception ex)
            {
                _reporter.Value?.LogWarning($"Failed to capture screenshot for '{message}': {ex.Message}");
            }
        }

        public static async Task FailWithScreenshotAsync(IPage page, string message)
        {
            try
            {
                var bytes = await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
                _reporter.Value?.LogStepWithScreenshot(message, bytes, LogLevel.Fail);
            }
            catch (Exception ex)
            {
                _reporter.Value?.LogWarning($"Failed to capture screenshot for '{message}': {ex.Message}");
            }
        }

        public static void AttachScreenshot(string screenshotPath, string title = "Screenshot")
        {
            _reporter.Value?.AttachScreenshot(screenshotPath, title);
        }

        public static void AttachScreenshot(byte[] screenshotBytes, string title = "Screenshot")
        {
            _reporter.Value?.AttachScreenshot(screenshotBytes, title);
        }

        public static void AttachVideo(string videoPath, string title = "Test Recording")
        {
            _reporter.Value?.AttachVideo(videoPath, title);
        }

        public static void LogJson(string json, string title = "JSON Data")
        {
            _reporter.Value?.LogJson(json, title);
        }

        public static void LogTable(Dictionary<string, string> data, string title = "Data")
        {
            _reporter.Value?.LogTable(data, title);
        }

        public static void LogException(Exception exception)
        {
            _reporter.Value?.LogException(exception);
        }

        public static async Task RunAndLogAsync(IPage page, string description, Func<Task> action)
        {
            await action();
            await InfoWithScreenshotAsync(page, description);
        }
    }
}


