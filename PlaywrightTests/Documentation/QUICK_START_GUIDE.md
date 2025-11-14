# Quick Start Guide
## Get Started with AI-Driven Shift-Left Automation

---

## 🚀 Overview

This guide gets you from zero to running automated tests in **under 30 minutes**. Follow these steps to set up your environment, create your first API test, and integrate with Azure DevOps.

---

## 📋 Prerequisites

### Required Software

| Software | Version | Purpose |
|----------|---------|---------|
| Visual Studio 2022 | 17.8+ | IDE |
| .NET SDK | 9.0+ | Runtime |
| GitHub Copilot | Latest | AI assistance |
| Git | Latest | Version control |
| Azure DevOps | Cloud | Work management |

### Required Access

- [ ] GitHub repository access
- [ ] Azure DevOps project access
- [ ] GitHub Copilot license
- [ ] Azure DevOps Test Plans license (optional)

---

## ⚡ 5-Minute Setup

### Step 1: Clone Repository

```powershell
# Clone the repo
git clone https://github.com/your-org/playwright-csharp-automation.git
cd playwright-csharp-automation/PlaywrightTests

# Restore packages
dotnet restore

# Install Playwright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Step 2: Verify Framework

```powershell
# Run sample tests
dotnet test --filter "Category=API&Category=Debug"

# Expected output:
# ✅ Test Run Successful.
# Total tests: 1
# Passed: 1
```

### Step 3: Open in Visual Studio

```powershell
# Open solution
start PlaywrightTests.sln
```

---

## 🎯 Your First Test (15 Minutes)

### Scenario: Create a Simple API Test

**User Story:**
```
As a developer
I want to test the JSONPlaceholder API
So that I can verify my framework works
```

### Step 1: Create Feature File (5 min)

Create: `Features/API/JSONPlaceholder.feature`

```gherkin
@API @QuickStart @Smoke
Feature: JSONPlaceholder API Testing
    Quick start example for testing public API

Background:
    Given I set the API base URL to "https://jsonplaceholder.typicode.com"
    And I set request header "Content-Type" to "application/json"

@GET @Users
Scenario: Get all users returns 200
    When I send a "GET" request to "/users"
    Then the response status code should be 200
    And the response JSON array should not be empty
    And the response JSON at "[0].name" should not be null

@GET @Users @PathParams
Scenario: Get specific user by ID
    When I send a "GET" request to "/users/1"
    Then the response status code should be 200
    And the response JSON should have "id"
    And the response JSON should have "name"
    And the response JSON should have "email"
    And the response JSON at "id" should be "1"
    And the response JSON at "name" should be "Leanne Graham"

@POST @Posts
Scenario: Create a new post
    When I set request body to:
        """
        {
            "title": "My First API Test",
            "body": "This is automated by Reqnroll",
            "userId": 1
        }
        """
    And I send a "POST" request to "/posts"
    Then the response status code should be 201
    And the response JSON should have "id"
    And the response JSON at "title" should be "My First API Test"
    When I save the response JSON at "id" as "postId"
    Then I print the saved variable "postId"
```

**✨ Pro Tip:** Use GitHub Copilot to generate this! Just type:
```gherkin
# Generate feature file for JSONPlaceholder API testing
# Include: GET users, GET user by ID, POST new post
# Use existing step definitions
```

### Step 2: Run Your Test (2 min)

```powershell
# Run all quick start tests
dotnet test --filter "Category=QuickStart"

# Run specific scenario
dotnet test --filter "Category=QuickStart&Category=GET"
```

### Step 3: View Report (3 min)

```powershell
# Open latest report
.\open-report.ps1
```

**Expected Result:**
- ✅ All 3 scenarios pass
- 📊 HTML report opens in browser
- 🎯 Tests run in ~5 seconds

---

## 🏢 Azure DevOps Integration (10 Minutes)

### Step 1: Create Work Item

1. Go to ADO → Boards → Work Items
2. Create new User Story:

```
Title: Test JSONPlaceholder API

Acceptance Criteria:
✓ GET /users returns list of users
✓ GET /users/{id} returns specific user
✓ POST /posts creates new post

