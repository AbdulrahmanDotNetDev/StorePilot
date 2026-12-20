$ErrorActionPreference = "Stop"

$frontendDirectory = Join-Path $PSScriptRoot "src/frontend/storepilot-web"
$apiProject = Join-Path $PSScriptRoot "src/backend/StorePilot.Api/StorePilot.Api.csproj"
$webRoot = Join-Path $PSScriptRoot "src/backend/StorePilot.Api/wwwroot"
$publishDirectory = Join-Path $PSScriptRoot "artifacts/pilot-release"

Write-Host "=== Building React frontend ===" -ForegroundColor Cyan

Push-Location $frontendDirectory

try {
    npm ci

    if ($LASTEXITCODE -ne 0) {
        throw "npm ci failed."
    }

    npm run build

    if ($LASTEXITCODE -ne 0) {
        throw "React build failed."
    }
}
finally {
    Pop-Location
}

$distDirectory = Join-Path $frontendDirectory "dist"

if (-not (Test-Path (Join-Path $distDirectory "index.html"))) {
    throw "React build output was not found."
}

Write-Host "=== Preparing ASP.NET Core wwwroot ===" -ForegroundColor Cyan

# wwwroot is generated from the React build.
# Any manually maintained static files should be placed
# in the frontend public directory instead.

if (Test-Path $webRoot) {
    Remove-Item $webRoot -Recurse -Force
}

New-Item -ItemType Directory -Path $webRoot -Force | Out-Null

Copy-Item `
    -Path (Join-Path $distDirectory "*") `
    -Destination $webRoot `
    -Recurse `
    -Force

if (-not (Test-Path (Join-Path $webRoot "index.html"))) {
    throw "React index.html was not copied to wwwroot."
}

Write-Host "=== Publishing StorePilot API ===" -ForegroundColor Cyan

dotnet publish $apiProject `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -o $publishDirectory

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed."
}

Write-Host ""
Write-Host "=== Pilot publish completed ===" -ForegroundColor Green
Write-Host "Output: $publishDirectory" -ForegroundColor Green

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
