# API-First Testing Workflow
## 100% API Coverage Before UI Automation

---

## 🎯 Overview

This document defines the **mandatory** workflow for shift-left testing where **100% API test coverage must be achieved before any UI automation begins**. This ensures that business logic is thoroughly validated at the API layer, making UI tests faster, more reliable, and focused on user experience rather than business logic validation.

---

## 📋 Table of Contents

1. [Core Principle](#core-principle)
2. [API Coverage Definition](#api-coverage-definition)
3. [Step-by-Step Workflow](#step-by-step-workflow)
4. [Quality Gates](#quality-gates)
5. [Team Collaboration](#team-collaboration)
6. [Metrics & Monitoring](#metrics--monitoring)

---

## 🎯 Core Principle

### The API-First Rule

```
┌─────────────────────────────────────────────────────────┐
│                                                         │
│   NO UI AUTOMATION SHALL BEGIN UNTIL:                  │
│                                                         │
│   ✅ 100% of API endpoints are tested                  │
│   ✅ All happy path scenarios pass                     │
│   ✅ All error scenarios pass                          │
│   ✅ All business validations pass                     │
│   ✅ API tests run in CI pipeline                      │
│   ✅ QA Manager approves API coverage                  │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

### Why API-First?

| Benefit | Description |
|---------|-------------|
| **Early Bug Detection** | Find issues before UI is built |
| **Faster Execution** | API tests run 10-100x faster than UI |
| **Better Reliability** | API tests are less flaky than UI |
| **Reusable Data Setup** | Use API calls to set up UI test data |
| **Business Logic Focus** | Validate all business rules at API level |
| **Cost Efficiency** | Fix bugs earlier = lower cost |

---

## 📊 API Coverage Definition

### What Counts as "100% Coverage"?

#### 1. **Endpoint Coverage**

Every REST endpoint must have automated tests:

```
✅ GET    /api/users           - List users
✅ GET    /api/users/{id}      - Get user by ID
✅ POST   /api/users           - Create user
✅ PUT    /api/users/{id}      - Update user
✅ DELETE /api/users/{id}      - Delete user
✅ POST   /api/users/login     - User login
✅ POST   /api/users/logout    - User logout
```

#### 2. **Scenario Coverage**

For each endpoint, test:

**Happy Path (Positive Scenarios)**
- ✅ Valid request with all required fields
- ✅ Valid request with optional fields
- ✅ Successful response validation
- ✅ Response data accuracy
- ✅ Response time within SLA

**Error Handling (Negative Scenarios)**
- ✅ Missing required fields (400)
- ✅ Invalid data format (400)
- ✅ Invalid data values (400)
- ✅ Authentication failure (401)
- ✅ Authorization failure (403)
- ✅ Resource not found (404)
- ✅ Duplicate resource (409)
- ✅ Server errors (500)

**Business Validation**
- ✅ Email format validation
- ✅ Password strength validation
- ✅ Age restrictions
- ✅ Business rule enforcement
- ✅ Data transformations
- ✅ Calculated fields

**Security Testing**
- ✅ Authentication required
- ✅ Authorization rules
- ✅ Input sanitization
- ✅ SQL injection prevention
- ✅ XSS prevention

#### 3. **Coverage Checklist Template**

Use this checklist for each user story:

```markdown
## API Coverage Checklist - [Story ID]

### Endpoints
- [ ] All endpoints documented in Swagger
- [ ] All endpoints have automated tests
- [ ] All HTTP methods tested (GET, POST, PUT, DELETE)

### Happy Path
- [ ] All success scenarios automated
- [ ] Response status codes validated
- [ ] Response schemas validated
- [ ] Response data accuracy verified
- [ ] Performance baselines established

### Error Handling
- [ ] All 4xx errors tested
- [ ] All 5xx errors tested
- [ ] Error messages validated
- [ ] Error response schemas validated

### Business Logic
- [ ] All validation rules tested
- [ ] All calculations tested
- [ ] All data transformations tested
- [ ] All state transitions tested

### Security
- [ ] Authentication tested
- [ ] Authorization tested
- [ ] Input validation tested
- [ ] Data encryption verified (if applicable)

### Integration
- [ ] Database operations verified
- [ ] External service calls tested/mocked
- [ ] Message queue operations tested (if applicable)

### Sign-Off
- [ ] QA Engineer: [Name] ✅
- [ ] QA Manager: [Name] ✅
- [ ] Date: [YYYY-MM-DD]
```

---

## 🔄 Step-by-Step Workflow

### Phase 1: Pre-Development (Sprint Planning)

#### Day 0: User Story Created

**Participants:** PO, Architect, QA Lead, Dev Lead

**Activities:**
1. **Product Owner** writes acceptance criteria in BDD format
2. **Architect** provides API contract/Swagger specification
3. **QA Lead** reviews for testability
4. **Dev Lead** reviews for feasibility

**Deliverables:**
- [ ] User story with BDD acceptance criteria
- [ ] API contract in Swagger/OpenAPI format
- [ ] Test data requirements documented
- [ ] Story marked "Ready for Sprint"

**Example ADO Work Item:**

```
Title: User Registration API

Description:
Implement user registration endpoint that allows new users to create accounts.

Acceptance Criteria (BDD Format):

Scenario: Successfully register with valid credentials
  Given the API is available at "/api/users/register"
  When I send a POST request with:
    - email: valid email format
    - password: meets strength requirements
    - firstName: non-empty string
    - lastName: non-empty string
  Then the response status should be 201 Created
  And the response should contain userId
  And the response should contain email
  And a welcome email should be sent

Scenario: Registration fails with invalid email
  Given the API is available at "/api/users/register"
  When I send a POST request with invalid email format
  Then the response status should be 400 Bad Request
  And the error message should indicate "Invalid email format"

[... more scenarios ...]

API Contract:
POST /api/v1/users/register
Request Body:
{
  "email": "string (email format, required)",
  "password": "string (min 8 chars, 1 uppercase, 1 number, required)",
  "firstName": "string (max 50 chars, required)",
  "lastName": "string (max 50 chars, required)"
}

Response 201:
{
  "userId": "guid",
  "email": "string",
  "createdAt": "datetime"
}

Response 400:
{
  "errors": [
    {
      "field": "string",
      "message": "string"
    }
  ]
}
```

---

### Phase 2: API Test Creation (Day 1)

#### Day 1 Morning: Create Feature File

**Owner:** QA Automation Engineer

**Activities:**
1. Create `.feature` file from acceptance criteria
2. Add appropriate tags (@API, @WorkItem:ID, @Smoke, etc.)
3. Use AI Copilot to generate scenarios
4. Link to ADO work item
5. Commit to feature branch

**Template:**

```gherkin
@API @WorkItem:12345 @UserManagement @Smoke
Feature: User Registration API
    As a new user
    I want to register via API
    So that I can access the system

Background:
    Given I set the API base URL to "https://api.example.com/v1"
    And I set request header "Content-Type" to "application/json"

# ... scenarios from acceptance criteria
```

**Time:** 30-60 minutes with AI assistance

---

#### Day 1 Afternoon: Implement API Tests

**Owner:** QA Automation Engineer

**Activities:**
1. Generate step definitions (reuse existing patterns)
2. Set up test data builders
3. Implement mock server if API not ready
4. Run tests against mock/contract
5. Tests should FAIL initially (TDD approach)

**Using Mock Server (WireMock):**

```csharp
// MockServers/UserRegistrationMock.cs
using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

public class UserRegistrationMock
{
    private WireMockServer _mockServer;

    public void Start()
    {
        _mockServer = WireMockServer.Start();

        // Mock successful registration
        _mockServer
            .Given(Request.Create()
                .WithPath("/api/v1/users/register")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(201)
                .WithHeader("Content-Type", "application/json")
                .WithBody(@"{
                    ""userId"": ""123e4567-e89b-12d3-a456-426614174000"",
                    ""email"": ""test@example.com"",
                    ""createdAt"": ""2024-01-01T10:00:00Z""
                }"));

        // Mock validation error
        _mockServer
            .Given(Request.Create()
                .WithPath("/api/v1/users/register")
                .WithBody(new JsonPathMatcher("$.email == 'invalid-email'")))
            .RespondWith(Response.Create()
                .WithStatusCode(400)
                .WithBody(@"{
                    ""errors"": [{
                        ""field"": ""email"",
                        ""message"": ""Invalid email format""
                    }]
                }"));
    }

    public string GetMockUrl() => _mockServer.Urls[0];

    public void Stop() => _mockServer.Stop();
}
```

**Time:** 2-4 hours (with existing framework + AI)

---

### Phase 3: Development (Day 1-2)

#### Parallel Development

**Developer Activities:**
1. Review feature file and API contract
2. Implement API endpoint
3. Run API tests locally during development
4. Fix issues until tests pass
5. Commit code to feature branch

**Collaboration Points:**
- Dev can ask QA about test scenarios
- QA can ask Dev about technical blockers
- Both use same API contract as source of truth

**Developer Workflow:**

```bash
# Clone repo and checkout feature branch
git checkout feature/user-registration

# Run API tests
dotnet test --filter "WorkItem:12345&Category=API"

# During development, tests initially fail
# ❌ Expected: 201, Actual: 500 (endpoint not implemented)

# After implementation, tests pass
# ✅ All API tests passing

# Commit changes
git add .
git commit -m "feat: implement user registration API"
git push origin feature/user-registration
```

**Time:** 1-2 days (depending on complexity)

---

### Phase 4: API Testing Complete (Day 2-3)

#### Pull Request & CI Pipeline

**Activities:**
1. Developer creates PR
2. CI pipeline runs automatically:
   - Build solution
   - Run API tests
   - Generate test report
   - Publish results to ADO
3. API tests MUST pass before merge
4. Code review includes test review

**Azure Pipeline (API Test Gate):**

```yaml
- stage: APITests
  displayName: 'API Tests (Mandatory Gate)'
  jobs:
  - job: RunAPITests
    steps:
    - task: DotNetCoreCLI@2
      displayName: 'Run API Tests'
      inputs:
        command: 'test'
        arguments: '--filter "Category=API" --logger trx'
      continueOnError: false  # FAIL pipeline if tests fail

    - task: PublishTestResults@2
      condition: always()
      inputs:
        testResultsFiles: '**/*.trx'
        testRunTitle: 'API Tests'
        failTaskOnFailedTests: true  # BLOCK merge if tests fail
```

**Quality Gate:**
- ✅ 100% API tests passing
- ✅ No critical/high severity bugs
- ✅ Code coverage ≥ 80%
- ✅ API performance within SLA

**Time:** Automated (5-10 minutes)

---

### Phase 5: UI Automation (Day 3-5)

#### Only After API Tests Pass

**QA Manager Approval Required:**
```
API Coverage Review Checklist:
✅ All endpoints tested
✅ All scenarios covered
✅ All tests passing in CI
✅ Test report reviewed
✅ No blocker issues
✅ Performance acceptable

Approved By: [QA Manager Name]
Date: [YYYY-MM-DD]

Status: ✅ APPROVED FOR UI AUTOMATION
```

**UI Test Creation:**
1. Create UI feature file (can reuse scenarios)
2. Implement Page Objects
3. Implement UI step definitions
4. Use API calls for test data setup
5. Run UI tests

**Using API for Test Data Setup:**

```csharp
[BeforeScenario("@UI", "@Registration")]
public async Task SetupTestData()
{
    // Use API to create test user (faster than UI)
    var apiHelper = new ApiHelper();
    apiHelper.SetBaseUrl("https://api.example.com/v1");
    
    var userData = UserTestDataBuilder.ValidUser();
    await apiHelper.SetRequestBodyFromObject(userData);
    await apiHelper.SendRequestAsync("POST", "/users/register");
    
    _scenarioContext.Set(userData.Email, "TestUserEmail");
    _scenarioContext.Set(userData.Password, "TestUserPassword");
}
```

**Time:** 1-2 days

---

## 🚦 Quality Gates

### Gate 1: API Contract Ready

**Criteria:**
- [ ] Swagger/OpenAPI spec complete
- [ ] Request/response schemas defined
- [ ] Error codes documented
- [ ] Authentication requirements clear

**Owner:** Architect + Dev Lead  
**Approver:** QA Lead

---

### Gate 2: API Tests Created

**Criteria:**
- [ ] Feature file created
- [ ] All scenarios from AC covered
- [ ] Step definitions implemented
- [ ] Tests can run (even if failing)
- [ ] Linked to ADO work item

**Owner:** QA Engineer  
**Approver:** QA Lead

---

### Gate 3: API Tests Passing

**Criteria:**
- [ ] 100% API tests passing
- [ ] All happy paths green
- [ ] All error scenarios green
- [ ] All validations green
- [ ] Performance acceptable
- [ ] Tests run in CI pipeline

**Owner:** Dev + QA Engineer  
**Approver:** QA Manager

**This gate MUST pass before UI work begins!**

---

### Gate 4: UI Tests Complete

**Criteria:**
- [ ] UI feature file created
- [ ] Page Objects implemented
- [ ] UI step definitions implemented
- [ ] 100% UI tests passing
- [ ] Tests run in CI pipeline

**Owner:** QA Engineer  
**Approver:** QA Manager

---

## 👥 Team Collaboration Model

### Daily Standup Topics

```
API-First Status Update:

1. Stories in "API Tests In Progress"
   - [12345] User Registration - 80% complete, ETA today
   - [12346] User Login - Just started

2. Stories "API Tests Complete" (ready for UI)
   - [12340] Password Reset - Ready for UI automation

3. Blockers
   - [12347] Waiting for API contract from architect
   - [12348] Mock server issues, need dev help
```

### Communication Channels

| Channel | Purpose | Participants |
|---------|---------|--------------|
| **Slack: #api-testing** | API test status updates | QA, Dev, Arch |
| **Slack: #api-contracts** | Contract discussions | Arch, Dev, QA |
| **ADO Board** | Work item tracking | All |
| **PR Comments** | Test-specific feedback | QA, Dev |

---

## 📈 Metrics & Monitoring

### Key Metrics Dashboard

Create ADO dashboard to track:

#### 1. API Coverage Metric

```
API Coverage % = (Stories with API Tests Passing / Total Stories) × 100

Target: 100% before UI work begins
Current: [Track in real-time]
```

#### 2. API-First Compliance

```
Compliance % = (Stories following API-first / Total Stories) × 100

Target: 100%
Current: [Track weekly]
```

#### 3. Time Metrics

| Metric | Target | Actual |
|--------|--------|--------|
| Time to create API tests | < 4 hours | - |
| Time for API tests to pass | < 2 days | - |
| Time to create UI tests | < 2 days | - |
| Total story cycle time | < 5 days | - |

#### 4. Quality Metrics

| Metric | Target | Actual |
|--------|--------|--------|
| API test pass rate | 100% | - |
| Bugs found by API tests | > 70% | - |
| UI test flakiness | < 5% | - |
| Production bugs | < 5/sprint | - |

### Weekly Report Template

```markdown
## API-First Testing Weekly Report
**Week of:** [Date Range]

### Summary
- Stories Completed: X
- API-First Compliance: 100% ✅
- Total API Tests Created: X
- Total UI Tests Created: Y

### API Coverage
- Stories with 100% API coverage: X/Y (Z%)
- Stories blocked waiting for API: N

### Quality
- Bugs found by API tests: X
- Bugs found by UI tests: Y
- Production bugs: Z

### Blockers
- [List any blockers to API-first workflow]

### Action Items
- [Improvements needed]
```

---

## 🎓 Training Checklist

### For QA Engineers

- [ ] BDD/Gherkin syntax training
- [ ] API testing fundamentals
- [ ] Framework walkthrough (Reqnroll + RestSharp)
- [ ] AI Copilot for test generation
- [ ] Mock server usage
- [ ] ADO integration
- [ ] API-first workflow

### For Developers

- [ ] API contract design
- [ ] Running automation tests locally
- [ ] Interpreting test failures
- [ ] API-first workflow
- [ ] Test data management

### For Product Owners

- [ ] Writing BDD acceptance criteria
- [ ] API coverage requirements
- [ ] Review feature files
- [ ] Understanding API-first benefits

---

## ✅ Success Criteria

The API-First workflow is successful when:

1. ✅ **100% stories** follow API-first approach
2. ✅ **Zero UI tests** created before API tests pass
3. ✅ **> 70% bugs** found at API layer
4. ✅ **< 5% flaky** UI tests
5. ✅ **< 5 days** average story cycle time
6. ✅ **Team adoption** is 100%

---

## 📚 Related Documentation

- [Main Architecture](./AI_DRIVEN_AUTOMATION_ARCHITECTURE.md)
- [ADO Integration](./ADO_INTEGRATION_GUIDE.md)
- [AI-Assisted Testing](./AI_ASSISTED_TEST_CREATION.md)

---

**Version:** 1.0  
**Last Updated:** November 2025  
**Maintained By:** QA Automation Team

