# 📊 Reporting & Logging Framework Documentation

## 🎯 Overview

This project uses a **robust, extensible reporting framework** based on the **Strategy Pattern**. It provides a unified interface (`IReporter`) for logging and reporting, with multiple implementations that can be used simultaneously.

### Key Benefits

✅ **Single Interface** - One consistent API for all reporting  
✅ **Multiple Outputs** - Console + ExtentReports + future reporters  
✅ **Reduced Code** - No more repetitive logging statements  
✅ **Extensible** - Easy to add new reporters (e.g., Allure, TestNG)  
✅ **Type-Safe** - Compile-time checking  
✅ **Thread-Safe** - AsyncLocal for parallel execution  

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────┐
│           IReporter Interface               │
│  (Abstraction - defines what reporters do)  │
└──────────────────┬──────────────────────────┘
                   │
        ┌──────────┴──────────┬───────────────┐
        │                     │               │
┌───────▼────────┐  ┌─────────▼─────┐  ┌─────▼──────────┐
│ ConsoleReporter│  │ ExtentReporter │  │ CustomReporter │
│ (Console logs) │  │ (HTML reports) │  │  (Your impl)   │
└────────────────┘  └────────────────┘  └────────────────┘
                             │
                    ┌────────▼───────┐
                    │ CompositeReporter│
                    │ (Uses multiple)  │
                    └──────────────────┘
                             │
                    ┌────────▼───────┐
                    │ReporterFactory│
                    │(Creates them)  │
                    └────────────────┘
```

---

## 📦 Components

### 1. `IReporter` Interface

The core interface that all reporters implement.

```csharp
public interface IReporter
{
    // Test lifecycle
    void OnTestStart(string testName, string description = "");
    void OnTestEnd(string testName, TestStatus status, string message = "");
    
    // Logging
    void LogPass(string message);
    void LogFail(string message, string? stackTrace = null);
    void LogWarning(string message);
    void LogInfo(string message);
    void LogDebug(string message);
    
    // Screenshots & Videos
    void AttachScreenshot(string screenshotPath, string title = "Screenshot");
    void AttachVideo(string videoPath, string title = "Test Recording");
    
    // Data logging
    void LogJson(string json, string title = "JSON Data");
    void LogTable(Dictionary<string, string> data, string title = "Data");
    
    // Other methods...
}
```

### 2. `ConsoleReporter`

Outputs formatted logs to the console with colors and timestamps.

**Features:**
- ✅ Colored output (red for errors, green for pass, etc.)
- ✅ Timestamps
- ✅ Emoji icons for better readability
- ✅ Configurable

**Usage:**
```csharp
var reporter = new ConsoleReporter(
    useColors: true,
    includeTimestamp: true
);
reporter.LogInfo("Test started");
```

### 3. `ExtentReporter`

Generates rich HTML reports using ExtentReports.

**Features:**
- ✅ Beautiful HTML reports
- ✅ Screenshots embedded
- ✅ JSON syntax highlighting
- ✅ Tables and code blocks
- ✅ Categories and tags

**Usage:**
```csharp
var extentTest = extent.CreateTest("My Test");
var reporter = new ExtentReporter(extentTest);
reporter.LogPass("Test passed!");
```

### 4. `CompositeReporter`

Delegates to multiple reporters simultaneously.

**Features:**
- ✅ Use multiple reporters at once
- ✅ Error isolation (one reporter failure doesn't affect others)
- ✅ Dynamic reporter management

**Usage:**
```csharp
var reporter = new CompositeReporter(
    new ConsoleReporter(),
    new ExtentReporter(extentTest)
);
reporter.LogInfo("Logged to both console AND ExtentReports!");
```

### 5. `ReporterFactory`

Creates and configures reporters.

**Usage:**
```csharp
// Configure once
ReporterFactory.Configure(config =>
{
    config.EnableConsoleReporter = true;
    config.ConsoleUseColors = true;
    config.EnableExtentReporter = true;
});

// Create reporters
var reporter = ReporterFactory.CreateDefaultReporter(extentTest);
```

---

## 🚀 Usage Examples

### Example 1: Basic Logging

```csharp
var reporter = ReporterFactory.CreateDefaultReporter(extentTest);

reporter.OnTestStart("Login Test", "Verify user can log in");
reporter.LogInfo("Navigating to login page");
reporter.LogPass("Login successful");
reporter.OnTestEnd("Login Test", TestStatus.Pass);
```

### Example 2: Logging with Screenshots

```csharp
// Using IReporter directly
var screenshotBytes = await page.ScreenshotAsync();
reporter.LogStepWithScreenshot("Clicked login button", screenshotBytes);

