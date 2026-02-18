@echo off
setlocal enabledelayedexpansion

echo [32mSpace Trader - Development Environment Setup[0m
echo [36m=============================================[0m
echo.

set PROJECT_ROOT=%~dp0..

:: Check prerequisites
echo [33mChecking prerequisites...[0m

:: Check .NET
dotnet --version > nul 2>&1
if %errorlevel% neq 0 (
    echo [31m✗ .NET is not installed or not in PATH[0m
    echo Please install .NET 8.0 or later from https://dotnet.microsoft.com/download
    pause
    exit /b 1
) else (
    for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VERSION=%%i
    echo [32m✓ .NET !DOTNET_VERSION! found[0m
)

:: Check Docker
docker --version > nul 2>&1
if %errorlevel% neq 0 (
    echo [31m✗ Docker is not installed or not in PATH[0m
    echo Please install Docker Desktop from https://www.docker.com/products/docker-desktop
    pause
    exit /b 1
) else (
    echo [32m✓ Docker found[0m
)

:: Check Docker Compose
docker-compose --version > nul 2>&1
if %errorlevel% neq 0 (
    echo [31m✗ Docker Compose is not installed or not in PATH[0m
    echo Please install Docker Compose
    pause
    exit /b 1
) else (
    echo [32m✓ Docker Compose found[0m
)

echo.

:: Restore NuGet packages
echo [33mRestoring NuGet packages...[0m
dotnet restore "%PROJECT_ROOT%" --verbosity quiet
if %errorlevel% neq 0 (
    echo [31m✗ Failed to restore NuGet packages[0m
    pause
    exit /b 1
) else (
    echo [32m✓ NuGet packages restored[0m
)

:: Build the solution
echo [33mBuilding solution...[0m
dotnet build "%PROJECT_ROOT%" --configuration Debug --verbosity quiet
if %errorlevel% neq 0 (
    echo [31m✗ Build failed[0m
    pause
    exit /b 1
) else (
    echo [32m✓ Solution built successfully[0m
)

:: Start Docker services
echo [33mStarting Docker services (Kafka, Zookeeper, etc.)...[0m
pushd "%PROJECT_ROOT%"
docker-compose up -d
popd
if %errorlevel% neq 0 (
    echo [31m✗ Failed to start Docker services[0m
    pause
    exit /b 1
) else (
    echo [32m✓ Docker services started[0m
)

:: Wait for services to be ready
echo [33mWaiting for services to be ready...[0m
timeout /t 15 /nobreak > nul

:: Setup Kafka topics
echo [33mSetting up Kafka topics...[0m
call "%~dp0setup-kafka-topics.bat"
if %errorlevel% neq 0 (
    echo [31m✗ Failed to setup Kafka topics[0m
) else (
    echo [32m✓ Kafka topics setup complete[0m
)

echo.
echo [32m✓ Development environment setup complete![0m
echo.
echo [33mNext steps:[0m
echo 1. Run 'run-all-services.bat' to start all Space Trader services
echo 2. Open http://localhost:8080 for Kafka UI (Kowl)
echo 3. Check service logs in their respective windows
echo.
echo [33mUseful commands:[0m
echo - run-all-services.bat    : Start all services
echo - stop-all-services.bat   : Stop all services
echo - setup-kafka-topics.bat  : Recreate Kafka topics
echo.
echo [36mPress any key to exit...[0m
pause > nul 