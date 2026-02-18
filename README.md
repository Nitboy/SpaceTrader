# Space Trader System

A distributed system for simulating a space trading environment using .NET services and Kafka.

## Quick Start - Visualizer Only

**Want to just see the visualization? Use these simple commands:**

### Windows
```bash
scripts\run-visualizer.bat
```

### Linux/macOS
```bash
chmod +x scripts/run-visualizer.sh
./scripts/run-visualizer.sh
```

**The script will:**
1. Kill any existing VisualizerService processes
2. Build the VisualizerService
3. Start the service at http://localhost:8080
4. Automatically open your browser

---

## System Components

### Core Services
- **TickService**: Produces tick events to Kafka
- **LoggerService**: Consumes and logs events from Kafka
- **UniverseService**: Manages grid coordinates and tracks ship movements with fuel costs
- **AgentService**: Manages NPC agents, their vehicles, residences, and missions
- **VisualizerService**: Console-based and web-based visualization of the space system

### Infrastructure
- **Kafka**: Message broker for event distribution
- **Zookeeper**: Required for Kafka operation
- **Kowl**: Web UI for Kafka monitoring

## World Components

### Duren System
The simulation takes place in the Duren star system, which includes:
- A central star
- Multiple planets
- Space stations and orbital facilities
- An asteroid belt
- Ships of various types

### Ships
The system includes various ship types:
- Cargo ships (haulers, freighters, couriers)
- Mining ships (excavators, prospectors, harvesters)
- Combat ships (interceptors, gunships, destroyers)
- Specialized ships (explorers, science vessels, transports)

### Agents
The system includes various agents:
- Corporate representatives
- Guild representatives
- Independent operators

Each agent has:
- Personal information and affiliations
- Assets (ships and/or residences)
- Missions and activities

## Getting Started

### Prerequisites
- Docker and Docker Compose
- .NET 10.0 SDK (for development)

### Running the System
1. Clone this repository
2. Start the system using Docker Compose:
   ```
   docker-compose up -d
   ```
3. Access Kowl at http://localhost:8080 to monitor Kafka topics

### Development
To build and run services locally:
1. Navigate to a service directory (e.g., `src/TickService`)
2. Build the service:
   ```
   dotnet build
   ```
3. Run the service:
   ```
   dotnet run
   ```

## Kafka Topics
- `space-trader-ticks`: System tick events
- `space-trader-position-updates`: Position updates for celestial bodies and ships
- `space-trader-agent-updates`: Agent status and location updates
- `space-trader-agent-missions`: Agent mission updates

## Project Structure
```
/
├── docs/                    # Documentation
│   └── world/               # World building files
│       ├── duren_system.json    # Celestial body definitions
│       ├── ship_types.md        # Ship type descriptions
│       ├── ship_stats.json      # Ship statistics
│       ├── agents.md            # Agent descriptions
│       └── agent_assets.json    # Agent vehicles and residences
├── scripts/                 # Setup and utility scripts
│   ├── run-visualizer.bat   # 🚀 Quick visualizer launcher (Windows)
│   ├── run-visualizer.sh    # 🚀 Quick visualizer launcher (Linux/macOS)
│   ├── stop-visualizer.bat  # 🛑 Stop visualizer processes (Windows)
│   ├── stop-visualizer.sh   # 🛑 Stop visualizer processes (Linux/macOS)
│   ├── run-all-services.bat # Run all services
│   └── setup-kafka-topics.* # Kafka setup scripts
├── src/                     # Source code
│   ├── TickService/         # Tick event generator
│   ├── LoggerService/       # Event logging service
│   ├── UniverseService/     # Universe simulation
│   ├── AgentService/        # Agent management
│   └── VisualizerService/   # Console and web visualization
└── docker-compose.yml       # Docker composition
```

## Prerequisites

- Docker and Docker Compose
- .NET 10.0 SDK or higher

### Docker Installation

