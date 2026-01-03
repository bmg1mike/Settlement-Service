@echo off
setlocal

echo ==========================================
echo   PhroneIQ Clean Architecture Template
echo   Installation Script
echo ==========================================
echo.

set "SCRIPT_DIR=%~dp0"
set "PACKAGE_FILE=%SCRIPT_DIR%PhroneIQ.CleanArchitecture.Template.1.0.0.nupkg"

REM Check if package exists
if not exist "%PACKAGE_FILE%" (
    echo ❌ Error: Template package not found!
    echo Expected: %PACKAGE_FILE%
    exit /b 1
)

echo Installing template from:
echo   %PACKAGE_FILE%
echo.

REM Install the template
dotnet new install "%PACKAGE_FILE%"

if errorlevel 1 (
    echo.
    echo ❌ Installation failed!
    echo Please check the error messages above.
    exit /b 1
)

echo.
echo ==========================================
echo ✅ Installation Successful!
echo ==========================================
echo.
echo Template installed: ruby-clean-template
echo.
echo Create a new project:
echo   dotnet new ruby-clean-template -n MyMicroservice
echo.
echo With custom options:
echo   dotnet new ruby-clean-template -n MyService ^
echo     --company-name Acme ^
echo     --database SqlServer
echo.
echo View all options:
echo   dotnet new ruby-clean-template -h
echo.
echo For full documentation, see README.md
echo.

endlocal
pause
