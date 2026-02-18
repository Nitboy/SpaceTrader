# Space Trader Data Generator Service

The DataGeneratorService is responsible for creating and initializing the canonical Duren System universe with all celestial bodies, agents, ships, and initial simulation state. It uses the shared `SpaceTrader.WorldData` library to ensure consistency with the master documentation files.

## Features

- **Canonical Universe Generation**: Creates the official Duren System with planets Orbus, Varae, Keltren, and space stations
- **Agent Population**: Initializes canonical agents (Milo Grant, Tena Vale, Dr. Maren Lusk, Jon "Jugg" Irel) with their configured assets
- **Ship Configuration**: Assigns ships to agents based on their affiliations and roles from JSON configuration
- **Kafka Integration**: Publishes universe state and updates to Kafka for consumption by other services
- **JSON-Driven Configuration**: All data sourced from canonical JSON files in `SpaceTrader.WorldData`

## Prerequisites

- .NET 10.0 SDK
- Running Kafka instance (default: localhost:9092)
- Access to `SpaceTrader.WorldData` shared library

## Configuration

The service uses embedded JSON configuration from `SpaceTrader.WorldData`:

- `duren_system.json`: Celestial bodies and system layout
- `agent_assets.json`: Canonical agents and their starting assets
- `ship_stats.json`: Ship specifications and capabilities
- `factions_and_guilds.json`: Political and economic entities
- `duren_resource_production.json`: Economic production data

Kafka configuration:
- Bootstrap servers: `localhost:9092`
- Topics: `universe-updates`, `agent-updates`, `ship-updates`

## Usage

### Command Line Interface

```bash
# Generate and publish the canonical Duren System
dotnet run -- generate-universe

# Generate universe with additional agents
dotnet run -- generate-universe --traders 5 --miners 3 --explorers 2 --security 2

# Continuous simulation mode
dotnet run -- simulate --ticks 1000
```

### Programmatic Usage

```csharp
var generator = new UniverseGeneratorService();
var universe = await generator.GenerateCanonicalDurenSystemAsync();

// Populate with agents from configuration
generator.PopulateWithAgents(universe, traderCount: 2, minerCount: 1, explorerCount: 1, securityCount: 1);

// Publish to Kafka
var kafkaProducer = new KafkaProducerService();
await kafkaProducer.PublishAllUpdatesAsync(universe);
```

## Architecture

### Services

- **UniverseGeneratorService**: Core universe creation logic
- **UniverseSimulationService**: Continuous simulation and updates
- **KafkaProducerService**: Message publishing to Kafka topics

### Models

- **Universe**: Container for all celestial bodies, agents, and ships
- **CelestialBody**: Planets, stars, stations, and asteroids
- **Agent**: AI-controlled characters with behaviors and assets
- **Ship**: Vessels owned by agents with specifications from JSON

### Dependencies

- **SpaceTrader.WorldData**: Canonical world configuration and models
- **Confluent.Kafka**: Kafka messaging client
- **System.CommandLine**: CLI argument parsing

## Integration with Space Trader

The DataGeneratorService acts as the foundational service that:

1. **Initializes Universe State**: Creates the canonical Duren System for other services
2. **Publishes to Kafka**: Sends initial universe data to topics consumed by:
   - EconomySimulationService: For market and resource tracking
   - AgentBehaviorService: For AI agent decision-making
   - UniverseService: For universe state management
   - VisualizerService: For real-time visualization

3. **Provides Reference Data**: Ensures all services work with consistent world state

## Message Formats

All Kafka messages follow the patterns defined in `SpaceTrader.Messaging`:

```json
// Universe Update
{
  "universeId": "duren-system",
  "name": "Duren's System",
  "timestamp": "2024-01-01T00:00:00Z",
  "celestialBodies": [...],
  "agents": [...],
  "ships": [...]
}

// Agent Update
{
  "agentId": "milo-grant",
  "name": "Milo Grant",
  "affiliation": "Traders Guild",
  "position": {...},
  "assets": [...],
  "timestamp": "2024-01-01T00:00:00Z"
}
```

## Development

### Building

```bash
dotnet build
```

### Testing

```bash
# Unit tests
dotnet test --filter Category=Unit

# Integration tests  
dotnet test --filter Category=Integration

# All tests
dotnet test
```

### Project Structure

```
DataGeneratorService/
├── DataGeneratorService/           # Main service
│   ├── Services/                   # Business logic
│   ├── Models/                     # Domain models
│   ├── Infrastructure/             # Kafka integration
│   └── Program.cs                  # Entry point
└── DataGeneratorService.Tests/    # Test suite
    ├── Unit/                       # Unit tests
    ├── Integration/               # Integration tests
    └── Scenario/                  # Scenario tests
```

## CodeAIBehavior Compliance

This service follows all CodeAIBehavior guidelines:
- ✅ Clean architecture with proper separation of concerns
- ✅ Dependency injection for testability
- ✅ Comprehensive test coverage (Unit, Integration, Scenario)
- ✅ JSON-driven configuration (no hardcoded data)
- ✅ Async/await patterns throughout
- ✅ Immutable records for data models
- ✅ Proper error handling and logging 
