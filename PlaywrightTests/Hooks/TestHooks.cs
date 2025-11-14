using Microsoft.Playwright;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Reqnroll;
using System.Text.Json;
using PlaywrightTests.Utils;
using PlaywrightTests.Reporting;

namespace PlaywrightTests.Hooks
{
    [Binding]
    public class TestHooks
    {
        private static IPlaywright _playwright;
        private static ExtentReports _extent;
        private static ExtentHtmlReporter _htmlReporter;
        private static string _reportsDir;
        private static string _runDir;
        private static string _reportPath;
        
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage _page;
        private ExtentTest _currentTest;
        private IReporter _reporter;
        private readonly ScenarioContext _scenarioContext;
        
        private string _baseUrl = "https://demo.nopcommerce.com";
        private string _browserType = "chromium";
        private bool _headless = false;
        private int _viewportWidth = 1920;
        private int _viewportHeight = 1080;

        public TestHooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeTestRun]
        public static async Task BeforeTestRun()
        {
            // Initialize Playwright engine once for all tests
            _playwright = await Playwright.CreateAsync();
            
            // Setup reports directory
            _reportsDir = Path.Combine(Directory.GetCurrentDirectory(), "reports");
            Directory.CreateDirectory(_reportsDir);
            
            _runDir = Path.Combine(_reportsDir, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(_runDir);
            _reportPath = Path.Combine(_runDir, "ExtentReport.html");
            
            _htmlReporter = new ExtentHtmlReporter(_reportPath);
            _htmlReporter.Config.DocumentTitle = "Playwright BDD Automation Report";
            _htmlReporter.Config.ReportName = "Reqnroll BDD Test Run";
            _htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Configuration.Theme.Standard;
            
            _extent = new ExtentReports();
            _extent.AttachReporter(_htmlReporter);
            
            // Add system info
            _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            _extent.AddSystemInfo("Framework", "Reqnroll BDD");
            _extent.AddSystemInfo(".NET", Environment.Version.ToString());
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            // Create Extent test node for this scenario
            var scenarioName = _scenarioContext.ScenarioInfo.Title;
            var tags = _scenarioContext.ScenarioInfo.Tags;
            
            _currentTest = _extent.CreateTest(scenarioName);
            
            // Create composite reporter (Console + ExtentReports)
            _reporter = ReporterFactory.CreateDefaultReporter(_currentTest);
            
            // Add tags as categories
            foreach (var tag in tags)
            {
                _reporter.AssignCategory(tag);
            }
            
            // Start test logging
            _reporter.OnTestStart(scenarioName, string.Join(", ", tags));
            
            // Store reporter in scenario context for step definitions
            _scenarioContext.Set(_reporter, "reporter");
            Logger.SetReporter(_reporter);
            
            // Check if this is an API test (no browser needed)
            bool isApiTest = tags.Any(t => t.Equals("API", StringComparison.OrdinalIgnoreCase));
            _scenarioContext.Set(isApiTest, "isApiTest");
            
            if (isApiTest)
            {
                // API test - no browser initialization needed
                _extent.AddSystemInfo("Test Type", "API");
                return;
            }
            
            // UI test - initialize browser
            _extent.AddSystemInfo("Test Type", "UI");
            
            // Load configuration from appsettings.json if available
            if (File.Exists("appsettings.json"))
            {
                var json = await File.ReadAllTextAsync("appsettings.json");
                var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                _baseUrl = root.GetProperty("baseUrl").GetString()!;
                _browserType = root.GetProperty("browser").GetString()!;
                _headless = root.GetProperty("headless").GetBoolean();
                _viewportWidth = root.GetProperty("viewport").GetProperty("width").GetInt32();
                _viewportHeight = root.GetProperty("viewport").GetProperty("height").GetInt32();
            }
            
            // Update system info with browser type
            _extent.AddSystemInfo("Browser", _browserType);
            _extent.AddSystemInfo("Headless", _headless.ToString());
            _extent.AddSystemInfo("BaseUrl", _baseUrl);

            // Launch browser
            IBrowserType browserType = _browserType.ToLower() switch
            {
                "firefox" => _playwright.Firefox,
                "webkit" => _playwright.Webkit,
                _ => _playwright.Chromium
            };

            _browser = await browserType.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = _headless
            });

