#!/bin/bash

# Kill any existing processes
pkill -f "VisualizerService" 2>/dev/null

# Build and run
dotnet build src/VisualizerService/VisualizerService/VisualizerService.csproj --configuration Release --verbosity quiet
if [ $? -ne 0 ]; then exit 1; fi

echo "Starting VisualizerService at http://localhost:5000"
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --configuration Release &
SERVICE_PID=$!

# Wait for service to start then open browser
sleep 3
if command -v xdg-open > /dev/null; then
    xdg-open http://localhost:5000
elif command -v open > /dev/null; then
    open http://localhost:5000
fi

# Wait for background process
wait $SERVICE_PID 