using AventStack.ExtentReports;
using AventStack.ExtentReports.MarkupUtils;
using System;
using System.Collections.Generic;
using System.IO;

namespace PlaywrightTests.Reporting
{
    /// <summary>
    /// ExtentReports-based reporter for rich HTML reports
    /// </summary>
    public class ExtentReporter : IReporter
    {
        private readonly ExtentTest _test;
        private readonly bool _attachScreenshotsAsBase64;

        public ExtentReporter(ExtentTest test, bool attachScreenshotsAsBase64 = false)
        {
            _test = test ?? throw new ArgumentNullException(nameof(test));
            _attachScreenshotsAsBase64 = attachScreenshotsAsBase64;
        }

        public void OnTestStart(string testName, string description = "")
        {
            if (!string.IsNullOrEmpty(description))
            {
                _test.Info($"<b>Test:</b> {testName}");
                _test.Info($"<b>Description:</b> {description}");
            }
        }

        public void OnTestEnd(string testName, TestStatus status, string message = "")
        {
            var statusEmoji = status switch
            {
                TestStatus.Pass => "✅",
                TestStatus.Fail => "❌",
                TestStatus.Skip => "⏭️",
                TestStatus.Warning => "⚠️",
                _ => "❓"
            };

            var statusMessage = $"{statusEmoji} <b>Test {status}</b>";
            if (!string.IsNullOrEmpty(message))
            {
                statusMessage += $": {message}";
            }

            switch (status)
            {
                case TestStatus.Pass:
                    _test.Pass(statusMessage);
                    break;
                case TestStatus.Fail:
                    _test.Fail(statusMessage);
                    break;
                case TestStatus.Skip:
                    _test.Skip(statusMessage);
                    break;
                case TestStatus.Warning:
                    _test.Warning(statusMessage);
                    break;
            }
        }

        public void LogStep(string message, LogLevel level = LogLevel.Info)
        {
            var icon = level switch
            {
                LogLevel.Debug => "🔍",
                LogLevel.Info => "ℹ️",
                LogLevel.Warning => "⚠️",
                LogLevel.Error => "❌",
                LogLevel.Pass => "✅",
                LogLevel.Fail => "❌",
                LogLevel.Skip => "⏭️",
                _ => "📝"
            };

            var formattedMessage = $"{icon} {message}";

            switch (level)
            {
                case LogLevel.Pass:
                    _test.Pass(formattedMessage);
                    break;
                case LogLevel.Fail:
                case LogLevel.Error:
                    _test.Fail(formattedMessage);
                    break;
                case LogLevel.Warning:
                    _test.Warning(formattedMessage);
                    break;
                case LogLevel.Skip:
                    _test.Skip(formattedMessage);
                    break;
                case LogLevel.Debug:
                case LogLevel.Info:
                default:
                    _test.Info(formattedMessage);
                    break;
            }
        }

        public void LogStepWithScreenshot(string message, string screenshotPath, LogLevel level = LogLevel.Info)
        {
            LogStep(message, level);
            AttachScreenshot(screenshotPath, message);
        }

        public void LogStepWithScreenshot(string message, byte[] screenshotBytes, LogLevel level = LogLevel.Info)
        {
            LogStep(message, level);
            AttachScreenshot(screenshotBytes, message);
        }

        public void LogPass(string message) => _test.Pass($"✅ {message}");

        public void LogFail(string message, string? stackTrace = null)
        {
            _test.Fail($"❌ {message}");
            if (!string.IsNullOrEmpty(stackTrace))
            {
                _test.Fail($"<pre>{stackTrace}</pre>");
            }
        }

        public void LogWarning(string message) => _test.Warning($"⚠️ {message}");
        public void LogInfo(string message) => _test.Info($"ℹ️ {message}");
        public void LogDebug(string message) => _test.Info($"🔍 {message}");
        public void LogSkip(string message) => _test.Skip($"⏭️ {message}");

        public void AttachScreenshot(string screenshotPath, string title = "Screenshot")
        {
            if (File.Exists(screenshotPath))
            {
                if (_attachScreenshotsAsBase64)
                {
                    var bytes = File.ReadAllBytes(screenshotPath);
                    AttachScreenshot(bytes, title);
                }
                else
                {
                    _test.Info($"📸 {title}", MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
                }
            }
            else
            {
                _test.Warning($"Screenshot not found: {screenshotPath}");
            }
        }

        public void AttachScreenshot(byte[] screenshotBytes, string title = "Screenshot")
        {
            var base64 = Convert.ToBase64String(screenshotBytes);
            _test.Info($"📸 {title}", MediaEntityBuilder.CreateScreenCaptureFromBase64String(base64).Build());
        }

        public void AttachVideo(string videoPath, string title = "Test Recording")
        {
            if (File.Exists(videoPath))
            {
                _test.Info($"🎥 <a href='{videoPath}' target='_blank'>{title}</a>");
            }
            else
            {
                _test.Warning($"Video not found: {videoPath}");
            }
        }

        public void LogJson(string json, string title = "JSON Data")
        {
            _test.Info($"📄 {title}");
            _test.Info($"<pre><code>{System.Net.WebUtility.HtmlEncode(json)}</code></pre>");
        }

        public void LogTable(Dictionary<string, string> data, string title = "Data")
        {
            _test.Info($"📊 {title}");
            var tableHtml = "<table border='1' cellpadding='5' cellspacing='0'>";
            tableHtml += "<thead><tr><th>Key</th><th>Value</th></tr></thead><tbody>";
            
            foreach (var kvp in data)
            {
                tableHtml += $"<tr><td>{System.Net.WebUtility.HtmlEncode(kvp.Key)}</td><td>{System.Net.WebUtility.HtmlEncode(kvp.Value)}</td></tr>";
            }
            
            tableHtml += "</tbody></table>";
            _test.Info(tableHtml);
        }

        public void LogException(Exception exception)
        {
            _test.Fail($"💥 <b>Exception:</b> {exception.GetType().Name}");
            _test.Fail($"<b>Message:</b> {exception.Message}");
            _test.Fail($"<pre>{exception.StackTrace}</pre>");
            
            if (exception.InnerException != null)
            {
                _test.Fail($"<b>Inner Exception:</b> {exception.InnerException.Message}");
            }
        }

        public void Flush()
        {
            // ExtentReports handles flushing at the report level, not test level
        }

        public void AssignCategory(string category)
        {
            _test.AssignCategory(category);
        }

        public void AssignAuthor(string author)
        {
            _test.AssignAuthor(author);
        }
    }
}

