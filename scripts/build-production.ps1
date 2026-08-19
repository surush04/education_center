param(
  [string]$ApiUrl = "",
  [switch]$SkipNpm,
  [switch]$SkipDocker
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $Root

Write-Host "=== Education Center — Production Build ===" -ForegroundColor Cyan

$websiteConfig = @'
window.APP_CONFIG = window.APP_CONFIG || {
  apiUrl: 'APIURL_PLACEHOLDER'
};
'@.Replace('APIURL_PLACEHOLDER', $ApiUrl)

$adminConfig = @'
window.APP_CONFIG = window.APP_CONFIG || {
  apiUrl: 'APIURL_PLACEHOLDER'
};
'@.Replace('APIURL_PLACEHOLDER', $ApiUrl)

Set-Content -Path "website/js/config.js" -Value $websiteConfig -Encoding UTF8 -NoNewline
Set-Content -Path "frontend/education-center/public/config.js" -Value $adminConfig -Encoding UTF8 -NoNewline
Write-Host "[OK] config.js updated (apiUrl='$ApiUrl')" -ForegroundColor Green

if (-not $SkipNpm) {
  Write-Host "Building Angular admin panel..." -ForegroundColor Yellow
  Push-Location "frontend/education-center"
  if (-not (Test-Path "node_modules")) { npm ci }
  npm run build
  Pop-Location

  $dist = "frontend/education-center/dist/education-center/browser"
  if (-not (Test-Path $dist)) { throw "Angular build output not found at $dist" }

  New-Item -ItemType Directory -Force -Path "deploy/admin" | Out-Null
  Copy-Item -Path "$dist/*" -Destination "deploy/admin/" -Recurse -Force
  Write-Host "[OK] Admin panel copied to deploy/admin/" -ForegroundColor Green
}

if (-not $SkipDocker) {
  Write-Host "Building Docker image..." -ForegroundColor Yellow
  docker build -t education-center:latest .
  Write-Host "[OK] Docker image: education-center:latest" -ForegroundColor Green
}

Write-Host ""
Write-Host "=== Build complete ===" -ForegroundColor Cyan
Write-Host "  Website:  website/"
Write-Host "  Admin:    deploy/admin/"
Write-Host "  Test:     docker compose up"
