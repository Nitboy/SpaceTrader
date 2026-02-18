@echo off
setlocal enabledelayedexpansion

echo [33mStopping Space Trader services...[0m
echo.

:: Kill all dotnet processes that might be running our services
echo [33mStopping .NET services...[0m

:: List of actual Space Trader service processes
set SERVICES=UniverseService VisualizerService ConsoleMonitorService AgentBehaviorService EconomySimulationService DataGeneratorService TestOrchestrator

for %%s in (%SERVICES%) do (
    echo Checking for %%s...
    tasklist /FI "IMAGENAME eq dotnet.exe" /FI "WINDOWTITLE eq *%%s*" /FO CSV | find /I "dotnet.exe" > nul
    if !errorlevel! equ 0 (
        echo [33mStopping %%s...[0m
        taskkill /FI "WINDOWTITLE eq *%%s*" /T /F > nul 2>&1
        if !errorlevel! equ 0 (
            echo [32m✓ %%s stopped[0m
        )
    )
)

:: Alternative approach - kill all dotnet processes (more aggressive)
echo.
echo [33mStopping any remaining .NET processes...[0m
taskkill /IM dotnet.exe /F > nul 2>&1
if %errorlevel% equ 0 (
    echo [32m✓ All .NET processes stopped[0m
) else (
    echo [36mNo additional .NET processes found[0m
)

:: Stop Docker services if they're running
echo.
echo [33mStopping Docker services...[0m
docker-compose down > nul 2>&1
if %errorlevel% equ 0 (
    echo [32m✓ Docker services stopped[0m
) else (
    echo [36mNo Docker services were running[0m
)

echo.
echo [32m✓ All Space Trader services have been stopped![0m
echo.
pause 