# Deploy to Render (No GitHub) — Step-by-step script
# Run AFTER Docker Desktop is installed and running.

$ErrorActionPreference = "Stop"
$Root = "C:\Users\SurushiQ\Desktop\маркази омузиши"
Set-Location $Root

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Education Center — Render Deploy" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check Docker
try {
  $dockerVer = docker --version
  Write-Host "[OK] $dockerVer" -ForegroundColor Green
} catch {
  Write-Host "[ERROR] Docker not found. Install Docker Desktop first:" -ForegroundColor Red
  Write-Host "  winget install Docker.DockerDesktop" -ForegroundColor Yellow
  Write-Host "  Then restart PC and run this script again." -ForegroundColor Yellow
  exit 1
}

# Check .env
if (-not (Test-Path ".env")) {
  Write-Host "[ERROR] .env file missing. Run build-production.ps1 first." -ForegroundColor Red
  exit 1
}

# Build production artifacts
Write-Host "Step 1: Building production artifacts..." -ForegroundColor Yellow
& "$Root\scripts\build-production.ps1" -SkipDocker

# Build Docker image
Write-Host "Step 2: Building Docker image..." -ForegroundColor Yellow
docker build -t education-center:latest .

# Ask for Docker Hub username
Write-Host ""
$dockerUser = Read-Host "Enter your Docker Hub username"
if ([string]::IsNullOrWhiteSpace($dockerUser)) {
  Write-Host "Docker Hub username required. Create free account at https://hub.docker.com" -ForegroundColor Red
  exit 1
}

$imageTag = "${dockerUser}/education-center:latest"
docker tag education-center:latest $imageTag

Write-Host "Step 3: Login to Docker Hub..." -ForegroundColor Yellow
docker login

Write-Host "Step 4: Pushing image to Docker Hub..." -ForegroundColor Yellow
docker push $imageTag

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Docker image pushed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Step 5: Deploy on Render.com" -ForegroundColor Cyan
Write-Host ""
Write-Host "  1. Go to https://dashboard.render.com" -ForegroundColor White
Write-Host "  2. New +  ->  Web Service" -ForegroundColor White
Write-Host "  3. Choose: Deploy an existing image from a registry" -ForegroundColor White
Write-Host "  4. Image URL: docker.io/$imageTag" -ForegroundColor Yellow
Write-Host "  5. Plan: Free" -ForegroundColor White
Write-Host "  6. Health Check Path: /health" -ForegroundColor White
Write-Host "  7. Add Disk: mount /data, size 1 GB" -ForegroundColor White
Write-Host ""
Write-Host "  Environment variables to set:" -ForegroundColor Cyan
Write-Host "  ASPNETCORE_ENVIRONMENT          = Production" -ForegroundColor White
Write-Host "  ConnectionStrings__DefaultConnection = Data Source=/data/educationcenter.db" -ForegroundColor White
Write-Host "  WEBROOT_PATH                    = /data/wwwroot" -ForegroundColor White
Write-Host "  WEBSITE_ROOT                    = /app/website" -ForegroundColor White
Write-Host "  ADMIN_ROOT                      = /app/admin" -ForegroundColor White
Write-Host "  Jwt__Issuer                     = EducationCenter" -ForegroundColor White
Write-Host "  Jwt__Audience                   = EducationCenter" -ForegroundColor White
Write-Host "  Seed__ResetDatabase             = false" -ForegroundColor White

$jwtLine = Get-Content ".env" | Where-Object { $_ -match "^JWT_KEY=" }
if ($jwtLine) {
  $jwtVal = ($jwtLine -split "=", 2)[1]
  Write-Host "  Jwt__Key                        = $jwtVal" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "  8. Click Deploy" -ForegroundColor White
Write-Host ""
Write-Host "After deploy, open:" -ForegroundColor Green
Write-Host "  https://YOUR-APP.onrender.com/         (Website)" -ForegroundColor White
Write-Host "  https://YOUR-APP.onrender.com/admin/   (Admin Panel)" -ForegroundColor White
Write-Host "  https://YOUR-APP.onrender.com/health   (Health Check)" -ForegroundColor White
Write-Host ""
Write-Host "Login: owner / owner123  (change after first login!)" -ForegroundColor Yellow
