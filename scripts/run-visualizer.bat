@echo off

REM --- Kill any existing VisualizerService instances (self-contained or dotnet run) ---
REM Kill self-contained executable
for /f "tokens=2 delims=," %%a in ('tasklist /FI "IMAGENAME eq VisualizerService.exe" /FO:CSV /NH') do taskkill /F /PID %%~a >nul 2>&1

REM Kill dotnet.exe processes running VisualizerService.dll
for /f "tokens=2 delims=," %%a in ('wmic process where "CommandLine like '%%VisualizerService.dll%%' and Name='dotnet.exe'" get ProcessId /FORMAT:CSV ^| findstr /R /C:"^[^,]*,[0-9][0-9]*$"') do taskkill /F /PID %%a >nul 2>&1

REM --- Build the service ---
dotnet build src\VisualizerService\VisualizerService\VisualizerService.csproj --configuration Release --verbosity quiet
if %errorlevel% neq 0 exit /b 1

echo Starting VisualizerService at http://localhost:5000
start /B dotnet run --project src\VisualizerService\VisualizerService\VisualizerService.csproj --configuration Release

REM --- Wait for service to start then open browser ---
timeout /t 3 /nobreak >nul
start http://localhost:5000

REM --- Wait for background process ---
pause 