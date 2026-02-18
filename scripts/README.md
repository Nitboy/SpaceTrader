# Space Trader Scripts

This folder contains utility scripts for managing the Space Trader development environment and services.

## 📋 Overview

These scripts help automate common development tasks including environment setup, service management, and Kafka topic configuration.

## 🚀 Quick Start

For first-time setup:
```bash
# Run the development setup script
dev-setup.bat
```

For daily development:
```bash
# Start all services
run-all-services.bat

# Stop all services when done
stop-all-services.bat
```

## 📜 Script Descriptions

### `dev-setup.bat`
**Purpose**: Complete development environment initialization
**What it does**:
- ✅ Checks prerequisites (.NET, Docker, Docker Compose)
- ✅ Restores NuGet packages
- ✅ Builds the entire solution
- ✅ Starts Docker services (Kafka, Zookeeper, etc.)
- ✅ Sets up all required Kafka topics
- ✅ Provides next steps and useful information

**Usage**:
```bash
dev-setup.bat
```

**When to use**: First time setting up the project, or after major changes

---

### `run-all-services.bat`
**Purpose**: Start all Space Trader microservices
**What it does**:
- ✅ Builds the solution
- ✅ Starts services in dependency order:
  - UniverseService
  - VisualizerService
  - ConsoleMonitorService
  - AgentBehaviorService
  - EconomySimulationService
  - DataGeneratorService
  - TestOrchestrator (if exists)
- ✅ Opens each service in a separate command window
- ✅ Provides service management information

**Usage**:
```bash
run-all-services.bat
```

**When to use**: Daily development when you want to run the full system

---

### `stop-all-services.bat`
**Purpose**: Gracefully stop all running Space Trader services
**What it does**:
- ✅ Stops individual .NET services by name
- ✅ Kills any remaining .NET processes
- ✅ Stops Docker services
- ✅ Provides feedback on what was stopped

**Usage**:
```bash
stop-all-services.bat
```

**When to use**: When you want to stop all services cleanly

---

### `setup-kafka-topics.bat`
**Purpose**: Create and configure Kafka topics
**What it does**:
- ✅ Ensures Kafka container is running
- ✅ Creates all required topics:
  - `space-trader-ticks`
  - `space-trader-position-updates`
  - `space-trader-agent-updates`
  - `space-trader-agent-missions`
  - `space-trader-market-updates`
  - `space-trader-ship-updates`
  - `space-trader-system-updates`
- ✅ Configures topics with 3 partitions and replication factor of 1
- ✅ Lists all topics for verification

**Usage**:
```bash
setup-kafka-topics.bat
```

**When to use**: After Kafka container restarts, or when adding new topics

---

### `setup-kafka-topics.sh`
**Purpose**: Linux/Unix version of Kafka topic setup
**What it does**:
- Same functionality as the `.bat` version
- Color-coded output for better readability
- Designed for Linux/Docker environments

**Usage**:
```bash
./setup-kafka-topics.sh
```

**When to use**: When running in Linux containers or WSL

## 🔧 Prerequisites

Before using these scripts, ensure you have:

- **`.NET 8.0+`**: [Download from Microsoft](https://dotnet.microsoft.com/download)
- **Docker Desktop**: [Download from Docker](https://www.docker.com/products/docker-desktop)
- **Docker Compose**: Usually included with Docker Desktop

## 🏗️ Common Workflows

### First-Time Setup
```bash
1. Clone the repository
2. Run: dev-setup.bat
3. Wait for completion
4. Services are ready to use!
```

### Daily Development
```bash
1. Run: run-all-services.bat
2. Develop and test
3. Run: stop-all-services.bat (when done)
```

### Kafka Topic Management
```bash
# Recreate topics after Kafka restart
setup-kafka-topics.bat

# Check topics in Kafka UI
# Open: http://localhost:8080
```

## 🌐 Service URLs

After running services, these URLs will be available:

- **Kafka UI (Kowl)**: http://localhost:8080
- **Individual Services**: Check each service window for specific URLs

## 📊 Kafka Topics

The following topics are automatically created:

| Topic Name | Purpose | Partitions |
|------------|---------|------------|
| `space-trader-ticks` | Game tick events | 3 |
| `space-trader-position-updates` | Ship/agent position changes | 3 |
| `space-trader-agent-updates` | Agent state updates | 3 |
| `space-trader-agent-missions` | Mission events | 3 |
| `space-trader-market-updates` | Market price changes | 3 |
| `space-trader-ship-updates` | Ship status updates | 3 |
| `space-trader-system-updates` | System state changes | 3 |

## 🐛 Troubleshooting

### "Docker not found"
- Install Docker Desktop
- Ensure Docker is running
- Restart terminal after installation

### "dotnet not found" 
- Install .NET 8.0+ SDK
- Add to PATH if necessary
- Restart terminal

### Services won't start
- Check if ports are already in use
- Ensure Docker containers are running
- Try running `dev-setup.bat` again

### Kafka topics not created
- Ensure Kafka container is healthy
- Check Docker logs: `docker-compose logs kafka`
- Wait longer for Kafka to start (increase timeout in scripts)

### Build failures
- Run `dotnet clean` then `dotnet restore`
- Check for missing NuGet packages
- Ensure all project files exist

## 📝 Script Maintenance

### Adding New Services
To add a new service to `run-all-services.bat`:
1. Add the service to the script's service startup section
2. Follow the existing pattern for error checking
3. Update this README

### Adding New Kafka Topics
To add new topics:
1. Add to both `.bat` and `.sh` versions of `setup-kafka-topics`
2. Update the topic table in this README
3. Test with both scripts

## 🎯 Best practices

- Always run `dev-setup.bat` after pulling major changes
- Use `stop-all-services.bat` before shutting down to clean up properly
- Check service logs in their individual windows for debugging
- Use Kafka UI (http://localhost:8080) to monitor message flow

---

**Need help?** Check the individual script comments or run scripts to see their built-in help messages. 