// Using Logger helper
await Logger.InfoWithScreenshotAsync(page, "Form submitted");
```

### Example 3: Logging JSON

```csharp
var json = "{ \"user\": \"john\", \"status\": \"active\" }";
reporter.LogJson(json, "User Response");
```

### Example 4: Logging Tables

```csharp
var data = new Dictionary<string, string>
{
    { "Username", "john.doe" },
    { "Email", "john@example.com" },
    { "Status", "Active" }
};
reporter.LogTable(data, "User Details");
```

### Example 5: Exception Logging

```csharp
try
{
    // Some code that throws
}
catch (Exception ex)
{
    reporter.LogException(ex);
}
```

---

## 🔧 Configuration

### Global Configuration

```csharp
// In BeforeTestRun or startup
ReporterFactory.Configure(config =>
{
    // Console settings
    config.EnableConsoleReporter = true;
    config.ConsoleUseColors = true;
    config.ConsoleIncludeTimestamp = true;
    
    // ExtentReports settings
    config.EnableExtentReporter = true;
    config.ExtentAttachScreenshotsAsBase64 = false;
    
    // General settings
    config.EnableDebugLogging = false;
    config.EnableVideoRecording = true;
    config.EnableScreenshotOnEveryStep = true;
});
```

---

## 📝 Using the Logger Helper

The `Logger` class provides convenient static methods:

```csharp
// Set reporter (done automatically in TestHooks)
Logger.SetReporter(reporter);

// Basic logging
Logger.Info("Information message");
Logger.Debug("Debug message");
Logger.Warn("Warning message");
Logger.Error("Error message");
Logger.Pass("Test passed");
Logger.Fail("Test failed");

// With screenshots
await Logger.InfoWithScreenshotAsync(page, "Step completed");
await Logger.PassWithScreenshotAsync(page, "Validation passed");
await Logger.FailWithScreenshotAsync(page, "Test failed");

// Attach files
Logger.AttachScreenshot("path/to/screenshot.png");
Logger.AttachVideo("path/to/video.mp4");

// Log data
Logger.LogJson(jsonString, "API Response");
Logger.LogTable(dictionary, "Test Data");

// Log exceptions
Logger.LogException(exception);
```

---

## 🎨 Customizing Console Output

The console reporter supports emoji icons and colors:

| Level   | Icon | Color      |
|---------|------|------------|
| Pass    | ✅   | Green      |
| Fail    | ❌   | Red        |
| Warning | ⚠️   | Yellow     |
| Info    | ℹ️   | White      |
| Debug   | 🔍   | Gray       |
| Skip    | ⏭️   | DarkYellow |

**Sample Output:**
```
[10:30:45.123] ▶️  TEST STARTED: User Login Test
[10:30:45.456] ℹ️  INFO: Navigating to login page
[10:30:46.789] 📸 Screenshot: Login page loaded
[10:30:47.012] ✅ PASS: User logged in successfully
[10:30:47.234] ✅ TEST PASS: User Login Test
```

---

## 🔌 Creating Custom Reporters

### Step 1: Implement IReporter

```csharp
public class MyCustomReporter : IReporter
{
    public void OnTestStart(string testName, string description = "")
    {
        // Your implementation
        Console.WriteLine($"Starting: {testName}");
    }

    public void LogPass(string message)
    {
        // Your implementation
        Console.WriteLine($"PASS: {message}");
    }

    // Implement other methods...
}
```

### Step 2: Use It

```csharp
var customReporter = new MyCustomReporter();
var reporter = new CompositeReporter(
    customReporter,
    new ConsoleReporter(),
    new ExtentReporter(extentTest)
);

// Now logs go to all three reporters!
reporter.LogInfo("Hello from custom reporter!");
```

---

## 🎯 Best Practices

### 1. Use Logger Helper for Convenience
```csharp
// Instead of:
var reporter = _scenarioContext.Get<IReporter>("reporter");
reporter.LogInfo("message");

// Use:
Logger.Info("message");
```

### 2. Log at Appropriate Levels
```csharp
Logger.Debug("Detailed internal state");      // Debugging only
Logger.Info("User clicked submit button");    // Normal steps
Logger.Warn("Retry attempt 2 of 3");          // Warnings
Logger.Error("Connection timeout");           // Errors
Logger.Pass("Assertion passed");              // Validations
Logger.Fail("Expected != Actual");            // Test failures
```

### 3. Attach Screenshots for Important Steps
```csharp
// For key steps
await Logger.PassWithScreenshotAsync(page, "Order submitted successfully");

