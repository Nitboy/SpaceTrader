# SpaceTrader Console Monitor Service

A real-time Kafka consumer that displays SpaceTrader messages in a beautifully formatted console interface. This service provides an alternative to the web visualizer for debugging, testing, and monitoring the SpaceTrader distributed simulation.

## Purpose

The ConsoleMonitorService is designed as a **console-based alternative to the web visualizer** for:

- **Development & Debugging**: Real-time message inspection during development
- **Performance Testing**: High-frequency message monitoring without web UI overhead  
- **System Integration**: Lightweight monitoring during automated testing
- **Production Monitoring**: Lightweight console-based system monitoring
- **Message Analysis**: Detailed inspection of Kafka message flows

## Features

### 🎨 Rich Console Display
- **Spectre.Console Integration**: Beautiful, colored console output with rich formatting
- **Message Type Differentiation**: Color-coded display for different SpaceTrader messages
- **Real-time Statistics**: Live message counts, rates, and timing information
- **Configurable Filtering**: Show/hide specific message types and topics

### 📊 Message Types Supported
- **Position Updates**: Real-time ship and asset position tracking with velocity
- **Simulation Ticks**: Master clock events with performance metrics
- **Market Updates**: Commodity price changes and supply/demand data
- **Agent Decisions**: AI agent decision-making processes with reasoning
- **Time Control**: Simulation speed changes and pause/resume events
- **Generic Messages**: Graceful handling of unknown or malformed messages

### ⚡ Performance & Reliability
- **High Throughput**: Handles hundreds of messages per second
- **Graceful Error Handling**: Continues operation despite malformed messages
- **Thread-Safe Statistics**: Concurrent message processing and display
- **Memory Efficient**: Minimal memory footprint for long-running monitoring

### 🔧 Advanced Features
- **Message Parsing**: Intelligent parsing of JSON messages to typed models
- **Statistics Tracking**: Real-time message rates, counts, and performance metrics
- **Configurable Display**: JSON-driven configuration for topics and display options
- **Health Monitoring**: Kafka connectivity health checks
- **Debug Modes**: Raw message logging and detailed error information

## Architecture

Built following **CodeAIBehavior standards** with:

- **.NET 10+**: Modern C# patterns and performance optimizations
- **Clean Architecture**: Separation of concerns with dependency injection
- **Immutable Records**: Type-safe message models using C# records
- **Configuration Management**: JSON-driven configuration with environment overrides
- **Comprehensive Testing**: Unit, Integration, and Scenario tests

### Project Structure

```
src/ConsoleMonitorService/
├── ConsoleMonitorService/                    # Core service implementation
│   ├── Services/                             # Business logic services
│   │   ├── KafkaConsumerService.cs           # Main Kafka consumption
│   │   ├── MessageParserService.cs           # Message parsing and typing
│   │   ├── ConsoleDisplayService.cs          # Rich console formatting
│   │   └── StatisticsService.cs              # Real-time analytics
│   ├── Models/                               # Domain models and DTOs
│   │   └── SpaceTraderMessage.cs             # Base message types
│   ├── Configuration/                        # Service configuration
│   │   └── ConsoleMonitorConfiguration.cs    # Typed configuration classes
│   ├── Program.cs                            # Service entry point
│   ├── appsettings.json                      # Main configuration
│   └── topics.json                           # Topic definitions
│
└── ConsoleMonitorService.Tests/              # Comprehensive test suite
    ├── Unit/                                 # Unit tests (fast, isolated)
    ├── Integration/                          # Integration tests (with Kafka)
    └── Scenario/                             # Real gameplay scenario tests
```

## Quick Start

### Prerequisites
- .NET 10+ SDK
- Running Kafka cluster (localhost:9092 by default)
- SpaceTrader services producing messages

### Installation

```bash
# Clone and build
git clone <repository>
cd src/ConsoleMonitorService
dotnet build

# Run with default settings
dotnet run --project ConsoleMonitorService

# Run with custom Kafka server
dotnet run --project ConsoleMonitorService -- --ConsoleMonitorService:Kafka:BootstrapServers=my-kafka:9092
```

### Configuration

The service uses JSON-driven configuration in `appsettings.json`:

```json
{
  "ConsoleMonitorService": {
    "Kafka": {
      "BootstrapServers": "localhost:9092",
      "GroupId": "spacetrader-console-monitor",
      "AutoOffsetReset": "Latest"
    },
    "Display": {
      "ShowPositionUpdates": true,
      "ShowSimulationTicks": true,
      "ShowMarketUpdates": true,
      "ShowAgentDecisions": true,
      "ShowDetailedReasons": false,
      "ShowStatistics": true,
      "StatisticsIntervalSeconds": 10
    }
  }
}
```

## Message Display Examples

### Position Updates
```
14:23:45.123 POS Merchant Vessel Alpha (Hauler) @ (150.25, 240.80) →(5.2, -3.1) tick:12345
```

### Simulation Ticks  
```
14:23:45.150 TICK #12345 ⚡2.5x 15.5ms 14:23:45
     Events: market-update-001, agent-decision-002
```

