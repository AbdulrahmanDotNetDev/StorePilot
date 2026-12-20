@echo off

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0start-pilot.ps1"

if errorlevel 1 (
    echo.
    echo Failed to start StorePilot.
    pause
)
