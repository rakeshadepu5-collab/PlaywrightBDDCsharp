# AI-Assisted Test Creation Guide
## Using GitHub Copilot & AI for Rapid Test Automation

---

## 🎯 Overview

This guide demonstrates how to leverage AI tools (GitHub Copilot, ChatGPT, Azure OpenAI) to dramatically accelerate test automation development. Learn proven prompts, patterns, and workflows that enable QA engineers to create tests **10x faster** than traditional methods.

---

## 📋 Table of Contents

1. [AI Tools Setup](#ai-tools-setup)
2. [Feature File Generation](#feature-file-generation)
3. [Step Definition Generation](#step-definition-generation)
4. [Page Object Generation](#page-object-generation)
5. [Test Data Generation](#test-data-generation)
6. [API Test Generation](#api-test-generation)
7. [Best Practices](#best-practices)
8. [Example Workflows](#example-workflows)

---

## 🛠️ AI Tools Setup

### GitHub Copilot Configuration

**Prerequisites:**
- GitHub Copilot subscription
- Visual Studio 2022 with Copilot extension
- Copilot enabled for your organization/repository

**VS 2022 Setup:**
1. Install: Extensions → Manage Extensions → Search "GitHub Copilot"
2. Sign in: Tools → Options → GitHub → Sign in with GitHub account
3. Enable: Tools → Options → GitHub Copilot → Enable Copilot

**Optimal Settings:**
```
Tools → Options → GitHub Copilot
├── Enable auto-completions: ✅
├── Enable inline suggestions: ✅
├── Show suggestions in comments: ✅
└── Suggestion trigger: Automatic
```

### Copilot Chat Setup

Enable Copilot Chat for conversational AI assistance:
- View → Other Windows → GitHub Copilot Chat
- Use `/` commands for specific tasks
- Context-aware suggestions based on open files

---

## 📝 Feature File Generation

### From Azure DevOps Acceptance Criteria

**ADO Work Item Example:**
```
Title: User Registration API

Acceptance Criteria:
1. User can register with valid email and password
2. System validates email format
3. System validates password strength (min 8 chars, 1 uppercase, 1 number)
4. System returns 400 for duplicate email
5. System returns 201 with userId on success
```

**Copilot Prompt in Feature File:**

```gherkin
# File: Features/API/UserRegistration.feature

# PROMPT: Generate complete Gherkin feature file for User Registration API
# Based on acceptance criteria:
# - Register with valid email/password → 201 with userId
# - Email format validation → 400
# - Password strength validation → 400
# - Duplicate email → 409
# Include: Background, positive scenario, negative scenarios
# Tags: @API, @UserManagement, @Smoke, @Regression

# [Press TAB after writing comment, Copilot generates:]

@API @UserManagement @Smoke
Feature: User Registration API
    As a new user
    I want to register with my email and password
    So that I can access the system

Background:
    Given I set the API base URL to "https://api.example.com/v1"
    And I set request header "Content-Type" to "application/json"
    And I set request header "Accept" to "application/json"

@Positive @HappyPath
Scenario: Successfully register a new user with valid credentials
    When I set request body to:
        """
        {
            "email": "newuser@example.com",
            "password": "SecurePass123!",
            "firstName": "John",
            "lastName": "Doe"
        }
        """
    And I send a "POST" request to "/users/register"
    Then the response status code should be 201
    And the response JSON should have "userId"
    And the response JSON should have "email"
    And the response JSON at "email" should be "newuser@example.com"
    When I save the response JSON at "userId" as "newUserId"
    Then I print the saved variable "newUserId"

@Negative @Validation
Scenario: Registration fails with invalid email format
    When I set request body to:
        """
        {
            "email": "invalid-email",
            "password": "SecurePass123!",
            "firstName": "John",
            "lastName": "Doe"
        }
        """
    And I send a "POST" request to "/users/register"
    Then the response status code should be 400
    And the response JSON should have "errors"
    And the response JSON at "errors[0].field" should be "email"
    And the response JSON at "errors[0].message" should contain "Invalid email format"

@Negative @Validation
Scenario: Registration fails with weak password
    When I set request body to:
        """
        {
            "email": "newuser@example.com",
            "password": "weak",
            "firstName": "John",
            "lastName": "Doe"
        }
        """
    And I send a "POST" request to "/users/register"
    Then the response status code should be 400
    And the response JSON should have "errors"
    And the response JSON at "errors[0].field" should be "password"
    And the response JSON at "errors[0].message" should contain "Password must be at least 8 characters"

@Negative @Conflict
Scenario: Registration fails with duplicate email
    # First registration
    When I set request body to:
        """
        {
            "email": "existing@example.com",
            "password": "SecurePass123!",
            "firstName": "Jane",
            "lastName": "Smith"
        }
        """
    And I send a "POST" request to "/users/register"
    And the response status code should be 201
    # Attempt duplicate registration
    When I set request body to:
        """
        {
            "email": "existing@example.com",
            "password": "DifferentPass123!",
            "firstName": "John",
            "lastName": "Doe"
        }
        """
    And I send a "POST" request to "/users/register"
    Then the response status code should be 409
    And the response body should contain "Email already registered"

@DataDriven @Validation
Scenario Outline: Registration validation with various inputs
    When I set request body to:
        """
        {
            "email": "<email>",
            "password": "<password>",
            "firstName": "Test",
            "lastName": "User"
        }
        """
    And I send a "POST" request to "/users/register"
    Then the response status code should be <statusCode>
    
    Examples:
        | email                  | password        | statusCode | description          |
        | valid@example.com      | ValidPass123!   | 201        | Valid credentials    |
        | invalid-email          | ValidPass123!   | 400        | Invalid email        |
        | test@example.com       | short           | 400        | Short password       |
        | test@example.com       | nouppercasenum  | 400        | No uppercase/number  |
        | missing.com            | ValidPass123!   | 400        | Missing @ symbol     |
```

### UI Feature File Generation

**Copilot Prompt:**

```gherkin
# File: Features/UI/UserRegistration.feature

# PROMPT: Generate UI feature file for user registration page
# Page URL: /register
# Elements: email input, password input, confirm password input, first name, last name, register button
# Validations: email format, password match, required fields, success message
# Include: positive flow, validation errors, accessibility checks
# Tags: @UI, @Registration, @Smoke

# [Copilot generates:]

@UI @Registration @Smoke
Feature: User Registration Page
    As a new user
    I want to register through the web interface
    So that I can create my account easily

Background:
    Given I am on the nopCommerce home page
    When I navigate to "/register"

@Positive @HappyPath
Scenario: Successfully register a new user via UI
    When I enter "John" in the "First Name" field
    And I enter "Doe" in the "Last Name" field
    And I enter "john.doe@example.com" in the "Email" field
    And I enter "SecurePass123!" in the "Password" field
    And I enter "SecurePass123!" in the "Confirm Password" field
    And I click the "Register" button
    Then I should see "Registration completed successfully" message
    And I should be redirected to the home page
    And I should see "My Account" link visible

@Negative @Validation
Scenario: Registration fails with mismatched passwords
    When I enter "John" in the "First Name" field
    And I enter "Doe" in the "Last Name" field
    And I enter "john.doe@example.com" in the "Email" field
    And I enter "SecurePass123!" in the "Password" field
    And I enter "DifferentPass123!" in the "Confirm Password" field
    And I click the "Register" button
    Then I should see "Passwords do not match" error message
    And the "Register" button should be disabled
```

---

## 🎯 Step Definition Generation

### API Step Definitions with Copilot

**Copilot Prompt in C# File:**

```csharp
// File: StepDefinitions/UserRegistrationSteps.cs

// PROMPT: Generate step definitions for User Registration API feature
// Use existing ApiSteps pattern (RestSharp, ScenarioContext)
// Include:
// - Input field validation
// - User registration
// - Success message verification
// - Error message verification
// - Navigate to different pages
// Follow async/await pattern

using Reqnroll;
using PlaywrightTests.Utils;
using PlaywrightTests.Pages;
using NUnit.Framework;

namespace PlaywrightTests.StepDefinitions
{
    [Binding]
    public class UserRegistrationSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly IPage _page;
        private RegisterPage _registerPage;

        public UserRegistrationSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _page = _scenarioContext.Get<IPage>("page");
            _registerPage = new RegisterPage(_page);
        }

        // [Copilot generates complete step definitions:]

        [When(@"I enter ""(.*)"" in the ""(.*)"" field")]
        public async Task WhenIEnterInTheField(string value, string fieldName)
        {
            await _registerPage.FillFieldAsync(fieldName, value);
            Logger.Info($"Entered '{value}' in '{fieldName}' field");
        }

        [When(@"I click the ""(.*)"" button")]
        public async Task WhenIClickTheButton(string buttonName)
        {
            await _registerPage.ClickButtonAsync(buttonName);
            Logger.Info($"Clicked '{buttonName}' button");
        }

        [Then(@"I should see ""(.*)"" message")]
        public async Task ThenIShouldSeeMessage(string expectedMessage)
        {
            var actualMessage = await _registerPage.GetSuccessMessageAsync();
            Assert.That(actualMessage, Does.Contain(expectedMessage),
                $"Expected message to contain '{expectedMessage}' but got '{actualMessage}'");
            Logger.Pass($"Successfully verified message: {expectedMessage}");
        }

        [Then(@"I should see ""(.*)"" error message")]
        public async Task ThenIShouldSeeErrorMessage(string expectedError)
        {
            var actualError = await _registerPage.GetErrorMessageAsync();
            Assert.That(actualError, Does.Contain(expectedError),
                $"Expected error to contain '{expectedError}' but got '{actualError}'");
            Logger.Pass($"Successfully verified error: {expectedError}");
        }

        [Then(@"the ""(.*)"" button should be disabled")]
        public async Task ThenTheButtonShouldBeDisabled(string buttonName)
        {
            var isDisabled = await _registerPage.IsButtonDisabledAsync(buttonName);
            Assert.That(isDisabled, Is.True, $"Expected '{buttonName}' button to be disabled");
            Logger.Pass($"Verified '{buttonName}' button is disabled");
        }

        [Then(@"I should be redirected to the (.*)")]
        public async Task ThenIShouldBeRedirectedToThePage(string pageName)
        {
            var currentUrl = _page.Url;
            var expectedUrl = pageName.ToLower().Replace(" ", "-");
            Assert.That(currentUrl, Does.Contain(expectedUrl),
                $"Expected to be on '{pageName}' but current URL is '{currentUrl}'");
            Logger.Pass($"Successfully redirected to {pageName}");
        }
    }
}
```

---

## 🏗️ Page Object Generation

### Using Copilot for Page Objects

**Copilot Prompt:**

```csharp
// File: Pages/RegisterPage.cs

// PROMPT: Generate Page Object for User Registration page
// URL: /register
// Elements:
// - First Name input (#FirstName)
// - Last Name input (#LastName)
// - Email input (#Email)
// - Password input (#Password)
// - Confirm Password input (#ConfirmPassword)
// - Register button (#register-button)
// - Success message (.result)
// - Error messages (.field-validation-error)
// Methods: FillForm, ValidateErrors, GetSuccessMessage
// Use Playwright for .NET
// Include waits and error handling

using Microsoft.Playwright;
using PlaywrightTests.Utils;

namespace PlaywrightTests.Pages
{
    public class RegisterPage
    {
        private readonly IPage _page;

        // Locators
        private ILocator FirstNameInput => _page.Locator("#FirstName");
        private ILocator LastNameInput => _page.Locator("#LastName");
        private ILocator EmailInput => _page.Locator("#Email");
        private ILocator PasswordInput => _page.Locator("#Password");
        private ILocator ConfirmPasswordInput => _page.Locator("#ConfirmPassword");
        private ILocator RegisterButton => _page.Locator("#register-button");
        private ILocator SuccessMessage => _page.Locator(".result");
        private ILocator ErrorMessages => _page.Locator(".field-validation-error");

        public RegisterPage(IPage page)
        {
            _page = page;
        }

        // [Copilot generates complete methods:]

        public async Task NavigateAsync()
        {
            await _page.GotoAsync("/register");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Logger.Info("Navigated to registration page");
        }

        public async Task FillFieldAsync(string fieldName, string value)
        {
            var locator = fieldName switch
            {
                "First Name" => FirstNameInput,
                "Last Name" => LastNameInput,
                "Email" => EmailInput,
                "Password" => PasswordInput,
                "Confirm Password" => ConfirmPasswordInput,
                _ => throw new ArgumentException($"Unknown field: {fieldName}")
            };

            await locator.FillAsync(value);
            await Task.Delay(100); // Small delay for UI stability
            Logger.Info($"Filled '{fieldName}' with value");
        }

        public async Task ClickButtonAsync(string buttonName)
        {
            var locator = buttonName switch
            {
                "Register" => RegisterButton,
                _ => _page.Locator($"button:has-text('{buttonName}')")
            };

            await locator.ClickAsync();
            Logger.Info($"Clicked '{buttonName}' button");
        }

        public async Task<string> GetSuccessMessageAsync()
        {
            await SuccessMessage.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });
            var message = await SuccessMessage.TextContentAsync();
            return message?.Trim() ?? string.Empty;
        }

        public async Task<string> GetErrorMessageAsync()
        {
            await ErrorMessages.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 5000
            });
            var error = await ErrorMessages.First.TextContentAsync();
            return error?.Trim() ?? string.Empty;
        }

        public async Task<bool> IsButtonDisabledAsync(string buttonName)
        {
            var locator = buttonName switch
            {
                "Register" => RegisterButton,
                _ => _page.Locator($"button:has-text('{buttonName}')")
            };

            var isDisabled = await locator.IsDisabledAsync();
            return isDisabled;
        }

        public async Task FillRegistrationFormAsync(
            string firstName,
            string lastName,
            string email,
            string password,
            string confirmPassword)
        {
            await FirstNameInput.FillAsync(firstName);
            await LastNameInput.FillAsync(lastName);
            await EmailInput.FillAsync(email);
            await PasswordInput.FillAsync(password);
            await ConfirmPasswordInput.FillAsync(confirmPassword);
            Logger.Info("Filled complete registration form");
        }

        public async Task<List<string>> GetAllErrorMessagesAsync()
        {
            var count = await ErrorMessages.CountAsync();
            var errors = new List<string>();

            for (int i = 0; i < count; i++)
            {
                var error = await ErrorMessages.Nth(i).TextContentAsync();
                if (!string.IsNullOrWhiteSpace(error))
                {
                    errors.Add(error.Trim());
                }
            }

            return errors;
        }
    }
}
```

---

## 🎲 Test Data Generation

### Using Bogus with Copilot

**Copilot Prompt:**

```csharp
// File: TestData/UserTestDataBuilder.cs

// PROMPT: Generate test data builder for User entity
// Use Bogus library for fake data generation
// Include methods for:
// - Valid user (all fields correct)
// - Invalid email formats
// - Weak passwords
// - Edge cases (very long names, special characters)
// - Builder pattern for flexibility

using Bogus;

namespace PlaywrightTests.TestData
{
    public class UserTestDataBuilder
    {
        private readonly Faker _faker;
        private string? _email;
        private string? _password;
        private string? _firstName;
        private string? _lastName;

        public UserTestDataBuilder()
        {
            _faker = new Faker();
        }

        // [Copilot generates complete builder:]

        public UserTestDataBuilder WithValidEmail()
        {
            _email = _faker.Internet.Email();
            return this;
        }

        public UserTestDataBuilder WithInvalidEmail(string invalidEmail)
        {
            _email = invalidEmail;
            return this;
        }

        public UserTestDataBuilder WithStrongPassword()
        {
            _password = _faker.Internet.Password(12, true, "\\w", "A1!");
            return this;
        }

        public UserTestDataBuilder WithWeakPassword()
        {
            _password = "weak";
            return this;
        }

        public UserTestDataBuilder WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        public UserTestDataBuilder WithRandomFirstName()
        {
            _firstName = _faker.Name.FirstName();
            return this;
        }

        public UserTestDataBuilder WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        public UserTestDataBuilder WithRandomLastName()
        {
            _lastName = _faker.Name.LastName();
            return this;
        }

        public UserRegistrationRequest Build()
        {
            return new UserRegistrationRequest
            {
                Email = _email ?? _faker.Internet.Email(),
                Password = _password ?? _faker.Internet.Password(12, true, "\\w", "A1!"),
                FirstName = _firstName ?? _faker.Name.FirstName(),
                LastName = _lastName ?? _faker.Name.LastName()
            };
        }

        // Predefined scenarios
        public static UserRegistrationRequest ValidUser()
        {
            return new UserTestDataBuilder()
                .WithValidEmail()
                .WithStrongPassword()
                .WithRandomFirstName()
                .WithRandomLastName()
                .Build();
        }

        public static UserRegistrationRequest InvalidEmailUser()
        {
            return new UserTestDataBuilder()
                .WithInvalidEmail("invalid-email")
                .WithStrongPassword()
                .WithRandomFirstName()
                .WithRandomLastName()
                .Build();
        }

        public static UserRegistrationRequest WeakPasswordUser()
        {
            return new UserTestDataBuilder()
                .WithValidEmail()
                .WithWeakPassword()
                .WithRandomFirstName()
                .WithRandomLastName()
                .Build();
        }
    }

    public class UserRegistrationRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
```

---

## 🚀 Complete Workflow Example

### End-to-End: From ADO Story to Running Test

**Step 1: ADO Work Item**
```
ID: 12345
Title: Implement User Registration API
Type: User Story

Acceptance Criteria:
✓ POST /users/register accepts email, password, firstName, lastName
✓ Returns 201 with userId on success
✓ Validates email format
✓ Validates password strength (min 8 chars)
✓ Returns 400 for validation errors
✓ Returns 409 for duplicate email
```

**Step 2: Create Feature File (with Copilot)**
```gherkin
# Type comment: Generate feature file for work item 12345
# [Copilot generates complete file]

@API @WorkItem:12345 @UserManagement
Feature: User Registration API
   # ... [generated scenarios]
```

**Step 3: Generate Step Definitions (with Copilot)**
```csharp
// Type comment: Generate step definitions for User Registration
// [Copilot generates using existing patterns]
```

**Step 4: Run Test & Publish**
```bash
dotnet test --filter "WorkItem:12345"
```

**Total Time: 15-20 minutes** (vs 2-3 hours manual)

---

## ✅ Best Practices

### 1. **Write Clear Prompts**

❌ Bad: "Generate test"
✅ Good: "Generate Gherkin feature file for user login API with positive and negative scenarios, including email validation and authentication errors"

### 2. **Provide Context**

Always include:
- Existing code patterns to follow
- Technology stack (Playwright, RestSharp, etc.)
- Naming conventions
- Error handling approach

### 3. **Review Generated Code**

- ✅ Verify logic is correct
- ✅ Check for security issues
- ✅ Ensure consistent with framework patterns
- ✅ Add missing error handling

### 4. **Iterate and Refine**

- Generate initial version
- Test and identify issues
- Refine prompt and regenerate
- Keep best version

### 5. **Build a Prompt Library**

Save effective prompts in your team wiki for reuse.

---

##📚 Copilot Chat Commands

```
/explain - Explain selected code
/fix - Fix errors in code
/tests - Generate unit tests
/doc - Generate documentation
/optimize - Suggest performance improvements
```

---

**Version:** 1.0  
**Last Updated:** November 2025  
**Maintained By:** QA Automation Team

