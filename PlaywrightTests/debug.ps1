# Quick Debug Test Runner
# Run your main happy path test for debugging

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "🔍 Running Debug Test" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

dotnet test --filter "Category=Debug" --logger "console;verbosity=normal"

Write-Host ""
Write-Host "=====================================" -ForegroundColor Green
Write-Host "✅ Debug Test Complete!" -ForegroundColor Green
Write-Host "=====================================" -ForegroundColor Green

