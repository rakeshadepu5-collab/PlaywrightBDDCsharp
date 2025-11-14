# Run API Tests
# Usage: .\run-api-tests.ps1 [filter]
# Examples:
#   .\run-api-tests.ps1          # Run all API tests
#   .\run-api-tests.ps1 Debug    # Run debug tests only
#   .\run-api-tests.ps1 GET      # Run GET tests only
#   .\run-api-tests.ps1 E2E      # Run E2E tests only

param(
    [string]$Filter = ""
)

Write-Host "🚀 Running API Tests..." -ForegroundColor Cyan

if ($Filter -eq "") {
    Write-Host "Filter: All API tests" -ForegroundColor Yellow
    dotnet test --filter "Category=API" --logger "console;verbosity=normal"
}
else {
    Write-Host "Filter: API + $Filter" -ForegroundColor Yellow
    dotnet test --filter "Category=API&Category=$Filter" --logger "console;verbosity=normal"
}

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✅ Tests Passed!" -ForegroundColor Green
} else {
    Write-Host "`n❌ Tests Failed!" -ForegroundColor Red
}

