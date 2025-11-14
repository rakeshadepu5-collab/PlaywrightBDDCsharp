# Quick script to run API debug test
Write-Host "🐛 Running API Debug Test..." -ForegroundColor Cyan
dotnet test --filter "Category=API&Category=Debug" --logger "console;verbosity=normal"

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✅ Debug Test Passed!" -ForegroundColor Green
} else {
    Write-Host "`n❌ Debug Test Failed!" -ForegroundColor Red
}

