# Azure DevOps Integration Guide
## Automation Framework + ADO Boards + Test Plans

---

## 🎯 Overview

This guide provides step-by-step instructions to integrate your Reqnroll automation framework with Azure DevOps for:
- ✅ Linking tests to user stories/work items
- ✅ Publishing test results to ADO Test Plans
- ✅ Automated test execution in ADO Pipelines
- ✅ Real-time status updates on work items
- ✅ Traceability from requirement to test result

---

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [ADO Work Item Customization](#ado-work-item-customization)
3. [Test Plans Setup](#test-plans-setup)
4. [Pipeline Configuration](#pipeline-configuration)
5. [Test Result Publishing](#test-result-publishing)
6. [Work Item Linking](#work-item-linking)
7. [Dashboard Creation](#dashboard-creation)

---

## ✅ Prerequisites

### Required Access
- Azure DevOps Project Administrator (for initial setup)
- Contributor access to repository
- Test Plans license (for test management)

### NuGet Packages
Add to `PlaywrightTests.csproj`:

```xml
<PackageReference Include="Microsoft.TeamFoundationServer.Client" Version="19.225.1" />
<PackageReference Include="Microsoft.VisualStudio.Services.Client" Version="19.225.1" />
<PackageReference Include="Microsoft.TeamFoundation.WorkItemTracking.Client" Version="19.225.1" />
```

---

## 🔧 ADO Work Item Customization

### Step 1: Add Custom Fields to User Story

Navigate to: `Project Settings` → `Process` → `[Your Process]` → `User Story`

#### Add these fields:

| Field Name | Type | Default | Description |
|------------|------|---------|-------------|
| `AutomationStatus` | Picklist | Not Started | Overall automation status |
| `APIContractReady` | Boolean | False | API spec documented |
| `APITestsCreated` | Boolean | False | API feature file exists |
| `APITestsPassing` | Boolean | False | API tests pass |
| `UITestsCreated` | Boolean | False | UI feature file exists |
| `UITestsPassing` | Boolean | False | UI tests pass |
| `FeatureFileLink` | String | - | Link to .feature file in repo |
| `TestReportURL` | URL | - | Link to latest ExtentReport |
| `LastTestRun` | DateTime | - | Timestamp of last test execution |
| `TestCoverage` | Integer | 0 | Percentage of scenarios automated |

#### AutomationStatus Picklist Values:
- Not Started
- API Tests In Progress
- API Tests Complete
- UI Tests In Progress
- UI Tests Complete
- Blocked

### Step 2: Customize Work Item Form

Add a new group "Test Automation" to the User Story layout:

```xml
<Group Label="Test Automation">
    <Control Label="Automation Status" Type="FieldControl" FieldName="Custom.AutomationStatus" />
    <Control Label="API Contract Ready" Type="FieldControl" FieldName="Custom.APIContractReady" />
    <Control Label="API Tests Created" Type="FieldControl" FieldName="Custom.APITestsCreated" />
    <Control Label="API Tests Passing" Type="FieldControl" FieldName="Custom.APITestsPassing" />
    <Control Label="UI Tests Created" Type="FieldControl" FieldName="Custom.UITestsCreated" />
    <Control Label="UI Tests Passing" Type="FieldControl" FieldName="Custom.UITestsPassing" />
    <Control Label="Feature File Link" Type="FieldControl" FieldName="Custom.FeatureFileLink" />
    <Control Label="Test Report URL" Type="FieldControl" FieldName="Custom.TestReportURL" />
    <Control Label="Test Coverage %" Type="FieldControl" FieldName="Custom.TestCoverage" />
</Group>
```

### Step 3: Update Definition of Done

Add to DoD criteria in process template:

```
- [ ] API Tests: 100% passing (Custom.APITestsPassing = True)
- [ ] UI Tests: 100% passing (Custom.UITestsPassing = True)
- [ ] Test coverage >= 80% (Custom.TestCoverage >= 80)
- [ ] Test Report generated and linked
```

---

## 📊 Test Plans Setup

### Step 1: Create Test Plan Hierarchy

```
Test Plan: [Project Name] - 2024
  │
  ├─ Test Suite: Sprint [Current Sprint]
  │   ├─ API Test Suite
  │   │   ├─ Authentication API
  │   │   ├─ User Management API
  │   │   └─ Order Management API
  │   │
  │   └─ UI Test Suite
  │       ├─ Authentication UI
  │       ├─ User Management UI
  │       └─ Order Management UI
  │
  └─ Test Suite: Regression
      ├─ API Regression
      └─ UI Regression
```

### Step 2: Create Test Cases from Feature Files

**Option A: Manual Creation**

For each feature file scenario, create a test case:
- Title: Scenario name
- Steps: Gherkin steps
- Tags: Add as test case tags
- Link to User Story

**Option B: Automated Creation** (Recommended)

Create a utility to auto-generate test cases from .feature files:

```csharp
// Utils/AdoTestCaseCreator.cs
using Microsoft.TeamFoundation.WorkItemTracking.WebApi;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi.Models;
using Microsoft.VisualStudio.Services.Common;
using Microsoft.VisualStudio.Services.WebApi;

public class AdoTestCaseCreator
{
    private readonly string _orgUrl;
    private readonly string _pat;
    private readonly string _project;

    public AdoTestCaseCreator(string orgUrl, string pat, string project)
    {
        _orgUrl = orgUrl;
        _pat = pat;
        _project = project;
    }

    public async Task<int> CreateTestCaseFromScenario(
        string featureName,
        string scenarioName,
        List<string> steps,
        List<string> tags,
        int userStoryId)
    {
        var credentials = new VssBasicCredential(string.Empty, _pat);
        var connection = new VssConnection(new Uri(_orgUrl), credentials);
        var witClient = connection.GetClient<WorkItemTrackingHttpClient>();

        var document = new JsonPatchDocument
        {
            new JsonPatchOperation
            {
                Operation = Operation.Add,
                Path = "/fields/System.Title",
                Value = $"{featureName} - {scenarioName}"
            },
            new JsonPatchOperation
            {
                Operation = Operation.Add,
                Path = "/fields/Microsoft.VSTS.TCM.Steps",
                Value = string.Join("<br>", steps)
            },
            new JsonPatchOperation
            {
                Operation = Operation.Add,
                Path = "/fields/System.Tags",
                Value = string.Join("; ", tags)
            },
            new JsonPatchOperation
            {
                Operation = Operation.Add,
                Path = "/relations/-",
                Value = new
                {
                    rel = "Microsoft.VSTS.Common.TestedBy-Reverse",
                    url = $"{_orgUrl}/{_project}/_apis/wit/workItems/{userStoryId}"
                }
            }
        };

        var result = await witClient.CreateWorkItemAsync(document, _project, "Test Case");
        return result.Id.Value;
    }
}
```

### Step 3: Link Test Cases to Automated Tests

Add test case IDs to feature files using tags:

```gherkin
@API @UserManagement @TestCase:12345
Scenario: Successfully register a new user
  Given I set the API base URL to "https://api.example.com"
  When I send a "POST" request to "/users/register"
  Then the response status code should be 201
```

---

## 🚀 Pipeline Configuration

### Create Azure Pipeline YAML

**File:** `azure-pipelines.yml` (root of repository)

```yaml
trigger:
  branches:
    include:
      - main
      - develop
      - feature/*

pr:
  branches:
    include:
      - main
      - develop

pool:
  vmImage: 'windows-latest'

variables:
  solution: '**/*.sln'
  buildPlatform: 'Any CPU'
  buildConfiguration: 'Release'
  testProject: '**/PlaywrightTests.csproj'

stages:
- stage: Build
  displayName: 'Build and Test'
  jobs:
  - job: BuildAndTest
    displayName: 'Build Solution and Run Tests'
    steps:
    
    # Install .NET SDK
    - task: UseDotNet@2
      displayName: 'Use .NET 9.0'
      inputs:
        packageType: 'sdk'
        version: '9.0.x'
    
    # Restore NuGet packages
    - task: DotNetCoreCLI@2
      displayName: 'Restore NuGet packages'
      inputs:
        command: 'restore'
        projects: '$(solution)'
    
    # Build solution
    - task: DotNetCoreCLI@2
      displayName: 'Build solution'
      inputs:
        command: 'build'
        projects: '$(solution)'
        arguments: '--configuration $(buildConfiguration) --no-restore'
    
    # Install Playwright browsers
    - task: PowerShell@2
      displayName: 'Install Playwright Browsers'
      inputs:
        targetType: 'inline'
        script: |
          cd PlaywrightTests
          pwsh bin/Debug/net9.0/playwright.ps1 install
    
    # Run API tests first (mandatory gate)
    - task: DotNetCoreCLI@2
      displayName: 'Run API Tests'
      inputs:
        command: 'test'
        projects: '$(testProject)'
        arguments: '--configuration $(buildConfiguration) --no-build --filter "Category=API" --logger trx --results-directory $(Agent.TempDirectory)/TestResults/API'
      continueOnError: false  # Fail pipeline if API tests fail
    
    # Publish API test results
    - task: PublishTestResults@2
      displayName: 'Publish API Test Results'
      condition: always()
      inputs:
        testResultsFormat: 'VSTest'
        testResultsFiles: '$(Agent.TempDirectory)/TestResults/API/**/*.trx'
        testRunTitle: 'API Automation Tests'
        mergeTestResults: true
        failTaskOnFailedTests: true
    
    # Run UI tests only if API tests pass
    - task: DotNetCoreCLI@2
      displayName: 'Run UI Tests'
      condition: succeeded()
      inputs:
        command: 'test'
        projects: '$(testProject)'
        arguments: '--configuration $(buildConfiguration) --no-build --filter "Category=Authentication|Category=Search" --logger trx --results-directory $(Agent.TempDirectory)/TestResults/UI'
      continueOnError: true
    
    # Publish UI test results
    - task: PublishTestResults@2
      displayName: 'Publish UI Test Results'
      condition: always()
      inputs:
        testResultsFormat: 'VSTest'
        testResultsFiles: '$(Agent.TempDirectory)/TestResults/UI/**/*.trx'
        testRunTitle: 'UI Automation Tests'
        mergeTestResults: true
        failTaskOnFailedTests: false
    
    # Publish HTML reports
    - task: PublishPipelineArtifact@1
      displayName: 'Publish Test Reports'
      condition: always()
      inputs:
        targetPath: '$(Build.SourcesDirectory)/PlaywrightTests/bin/$(buildConfiguration)/net9.0/reports'
        artifact: 'TestReports'
        publishLocation: 'pipeline'
    
    # Publish test videos
    - task: PublishPipelineArtifact@1
      displayName: 'Publish Test Videos'
      condition: failed()
      inputs:
        targetPath: '$(Build.SourcesDirectory)/PlaywrightTests/bin/$(buildConfiguration)/net9.0/reports/*/videos'
        artifact: 'TestVideos'
        publishLocation: 'pipeline'
    
    # Update work items with test results
    - task: PowerShell@2
      displayName: 'Update ADO Work Items'
      condition: always()
      inputs:
        targetType: 'filePath'
        filePath: '$(Build.SourcesDirectory)/Scripts/UpdateWorkItems.ps1'
      env:
        SYSTEM_ACCESSTOKEN: $(System.AccessToken)
```

### Grant Pipeline Permissions

1. Go to Project Settings → Pipelines → Settings
2. Enable: "Allow scripts to access the OAuth token"
3. Grant "Contribute" permission to build service account

---

## 📤 Test Result Publishing

### Step 1: Create Work Item Updater Script

**File:** `Scripts/UpdateWorkItems.ps1`

```powershell
param(
    [string]$Organization = $env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI,
    [string]$Project = $env:SYSTEM_TEAMPROJECT,
    [string]$AccessToken = $env:SYSTEM_ACCESSTOKEN,
    [string]$TestResultsPath = "$env:AGENT_TEMPDIRECTORY/TestResults"
)

# Install required module
if (-not (Get-Module -ListAvailable -Name VSTeam)) {
    Install-Module VSTeam -Force -Scope CurrentUser
}

Import-Module VSTeam

# Authenticate
$vstsAccount = $Organization -replace 'https://dev.azure.com/', ''
Set-VSTeamAccount -Account $vstsAccount -PersonalAccessToken $AccessToken

Write-Host "Analyzing test results..." -ForegroundColor Cyan

# Parse test results
$apiTestResults = Get-ChildItem "$TestResultsPath/API/*.trx" -ErrorAction SilentlyContinue
$uiTestResults = Get-ChildItem "$TestResultsPath/UI/*.trx" -ErrorAction SilentlyContinue

$apiPassed = $false
$apiTotal = 0
$apiPasses = 0

if ($apiTestResults) {
    [xml]$apiXml = Get-Content $apiTestResults[0].FullName
    $apiTotal = $apiXml.TestRun.ResultSummary.Counters.total
    $apiPasses = $apiXml.TestRun.ResultSummary.Counters.passed
    $apiPassed = ($apiTotal -eq $apiPasses)
    
    Write-Host "API Tests: $apiPasses/$apiTotal passed" -ForegroundColor $(if($apiPassed){"Green"}else{"Red"})
}

$uiPassed = $false
$uiTotal = 0
$uiPasses = 0

if ($uiTestResults) {
    [xml]$uiXml = Get-Content $uiTestResults[0].FullName
    $uiTotal = $uiXml.TestRun.ResultSummary.Counters.total
    $uiPasses = $uiXml.TestRun.ResultSummary.Counters.passed
    $uiPassed = ($uiTotal -eq $uiPasses)
    
    Write-Host "UI Tests: $uiPasses/$uiTotal passed" -ForegroundColor $(if($uiPassed){"Green"}else{"Red"})
}

# Find work items linked to this build
$buildId = $env:BUILD_BUILDID
$workItems = Get-VSTeamBuildWorkItem -ProjectName $Project -BuildId $buildId

foreach ($wi in $workItems) {
    $workItemId = $wi.id
    Write-Host "Updating Work Item $workItemId..." -ForegroundColor Yellow
    
    $updates = @()
    
    # Update API test status
    if ($apiTestResults) {
        $updates += @{
            op = "add"
            path = "/fields/Custom.APITestsPassing"
            value = $apiPassed
        }
        $updates += @{
            op = "add"
            path = "/fields/Custom.LastTestRun"
            value = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ssZ")
        }
    }
    
    # Update UI test status
    if ($uiTestResults) {
        $updates += @{
            op = "add"
            path = "/fields/Custom.UITestsPassing"
            value = $uiPassed
        }
    }
    
    # Calculate overall status
    $status = "API Tests In Progress"
    if ($apiPassed -and -not $uiTestResults) {
        $status = "API Tests Complete"
    } elseif ($apiPassed -and $uiTestResults) {
        if ($uiPassed) {
            $status = "UI Tests Complete"
        } else {
            $status = "UI Tests In Progress"
        }
    }
    
    $updates += @{
        op = "add"
        path = "/fields/Custom.AutomationStatus"
        value = $status
    }
    
    # Add comment with results
    $comment = @"
**Automated Test Results - Build $buildId**

**API Tests:** $apiPasses/$apiTotal passed $(if($apiPassed){"✅"}else{"❌"})
**UI Tests:** $uiPasses/$uiTotal passed $(if($uiPassed){"✅"}else{"❌"})

[View Full Report]($(Build.BuildUri)/_build/results?buildId=$buildId)
"@
    
    $updates += @{
        op = "add"
        path = "/fields/System.History"
        value = $comment
    }
    
    # Update work item
    Update-VSTeamWorkItem -Id $workItemId -JsonPatch $updates -ProjectName $Project
    
    Write-Host "Work Item $workItemId updated successfully" -ForegroundColor Green
}

Write-Host "All work items updated!" -ForegroundColor Cyan
```

---

## 🔗 Work Item Linking in Tests

### Method 1: Using Tags in Feature Files

```gherkin
@API @WorkItem:12345
Scenario: User registration with valid data
  Given I set the API base URL to "https://api.example.com"
  When I send a "POST" request to "/users/register"
  Then the response status code should be 201
```

### Method 2: Using TestProperty Attribute

```csharp
[TestProperty("WorkItemId", "12345")]
[Test]
public async Task UserRegistrationTest()
{
    // Test implementation
}
```

### Method 3: Programmatic Linking in Hooks

```csharp
// Hooks/AdoIntegration.cs
using Microsoft.TeamFoundation.WorkItemTracking.WebApi;
using Reqnroll;

[Binding]
public class AdoIntegration
{
    private readonly ScenarioContext _scenarioContext;

    public AdoIntegration(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public void LinkToWorkItem()
    {
        var tags = _scenarioContext.ScenarioInfo.Tags;
        var workItemTag = tags.FirstOrDefault(t => t.StartsWith("WorkItem:"));
        
        if (workItemTag != null)
        {
            var workItemId = workItemTag.Replace("WorkItem:", "");
            _scenarioContext.Set(workItemId, "WorkItemId");
            
            // Add to test run title
            TestContext.Progress.WriteLine($"[ADO] Linked to Work Item: {workItemId}");
        }
    }
}
```

---

## 📈 Dashboard Creation

### Create Custom Dashboard

1. Navigate to: `Dashboards` → `New Dashboard`
2. Name: "Automation Quality Dashboard"
3. Add following widgets:

#### Widget 1: Test Pass Rate

```
Type: Chart for Work Items
Query: 
  Work Item Type = User Story
  AND State = Active
  GROUP BY Custom.AutomationStatus
```

#### Widget 2: API Test Coverage

```
Type: Query Results
Query:
  Work Item Type = User Story
  AND Custom.APITestsPassing = True
  COUNT
```

#### Widget 3: Test Execution Trend

```
Type: Test Results Trend
Test Plan: [Your Test Plan]
Period: Last 30 days
```

#### Widget 4: Failed Tests

```
Type: Query Results
Query:
  Work Item Type = Test Case
  AND Outcome = Failed
  AND Automated Test Name <> ''
```

### Sample Query for Automation Status

```wiql
SELECT
    [System.Id],
    [System.Title],
    [System.State],
    [Custom.AutomationStatus],
    [Custom.APITestsPassing],
    [Custom.UITestsPassing],
    [Custom.TestCoverage]
FROM workitems
WHERE
    [System.WorkItemType] = 'User Story'
    AND [System.TeamProject] = @project
    AND [System.IterationPath] UNDER @currentIteration
    AND [Custom.AutomationStatus] <> 'UI Tests Complete'
ORDER BY [System.ChangedDate] DESC
```

---

## 🔐 Security & Permissions

### Personal Access Token (PAT) Setup

1. Go to: User Settings → Personal Access Tokens
2. Create new token with scopes:
   - **Work Items:** Read, Write
   - **Test Management:** Read, Write
   - **Build:** Read, Execute
   - **Code:** Read

3. Store PAT securely:
   - Azure Pipeline: Library Variable Group (mark as secret)
   - Local development: User secrets / environment variable

### Service Connection Setup

1. Project Settings → Service Connections → New Service Connection
2. Choose: Azure Repos/Team Foundation Server
3. Configure:
   - Server URL: Your ADO URL
   - Authentication: Personal Access Token
   - Name: ADO-TestAutomation

---

## ✅ Testing the Integration

### Step-by-Step Verification

1. **Create Test User Story**
   ```
   Title: Test ADO Integration
   Acceptance Criteria:
   - API endpoint /test returns 200
   - Response contains "success" field
   ```

2. **Create Feature File**
   ```gherkin
   @API @WorkItem:[StoryID]
   Feature: Test ADO Integration
   
   Scenario: Verify API endpoint
     Given I set the API base URL to "https://httpbin.org"
     When I send a "GET" request to "/status/200"
     Then the response status code should be 200
   ```

3. **Commit and Push**
   ```bash
   git add .
   git commit -m "Test ADO integration"
   git push
   ```

4. **Verify Pipeline Run**
   - Check pipeline execution
   - Verify test results published
   - Check work item updated with test status

5. **Verify Dashboard**
   - Open Automation Quality Dashboard
   - Verify widgets show updated data

---

## 🐛 Troubleshooting

### Common Issues

**Issue:** Tests run but results not published
**Solution:** Ensure test results path matches pipeline configuration

**Issue:** Work items not updating
**Solution:** Verify PAT has correct permissions and hasn't expired

**Issue:** Test cases not linking to user stories
**Solution:** Check test case IDs in feature file tags match ADO

**Issue:** Dashboard showing no data
**Solution:** Verify custom fields are populated and query syntax is correct

---

## 📚 Resources

- [Azure DevOps REST API](https://docs.microsoft.com/en-us/rest/api/azure/devops/)
- [Azure Pipelines YAML Schema](https://docs.microsoft.com/en-us/azure/devops/pipelines/yaml-schema/)
- [Work Item Tracking API](https://docs.microsoft.com/en-us/rest/api/azure/devops/wit/)
- [Test Management API](https://docs.microsoft.com/en-us/rest/api/azure/devops/test/)

---

**Version:** 1.0  
**Last Updated:** November 2025  
**Maintained By:** QA Automation Team

