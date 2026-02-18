@echo off
taskkill /f /im VisualizerService.exe >nul 2>&1

REM --- Kill any existing VisualizerService instances (self-contained or dotnet run) ---
REM Kill self-contained executable
for /f "tokens=2 delims=," %%a in ('tasklist /FI "IMAGENAME eq VisualizerService.exe" /FO:CSV /NH') do taskkill /F /PID %%~a >nul 2>&1

REM Kill dotnet.exe processes running VisualizerService.dll
for /f "tokens=2 delims=," %%a in ('wmic process where "CommandLine like '%%VisualizerService.dll%%' and Name='dotnet.exe'" get ProcessId /FORMAT:CSV ^| findstr /R /C:"^[^,]*,[0-9][0-9]*$"') do taskkill /F /PID %%a >nul 2>&1


echo VisualizerService stopped 