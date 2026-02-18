@echo off
setlocal enabledelayedexpansion

echo [32mBuilding and running Space Trader services[0m
echo.

:: Configuration
set PROJECT_ROOT=%~dp0..
set BUILD_CONFIG=Debug

:: Build the solution
echo [33mBuilding solution...[0m
dotnet build "%PROJECT_ROOT%" --configuration %BUILD_CONFIG%
if %errorlevel% neq 0 (
    echo [31mBuild failed! Exiting...[0m
    pause
    exit /b 1
)
echo [32m✓ Build completed successfully[0m
echo.

:: Function to start service
goto :start_services

:start_service
set SERVICE_NAME=%1
set PROJECT_PATH=%2
set DISPLAY_NAME=%3

echo [33mStarting %DISPLAY_NAME%...[0m

:: Check if project exists
if not exist "%PROJECT_PATH%" (
    echo [31m✗ Project not found: %PROJECT_PATH%[0m
    goto :eof
)

:: Start the service in a new window
start "%DISPLAY_NAME%" cmd /k "echo [32m%DISPLAY_NAME% - Starting...[0m && dotnet run --project "%PROJECT_PATH%" --configuration %BUILD_CONFIG%"

:: Wait to ensure the service has time to start
timeout /t 2 /nobreak > nul
echo [32m✓ %DISPLAY_NAME% started[0m
goto :eof

:start_services
echo [33mStarting services in order...[0m
echo.

:: Start core services first
call :start_service UniverseService "%PROJECT_ROOT%\src\UniverseService\UniverseService\UniverseService.csproj" "Space Trader - UniverseService"

call :start_service VisualizerService "%PROJECT_ROOT%\src\VisualizerService\VisualizerService\VisualizerService.csproj" "Space Trader - VisualizerService"

call :start_service ConsoleMonitorService "%PROJECT_ROOT%\src\ConsoleMonitorService\ConsoleMonitorService\ConsoleMonitorService.csproj" "Space Trader - ConsoleMonitorService"

call :start_service AgentBehaviorService "%PROJECT_ROOT%\src\AgentBehaviorService\AgentBehaviorService\AgentBehaviorService.csproj" "Space Trader - AgentBehaviorService"

call :start_service EconomySimulationService "%PROJECT_ROOT%\src\EconomySimulationService\EconomySimulationService\EconomySimulationService.csproj" "Space Trader - EconomySimulationService"

call :start_service DataGeneratorService "%PROJECT_ROOT%\src\DataGeneratorService\DataGeneratorService\DataGeneratorService.csproj" "Space Trader - DataGeneratorService"

:: Optional: Start test orchestrator if needed
if exist "%PROJECT_ROOT%\src\TestOrchestrator\TestOrchestrator\TestOrchestrator.csproj" (
    call :start_service TestOrchestrator "%PROJECT_ROOT%\src\TestOrchestrator\TestOrchestrator\TestOrchestrator.csproj" "Space Trader - TestOrchestrator"
)

echo.
echo [32m✓ All services started successfully![0m
echo.
echo [33mService Information:[0m
echo - Services are running in separate command windows
echo - Use Ctrl+C in each window to stop individual services
echo - Close all windows to stop all services
echo.
echo [33mUseful URLs:[0m
echo - Kowl UI (Kafka): http://localhost:8080
echo - Check individual service windows for their specific URLs
echo.
echo [36mPress any key to exit this launcher...[0m
pause > nul 