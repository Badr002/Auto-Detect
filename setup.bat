@echo off
REM Setup script for Auto-Detect Workspace (Windows)

echo ===================================
echo Auto-Detect Setup Script
echo ===================================
echo.

REM Check for .NET SDK
echo Checking .NET SDK installation...
dotnet --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: .NET SDK is not installed. Please install .NET 8.0 SDK
    exit /b 1
)

for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VERSION=%%i
echo ✓ .NET SDK found: %DOTNET_VERSION%
echo.

REM Check for Node.js
echo Checking Node.js installation...
node --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Node.js is not installed. Please install Node.js 18+
    exit /b 1
)

for /f "tokens=*" %%i in ('node --version') do set NODE_VERSION=%%i
for /f "tokens=*" %%i in ('npm --version') do set NPM_VERSION=%%i
echo ✓ Node.js found: %NODE_VERSION%
echo ✓ npm found: %NPM_VERSION%
echo.

REM Restore NuGet packages
echo Restoring NuGet packages...
cd Backend
dotnet restore Backend.sln
cd ..

REM Install Angular dependencies
echo.
echo Installing Angular dependencies...
cd Frontend\AngularDashboard
call npm install
cd ..\..

echo.
echo ===================================
echo Setup completed successfully!
echo ===================================
echo.
echo To start development:
echo   Backend: cd Backend ^&^& dotnet run --project ApiGateway
echo   Frontend: cd Frontend\AngularDashboard ^&^& npm start
echo.
pause
