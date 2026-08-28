@echo off
chcp 65001 >nul
cd /d "%~dp0"

echo.
echo ========================================
echo   Push to GitHub - Render deploy
echo ========================================
echo.
echo 5 commits waiting to deploy admin panel.
echo.

git status -sb
echo.

git push origin main
if %ERRORLEVEL% EQU 0 (
    echo.
    echo [OK] Push successful!
    echo Render will auto-deploy in 2-5 minutes.
    echo.
    echo Check:
    echo   https://education-center-38sa.onrender.com/admin/
    echo   https://education-center-38sa.onrender.com/health
    echo.
) else (
    echo.
    echo [FAILED] Push failed. Try:
    echo   1. GitHub Desktop app
    echo   2. Mobile hotspot / VPN
    echo   3. github.com - sign in, upload manually
    echo.
)

pause