// For failures (automatic in TestHooks)
await Logger.FailWithScreenshotAsync(page, "Validation failed");
```

### 4. Use JSON Logging for API Tests
```csharp
var response = await apiClient.GetAsync("/users");
Logger.LogJson(response.Content, "API Response");
```

### 5. Use Tables for Structured Data
```csharp
var testData = new Dictionary<string, string>
{
    { "Environment", "Production" },
    { "Browser", "Chrome" },
    { "Version", "120.0" }
};
Logger.LogTable(testData, "Test Configuration");
```

---

## 🧪 Testing the Framework

### Unit Test Example

```csharp
[Test]
public void TestCustomReporter()
{
    var reporter = new ConsoleReporter();
    reporter.OnTestStart("Sample Test");
    reporter.LogInfo("This is info");
    reporter.LogPass("Test passed");
    reporter.OnTestEnd("Sample Test", TestStatus.Pass);
}
```

---

## 🔄 Migration Guide

### Old Code (Before Framework)

```csharp
_currentTest.Info("Clicked button");
var bytes = await page.ScreenshotAsync();
var base64 = Convert.ToBase64String(bytes);
var entity = MediaEntityBuilder
    .CreateScreenCaptureFromBase64String(base64)
    .Build();
_currentTest.Info("Screenshot", entity);
```

### New Code (After Framework)

```csharp
await Logger.InfoWithScreenshotAsync(page, "Clicked button");
```

**Result: 80% less code!** 🎉

---

## 📊 Framework Comparison

| Feature | Old Approach | New Framework |
|---------|--------------|---------------|
| Code Lines | ~8 lines per log | ~1 line per log |
| Flexibility | Hard-coded | Interface-based |
| Multiple Outputs | Manual | Automatic |
| Extensibility | Difficult | Easy |
| Testability | Hard | Easy |
| Maintenance | High | Low |

---

## 🚀 Future Extensions

### Possible Future Reporters

1. **AllureReporter** - Allure test reports
2. **FileReporter** - Log to text files
3. **DatabaseReporter** - Log to database
4. **SlackReporter** - Send notifications to Slack
5. **JiraReporter** - Create Jira tickets for failures
6. **ElasticsearchReporter** - Send logs to ELK stack

### Adding a New Reporter

```csharp
public class AllureReporter : IReporter
{
    // Implement IReporter interface
}

// Use it
var reporter = ReporterFactory.CreateCompositeReporter(
    new ConsoleReporter(),
    new ExtentReporter(extentTest),
    new AllureReporter()  // New reporter!
);
```

---

## 📚 API Reference

### IReporter Methods

| Method | Purpose |
|--------|---------|
| `OnTestStart` | Mark beginning of test |
| `OnTestEnd` | Mark end of test |
| `LogPass` | Log successful step |
| `LogFail` | Log failed step |
| `LogWarning` | Log warning |
| `LogInfo` | Log information |
| `LogDebug` | Log debug information |
| `LogSkip` | Log skipped step |
| `LogStep` | Log generic step with level |
| `LogStepWithScreenshot` | Log step + screenshot |
| `AttachScreenshot` | Attach screenshot file/bytes |
| `AttachVideo` | Attach video file |
| `LogJson` | Log JSON data |
| `LogTable` | Log table data |
| `LogException` | Log exception details |
| `AssignCategory` | Assign test category |
| `AssignAuthor` | Assign test author |
| `Flush` | Flush/finalize reports |

---

## 🎉 Summary

The reporting framework provides:

✅ **Clean Architecture** - Strategy pattern with interface  
✅ **Single Responsibility** - Each reporter does one thing well  
✅ **Open/Closed Principle** - Open for extension, closed for modification  
✅ **Dependency Inversion** - Depend on abstraction, not implementation  
✅ **80% Code Reduction** - Less boilerplate, more testing  
✅ **Future-Proof** - Easy to add new reporters  

**Happy Testing with Clean Reporting!** 🚀📊

---

For more information:
- **Main README**: [README.md](README.md)
- **API Testing**: [API_TESTING_GUIDE.md](API_TESTING_GUIDE.md)
- **BDD Migration**: [BDD_MIGRATION_SUMMARY.md](BDD_MIGRATION_SUMMARY.md)

