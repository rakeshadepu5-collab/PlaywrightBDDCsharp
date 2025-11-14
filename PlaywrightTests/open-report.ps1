#!/usr/bin/env pwsh
# Script to open the latest HTML test report

$reportDir = "bin\Debug\net9.0\reports"

if (!(Test-Path $reportDir)) {
    Write-Host "Reports directory not found: $reportDir" -ForegroundColor Red
    Write-Host "Run tests first to generate reports." -ForegroundColor Yellow
    exit 1
}

$latestReport = Get-ChildItem -Path $reportDir -Directory | 
                Sort-Object LastWriteTime -Descending | 
                Select-Object -First 1

if ($null -eq $latestReport) {
    Write-Host "No reports found in $reportDir" -ForegroundColor Red
    exit 1
}

$reportPath = Join-Path $latestReport.FullName "index.html"

if (!(Test-Path $reportPath)) {
    Write-Host "Report file not found: $reportPath" -ForegroundColor Red
    exit 1
}

Write-Host "Opening Latest Test Report" -ForegroundColor Cyan
Write-Host "Generated: $($latestReport.LastWriteTime)" -ForegroundColor Yellow
Write-Host "Location: $reportPath" -ForegroundColor Green
Write-Host ""

Start-Process $reportPath
