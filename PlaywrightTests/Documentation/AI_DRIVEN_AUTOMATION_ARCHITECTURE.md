# AI-Driven QA Automation Architecture

## Shift-Left Testing with Azure DevOps Integration

---

## 🎯 Executive Summary

This document outlines a **shift-left automation framework** that enables:

- ✅ **API-First Testing**: 100% API coverage before UI automation
- ✅ **Early Automation**: Tests start during development, not after manual QA
- ✅ **AI-Assisted Development**: Leverage GitHub Copilot & AI tools for rapid test creation
- ✅ **Azure DevOps Integration**: Seamless workflow from user story to automated test
- ✅ **BDD Framework**: Business-readable tests using Reqnroll (SpecFlow)

---

## 📋 Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Technology Stack](#technology-stack)
3. [Test Pyramid Strategy](#test-pyramid-strategy)
4. [Workflow Integration](#workflow-integration)
5. [AI-Assisted Automation](#ai-assisted-automation)
6. [Azure DevOps Setup](#azure-devops-setup)
7. [Team Roles &amp; Responsibilities](#team-roles--responsibilities)

---

## 🏗️ Architecture Overview

### Core Principles

```
┌─────────────────────────────────────────────────────────────┐
│                    SHIFT-LEFT STRATEGY                      │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  User Story → API Contract → API Tests → Dev → UI Tests    │
│                                                             │
│  ┌──────────┐   ┌──────────┐   ┌──────────┐   ┌─────────┐│
│  │ ADO Work │ → │   API    │ → │   API    │ → │   UI    ││
│  │   Item   │   │ Contract │   │  Tests   │   │  Tests  ││
│  └──────────┘   └──────────┘   └──────────┘   └─────────┘│
│       ↓              ↓              ↓              ↓       │
│    Sprint 0      Sprint N       Sprint N      Sprint N+1  │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

### Three-Layer Test Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                   │
│                     (BDD/Gherkin)                       │
│  ┌────────────────────────────────────────────────────┐ │
│  │  Feature Files (.feature)                          │ │
│  │  - Business-readable scenarios                     │ │
│  │  - Shared between API and UI tests                 │ │
│  └────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                    AUTOMATION LAYER                     │
│                  (Step Definitions)                     │
│  ┌────────────────┐              ┌──────────────────┐  │
│  │   API Steps    │              │    UI Steps      │  │
│  │  - RestSharp   │              │  - Playwright    │  │
│  │  - Reusable    │              │  - Page Objects  │  │
│  └────────────────┘              └──────────────────┘  │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                    FRAMEWORK LAYER                      │
│              (Core Infrastructure)                      │
│  ┌────────────────────────────────────────────────────┐ │
│  │  • Reporting (ExtentReports + Azure DevOps)        │ │
│  │  • Logging (IReporter pattern)                     │ │
│  │  • Test Data Management                            │ │
│  │  • Configuration Management                        │ │
│  │  • CI/CD Pipeline Integration                      │ │
│  └────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────┘
```

---

## 🛠️ Technology Stack

### Current Framework Components

| Component                 | Technology             | Purpose                           |
| ------------------------- | ---------------------- | --------------------------------- |
| **BDD Framework**   | Reqnroll (SpecFlow)    | Business-readable test scenarios  |
| **UI Automation**   | Playwright for .NET    | Cross-browser UI testing          |
| **API Automation**  | RestSharp              | RESTful API testing               |
| **Test Runner**     | NUnit                  | Test execution engine             |
| **Reporting**       | ExtentReports          | Rich HTML test reports            |
| **IDE**             | Visual Studio 2022     | Primary development environment   |
| **AI Assistant**    | GitHub Copilot         | AI-powered code generation        |
| **Version Control** | GitHub                 | Source code management            |
| **CI/CD**           | Azure DevOps Pipelines | Continuous integration/deployment |
| **Work Management** | Azure DevOps Boards    | Story/task tracking               |

### Additional Integrations Needed

| Component                  | Technology                  | Purpose                        |
| -------------------------- | --------------------------- | ------------------------------ |
| **API Contract**     | Swagger/OpenAPI             | API specification & validation |
| **Contract Testing** | Pact (optional)             | Consumer-driven contracts      |
| **Mock Server**      | WireMock.Net                | API mocking for early testing  |
| **Test Data**        | Bogus/Faker                 | Dynamic test data generation   |
| **ADO Reporter**     | Azure DevOps Test Plans API | Push results to ADO            |

---

## 📊 Test Pyramid Strategy

### Shift-Left Testing Approach

```
                    ▲ Manual Testing
                   ╱ ╲
                  ╱   ╲ (Exploratory, Edge Cases)
                 ╱─────╲
                ╱  E2E  ╲
               ╱  (10%)  ╲ (Critical User Journeys)
              ╱───────────╲
             ╱     UI      ╲
            ╱   (20-30%)    ╲ (Key User Flows)
           ╱─────────────────╲
          ╱    Integration    ╲
         ╱      (30-40%)       ╲ (Service Integration)
        ╱─────────────────────────╲
       ╱        API Tests          ╲
      ╱         (50-60%)            ╲ (Business Logic)
     ╱───────────────────────────────╲
    ╱          Unit Tests             ╲
   ╱            (70-80%)               ╲ (Code Level)
  ╱─────────────────────────────────────╲
```

### API-First Coverage Requirements

**Before ANY UI automation can begin:**

✅ **API Coverage Checklist:**

- [ ] 100% of endpoints documented in Swagger/OpenAPI
- [ ] 100% of happy path scenarios automated
- [ ] 100% of error scenarios (4xx, 5xx) automated
- [ ] 100% of business validation rules tested
- [ ] 100% of data transformations validated
- [ ] Security testing (auth, authorization) completed
- [ ] Performance baselines established
- [ ] Contract tests validated (if applicable)

---

## 🔄 Workflow Integration

### Sprint 0: Foundation Setup

**Goal:** Establish automation foundation before development begins

```
Week 1-2: Framework Setup
├── Set up automation project in GitHub
├── Configure Azure DevOps integration
├── Create pipeline templates
├── Establish coding standards & conventions
├── Train team on BDD/Reqnroll
└── Set up AI Copilot guidelines

Week 3-4: API Contract Definition
├── Work with architects to define API contracts
├── Create Swagger/OpenAPI specifications
├── Set up mock servers for early testing
├── Create reusable API step definitions
└── Document API testing patterns
```

### Sprint N: Development Sprint Workflow

#### **Phase 1: User Story Created (Day 1)**

```
Azure DevOps Work Item Created
         ↓
┌─────────────────────────────────────────┐
│  PO/BA writes Acceptance Criteria       │
│  in BDD format (Given-When-Then)        │
└─────────────────────────────────────────┘
         ↓
┌─────────────────────────────────────────┐
│  Architect provides API contract/spec   │
│  (Swagger/OpenAPI)                      │
└─────────────────────────────────────────┘
         ↓
┌─────────────────────────────────────────┐
│  QA Engineer creates .feature file      │
│  - Uses Copilot to generate scenarios   │
│  - Links to ADO work item               │
│  - Commits to feature branch            │
└─────────────────────────────────────────┘
```

#### **Phase 2: API Automation (Day 1-2)**

```
Developer Starts Coding
         ↓
┌─────────────────────────────────────────┐
│  QA Engineer writes API tests           │
│  - Uses mock server if API not ready    │
│  - Tests against contract/spec          │
│  - AI Copilot generates step definitions│
│  - Tests fail (expected - TDD approach) │
└─────────────────────────────────────────┘
         ↓
┌─────────────────────────────────────────┐
│  Developer completes API implementation  │
│  - Runs API tests locally                │
│  - Fixes issues until tests pass         │
└─────────────────────────────────────────┘
         ↓
┌─────────────────────────────────────────┐
│  Pull Request Created                    │
│  - API tests run in CI pipeline          │
│  - Must pass before merge                │
│  - Results posted to ADO work item       │
└─────────────────────────────────────────┘
```

#### **Phase 3: UI Automation (Day 3-5)**

```
API Tests Passing (100% Coverage)
         ↓
┌─────────────────────────────────────────┐
│  QA Engineer creates UI tests           │
│  - Reuses feature file scenarios        │
│  - Implements UI step definitions       │
│  - Uses Page Object Model               │
│  - AI Copilot generates page objects    │
└─────────────────────────────────────────┘
         ↓
┌─────────────────────────────────────────┐
│  Developer completes UI implementation   │
│  - Runs UI tests locally                 │
│  - Fixes issues until tests pass         │
└─────────────────────────────────────────┘
         ↓
┌─────────────────────────────────────────┐
│  Pull Request Updated                    │
│  - All tests (API + UI) run in pipeline  │
│  - Results published to ADO Test Plans   │
└─────────────────────────────────────────┘
```

---

## 🤖 AI-Assisted Automation

### GitHub Copilot Best Practices

#### 1. **Feature File Generation**

**Prompt Template:**

```
// Generate a Gherkin feature file for [feature name]
// Given: [preconditions]
// When: [action]
// Then: [expected outcome]
// Include: positive scenarios, negative scenarios, edge cases
// Tags: @API, @Smoke, @Regression
```

**Example:**

```gherkin
# Copilot generates from ADO acceptance criteria
@API @UserManagement @Smoke
Feature: User Registration API
    As a new user
    I want to register with my email
    So that I can access the system

Background:
    Given I set the API base URL to "https://api.example.com/v1"
    And I set request header "Content-Type" to "application/json"

Scenario: Successfully register a new user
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
```

#### 2. **API Step Definitions**

**Copilot Prompt:**

```csharp
// Generate step definitions for user registration API
// Use RestSharp for HTTP requests
// Include proper error handling and assertions
// Follow existing ApiSteps.cs pattern
```

#### 3. **Page Object Generation**

**Copilot Prompt:**

```csharp
// Generate a Page Object for the User Registration page
// URL: /register
// Elements: email input, password input, confirm password input, register button
// Use Playwright for .NET
// Include async methods with proper waits
// Follow existing Page Object pattern
```

#### 4. **Test Data Generation**

**Copilot Prompt:**

```csharp
// Generate test data builder for User entity
// Use Bogus library for fake data
// Include methods for valid user, invalid email, weak password scenarios
```

### AI-Driven Test Generation Workflow

```
┌─────────────────────────────────────────────────────────┐
│  1. Extract Acceptance Criteria from ADO Work Item      │
│     → Use ADO API to fetch work item details            │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│  2. AI analyzes acceptance criteria                     │
│     → GitHub Copilot suggests test scenarios            │
│     → Engineer reviews and refines                      │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│  3. Generate feature file with Copilot                  │
│     → Converts AC to Gherkin format                     │
│     → Adds appropriate tags                             │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│  4. Generate step definitions with Copilot              │
│     → API tests: Use RestSharp pattern                  │
│     → UI tests: Use Playwright + POM pattern            │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│  5. Generate test data with Copilot                     │
│     → Use Bogus/Faker for dynamic data                  │
│     → Create data builders                              │
└─────────────────────────────────────────────────────────┘
```

---

## 🔗 Azure DevOps Setup

### ADO Board Configuration

#### 1. **Custom Fields for User Stories**

Add these fields to User Story work item type:

| Field Name              | Type    | Purpose                 |
| ----------------------- | ------- | ----------------------- |
| `API Contract Ready`  | Boolean | API spec is documented  |
| `API Tests Created`   | Boolean | API feature file exists |
| `API Tests Passing`   | Boolean | All API tests pass      |
| `UI Tests Created`    | Boolean | UI feature file exists  |
| `UI Tests Passing`    | Boolean | All UI tests pass       |
| `Automation Complete` | Boolean | All automation done     |
| `Test Report URL`     | URL     | Link to ExtentReport    |

#### 2. **Definition of Ready (DoR)**

A User Story is ready for Sprint when:

- [ ] Acceptance criteria written in BDD format
- [ ] API contract/spec provided (if API changes)
- [ ] Mock data/endpoints available
- [ ] Test data requirements documented
- [ ] Dependencies identified

#### 3. **Definition of Done (DoD)**

A User Story is complete when:

- [ ] Code committed and PR approved
- [ ] **API Tests: 100% passing** ✅
- [ ] **UI Tests: 100% passing** (if applicable) ✅
- [ ] All tests run in CI pipeline
- [ ] Test results published to ADO Test Plans
- [ ] Code coverage meets threshold (80%+)
- [ ] No critical/high severity bugs
- [ ] Documentation updated

### ADO Test Plans Integration

#### Test Hierarchy

```
Test Plan: Sprint 2024-01
  │
  ├─ Test Suite: User Management
  │   ├─ API Tests
  │   │   ├─ User Registration API
  │   │   ├─ User Login API
  │   │   └─ User Profile API
  │   │
  │   └─ UI Tests
  │       ├─ User Registration UI
  │       ├─ User Login UI
  │       └─ User Profile UI
  │
  └─ Test Suite: Order Management
      ├─ API Tests
      └─ UI Tests
```

#### Automated Test Publishing

Configure CI pipeline to publish results:

```yaml
# azure-pipelines.yml
- task: PublishTestResults@2
  inputs:
    testResultsFormat: 'NUnit'
    testResultsFiles: '**/TestResults/*.trx'
    testRunTitle: 'API + UI Automation Tests'
    mergeTestResults: true
    publishRunAttachments: true

- task: PublishPipelineArtifact@1
  inputs:
    targetPath: '$(Build.SourcesDirectory)/reports'
    artifact: 'TestReports'
    publishLocation: 'pipeline'
```

---

## 👥 Team Roles & Responsibilities

### QA Automation Engineer

**Primary Responsibilities:**

- Write feature files from acceptance criteria
- Implement API test automation (priority 1)
- Implement UI test automation (priority 2)
- Review and maintain test framework
- Collaborate with developers on testability
- Publish test results to ADO

**Daily Activities:**

- Review new user stories at sprint start
- Create/update feature files same day
- Write API tests before/during development
- Run tests locally and in pipeline
- Triage test failures
- Update test reports in ADO

### Developer

**Primary Responsibilities:**

- Provide API contracts/specs before coding
- Implement features with testability in mind
- Run automation tests locally before PR
- Fix failing tests before merging
- Collaborate on test data setup

**Daily Activities:**

- Review feature files when starting story
- Ensure API matches contract/spec
- Run API tests during development
- Fix test failures immediately
- Assist QA with technical blockers

### Product Owner / Business Analyst

**Primary Responsibilities:**

- Write acceptance criteria in BDD format
- Provide clear business rules
- Review feature files for accuracy
- Prioritize automation coverage

**Template for BDD Acceptance Criteria:**

```
Feature: [Feature Name]

Scenario: [Scenario Name]
  Given [precondition/context]
  When [user action/trigger]
  Then [expected outcome]
  And [additional validation]

Example:
Feature: User Registration

Scenario: Register with valid email and password
  Given I am a new user on the registration page
  When I enter email "test@example.com"
  And I enter password "SecurePass123!"
  And I click the "Register" button
  Then I should see "Registration successful" message
  And I should receive a welcome email
  And my account should be created in the system
```

---

## 📈 Success Metrics

### Key Performance Indicators (KPIs)

| Metric                              | Target     | Current | Tracking         |
| ----------------------------------- | ---------- | ------- | ---------------- |
| API Test Coverage                   | 100%       | -       | ADO Dashboard    |
| API Tests Created Before Dev        | 100%       | -       | ADO Custom Field |
| Test Automation Ratio               | 80%+       | -       | Test Plans       |
| Avg Time to Create Test             | < 2 hours  | -       | Manual tracking  |
| Test Failure Rate (False Positives) | < 5%       | -       | Pipeline metrics |
| Time to Fix Test Failures           | < 24 hours | -       | Pipeline metrics |
| Bugs Found by Automation            | 70%+       | -       | Bug tracking     |

### Reporting Dashboards

Create Azure DevOps dashboards to track:

1. **Sprint Automation Dashboard**

   - Stories with API tests vs without
   - API test pass rate
   - UI test pass rate
   - Automation completion rate
2. **Quality Trends Dashboard**

   - Test coverage over time
   - Automation ROI (bugs found)
   - Test execution time trends
   - Flaky test trends

---

## 🚀 Implementation Roadmap

### Phase 1: Foundation (Weeks 1-2)

- ✅ Framework already exists (Reqnroll + Playwright + RestSharp)

- [ ] Set up Azure DevOps integration
- [ ] Configure CI/CD pipelines
- [ ] Create test result publishing
- [ ] Train team on framework

### Phase 2: Process Integration (Weeks 3-4)

- [ ] Update ADO work item templates
- [ ] Define DoR/DoD with automation gates
- [ ] Create BDD writing guidelines for POs
- [ ] Set up AI Copilot templates
- [ ] Document workflow

### Phase 3: API-First Implementation (Weeks 5-8)

- [ ] Catalog all existing APIs
- [ ] Create Swagger/OpenAPI specs
- [ ] Migrate/create API tests
- [ ] Achieve 100% API coverage
- [ ] Establish API test patterns

### Phase 4: Scale & Optimize (Weeks 9-12)

- [ ] Implement parallel execution
- [ ] Optimize test execution time
- [ ] Create reusable component library
- [ ] Advanced reporting & analytics
- [ ] Continuous improvement

---

## 📚 Next Steps

1. **Read Related Documentation:**

   - [ADO Integration Guide](./ADO_INTEGRATION_GUIDE.md)
   - [AI-Assisted Test Creation](./AI_ASSISTED_TEST_CREATION.md)
   - [API-First Testing Workflow](./API_FIRST_WORKFLOW.md)
2. **Set Up Your Environment:**

   - Clone the repository
   - Install Visual Studio 2022
   - Enable GitHub Copilot
   - Configure Azure DevOps connection
3. **Try It Out:**

   - Pick a user story
   - Create a feature file
   - Generate API tests with Copilot
   - Run tests and publish results

---

**Version:** 1.0
**Last Updated:** November 2025
**Framework:** Reqnroll + Playwright + RestSharp
**Maintained By:** QA Automation Team
