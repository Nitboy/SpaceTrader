# Space Trader Economy Simulation Service

The EconomySimulationService manages the dynamic economic systems of the Duren System, including resource production, market pricing, and economic interactions between agents, corporations, and factions.

## Features

- **Resource Production Simulation**: Manages production rates and outputs from mining operations, factories, and other facilities
- **Dynamic Market Pricing**: Calculates supply and demand effects on commodity prices
- **Economic Flow Simulation**: Simulates cargo movement and resource flows through agent ship operations
- **Corporate Economic Behavior**: Models the economic decisions of megacorporations and guilds
- **Market Events**: Handles economic disruptions, discoveries, and policy changes
- **Economic Analytics**: Provides economic data and metrics for other services

## Prerequisites

- .NET 10.0 SDK
- Running Kafka instance (default: localhost:9092)
- Access to `SpaceTrader.WorldData` shared library
- DataGeneratorService (for initial universe state)

## Configuration

The service uses configuration from `SpaceTrader.WorldData`:

- `duren_resource_production.json`: Production sites and material categories
- `duren_system.json`: Trade routes and economic nodes
- `factions_and_guilds.json`: Corporate entities and their economic strategies

Economic parameters:
- Base production rates per facility type
- Market volatility coefficients
- Supply/demand elasticity settings
- Trade route security levels

## Usage

### Command Line Interface

```bash
# Start the economy simulation service
dotnet run

# Run with custom market volatility
dotnet run -- --volatility-factor 1.5

# Enable detailed economic logging
dotnet run -- --log-level Debug
```

### Service Integration

The service automatically:
1. Subscribes to universe updates from DataGeneratorService
2. Monitors agent actions from AgentBehaviorService
3. Publishes market data and economic events
4. Responds to economic policy changes

## Architecture

### Services

- **MarketSimulationService**: Core market dynamics and pricing
- **ProductionService**: Resource production and facility management
- **TradeRouteService**: Cargo flow and route economics
- **EconomicAnalyticsService**: Data analysis and metrics
- **EventProcessingService**: Economic event handling

### Models

- **Market**: Commodity markets with supply/demand mechanics
- **ProductionFacility**: Mines, factories, and production sites
- **TradeRoute**: Economic connections between system nodes
- **EconomicEvent**: Market disruptions and policy changes
- **CommodityPrice**: Real-time pricing with historical trends

### Dependencies

- **SpaceTrader.WorldData**: Economic configuration and entities
- **SpaceTrader.Messaging**: Kafka message definitions
- **Confluent.Kafka**: Message streaming infrastructure

## Economic Systems

### Resource Production

```csharp
// Production rates from duren_resource_production.json
{
  "site_name": "Epsilon Mine Complex",
  "controlling_entity": "Helix Terra",
  "production_rate": {
    "iron": 1200,      // units per day
    "copper": 800,
    "titanium": 300
  }
}
```

### Market Dynamics

- **Supply & Demand**: Real-time calculation based on production and consumption
- **Price Volatility**: Influenced by market events and route security
- **Corporate Influence**: Megacorp strategies affect regional pricing
- **Transport Costs**: Distance and route security impact delivered prices

### Trade Economics

- **Route Efficiency**: Shorter, safer routes have lower costs
- **Convoy Management**: Bulk transport vs. individual ship economics  
- **Security Premiums**: Dangerous routes command higher margins
- **Market Arbitrage**: Price differences drive trade flows

## Integration with Space Trader

### Consumes From

- **DataGeneratorService**: Initial universe and facility states
- **AgentBehaviorService**: Trade orders and agent economic actions
- **UniverseService**: Position updates and route status
- **TickService**: Time progression for production cycles

### Publishes To

- **market-updates**: Real-time commodity pricing
- **production-updates**: Facility output and status
- **economic-events**: Market disruptions and policy changes
- **trade-analytics**: Economic metrics and trends

## Message Formats

```json
// Market Update
{
  "marketId": "varae-central-market",
  "commodities": [
    {
      "resourceId": "iron",
      "price": 45.20,
      "supply": 15000,
      "demand": 12000,
      "trend": "rising"
    }
  ],
  "timestamp": "2024-01-01T00:00:00Z"
}

// Production Update
{
  "facilityId": "epsilon-mine-complex",
  "controllingEntity": "Helix Terra",
  "production": {
    "iron": 1200,
    "copper": 800,
    "titanium": 300
  },
  "efficiency": 0.95,
  "timestamp": "2024-01-01T00:00:00Z"
}

// Economic Event
{
  "eventId": "keltren-seismic-disruption",
  "type": "production_disruption",
  "affectedFacilities": ["magma-tap-facility"],
  "severity": "major",
  "duration": "7-14 days",
  "economicImpact": {
    "rareEarthElements": {
      "productionReduction": 0.60,
      "priceIncrease": 0.35
    }
  }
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

# Scenario tests (economic simulations)
dotnet test --filter Category=Scenario

# All tests
dotnet test
```

### Project Structure

```
EconomySimulationService/
├── EconomySimulationService/       # Main service
│   ├── Services/                   # Business logic
│   │   ├── MarketSimulationService.cs
│   │   ├── ProductionService.cs
│   │   └── TradeRouteService.cs
│   ├── Models/                     # Domain models
│   │   ├── Market.cs
│   │   ├── ProductionFacility.cs
│   │   └── EconomicEvent.cs
│   ├── Infrastructure/             # Kafka integration
│   └── Configuration/              # Service configuration
└── EconomySimulationService.Tests/ # Test suite
    ├── Unit/                       # Unit tests
    ├── Integration/               # Integration tests
    └── Scenario/                  # Economic scenario tests
```

## Economic Scenarios

The service supports complex economic simulations:

### Production Disruption
- Volcanic activity on Keltren affects rare earth mining
- Price spikes trigger alternative supply routes
- Corporate responses and market adaptation

### Trade War
- Faction conflicts disrupt major trade routes
- Security premiums increase transportation costs
- Market fragmentation and arbitrage opportunities

### Resource Discovery  
- New asteroid claims in Duren's Belt
- Market oversupply and price corrections
- Corporate acquisition battles

## CodeAIBehavior Compliance

This service follows all CodeAIBehavior guidelines:
- ✅ Clean architecture with domain-driven design
- ✅ Dependency injection for all services
- ✅ Comprehensive test coverage including economic scenarios
- ✅ JSON-driven configuration from canonical sources
- ✅ Async/await patterns for all operations
- ✅ Immutable records for economic data
- ✅ Event-driven architecture with Kafka integration 
