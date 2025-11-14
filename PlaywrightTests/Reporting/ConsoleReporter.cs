using System;
using System.Collections.Generic;

namespace PlaywrightTests.Reporting
{
    /// <summary>
    /// Console-based reporter for test execution
    /// Outputs formatted logs to the console
    /// </summary>
    public class ConsoleReporter : IReporter
    {
        private readonly bool _useColors;
        private readonly bool _includeTimestamp;

        public ConsoleReporter(bool useColors = true, bool includeTimestamp = true)
        {
            _useColors = useColors;
            _includeTimestamp = includeTimestamp;
        }

        public void OnTestStart(string testName, string description = "")
        {
            WriteLine($"▶️  TEST STARTED: {testName}", ConsoleColor.Cyan);
            if (!string.IsNullOrEmpty(description))
            {
                WriteLine($"   Description: {description}", ConsoleColor.Gray);
            }
            WriteLine(new string('-', 80), ConsoleColor.DarkGray);
        }

        public void OnTestEnd(string testName, TestStatus status, string message = "")
        {
            WriteLine(new string('-', 80), ConsoleColor.DarkGray);
            var statusIcon = status switch
            {
                TestStatus.Pass => "✅",
                TestStatus.Fail => "❌",
                TestStatus.Skip => "⏭️",
                TestStatus.Warning => "⚠️",
                _ => "❓"
            };
            
            var color = status switch
            {
                TestStatus.Pass => ConsoleColor.Green,
                TestStatus.Fail => ConsoleColor.Red,
                TestStatus.Skip => ConsoleColor.Yellow,
                TestStatus.Warning => ConsoleColor.DarkYellow,
                _ => ConsoleColor.White
            };

            WriteLine($"{statusIcon} TEST {status.ToString().ToUpper()}: {testName}", color);
            if (!string.IsNullOrEmpty(message))
            {
                WriteLine($"   Message: {message}", color);
            }
            Console.WriteLine();
        }

        public void LogStep(string message, LogLevel level = LogLevel.Info)
        {
            var prefix = level switch
            {
                LogLevel.Debug => "🔍 DEBUG",
                LogLevel.Info => "ℹ️  INFO",
                LogLevel.Warning => "⚠️  WARN",
                LogLevel.Error => "❌ ERROR",
                LogLevel.Pass => "✅ PASS",
                LogLevel.Fail => "❌ FAIL",
                LogLevel.Skip => "⏭️  SKIP",
                _ => "   "
            };

            var color = level switch
            {
                LogLevel.Debug => ConsoleColor.Gray,
                LogLevel.Info => ConsoleColor.White,
                LogLevel.Warning => ConsoleColor.Yellow,
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Pass => ConsoleColor.Green,
                LogLevel.Fail => ConsoleColor.Red,
                LogLevel.Skip => ConsoleColor.DarkYellow,
                _ => ConsoleColor.White
            };

            WriteLine($"{prefix}: {message}", color);
        }

        public void LogStepWithScreenshot(string message, string screenshotPath, LogLevel level = LogLevel.Info)
        {
            LogStep(message, level);
            WriteLine($"   📸 Screenshot: {screenshotPath}", ConsoleColor.DarkGray);
        }

        public void LogStepWithScreenshot(string message, byte[] screenshotBytes, LogLevel level = LogLevel.Info)
        {
            LogStep(message, level);
            WriteLine($"   📸 Screenshot captured ({screenshotBytes.Length} bytes)", ConsoleColor.DarkGray);
        }

        public void LogPass(string message) => LogStep(message, LogLevel.Pass);
        public void LogFail(string message, string? stackTrace = null)
        {
            LogStep(message, LogLevel.Fail);
            if (!string.IsNullOrEmpty(stackTrace))
            {
                WriteLine($"   Stack Trace:", ConsoleColor.DarkRed);
                WriteLine($"   {stackTrace}", ConsoleColor.DarkRed);
            }
        }
        public void LogWarning(string message) => LogStep(message, LogLevel.Warning);
        public void LogInfo(string message) => LogStep(message, LogLevel.Info);
        public void LogDebug(string message) => LogStep(message, LogLevel.Debug);
        public void LogSkip(string message) => LogStep(message, LogLevel.Skip);

        public void AttachScreenshot(string screenshotPath, string title = "Screenshot")
        {
            WriteLine($"📸 {title}: {screenshotPath}", ConsoleColor.DarkGray);
        }

        public void AttachScreenshot(byte[] screenshotBytes, string title = "Screenshot")
        {
            WriteLine($"📸 {title} captured ({screenshotBytes.Length} bytes)", ConsoleColor.DarkGray);
        }

        public void AttachVideo(string videoPath, string title = "Test Recording")
        {
            WriteLine($"🎥 {title}: {videoPath}", ConsoleColor.DarkGray);
        }

        public void LogJson(string json, string title = "JSON Data")
        {
            WriteLine($"📄 {title}:", ConsoleColor.Cyan);
            WriteLine(json, ConsoleColor.DarkGray);
        }

        public void LogTable(Dictionary<string, string> data, string title = "Data")
        {
            WriteLine($"📊 {title}:", ConsoleColor.Cyan);
            foreach (var kvp in data)
            {
                WriteLine($"   {kvp.Key}: {kvp.Value}", ConsoleColor.Gray);
            }
        }

        public void LogException(Exception exception)
        {
            WriteLine($"💥 EXCEPTION: {exception.GetType().Name}", ConsoleColor.Red);
            WriteLine($"   Message: {exception.Message}", ConsoleColor.Red);
            WriteLine($"   Stack Trace:", ConsoleColor.DarkRed);
            WriteLine($"   {exception.StackTrace}", ConsoleColor.DarkRed);
        }

        public void Flush()
        {
            // Console writes are immediate, no need to flush
        }

        public void AssignCategory(string category)
        {
            WriteLine($"🏷️  Category: {category}", ConsoleColor.DarkCyan);
        }

        public void AssignAuthor(string author)
        {
            WriteLine($"👤 Author: {author}", ConsoleColor.DarkCyan);
        }

        private void WriteLine(string message, ConsoleColor color)
        {
            var timestamp = _includeTimestamp ? $"[{DateTime.Now:HH:mm:ss.fff}] " : "";
            
            if (_useColors)
            {
                var originalColor = Console.ForegroundColor;
                Console.ForegroundColor = color;
                Console.WriteLine($"{timestamp}{message}");
                Console.ForegroundColor = originalColor;
            }
            else
            {
                Console.WriteLine($"{timestamp}{message}");
            }
        }
    }
}

