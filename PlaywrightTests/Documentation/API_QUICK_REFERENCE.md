# 📇 API Testing - Quick Reference Card

## 🚀 Quick Start (Copy & Paste)

```gherkin
@API @Debug
Scenario: Your First API Test
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"
    When I set request body to:
        """
        {"name": "Fluffy", "status": "available"}
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Fluffy"
```

---

## 📋 Most Used Steps

### Setup
```gherkin
Given I set the API base URL to "{url}"
And I set request header "{name}" to "{value}"
And I set query parameter "{name}" to "{value}"
```

### Request Body (3 Options)
```gherkin
# Option 1: Inline JSON
When I set request body to:
    """
    {"key": "value"}
    """

# Option 2: JSON File ⭐
When I set request body from file "TestData/request.json"

# Option 3: Table
When I set request body from table:
    | Key    | Value  |
    | name   | Max    |
    | status | active |
```

### Send Request
```gherkin
When I send a "GET" request to "/endpoint"
When I send a "POST" request to "/endpoint"
When I send a "PUT" request to "/endpoint"
When I send a "DELETE" request to "/endpoint/{id}"
```

### Validations
```gherkin
# Status
Then the response status code should be 200

# Body
Then the response body should contain "text"

# JSON Path
Then the response JSON at "name" should be "value"
Then the response JSON should have "fieldName"

# Arrays
Then the response JSON array should have 5 items
```

### Save & Reuse Values ⭐
```gherkin
# Save
When I save the response JSON at "id" as "userId"

# Use
When I send a "GET" request to "/user/{userId}"
And I set request body to:
    """
    {"id": {userId}}
    """
```

---

## 🎯 Common Patterns

### CRUD Operations
```gherkin
# CREATE
When I set request body to:
    """
    {"name": "Test"}
    """
And I send a "POST" request to "/resource"
When I save the response JSON at "id" as "resourceId"

# READ
When I send a "GET" request to "/resource/{resourceId}"

# UPDATE
When I set request body to:
    """
    {"id": {resourceId}, "name": "Updated"}
    """
And I send a "PUT" request to "/resource"

# DELETE
When I send a "DELETE" request to "/resource/{resourceId}"
```

---

## 📊 All Validation Steps

```gherkin
# Status Code
Then the response status code should be 200
Then the response status code should not be 404
Then the response status code should be between 200 and 299

# Body
Then the response body should contain "text"
Then the response body should not contain "text"
Then the response body should be empty
Then the response body should not be empty
Then the response body should match regex "pattern"

# JSON Path
Then the response JSON should have "field"
Then the response JSON should not have "field"
Then the response JSON at "field" should be "value"
Then the response JSON at "field" should contain "text"
Then the response JSON at "field" should match regex "pattern"
Then the response JSON at "field" should be null
Then the response JSON at "field" should not be null
Then the response JSON at "field" should be greater than 10
Then the response JSON at "field" should be less than 100

# Arrays
Then the response JSON array should have 5 items
Then the response JSON array should not be empty
Then the response JSON array should be empty
Then the response JSON array at "items" should have 10 items

# Headers
Then the response header "Content-Type" should be "application/json"
Then the response header "Content-Type" should contain "json"
Then the response header "Content-Type" should exist
```

---

## 🏃 Run Commands

```bash
# All API tests
dotnet test --filter "Category=API"

# Debug API test
dotnet test --filter "Category=API&Category=Debug"

# By HTTP method
dotnet test --filter "Category=POST"
dotnet test --filter "Category=GET"

# E2E tests
dotnet test --filter "Category=E2E&Category=API"
```

---

## 💡 Pro Tips

1. **Use files for large JSON**:
   ```gherkin
   When I set request body from file "TestData/LargeRequest.json"
   ```

2. **Save & reuse IDs**:
   ```gherkin
   When I save the response JSON at "id" as "petId"
   And I send a "GET" request to "/pet/{petId}"
   ```

3. **Use Background for common setup**:
   ```gherkin
   Background:
       Given I set the API base URL to "https://api.example.com"
       And I set request header "Content-Type" to "application/json"
   ```

4. **Print for debugging**:
   ```gherkin
   Then I print the response body
   And I print the saved variable "userId"
   ```

---

## 📖 Full Documentation

For complete guide with all examples:
**[API_TESTING_GUIDE.md](API_TESTING_GUIDE.md)**

For main README:
**[README.md](README.md)**

---

**Quick, Easy, Reusable!** 🎯

