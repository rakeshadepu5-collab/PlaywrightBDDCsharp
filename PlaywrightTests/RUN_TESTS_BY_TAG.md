# Running Tests by Tag - Quick Reference

## 🏷️ Available Tags

### Test Categories
- **@Debug** - Quick debugging test (runs the main happy path registration)
- **@Smoke** - Critical functionality tests (should always pass)
- **@Regression** - Full regression suite
- **@HappyPath** - Positive test scenarios
- **@Negative** - Negative test scenarios

### Feature Areas
- **@Authentication** - User authentication tests
- **@Search** - Product search tests
- **@Validation** - Input validation tests

---

## 🚀 Quick Commands

### Run Debug Test (Fastest - For Active Development)
```bash
dotnet test --filter "Category=Debug"
```

### Run Smoke Tests (Quick Sanity Check)
```bash
dotnet test --filter "Category=Smoke"
```

### Run Happy Path Tests (All Positive Scenarios)
```bash
dotnet test --filter "Category=HappyPath"
```

### Run Regression Tests (Full Suite)
```bash
dotnet test --filter "Category=Regression"
```

### Run Negative Tests Only
```bash
dotnet test --filter "Category=Negative"
```

### Run Authentication Tests Only
```bash
dotnet test --filter "Category=Authentication"
```

### Run Search Tests Only
```bash
dotnet test --filter "Category=Search"
```

### Run Validation Tests
```bash
dotnet test --filter "Category=Validation"
```

---

## 🎯 Combined Filters

### Run Smoke Tests for Authentication Only
```bash
dotnet test --filter "Category=Smoke&Category=Authentication"
```

### Run All Negative Tests Except Validation
```bash
dotnet test --filter "Category=Negative&Category!=Validation"
```

### Run Everything Except Debug
```bash
dotnet test --filter "Category!=Debug"
```

---

## 📝 Scenario Tags Breakdown

### Authentication Feature
1. **User registers successfully with valid data**
   - Tags: `@Debug @Smoke @HappyPath @Authentication`
   - Purpose: Main debugging test, always run first

2. **User logs in with valid credentials**
   - Tags: `@Smoke @HappyPath @Authentication`
   
3. **User login fails with invalid password**
   - Tags: `@Regression @Negative @Authentication`
   
4. **Registration fails when using an existing email**
   - Tags: `@Regression @Negative @Authentication`
   
5. **Login validation with empty fields**
   - Tags: `@Regression @Negative @Authentication @Validation`

### Product Search Feature
1. **Search for product with exact match**
   - Tags: `@Smoke @HappyPath @Search`
   
2. **Search with no matches returns empty results**
   - Tags: `@Regression @Search`
   
3. **Search with empty query shows validation message**
   - Tags: `@Regression @Negative @Search @Validation`

---

## 🔥 PowerShell Scripts

### Create Quick Debug Script (debug.ps1)
```powershell
# Save this as debug.ps1
Write-Host "🔍 Running Debug Test..." -ForegroundColor Cyan
dotnet test --filter "Category=Debug" --logger "console;verbosity=detailed"
```

### Create Smoke Test Script (smoke.ps1)
```powershell
# Save this as smoke.ps1
Write-Host "🚬 Running Smoke Tests..." -ForegroundColor Yellow
dotnet test --filter "Category=Smoke"
```

### Create Full Suite Script (regression.ps1)
```powershell
# Save this as regression.ps1
Write-Host "🔄 Running Full Regression Suite..." -ForegroundColor Green
dotnet test --filter "Category=Regression|Category=Smoke"
```

---

## 🎨 VS Code / Visual Studio

### In Visual Studio Test Explorer
1. Right-click on a test
2. Select "Group By" → "Traits"
3. You'll see tests grouped by tags
4. Run specific tag groups

### In VS Code with NUnit Test Adapter
1. Tests will appear with their tags
2. Use the filter icon in Test Explorer
3. Type the category name to filter

---

## 💡 Tips

1. **Always run @Debug first** when developing new features
2. **Run @Smoke tests** before committing code
3. **Run @Regression** before releasing
4. **Use multiple tags** to fine-tune your test selection

---

## 📊 Recommended Test Strategy

```bash
# 1. During Development (Fast Feedback)
dotnet test --filter "Category=Debug"

# 2. Before Committing (Quick Verification)
dotnet test --filter "Category=Smoke"

# 3. Before Creating PR (Thorough Check)
dotnet test --filter "Category=Smoke|Category=HappyPath"

# 4. Before Release (Full Coverage)
dotnet test
```

---

## 🛠️ Creating Custom Tag Combinations

You can create your own PowerShell scripts for custom combinations:

```powershell
# my-custom-run.ps1
$tags = "Smoke", "Authentication"
foreach ($tag in $tags) {
    Write-Host "Running $tag tests..." -ForegroundColor Cyan
    dotnet test --filter "Category=$tag"
}
```

---

**Happy Testing! 🎉**

