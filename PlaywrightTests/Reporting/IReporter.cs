using AventStack.ExtentReports;
using Microsoft.Playwright;

namespace PlaywrightTests.Reporting
{
    /// <summary>
    /// Interface for test reporting and logging
    /// Supports both logging and visual reporting (e.g., ExtentReports)
    /// </summary>
    public interface IReporter
    {
        // Test lifecycle methods
        void OnTestStart(string testName, string description = "");
        void OnTestEnd(string testName, TestStatus status, string message = "");
        
        // Step logging
        void LogStep(string message, LogLevel level = LogLevel.Info);
        void LogStepWithScreenshot(string message, string screenshotPath, LogLevel level = LogLevel.Info);
        void LogStepWithScreenshot(string message, byte[] screenshotBytes, LogLevel level = LogLevel.Info);
        
        // Status-specific logging
        void LogPass(string message);
        void LogFail(string message, string? stackTrace = null);
        void LogWarning(string message);
        void LogInfo(string message);
        void LogDebug(string message);
        void LogSkip(string message);
        
        // Screenshot handling
        void AttachScreenshot(string screenshotPath, string title = "Screenshot");
        void AttachScreenshot(byte[] screenshotBytes, string title = "Screenshot");
        
        // Video handling
        void AttachVideo(string videoPath, string title = "Test Recording");
        
        // Data/JSON logging
        void LogJson(string json, string title = "JSON Data");
        void LogTable(Dictionary<string, string> data, string title = "Data");
        
        // Exceptions
        void LogException(Exception exception);
        
        // Reporting finalization
        void Flush();
        
        // Categories and tags
        void AssignCategory(string category);
        void AssignAuthor(string author);
    }

    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error,
        Pass,
        Fail,
        Skip
    }

    public enum TestStatus
    {
        Pass,
        Fail,
        Skip,
        Warning
    }
}

