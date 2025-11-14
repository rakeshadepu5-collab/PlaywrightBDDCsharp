using System;
using System.Collections.Generic;
using System.Linq;

namespace PlaywrightTests.Reporting
{
    /// <summary>
    /// Composite reporter that delegates to multiple reporters
    /// Allows simultaneous logging to console, ExtentReports, and any future reporters
    /// </summary>
    public class CompositeReporter : IReporter
    {
        private readonly List<IReporter> _reporters;

        public CompositeReporter(params IReporter[] reporters)
        {
            _reporters = reporters?.ToList() ?? new List<IReporter>();
        }

        public CompositeReporter(IEnumerable<IReporter> reporters)
        {
            _reporters = reporters?.ToList() ?? new List<IReporter>();
        }

        public void AddReporter(IReporter reporter)
        {
            if (reporter != null && !_reporters.Contains(reporter))
            {
                _reporters.Add(reporter);
            }
        }

        public void RemoveReporter(IReporter reporter)
        {
            _reporters.Remove(reporter);
        }

        public void OnTestStart(string testName, string description = "")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.OnTestStart(testName, description);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void OnTestEnd(string testName, TestStatus status, string message = "")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.OnTestEnd(testName, status, message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogStep(string message, LogLevel level = LogLevel.Info)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogStep(message, level);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogStepWithScreenshot(string message, string screenshotPath, LogLevel level = LogLevel.Info)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogStepWithScreenshot(message, screenshotPath, level);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogStepWithScreenshot(string message, byte[] screenshotBytes, LogLevel level = LogLevel.Info)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogStepWithScreenshot(message, screenshotBytes, level);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogPass(string message)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogPass(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogFail(string message, string? stackTrace = null)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogFail(message, stackTrace);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogWarning(string message)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogWarning(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogInfo(string message)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogInfo(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogDebug(string message)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogDebug(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogSkip(string message)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogSkip(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void AttachScreenshot(string screenshotPath, string title = "Screenshot")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.AttachScreenshot(screenshotPath, title);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void AttachScreenshot(byte[] screenshotBytes, string title = "Screenshot")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.AttachScreenshot(screenshotBytes, title);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void AttachVideo(string videoPath, string title = "Test Recording")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.AttachVideo(videoPath, title);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogJson(string json, string title = "JSON Data")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogJson(json, title);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogTable(Dictionary<string, string> data, string title = "Data")
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogTable(data, title);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void LogException(Exception exception)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.LogException(exception);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void Flush()
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.Flush();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void AssignCategory(string category)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.AssignCategory(category);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }

        public void AssignAuthor(string author)
        {
            foreach (var reporter in _reporters)
            {
                try
                {
                    reporter.AssignAuthor(author);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in reporter {reporter.GetType().Name}: {ex.Message}");
                }
            }
        }
    }
}