Make sure Docker Desktop is installed and running:
1. Download Docker Desktop from [https://www.docker.com/products/docker-desktop/](https://www.docker.com/products/docker-desktop/)
2. Install and start Docker Desktop
3. Verify installation with: `docker --version` and `docker-compose --version`

## Setup

1. Start the Kafka infrastructure:

```bash
docker-compose up -d
```

2. Set up the Kafka topics:

```bash
# On Linux/macOS
chmod +x scripts/setup-kafka-topics.sh
./scripts/setup-kafka-topics.sh
chmod +x scripts/setup-universe-topics.sh
./scripts/setup-universe-topics.sh

# On Windows
scripts\setup-kafka-topics.bat
scripts\setup-universe-topics.bat
```

3. Build the .NET solution:

```bash
dotnet build
```

## Running the Services

### Option 1: Run Just the Visualizer (Recommended for Quick Start)

**Windows:**
```bash
scripts\run-visualizer.bat
```

**Linux/macOS:**
```bash
./scripts/run-visualizer.sh
```

The web dashboard will **automatically open** in your browser at **http://localhost:8080**!

**To stop the visualizer:**
```bash
# Windows
scripts\stop-visualizer.bat

# Linux/macOS
./scripts/stop-visualizer.sh
```

### Option 2: Run All Services with One Command (Windows)

```bash
scripts\run-all-services.bat
```

### Option 3: Run Services Individually

1. Start the TickService (in a new terminal):

```bash
dotnet run --project src/TickService/TickService/TickService.csproj
```

2. Start the LoggerService (in a new terminal):

```bash
dotnet run --project src/LoggerService/LoggerService/LoggerService.csproj
```

3. Start the UniverseService (in a new terminal):

```bash
dotnet run --project src/UniverseService/UniverseService/UniverseService.csproj
```

4. Start the VisualizerService (in a new terminal):

```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj
```

## Visualizer Options

The VisualizerService supports multiple modes:

### Grid Visualizer (Default)
```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj
```
- Real-time console visualization with grid coordinates
- Agent behavior tracking and decision visualization
- Fuel monitoring with critical alerts
- Interactive controls for zoom, grid overlay, etc.

### Web-Only Mode
```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --web-only
```
- Browser-based dashboard at http://localhost:8080
- Interactive pan/zoom capabilities
- Real-time position updates

### Console-Only Mode
```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --grid-only
```
- Terminal-based visualization only
- Lower resource usage
- Perfect for headless environments

### Custom Configuration
```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --kafka-servers broker1:9092 --web-port 8888
```

## System Components

### Duren System Simulation

The UniverseService manages the Duren star system with:
- Static grid coordinates for all major points of interest
- Vector rally movement system with turn-based mechanics
- Ship-type specific fuel costs for strategic movement planning
- Duren's Belt as a special dynamic region within ring boundaries

The service tracks ship positions and movements on a simplified coordinate grid and publishes updates to Kafka.

### Console-based Visualization

The VisualizerService provides a real-time ASCII visualization of the Duren system:
- Star at the center of the display
- Planets orbiting with calculated velocities
- Space stations and facilities
- Asteroid belt represented as multiple individual asteroids
- Legend to identify different types of celestial bodies

## Accessing Kowl UI (Kafka Web Interface)

- Open [http://localhost:8080](http://localhost:8080) in your browser to view the Kowl UI
- You can view topics, messages, and other Kafka details through this interface

## Stopping the Services

- Press `Ctrl+C` in each service terminal to stop the services
- Stop the Kafka infrastructure with:

```bash
docker-compose down
```

## Troubleshooting

### Docker Issues
- Ensure Docker Desktop is running
- Try restarting Docker Desktop if you encounter connection issues
- Check if ports 2181, 9092, and 8080 are available and not used by other applications

### Visualizer Issues
- **Web dashboard not loading**: Check that port 8080 is not in use by another application
- **No data in visualizer**: Ensure other services (UniverseService, etc.) are running and publishing to Kafka
- **Kafka connection errors**: Verify Kafka is running with `docker-compose ps`
- **"File is locked" or build errors**: The launcher script automatically kills existing processes
- **Process management**: Use `scripts\stop-visualizer.bat` (Windows) or `./scripts/stop-visualizer.sh` (Linux/macOS) to stop the service

### Quick Troubleshooting Commands
```bash
# Check if Kafka is running
docker-compose ps

# Check Kafka topics
docker exec -it spacetrader-kafka-1 kafka-topics --bootstrap-server localhost:9092 --list

# Restart Kafka infrastructure
docker-compose down && docker-compose up -d
```

# Space Trader Visualization System

A hybrid visualization system for the Space Trader application, providing both console-based and web-based visualization options.

## Features

- **Web Dashboard**: Interactive browser-based visualization with pan/zoom capabilities
- **Console Visualizers**: Text-based visualization options for terminal environments
- **Kafka Integration**: Real-time updates from the Space Trader universe
- **Hybrid Mode**: Run both visualizations simultaneously

## Prerequisites

- .NET 10.0 or later
- Kafka cluster running (local or remote)
- Space Trader services publishing position updates to Kafka

## Getting Started

### Building the Project

```bash
# Build the entire solution
dotnet build

# Build just the visualizer service
dotnet build src/VisualizerService/VisualizerService/VisualizerService.csproj
```

### Running the Service

#### Web-Only Mode

Run only the web dashboard visualization:

```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --web-only
```

Then open your browser and navigate to `http://localhost:8080` to view the dashboard.

#### Console-Only Mode

Run only the console-based visualization:

```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --console-only
```

#### Hybrid Mode (Default)

Run both web dashboard and console visualization simultaneously:

```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj
```

Or explicitly specify hybrid mode:

```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --hybrid
```

### Configuration Options

The visualizer service supports various command-line options:

```
Options:
  --console-only       Use only console visualization
  --web-only           Use only web visualization
  --hybrid             Use both console and web visualization (default)
  --kafka-servers      Kafka bootstrap servers (default: localhost:9092)
  --kafka-topic        Kafka topic to consume (default: space-trader-positions)
  --kafka-group        Kafka consumer group ID (default: visualizer-service)
  --web-port           Web dashboard port (default: 8080)
  --help, -h           Show this help message
```

Example with custom settings:

```bash
dotnet run --project src/VisualizerService/VisualizerService/VisualizerService.csproj --web-only --kafka-servers broker1:9092,broker2:9092 --kafka-topic universe-state --web-port 8888
```

## Kafka Topic Format

The visualizer expects messages in the following format:

```json
{
  "Ships": [
    {
      "Id": "ship-1",
      "Name": "Voyager",
      "Position": { "X": 10.5, "Y": 20.3 },
      "Velocity": { "X": 0.5, "Y": -0.2 },
      "Mass": 1000.0,
      "Radius": 5.0,
      "OwnerName": "Player1",
      "OwnerFaction": "Traders"
    }
  ],
  "CelestialBodies": [
    {
      "Id": "planet-1",
      "Name": "Duren",
      "Type": "Planet",
      "Position": { "X": 0.0, "Y": 0.0 },
      "Velocity": { "X": 0.0, "Y": 0.0 },
      "Mass": 10000.0,
      "Radius": 20.0,
      "ImageKey": "duren"
    }
  ]
}
```

## Troubleshooting

### Kafka Connection Issues

If you see errors like "Unknown topic or partition", make sure:
1. The Kafka cluster is running and accessible
2. The specified topic exists and has messages
3. The bootstrap servers are correctly configured

To create the required Kafka topic:

```bash
kafka-topics --bootstrap-server localhost:9092 --create --topic space-trader-positions --partitions 3 --replication-factor 1
```

### Web Dashboard Not Loading

If the web dashboard doesn't load properly:
1. Check that the service is running and listening on the expected port
2. Verify there are no firewall issues blocking the port
3. Check browser console for any JavaScript errors 
