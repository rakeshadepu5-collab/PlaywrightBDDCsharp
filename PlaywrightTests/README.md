# Playwright C# Automation – BDD Framework (UI + API)

![.NET](https://img.shields.io/badge/.NET-9.0-blueviolet)
![Reqnroll](https://img.shields.io/badge/TestFramework-Reqnroll-green)
![BDD](https://img.shields.io/badge/BDD-Gherkin-blue)
![Playwright](https://img.shields.io/badge/Playwright-C%23-2ea44f)
![API](https://img.shields.io/badge/API-RestSharp-orange)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)
![Status](https://img.shields.io/badge/Status-Active-success)

Comprehensive test automation framework using **Reqnroll BDD** for both **UI (Playwright)** and **API (RestSharp)** testing.  
- **UI Tests**: [nopCommerce Demo](https://demo.nopcommerce.com)
- **API Tests**: [PetStore Swagger API](https://petstore.swagger.io/)

## 🎯 Framework Features

### UI Testing (Playwright)
- ✅ **BDD with Gherkin**: Human-readable test scenarios
- ✅ **Page Object Model**: Clean, maintainable code structure
- ✅ **ExtentReports**: Beautiful HTML reports with screenshots [[memory:8642335]]
- ✅ **Parallel Execution**: Fast test runs with proper isolation
- ✅ **Video Recording**: Each scenario recorded for debugging

### API Testing (RestSharp) ⭐ NEW
- ✅ **Zero Code API Tests**: Fully reusable step definitions
- ✅ **Multiple Input Methods**: Inline JSON, JSON files, or table data
- ✅ **Variable Storage**: Save and reuse response values across steps
- ✅ **Comprehensive Validations**: Status, body, JSON path, arrays, headers
- ✅ **All HTTP Methods**: GET, POST, PUT, DELETE, PATCH supported
- ✅ **Dynamic Requests**: Use saved variables in requests/endpoints

📖 **[Complete API Testing Guide →](API_TESTING_GUIDE.md)**

### Reporting & Logging Framework ⭐ NEW
- ✅ **Interface-Based Design**: `IReporter` interface for extensibility
- ✅ **Multiple Reporters**: Console + ExtentReports simultaneously
- ✅ **86% Code Reduction**: One line instead of 8-10 lines per log
- ✅ **Extensible**: Easy to add custom reporters (Slack, Allure, etc.)
- ✅ **Thread-Safe**: Works perfectly with parallel execution
- ✅ **Simple API**: `Logger.Info()`, `Logger.PassWithScreenshot()`, etc.

📖 **[Complete Reporting Guide →](REPORTING_FRAMEWORK.md)**

---


## 📦 Prerequisites
- **.NET SDK**: 8.0+ (works with 6/7/8/9)
- **Node.js**: 18+ (LTS recommended)
- **PowerShell**: 7+ recommended (Windows PowerShell 5.1 works too)
- Optional: Visual Studio 2022 (latest) with .NET and Test workloads

### Install Node.js
- Download and install from `https://nodejs.org` (choose LTS).  
- Verify:
```bash
node -v
npm -v
```

### Install Playwright browsers (for .NET)
From the project folder (`PlaywrightTests`):
```bash
# Restore NuGet packages
dotnet restore

# Install Playwright drivers/browsers for .NET
# Windows PowerShell
pwsh bin/Debug/net*/playwright.ps1 install
# or
powershell -File bin/Debug/net9.0/playwright.ps1 install

# If the script is not present yet, run a first build to generate it
dotnet build
pwsh bin/Debug/net*/playw0010808081985right.ps1 install
```

Notes:
- The script path includes your target framework folder (e.g., `net9.0`). Use the wildcard version above to avoid guessing.
- If behind a proxy, configure `npm config set proxy` and `HTTPS_PROXY` environment variables.

---

## 📂 Project Structure

```
PlaywrightTests/
│
├── Features/                          # 📝 Gherkin Feature Files
│   ├── Authentication.feature         # UI: User auth scenarios
│   ├── ProductSearch.feature          # UI: Search scenarios
│   └── PetStoreAPI.feature           # ⭐ API: REST API scenarios
│
├── StepDefinitions/                   # 🔧 Step Implementations
│   ├── AuthenticationSteps.cs         # UI: Auth steps
│   ├── ProductSearchSteps.cs          # UI: Search steps
│   ├── CommonSteps.cs                 # UI: Shared steps
│   └── ApiSteps.cs                   # ⭐ API: Generic reusable steps
│
├── Hooks/                             # 🎣 Test Lifecycle
│   └── TestHooks.cs                   # BeforeScenario, AfterScenario
│
├── Pages/                             # 📄 Page Object Models (UI)
│   ├── HomePage.cs
│   ├── LoginPage.cs
│   ├── RegisterPage.cs
│   └── SearchResultsPage.cs
│
├── Utils/                             # 🛠️ Helper Classes
│   ├── ApiHelper.cs                  # ⭐ API HTTP client wrapper
│   ├── Logger.cs                     # ⭐ Refactored to use IReporter
│   ├── CredentialStore.cs
│   └── PlaywrightLoggingExtensions.cs
│
├── Reporting/                         # ⭐ Reporting Framework (NEW)
│   ├── IReporter.cs                  # Interface for all reporters
│   ├── ConsoleReporter.cs            # Console output
│   ├── ExtentReporter.cs             # ExtentReports HTML
│   ├── CompositeReporter.cs          # Multi-reporter orchestrator
│   └── ReporterFactory.cs            # Factory for creating reporters
│
├── TestData/                          # ⭐ API Request Payloads
│   ├── CreatePet.json
│   ├── UpdatePet.json
│   ├── CreateOrder.json
│   └── CreateUser.json
│
├── appsettings.json                   # ⚙️ Configuration
├── reqnroll.json                      # 📋 Reqnroll Config
├── API_TESTING_GUIDE.md              # ⭐ Complete API guide
├── REPORTING_FRAMEWORK.md            # ⭐ Reporting framework guide
└── README.md
```
---

## ▶️ How to Run

### From CLI
```bash
# Navigate to project folder
cd PlaywrightTests

# Restore and build
dotnet restore
dotnet build -c Debug

# Install Playwright browsers (first run only - for UI tests)
pwsh bin/Debug/net*/playwright.ps1 install

# Run all tests (UI + API)
dotnet test -c Debug

# Run only UI tests
dotnet test --filter "TestCategory!=API"

# Run only API tests ⭐
dotnet test --filter "Category=API"
```

### 🏷️ Run Tests by Tag

#### UI Tests
```bash
# Run DEBUG test only (fastest - for active development)
dotnet test --filter "Category=Debug"

# Run SMOKE tests (critical functionality)
dotnet test --filter "Category=Smoke"

# Run by feature area
dotnet test --filter "Category=Authentication"
dotnet test --filter "Category=Search"
```

#### API Tests ⭐
```bash
# Quick scripts (recommended)
.\debug-api.ps1                    # Debug test only (fastest)
.\run-api-tests.ps1                # All API tests
.\run-api-tests.ps1 Debug          # Debug tests
.\run-api-tests.ps1 GET            # GET tests only
.\run-api-tests.ps1 E2E            # E2E tests only

# OR use dotnet test directly
dotnet test --filter "Category=API"                      # All API tests
dotnet test --filter "Category=API&Category=Debug"       # Debug test
dotnet test --filter "Category=GET"                      # GET tests
dotnet test --filter "Category=POST"                     # POST tests
dotnet test --filter "Category=PetStore"                 # PetStore tests
dotnet test --filter "Category=E2E&Category=API"         # E2E tests
```

### Combined Filters
```bash
# Run Smoke + Happy Path tests
dotnet test --filter "Category=Smoke|Category=HappyPath"

# Run Authentication Smoke tests only
dotnet test --filter "Category=Smoke&Category=Authentication"
```

📖 **See [RUN_TESTS_BY_TAG.md](RUN_TESTS_BY_TAG.md) for complete tag reference**

### From Visual Studio
- Open `PlaywrightTests.sln`
- Test → Test Explorer → Run All Tests
- Feature files will be automatically compiled to test classes by Reqnroll

### View Test Results
- **Console Output**: Detailed step-by-step execution
- **ExtentReports**: Open `reports/<timestamp>/ExtentReport.html` for beautiful HTML report with screenshots

---

## 🧪 Test Coverage

### UI Tests (Playwright)

#### Authentication Feature
- ✅ **User registration with valid data** `@Debug @Smoke @HappyPath`
- ✅ **User login with valid credentials** `@Smoke @HappyPath`
- ✅ Login failure with invalid password `@Regression @Negative`
- ✅ Registration failure with existing email `@Regression @Negative`
- ✅ Login validation with empty fields `@Regression @Negative @Validation`

#### Product Search Feature
- ✅ **Search for product with exact match** `@Smoke @HappyPath`
- ✅ Search with no matches returns empty results `@Regression`
- ✅ Search with empty query shows validation message `@Regression @Negative @Validation`

### API Tests (RestSharp) ⭐

#### PetStore API
- ✅ **Create pet (inline JSON)** `@Debug @API @POST`
- ✅ Create pet from JSON file `@API @FileInput`
- ✅ Create pet using table data `@API @TableInput`
- ✅ Find pets by status `@API @GET`
- ✅ Get pet by ID `@API @GET`
- ✅ Update pet `@API @PUT`
- ✅ Delete pet `@API @DELETE`
- ✅ Complete CRUD flow `@API @E2E`
- ✅ Various validations (status, body, JSON path, arrays, headers)

**Bold** = Smoke/Debug tests (run these first)

📖 **[See API Testing Guide for all 22+ scenarios →](API_TESTING_GUIDE.md)**

## 🚀 Parallel Execution
- Configured at assembly level in `ParallelConfig.cs`
- Each scenario runs in its own isolated browser context
- Parallel execution is enabled by default for faster test runs
- Each test gets its own video recording and screenshot capture

---

## 📊 HTML Reporting
- Uses **ExtentReports** for beautiful HTML reports [[memory:8642338]]
- Output location: `reports/<timestamp>/ExtentReport.html`
- **Features**:
  - 📸 Screenshot attached to every step [[memory:8642335]]
  - ❌ Failure screenshots with full page capture
  - 🎥 Video recordings for each scenario
  - 📊 Test execution summary and statistics
  - 🏷️ Organized by feature and scenario

Open the latest HTML report under `reports/` folder after a test run.

---

## ⚙️ Configuration

### appsettings.json
```json
{
  "baseUrl": "https://demo.nopcommerce.com",
  "browser": "chromium",  // chromium, firefox, webkit
  "headless": false,      // true for headless mode
  "viewport": { 
    "width": 1920, 
    "height": 1080 
  }
}
```

### reqnroll.json
```json
{
  "language": { "feature": "en" },
  "bindingCulture": { "name": "en-US" },
  "runtime": {
    "stopAtFirstError": false,
    "missingOrPendingStepsOutcome": "Inconclusive"
  },
  "generator": {
    "allowDebugGeneratedFiles": false,
    "allowRowTests": true,
    "generateAsyncTests": true
  }
}
```

---

## 🧰 Troubleshooting
- **Browsers not installed**: Run the Playwright install script again (see above)
- **Locked files on Windows**: Close the HTML report in any browser before running new tests
- **Slow or flaky tests**: Run headless, or increase timeouts in the tests as needed
- **Feature file changes not reflected**: Clean and rebuild the project (`dotnet clean && dotnet build`)
- **Step definition not found**: Ensure step definition methods match the Gherkin syntax exactly

## 📝 Writing New BDD Scenarios

1. **Create/Update Feature File** (in `Features/` folder):
```gherkin
Feature: My New Feature
    As a user
    I want to perform some action
    So that I can achieve a goal

Scenario: My test scenario
    Given I am on the home page
    When I perform an action
    Then I should see the result
```

2. **Implement Step Definitions** (in `StepDefinitions/` folder):
```csharp
[Given(@"I am on the home page")]
public async Task GivenIAmOnTheHomePage()
{
    // Implementation
}
```

3. **Build and Run**:
```bash
dotnet build
dotnet test
```

## 🔧 Technologies Used
- **Playwright**: Browser automation
- **Reqnroll**: BDD framework (SpecFlow successor)
- **NUnit**: Test runner
- **ExtentReports**: HTML reporting
- **.NET 9**: Modern C# features
- **Gherkin**: Human-readable test scenarios

---

👩‍💻 **Author**: Heba  
📌 **Purpose**: Professional portfolio project for Test Automation Engineer role  
🎯 **Focus**: Modern BDD practices with Playwright and Reqnroll