### Market Updates
```
14:23:45.200 MKT ↗ Water @ Mars Central Exchange $125.50 S:1500 D:2000
```

### Agent Decisions
```
14:23:45.250 AGT Merchant Bot Alpha → BuyWater (85%) 250ms
     High demand on Mars, low supply, profit margin 23%
```

## Configuration Options

### Topic Filtering
```json
{
  "Display": {
    "EnableFiltering": true,
    "TopicFilters": [
      "space-trader-position-updates",
      "market-updates"
    ]
  }
}
```

### Message Type Controls
```json
{
  "Display": {
    "ShowPositionUpdates": true,
    "ShowSimulationTicks": true,
    "ShowMarketUpdates": true,
    "ShowAgentDecisions": true,
    "ShowTimeControl": true,
    "ShowGenericMessages": false,
    "ShowDetailedReasons": true
  }
}
```

### Debug Options
```json
{
  "Debug": {
    "LogRawMessages": false,
    "LogKafkaStatistics": false,
    "LogParsingErrors": true,
    "SaveMessagesToFile": false,
    "EnableProfiling": false
  }
}
```

## Development & Testing

### Build and Test
```bash
# Build all services
dotnet build

# Service-level testing
dotnet test --filter Category=Unit
dotnet test --filter Category=Integration  
dotnet test --filter Category=Scenario

# Run all tests
dotnet test
```

### Test Categories

- **Unit Tests** (`[Trait("Category", "Unit")]`): Fast, isolated tests of core logic
- **Integration Tests** (`[Trait("Category", "Integration")]`): Real Kafka message flows
- **Scenario Tests** (`[Trait("Category", "Scenario")]`): Complete gameplay simulations

### Example Scenario Tests

- **Trading Mission**: Complete Earth→Mars trading journey
- **High Frequency Combat**: Rapid position updates during space combat
- **Economic Crisis**: Market volatility and price crashes
- **Time Control Debugging**: Time scale changes and pause/resume
- **Error Handling**: Mixed valid/invalid message processing

## Performance Characteristics

- **Throughput**: Tested up to 1000+ messages/second
- **Memory**: ~50MB baseline, scales with message volume
- **Latency**: Sub-millisecond message processing
- **Reliability**: Continues operation despite network issues or malformed messages

## Integration with SpaceTrader

### Monitored Topics

| Topic | Description | Frequency |
|-------|-------------|-----------|
| `space-trader-position-updates` | Asset positions and velocities | High (per tick) |
| `simulation-ticks` | Master simulation clock | Medium (1-1000Hz) |
| `market-updates` | Commodity price changes | Medium (per cycle) |
| `agent-decisions` | AI decision processes | Medium (per agent) |
| `time-control-events` | Simulation control | Low (manual) |

### Message Parsing

The service intelligently parses Kafka messages:

1. **Topic-based Routing**: Different parsers for different message types
2. **Graceful Degradation**: Unknown topics become generic messages  
3. **Error Recovery**: Malformed JSON doesn't crash the service
4. **Type Safety**: All parsed messages use immutable C# records

## Comparison with Web Visualizer

| Feature | Console Monitor | Web Visualizer |
|---------|----------------|----------------|
| **Resource Usage** | Minimal | Higher (browser, rendering) |
| **Setup Complexity** | Simple CLI | Web server + client |
| **Real-time Performance** | Excellent | Good |
| **Message Detail** | High (text-based) | Medium (visual) |
| **Debugging** | Excellent | Good |
| **Production Use** | Ideal | Limited |
| **Historical Data** | Limited | Persistent |
| **Multi-user** | No | Yes |

## Use Cases

### Development Workflow
```bash
# Start SpaceTrader services
docker-compose up kafka universe-service economy-service

# Monitor all messages during development
dotnet run --project ConsoleMonitorService

# Filter to specific messages during debugging
dotnet run --project ConsoleMonitorService -- --ConsoleMonitorService:Display:ShowPositionUpdates=false
```

### Performance Testing
```bash
# High-frequency monitoring without web overhead
dotnet run --project ConsoleMonitorService -- --ConsoleMonitorService:Display:ShowStatistics=true --ConsoleMonitorService:Display:StatisticsIntervalSeconds=1
```

### Production Monitoring
```bash
# Lightweight monitoring on production servers
dotnet run --project ConsoleMonitorService -- --ConsoleMonitorService:Display:ShowGenericMessages=false --ConsoleMonitorService:Debug:LogParsingErrors=true
```

## Contributing

Follow CodeAIBehavior standards:

1. **Clean Architecture**: Maintain separation of concerns
2. **Comprehensive Testing**: Add tests for all new features
3. **JSON Configuration**: Keep hardcoded values in configuration files
4. **Immutable Models**: Use C# records for all message types
5. **Performance**: Consider high-throughput scenarios

## Dependencies

- **Confluent.Kafka**: Kafka client library
- **Spectre.Console**: Rich console formatting
- **Microsoft.Extensions.Hosting**: Background service hosting
- **System.Text.Json**: High-performance JSON parsing

## License

Part of the SpaceTrader distributed simulation project. 
