@echo off
echo ========================================
echo   British School - Deploy (no GitHub)
echo ========================================
echo.
echo This will open PowerShell as Administrator.
echo After WSL installs, RESTART PC and run this file again.
echo.
pause
powershell -Command "Start-Process powershell -Verb RunAs -ArgumentList '-NoProfile -ExecutionPolicy Bypass -File \"%~dp0scripts\setup-and-deploy.ps1\"'"
pause
