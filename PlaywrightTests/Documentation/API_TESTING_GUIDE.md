# 🚀 API Testing Framework Guide

## 📖 Overview

This framework provides **fully reusable** API testing step definitions for Reqnroll/BDD. You can create comprehensive API tests by writing feature files **without implementing new step definitions**.

---

## ✨ Key Features

- ✅ **Zero Code Needed** - All steps are reusable
- ✅ **Multiple Input Methods** - Inline JSON, JSON files, or tables
- ✅ **Variable Storage & Reuse** - Save and reuse response values
- ✅ **Comprehensive Validations** - Status, body, JSON path, arrays, headers
- ✅ **All HTTP Methods** - GET, POST, PUT, DELETE, PATCH, etc.
- ✅ **Dynamic Values** - Use saved variables in requests
- ✅ **ExtentReports Integration** - Beautiful test reports

---

## 📁 Project Structure

```
PlaywrightTests/
├── Features/
│   ├── PetStoreAPI.feature          # API test examples
│   ├── Authentication.feature       # UI tests
│   └── ProductSearch.feature        # UI tests
├── StepDefinitions/
│   ├── ApiSteps.cs                  # ⭐ Generic API steps (reusable)
│   ├── AuthenticationSteps.cs       # UI steps
│   └── ProductSearchSteps.cs        # UI steps
├── Utils/
│   ├── ApiHelper.cs                 # API helper class
│   └── Logger.cs
├── TestData/
│   ├── CreatePet.json              # Request payload examples
│   ├── UpdatePet.json
│   ├── CreateOrder.json
│   └── CreateUser.json
└── README.md
```

---

## 🎯 Quick Start

### Basic Example

```gherkin
@API @Debug
Scenario: Create a new pet
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"
    When I set request body to:
        """
        {
            "name": "Fluffy",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Fluffy"
```

---

## 📚 Complete Step Reference

### 1️⃣ Setup Steps

#### Set Base URL
```gherkin
Given I set the API base URL to "https://petstore.swagger.io/v2"
When I set the API base URL to "https://api.example.com"
```

#### Set Headers
```gherkin
Given I set request header "Content-Type" to "application/json"
And I set request header "Authorization" to "Bearer {token}"
And I set request header "api-key" to "my-api-key-123"
```

#### Set Query Parameters
```gherkin
Given I set query parameter "status" to "available"
And I set query parameter "page" to "1"
And I set query parameter "limit" to "10"
```

---

### 2️⃣ Request Body Setup

#### Option A: Inline JSON (Small Payloads)
```gherkin
When I set request body to:
    """
    {
        "name": "Fluffy",
        "status": "available",
        "age": 3
    }
    """
```

#### Option B: JSON from File (Large Payloads) ⭐
```gherkin
When I set request body from file "TestData/CreatePet.json"
And I set request body from file "TestData/ComplexRequest.json"
```

**File Path**: Relative to project root (where you run `dotnet test`)

#### Option C: Table Data (Structured Data)
```gherkin
When I set request body from table:
    | Key       | Value          |
    | name      | Max            |
    | status    | available      |
    | age       | 5              |
    | breed     | Golden Retriever |
```

---

### 3️⃣ Sending Requests

```gherkin
# GET
When I send a "GET" request to "/pet/1"
When I send a "GET" request to "/pet/findByStatus"

# POST
When I send a "POST" request to "/pet"

# PUT
When I send a "PUT" request to "/pet"

# DELETE
When I send a "DELETE" request to "/pet/123"

# PATCH
When I send a "PATCH" request to "/pet/123"

# With saved variables
When I send a "GET" request to "/pet/{petId}"
When I send a "DELETE" request to "/pet/{savedId}"
```

---

### 4️⃣ Status Code Validation

```gherkin
# Exact match
Then the response status code should be 200
Then the response status code should be 201
Then the response status code should be 404

# Not equal
Then the response status code should not be 404

# Range
Then the response status code should be between 200 and 299
Then the response status code should be between 400 and 499
```

---

### 5️⃣ Response Body Validation

#### Contains / Not Contains
```gherkin
Then the response body should contain "Fluffy"
And the response body should contain "available"
And the response body should not contain "deleted"
```

#### Empty / Not Empty
```gherkin
Then the response body should be empty
Then the response body should not be empty
```

#### Regex Match
```gherkin
Then the response body should match regex "\"name\":\s*\"Fluffy\""
Then the response body should match regex "^{.*}$"
```

---

### 6️⃣ JSON Path Validation ⭐