API Contract:
- Base URL: https://jsonplaceholder.typicode.com
- Endpoints: /users, /users/{id}, /posts
- Auth: None (public API)
```

3. Note the Work Item ID (e.g., 12345)

### Step 2: Link Test to Work Item

Update your feature file:

```gherkin
@API @WorkItem:12345 @QuickStart @Smoke
Feature: JSONPlaceholder API Testing
    # ... rest of file
```

### Step 3: Set Up Pipeline (5 min)

**Option A: Use Existing Pipeline**
```yaml
# azure-pipelines.yml already configured
# Just commit and push your feature file
git add .
git commit -m "Add JSONPlaceholder API tests [WorkItem:12345]"
git push origin feature/quickstart-test
```

**Option B: Manual Run**
```powershell
# Run tests
dotnet test --filter "WorkItem:12345"

# Results appear in console
# For ADO integration, see ADO_INTEGRATION_GUIDE.md
```

---

## 🤖 Using AI Copilot (10 Minutes)

### Example 1: Generate Feature File

**In .feature file, type comment:**

```gherkin
# Generate API test feature for User Management
# Endpoints: GET /users, POST /users, PUT /users/{id}, DELETE /users/{id}
# Include: positive scenarios, validation errors, authentication
# Use existing step patterns
# Tags: @API, @UserManagement, @CRUD
```

**Press TAB** → Copilot generates complete feature file!

### Example 2: Generate Page Object

**In .cs file, type comment:**

```csharp
// Generate Page Object for Login page
// URL: /login
// Elements: email input (#email), password input (#password), login button (#loginBtn)
// Methods: Login(email, password), GetErrorMessage(), IsLoggedIn()
// Use Playwright for .NET with async/await
// Include proper waits and error handling
```

**Press TAB** → Copilot generates complete class!

### Example 3: Generate Test Data

**In .cs file, type comment:**

```csharp
// Generate test data builder for Product entity
// Use Bogus library
// Fields: name, description, price, category, inStock
// Methods: WithRandomData(), WithValidPrice(), WithInvalidPrice()
// Builder pattern
```

**Press TAB** → Copilot generates complete builder!

---

## 📚 Common Commands

### Running Tests

```powershell
# Run all API tests
dotnet test --filter "Category=API"

# Run all UI tests
dotnet test --filter "Category=UI"

# Run smoke tests
dotnet test --filter "Category=Smoke"

# Run specific feature
dotnet test --filter "FullyQualifiedName~JSONPlaceholder"

# Run by work item
dotnet test --filter "Category=WorkItem:12345"

# Run with detailed output
dotnet test --filter "Category=API" --logger "console;verbosity=detailed"
```

### Viewing Reports

```powershell
# Open latest report
.\open-report.ps1

# Or manually
cd bin\Debug\net9.0\reports
# Open latest folder → index.html
```

### Building

```powershell
# Clean build
dotnet clean
dotnet build

# Build and run
dotnet build && dotnet test --filter "Category=Smoke"
```

---

## 🎓 Next Steps

### Level 1: Basic (Complete in 1 day)

- [x] Complete quick start
- [ ] Read [API Testing Guide](./API_TESTING_GUIDE.md)
- [ ] Create 3 API tests using Copilot
- [ ] Run tests in Visual Studio
- [ ] View HTML reports

### Level 2: Intermediate (Complete in 1 week)

- [ ] Read [API-First Workflow](./API_FIRST_WORKFLOW.md)
- [ ] Read [AI-Assisted Testing](./AI_ASSISTED_TEST_CREATION.md)
- [ ] Integrate with Azure DevOps
- [ ] Set up CI pipeline
- [ ] Create Page Objects for UI tests

### Level 3: Advanced (Complete in 2 weeks)

- [ ] Read [Full Architecture](./AI_DRIVEN_AUTOMATION_ARCHITECTURE.md)
- [ ] Read [ADO Integration](./ADO_INTEGRATION_GUIDE.md)
- [ ] Implement custom reporters
- [ ] Create reusable component library
- [ ] Optimize parallel execution

---

## 🐛 Troubleshooting

### Issue: Playwright browsers not installed

**Error:**
```
Browser executable not found
```

**Solution:**
```powershell
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Issue: Tests fail with "page not defined"