            // Create unique video directory per scenario
            var safeName = string.Join("_", scenarioName.Split(Path.GetInvalidFileNameChars()));
            var videosDir = Path.Combine(_runDir, "videos", safeName + "_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(videosDir);

            // Create browser context with video recording
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = _viewportWidth, Height = _viewportHeight },
                RecordVideoDir = videosDir,
                RecordVideoSize = new RecordVideoSize { Width = _viewportWidth, Height = _viewportHeight }
            });

            // Create new page
            _page = await _context.NewPageAsync();
            
            // Store page and baseUrl in scenario context for step definitions
            _scenarioContext.Set(_page, "page");
            _scenarioContext.Set(_baseUrl, "baseUrl");
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            var scenarioError = _scenarioContext.TestError;
            var scenarioName = _scenarioContext.ScenarioInfo.Title;
            bool isApiTest = _scenarioContext.Get<bool>("isApiTest");
            
            if (scenarioError != null)
            {
                if (!isApiTest && _page != null)
                {
                    try
                    {
                        // Capture screenshot on failure for UI tests [[memory:8642335]]
                        var bytes = await _page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
                        _reporter.LogStepWithScreenshot($"FAILURE: {scenarioError.Message}", bytes, LogLevel.Fail);
                        _reporter.LogFail(scenarioError.Message, scenarioError.StackTrace);
                    }
                    catch (Exception ex)
                    {
                        _reporter.LogWarning($"Failed to capture screenshot: {ex.Message}");
                    }
                }
                else
                {
                    // API test - just log the error without screenshot
                    _reporter.LogFail(scenarioError.Message, scenarioError.StackTrace);
                }
                
                _reporter.OnTestEnd(scenarioName, TestStatus.Fail, scenarioError.Message);
            }
            else
            {
                _reporter.OnTestEnd(scenarioName, TestStatus.Pass);
            }

            // Cleanup browser resources for UI tests only
            if (!isApiTest)
            {
                if (_context != null)
                {
                    // Close the context to finalize video
                    await _context.CloseAsync();

                    // Try to attach video path
                    try
                    {
                        if (_page?.Video != null)
                        {
                            var videoPath = await _page.Video.PathAsync();
                            if (!string.IsNullOrWhiteSpace(videoPath) && File.Exists(videoPath))
                            {
                                _reporter.AttachVideo(videoPath, "Scenario Recording");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _reporter.LogWarning($"Could not resolve video path: {ex.Message}");
                    }
                }

                if (_browser != null)
                {
                    // Close browser
                    await _browser.CloseAsync();
                }
            }

            // Flush reporters
            _reporter.Flush();
            _extent.Flush();
            
            Logger.Clear();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            // Dispose Playwright engine
            _playwright?.Dispose();
            
            // Final flush
            _extent?.Flush();
            
            // Clean up credential files
            var dir = Directory.GetCurrentDirectory();
            foreach (var file in Directory.GetFiles(dir, "lastUser_*.json"))
            {
                try
                {
                    File.Delete(file);
                    Console.WriteLine($"[CLEANUP] Deleted {Path.GetFileName(file)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CLEANUP-ERROR] {ex.Message}");
                }
            }
        }

        [AfterStep]
        public async Task AfterStep()
        {
            var stepText = _scenarioContext.StepContext.StepInfo.Text;
            bool isApiTest = _scenarioContext.Get<bool>("isApiTest");
            
            if (isApiTest)
            {
                // API test - just log the step without screenshot
                _reporter.LogInfo(stepText);
            }
            else
            {
                // UI test - log step with screenshot [[memory:8642335]]
                try
                {
                    var bytes = await _page.ScreenshotAsync(new PageScreenshotOptions { FullPage = false });
                    _reporter.LogStepWithScreenshot(stepText, bytes);
                }
                catch (Exception ex)
                {
                    _reporter.LogWarning($"{stepText} (Screenshot failed: {ex.Message})");
                }
            }
        }
    }
}

