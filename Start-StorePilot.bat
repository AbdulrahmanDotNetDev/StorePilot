@echo off

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0start-pilot.ps1"

if errorlevel 1 (
    echo.
    echo Failed to start StorePilot.
    pause
)

Write-Host "=== Copying startup files ===" -ForegroundColor Cyan

Copy-Item `
    -Path (Join-Path $PSScriptRoot "start-pilot.ps1") `
    -Destination $publishDirectory `
    -Force

Copy-Item `
    -Path (Join-Path $PSScriptRoot "Start-StorePilot.bat") `
    -Destination $publishDirectory `
    -Force

Write-Host "Startup files copied successfully." -ForegroundColor Green