**Error:**
```
System.Collections.Generic.KeyNotFoundException: 'page'
```

**Solution:**
```
This is an API test - API tests don't need browsers.
Make sure your feature has @API tag.
```

### Issue: Step definition not found

**Error:**
```
No matching step definition found
```

**Solution:**
```csharp
// Generate step definition with Copilot:
// 1. Copy the step text from error
// 2. In StepDefinitions file, type comment:
// Generate step definition for: "I do something"
// 3. Press TAB
```

### Issue: NuGet restore fails

**Solution:**
```powershell
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore
```

---

## 💡 Tips & Tricks

### 1. Use Copilot Effectively

```
✅ Good Prompt:
"Generate Gherkin feature file for user login API
with positive scenario, invalid credentials, and account locked scenarios
using existing step definitions from ApiSteps.cs"

❌ Bad Prompt:
"make test"
```

### 2. Organize Tests by Tags

```gherkin
@API @Smoke @HappyPath @Priority1
Scenario: Critical user journey

@API @Regression @Negative @Priority2
Scenario: Edge case validation
```

### 3. Reuse Test Data

```csharp
// Create reusable test data
public static class TestUsers
{
    public static UserData ValidUser => new()
    {
        Email = "valid@example.com",
        Password = "SecurePass123!"
    };
    
    public static UserData InvalidUser => new()
    {
        Email = "invalid-email",
        Password = "weak"
    };
}
```

### 4. Use Background for Common Steps

```gherkin
Background:
    Given I set the API base URL to "https://api.example.com"
    And I set request header "Content-Type" to "application/json"
    And I set request header "Authorization" to "Bearer {token}"

# These steps run before EVERY scenario
```

### 5. Save Variables Between Steps

```gherkin
Scenario: Create and verify user
    When I send a "POST" request to "/users"
    And I save the response JSON at "userId" as "createdUserId"
    # Later in same scenario:
    When I send a "GET" request to "/users/{createdUserId}"
    Then the response JSON at "id" should be "{createdUserId}"
```

---

## 📞 Support

### Resources

| Resource | Link |
|----------|------|
| **Framework Docs** | `Documentation/` folder |
| **API Examples** | `Features/API/PetStoreAPI.feature` |
| **UI Examples** | `Features/UI/Authentication.feature` |
| **Step Definitions** | `StepDefinitions/ApiSteps.cs` |

### Getting Help

1. **Check Documentation** in `Documentation/` folder
2. **Review Examples** in `Features/` folder  
3. **Ask Copilot** in VS Code chat
4. **Contact Team**:
   - Slack: #qa-automation
   - Email: qa-team@company.com

---

## ✅ Quick Start Checklist

Complete this checklist to verify your setup:

- [ ] Repository cloned
- [ ] .NET SDK installed
- [ ] Playwright browsers installed
- [ ] Sample tests run successfully
- [ ] HTML report viewed
- [ ] Visual Studio opened
- [ ] GitHub Copilot enabled
- [ ] First API test created
- [ ] Test linked to ADO work item
- [ ] Tests run from command line
- [ ] Tests run from Visual Studio

**Time to Complete:** ~30 minutes

**You're Ready! 🎉**

---

## 🎯 Daily Workflow Template

```
Morning:
1. Check ADO board for assigned stories
2. Review acceptance criteria
3. Create feature file with Copilot
4. Run existing tests to verify setup

Development:
5. Implement API tests (parallel with dev)
6. Run tests locally
7. Fix any failures
8. Commit and push

Afternoon:
9. Review PR and test results
10. Update ADO work items
11. Begin UI tests (after API passes)
12. Generate reports

End of Day:
13. Update standup notes
14. Review test coverage
15. Plan next day's tests
```

---

**Version:** 1.0  
**Last Updated:** November 2025  
**Maintained By:** QA Automation Team

**🚀 Happy Testing!**

