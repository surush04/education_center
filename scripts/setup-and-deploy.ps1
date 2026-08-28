# Run as Administrator: Right-click PowerShell -> Run as administrator
# Then: Set-ExecutionPolicy Bypass -Scope Process; .\scripts\setup-and-deploy.ps1

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $Root

Write-Host "=== Education Center — Setup & Deploy ===" -ForegroundColor Cyan

# Step 1: WSL (required for Docker on Windows)
$wslStatus = wsl --status 2>&1
if ($LASTEXITCODE -ne 0) {
  Write-Host "Installing WSL..." -ForegroundColor Yellow
  wsl --install --no-distribution
  Write-Host ""
  Write-Host "WSL installed. RESTART your PC, then run this script again." -ForegroundColor Green
  exit 0
}
Write-Host "[OK] WSL is installed" -ForegroundColor Green

# Step 2: Docker
$docker = "C:\Program Files\Docker\Docker\resources\bin\docker.exe"
if (-not (Test-Path $docker)) {
  Write-Host "Installing Docker Desktop..." -ForegroundColor Yellow
  winget install Docker.DockerDesktop --accept-package-agreements --accept-source-agreements
  Write-Host "Start Docker Desktop, wait until running, then run this script again." -ForegroundColor Yellow
  Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
  exit 0
}

& $docker info 2>&1 | Out-Null
if ($LASTEXITCODE -ne 0) {
  Write-Host "Starting Docker Desktop..." -ForegroundColor Yellow
  Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
  Write-Host "Wait 1-2 minutes until Docker is running, then run this script again." -ForegroundColor Yellow
  exit 0
}
Write-Host "[OK] Docker is running" -ForegroundColor Green

# Step 3: Build & push
& "$Root\scripts\deploy-render.ps1"
