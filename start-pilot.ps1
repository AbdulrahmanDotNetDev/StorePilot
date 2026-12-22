$ErrorActionPreference = "Stop"

# Support running from the repository root
# or directly from the published folder.
$publishDirectory = $PSScriptRoot

if (-not (Test-Path (Join-Path $publishDirectory "StorePilot.Api.exe"))) {
    $publishDirectory = Join-Path $PSScriptRoot "artifacts/pilot-release"
}

$exePath = Join-Path $publishDirectory "StorePilot.Api.exe"
$baseUrl = "http://127.0.0.1:5180"
$healthUrl = "$baseUrl/api/system/health"

if (-not (Test-Path $exePath)) {
    throw "StorePilot.Api.exe was not found. Publish the application first."
}

# If StorePilot is already running, reuse it.
try {
    $health = Invoke-RestMethod -Uri $healthUrl -TimeoutSec 2

    if ($health.status -eq "Ready") {
        Start-Process $baseUrl
        exit 0
    }
}
catch {
    # The application is not ready yet.
}

Write-Host "Starting StorePilot..." -ForegroundColor Cyan

$env:ASPNETCORE_URLS = $baseUrl

$server = Start-Process `
    -FilePath $exePath `
    -WorkingDirectory $publishDirectory `
    -WindowStyle Minimized `
    -PassThru

$ready = $false

for ($i = 0; $i -lt 30; $i++) {

    if ($server.HasExited) {
        throw "StorePilot stopped unexpectedly. Check the application logs."
    }

    try {
        $health = Invoke-RestMethod -Uri $healthUrl -TimeoutSec 2

        if ($health.status -eq "Ready") {
            $ready = $true
            break
        }
    }
    catch {
        # Keep waiting while the application initializes.
    }

    Start-Sleep -Seconds 1
}

if (-not $ready) {
    throw "StorePilot did not become ready within 30 seconds."
}

Start-Process $baseUrl

Write-Host "StorePilot is ready." -ForegroundColor Green