[Based on Newtonsoft.Json.Linq](https://www.newtonsoft.com/json/help/html/QueryJsonSelectTokenJsonPath.htm)

#### Check Existence
```gherkin
Then the response JSON should have "id"
Then the response JSON should have "name"
Then the response JSON should have "category.name"
Then the response JSON should not have "deletedAt"
```

#### Value Matching
```gherkin
Then the response JSON at "name" should be "Fluffy"
Then the response JSON at "status" should be "available"
Then the response JSON at "category.name" should be "Dogs"
Then the response JSON at "tags[0].name" should be "friendly"
```

#### Contains
```gherkin
Then the response JSON at "name" should contain "Fluff"
Then the response JSON at "description" should contain "friendly"
```

#### Regex
```gherkin
Then the response JSON at "email" should match regex "^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$"
```

#### Null Checks
```gherkin
Then the response JSON at "deletedAt" should be null
Then the response JSON at "name" should not be null
```

#### Numeric Comparisons
```gherkin
Then the response JSON at "age" should be greater than 0
Then the response JSON at "age" should be greater than 2
Then the response JSON at "price" should be less than 1000
```

---

### 7️⃣ Array Validation

```gherkin
# Response is an array
Then the response JSON array should have 5 items
Then the response JSON array should not be empty
Then the response JSON array should be empty

# Nested array
Then the response JSON array at "items" should have 10 items
Then the response JSON array at "tags" should have 2 items
```

---

### 8️⃣ Header Validation

```gherkin
Then the response header "Content-Type" should be "application/json"
Then the response header "Content-Type" should contain "json"
Then the response header "Content-Type" should exist
Then the response header "Authorization" should exist
```

---

### 9️⃣ Variable Storage & Reuse ⭐

#### Save Response Values
```gherkin
When I save the response JSON at "id" as "petId"
And I save the response JSON at "name" as "petName"
And I save the response JSON at "category.id" as "categoryId"
```

#### Use Saved Variables
```gherkin
# In request body
When I set request body to:
    """
    {
        "id": {petId},
        "name": "{petName} - Updated"
    }
    """

# In endpoints
When I send a "GET" request to "/pet/{petId}"
When I send a "DELETE" request to "/order/{orderId}"

# In headers
And I set request header "X-Pet-ID" to "{petId}"

# In query parameters
And I set query parameter "id" to "{petId}"
```

---

### 🔟 Debugging Steps

```gherkin
# Print response body
Then I print the response body

# Print saved variable
Then I print the saved variable "petId"
Then I print the saved variable "token"
```

---

### 1️⃣1️⃣ Cleanup

```gherkin
# Clear all request data (headers, params, body, saved values)
Given I clear all API request data
```

---

## 🎯 Complete Examples

### Example 1: Simple GET Request
```gherkin
Scenario: Get pet by ID
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    When I send a "GET" request to "/pet/1"
    Then the response status code should be 200
    And the response JSON should have "id"
    And the response JSON should have "name"
```

### Example 2: POST with Inline JSON
```gherkin
Scenario: Create a pet with inline JSON
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"
    When I set request body to:
        """
        {
            "name": "Buddy",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Buddy"
```

### Example 3: POST with JSON File (Large Payload)
```gherkin
Scenario: Create a pet from file
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"
    When I set request body from file "TestData/CreatePet.json"
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Fluffy"
```

### Example 4: Save and Reuse Values
```gherkin
Scenario: Create and then update a pet
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"
    
    # Create
    When I set request body to:
        """
        {
            "name": "Max",
            "status": "available"
        }
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    When I save the response JSON at "id" as "petId"
    
    # Update using saved ID
    When I set request body to:
        """
        {
            "id": {petId},
            "name": "Max Updated",
            "status": "sold"
        }
        """
    And I send a "PUT" request to "/pet"
    Then the response status code should be 200
    And the response JSON at "name" should be "Max Updated"
```

### Example 5: Complete CRUD Flow
```gherkin
Scenario: Complete CRUD operations
    Given I set the API base URL to "https://petstore.swagger.io/v2"
    And I set request header "Content-Type" to "application/json"
    
    # CREATE
    When I set request body to:
        """
        {"name": "Rex", "status": "available"}
        """
    And I send a "POST" request to "/pet"
    Then the response status code should be 200
    When I save the response JSON at "id" as "petId"
    
    # READ
    When I send a "GET" request to "/pet/{petId}"
    Then the response status code should be 200
    And the response JSON at "name" should be "Rex"
    
    # UPDATE
    When I set request body to:
        """
        {"id": {petId}, "name": "Rex Updated", "status": "sold"}
        """
    And I send a "PUT" request to "/pet"
    Then the response status code should be 200
    
    # DELETE
    When I send a "DELETE" request to "/pet/{petId}"
    Then the response status code should be 200
    
    # VERIFY DELETION
    When I send a "GET" request to "/pet/{petId}"
    Then the response status code should be 404
```

---

## 🏃 Running API Tests

### Run All API Tests
```bash
dotnet test --filter "Category=API"
```

### Run API Debug Test
```bash
dotnet test --filter "Category=API&Category=Debug"
```

### Run by HTTP Method
```bash
dotnet test --filter "Category=GET"
dotnet test --filter "Category=POST"
dotnet test --filter "Category=DELETE"
```

### Run by Feature Area
```bash
dotnet test --filter "Category=PetStore"
dotnet test --filter "Category=Store"
dotnet test --filter "Category=User"
```

### Run E2E Tests
```bash
dotnet test --filter "Category=E2E"
```

---

## 📦 Adding Your Own Test Data

1. Create JSON file in `TestData/` folder:

```json
// TestData/MyCustomRequest.json
{
    "field1": "value1",
    "field2": "value2",
    "nested": {
        "field3": "value3"
    }
}
```

2. Use in feature file:

```gherkin
When I set request body from file "TestData/MyCustomRequest.json"
```

---

## 🎨 JSON Path Examples

```gherkin
# Simple field
"name"                      → Root level field

# Nested field
"category.name"             → Nested object field
"address.city"              → address.city

# Array index
"tags[0]"                   → First item in tags array
"items[2].name"             → Name of third item

# Array fields
"tags[0].name"              → Name of first tag
"photoUrls[1]"              → Second photo URL

# All items in array
"tags[*].name"              → All tag names
```

For complete JSON Path syntax, see [Newtonsoft.Json Documentation](https://www.newtonsoft.com/json/help/html/QueryJsonSelectTokenJsonPath.htm)

---

## 🔧 Tips & Best Practices

### 1. Use Variables for Dynamic Data
```gherkin
When I save the response JSON at "id" as "userId"
And I send a "GET" request to "/user/{userId}/orders"
```

### 2. Use Background for Common Setup
```gherkin
Background:
    Given I set the API base URL to "https://api.example.com"
    And I set request header "Content-Type" to "application/json"
    And I set request header "api-key" to "my-key"
```

### 3. Use Files for Large/Complex Payloads
```gherkin
# DON'T do this for large JSONs
When I set request body to:
    """
    {
        ... 100 lines of JSON ...
    }
    """

# DO this instead
When I set request body from file "TestData/LargeRequest.json"
```

### 4. Tag Your Scenarios
```gherkin
@API @Smoke @GET
Scenario: Get user by ID
    ...

@API @Regression @POST @Negative
Scenario: Create user with invalid data
    ...
```

### 5. Use Descriptive Scenario Names
```gherkin
✅ Good: "Create a new pet and verify all fields are saved correctly"
❌ Bad: "Test 1"
```

---

## 🐛 Troubleshooting

### Issue: "File not found"
**Solution**: Ensure JSON files are in `TestData/` and path is correct
```gherkin
# Correct
"TestData/CreatePet.json"

# Incorrect
"/TestData/CreatePet.json"
"CreatePet.json"
```

### Issue: "JSON Path not found"
**Solution**: Print response body to verify structure
```gherkin
Then I print the response body
And the response JSON at "correct.path.here" should be "value"
```

### Issue: Variable not replaced
**Solution**: Ensure you saved the variable first
```gherkin
# Save first
When I save the response JSON at "id" as "petId"

# Then use
When I send a "GET" request to "/pet/{petId}"
```

---

## 📊 Framework Architecture

```
┌─────────────────────────────────────────┐
│        Feature Files (.feature)         │
│  (Gherkin - No code, just data)        │
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│     Step Definitions (ApiSteps.cs)      │
│  (Generic, reusable step implementations)│
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│       API Helper (ApiHelper.cs)         │
│  (RestSharp HTTP client wrapper)        │
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│          RestSharp Client               │
│       (HTTP communication)              │
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│           API Server                    │
│     (PetStore, Your API, etc.)         │
└─────────────────────────────────────────┘
```

---

## 🎉 Summary

With this framework, you can:
- ✅ Write API tests **without any C# code**
- ✅ Use **inline JSON**, **JSON files**, or **table data**
- ✅ **Save and reuse** values across steps
- ✅ Perform **comprehensive validations**
- ✅ Test **any REST API** with the same steps

**No new step definitions needed - ever!** 🚀

---

For UI testing guide, see [README.md](README.md)
For BDD migration details, see [BDD_MIGRATION_SUMMARY.md](BDD_MIGRATION_SUMMARY.md)

**Happy API Testing!** 🎯

