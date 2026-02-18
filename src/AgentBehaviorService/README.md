# Space Trader Agent Behavior Service

The AgentBehaviorService manages the AI-driven decision-making systems for all autonomous agents in the Duren System. It processes agent goals, evaluates economic opportunities, and executes complex trading, mining, exploration, and security behaviors.

## Features

- **Intelligent Agent AI**: Multi-layered decision-making for traders, miners, explorers, and security agents
- **Economic Opportunity Analysis**: Real-time evaluation of market conditions and trade routes
- **Dynamic Goal Management**: Adaptive planning based on changing universe conditions
- **Fleet Coordination**: Multi-ship operations and convoy management
- **Risk Assessment**: Security threat evaluation and route safety analysis
- **Faction Relationships**: Political and economic alliance management
- **Ship Route Assignment System**: Assign ships to specific routes (origin → destination)
- **Route Types**: Mining, Supply, Hauling, and Fuel delivery routes
- **Fleet Management**: Each agent can assign their fleet to different routes
- **Cargo Specialization**: Route assignments based on cargo type and ship capabilities
- **Status Tracking**: Monitor assignment status (Active, Paused, Completed, Cancelled)

## Prerequisites

- .NET 10.0 SDK
- Running Kafka instance (default: localhost:9092)
- Access to `SpaceTrader.WorldData` shared library
- EconomySimulationService (for market data)
- UniverseService (for position updates)

## Configuration

The service uses configuration from `SpaceTrader.WorldData`:

- `agent_assets.json`: Initial agent configurations and assets
- `factions_and_guilds.json`: Faction relationships and policies
- `ship_stats.json`: Ship capabilities for route planning

Behavior parameters:
- Risk tolerance levels per agent type
- Economic threshold settings
- Faction relationship modifiers
- Decision-making algorithms

## Usage

### Command Line Interface

```bash
# Start the agent behavior service
dotnet run

# Run with enhanced AI logging
dotnet run -- --log-level Debug --trace-decisions

# Enable specific agent behavior analysis
dotnet run -- --agent-focus milo-grant
```

### Agent Types

The service manages four primary agent types:

- **Traders**: Focus on profitable cargo runs and market arbitrage
- **Miners**: Asteroid mining and resource extraction operations
- **Explorers**: Survey missions and route discovery
- **Security**: Convoy protection and threat response

## Architecture

### Services

- **AgentDecisionService**: Core AI decision-making engine
- **EconomicAnalysisService**: Market opportunity evaluation
- **NavigationPlanningService**: Route optimization and safety analysis
- **FleetCoordinationService**: Multi-ship operation management
- **RelationshipService**: Faction and guild interaction management
- **ShipRouteAssignmentService**: Manages ship-to-route assignments
- **RouteAssignmentManager**: Automatically assigns ships to optimal routes

### Models

- **Agent**: AI entity with goals, assets, and decision state
- **Decision**: Evaluated action with priority and risk assessment
- **Mission**: Complex multi-step operations
- **FleetOperation**: Coordinated multi-ship activities
- **ThreatAssessment**: Security risk evaluation

### Dependencies

- **SpaceTrader.WorldData**: Agent configurations and relationships
- **SpaceTrader.Messaging**: Inter-service communication
- **Confluent.Kafka**: Real-time data streaming

## Agent Behaviors

### Trader Behavior

```csharp
// Example trader decision flow
public async Task<Decision> EvaluateTradeOpportunity(Agent trader, MarketData markets)
{
    var opportunities = await _economicAnalysis.FindArbitrageOpportunities(markets);
    var routes = await _navigation.PlanSafeRoutes(trader.Position, opportunities);
    
    return routes
        .Where(r => r.ProfitMargin > trader.MinimumProfitThreshold)
        .OrderByDescending(r => r.RiskAdjustedReturn)
        .FirstOrDefault();
}
```

### Miner Behavior

- **Claim Evaluation**: Analyze asteroid fields for resource density
- **Equipment Optimization**: Select appropriate mining vessels and equipment
- **Security Coordination**: Arrange protection for high-value operations
- **Transport Logistics**: Coordinate ore hauling to processing facilities

### Explorer Behavior

- **Survey Planning**: Identify unexplored regions with potential value
- **Risk Management**: Balance discovery rewards against survival probability
- **Data Collection**: Gather intelligence on new trade routes and resources
- **Faction Reporting**: Share discoveries with aligned organizations

### Security Behavior

- **Threat Detection**: Monitor for pirate activity and factional conflicts
- **Convoy Protection**: Escort valuable cargo shipments
- **Response Coordination**: Organize defensive operations
- **Intelligence Gathering**: Track hostile movements and capabilities

## Integration with Space Trader

### Consumes From

- **EconomySimulationService**: Market prices and economic events
- **UniverseService**: Position updates and universe state
- **DataGeneratorService**: Initial agent configurations
- **TickService**: Time progression for decision cycles

### Publishes To

- **agent-decisions**: Planned actions and movements
- **fleet-operations**: Multi-ship coordination commands
- **threat-alerts**: Security warnings and incidents
- **economic-orders**: Trade requests and market interactions

## Message Formats

```json
// Agent Decision
{
  "agentId": "milo-grant",
  "decisionType": "trade_mission",
  "action": {
    "type": "cargo_run",
    "origin": "varae-central-market",
    "destination": "orbus-landing-fields",
    "cargo": {
      "resourceId": "manufactured_goods",
      "quantity": 500,
      "expectedProfit": 15000
    },
    "route": [...],
    "estimatedDuration": "4.5 hours"
  },
  "priority": "high",
  "riskLevel": "low",
  "timestamp": "2024-01-01T00:00:00Z"
}

// Fleet Operation
{
  "operationId": "convoy-epsilon-7",
  "type": "protected_convoy",
  "participants": [
    {
      "agentId": "milo-grant",
      "shipId": "stellar-fortune",
      "role": "cargo_hauler"
    },
    {
      "agentId": "jugg-irel",
      "shipId": "iron-maiden",
      "role": "escort"
    }
  ],
  "route": [...],
  "coordination": {
    "formation": "diamond",
    "communicationFreq": "convoy-7-secure",
    "emergencyProcedures": [...]
  }
}

// Threat Alert
{
  "alertId": "pirate-activity-belt-sector-7",
  "threatLevel": "medium",
  "location": {
    "region": "durens-belt",
    "coordinates": {...}
  },
  "threatType": "pirate_raiders",
  "estimatedForce": "3-5 fighters",
  "recommendedAction": "avoid_or_escort",
  "validUntil": "2024-01-01T18:00:00Z"
}
```

## AI Decision Framework

### Decision Layers

1. **Reactive Layer**: Immediate threat response and emergency actions
2. **Tactical Layer**: Short-term goal execution and resource optimization
3. **Strategic Layer**: Long-term planning and relationship management
4. **Meta Layer**: Learning and behavior adaptation

### Evaluation Criteria

```csharp
public class DecisionEvaluation
{
    public decimal ExpectedReturn { get; set; }
    public decimal RiskLevel { get; set; }
    public decimal OpportunityCost { get; set; }
    public decimal FactionImpact { get; set; }
    public TimeSpan EstimatedDuration { get; set; }
    
    public decimal RiskAdjustedValue => 
        ExpectedReturn / (1 + RiskLevel) - OpportunityCost;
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

# Scenario tests (agent behavior simulations)
dotnet test --filter Category=Scenario

# All tests
dotnet test
```

### Project Structure

```
AgentBehaviorService/
├── AgentBehaviorService/           # Main service
│   ├── Services/                   # Business logic
│   │   ├── AgentDecisionService.cs
│   │   ├── EconomicAnalysisService.cs
│   │   └── NavigationPlanningService.cs
│   ├── Models/                     # Domain models
│   │   ├── Agent.cs
│   │   ├── Decision.cs
│   │   └── Mission.cs
│   ├── AI/                         # Decision algorithms
│   │   ├── TraderAI.cs
│   │   ├── MinerAI.cs
│   │   └── ExplorerAI.cs
│   └── Infrastructure/             # Kafka integration
└── AgentBehaviorService.Tests/    # Test suite
    ├── Unit/                       # Unit tests
    ├── Integration/               # Integration tests
    └── Scenario/                  # Behavior scenario tests
```

## Behavior Scenarios

The service handles complex multi-agent scenarios:

### Trade War Response
- Faction conflicts disrupt established trade routes
- Agents adapt by finding alternative paths
- Security agents provide convoy protection
- Economic relationships shift based on faction loyalty

### Resource Rush
- New asteroid field discovery triggers mining rush
- Competition for prime claims drives agent behavior
- Security concerns increase in contested areas
- Market dynamics shift based on new supply

### Emergency Response
- Station emergency requires immediate supply runs
- Agents coordinate humanitarian missions
- Risk/reward calculations favor emergency aid
- Faction relationships influence response priority

## CodeAIBehavior Compliance

This service follows all CodeAIBehavior guidelines:
- ✅ Clean architecture with domain-driven AI design
- ✅ Dependency injection for all AI components
- ✅ Comprehensive test coverage including behavior scenarios
- ✅ JSON-driven configuration for agent personalities
- ✅ Async/await patterns for all decision processing
- ✅ Immutable records for decision data
- ✅ Event-driven architecture with real-time response 

## API Endpoints

### Ship Route Management

```
GET    /api/ShipRoute/assignments                    - Get all active assignments
GET    /api/ShipRoute/assignments/agent/{agentId}    - Get agent's ship assignments
GET    /api/ShipRoute/assignments/ship/{shipId}      - Get specific ship assignment
POST   /api/ShipRoute/assignments                    - Assign ship to route
DELETE /api/ShipRoute/assignments/ship/{shipId}      - Unassign ship
PATCH  /api/ShipRoute/assignments/ship/{shipId}/status - Update assignment status
DELETE /api/ShipRoute/assignments/agent/{agentId}    - Clear all agent assignments

GET    /api/ShipRoute/routes/available               - Get available route templates
GET    /api/ShipRoute/assignments/type/{routeType}   - Filter by route type
GET    /api/ShipRoute/assignments/cargo/{cargoType}  - Filter by cargo type
```

### Example Assignment

```json
{
  "agent_id": "agent-1",
  "ship_id": "ship-1",
  "route": {
    "origin": "asteroid-mining-alpha",
    "destination": "theta-manufacturing-hub",
    "route_type": "Mining",
    "estimated_travel_time": 45.0,
    "fuel_cost": 25.0,
    "priority": "High"
  },
  "cargo_type": "minerals",
  "status": "Active"
}
```

## Configuration

### Environment Variables

- `Kafka:BootstrapServers`: Kafka broker address (default: localhost:9092)
- `Kafka:GroupId`: Consumer group ID (default: agent-behavior-service)
- `DecisionInterval`: Agent decision interval in milliseconds (default: 3000)

### Route Templates

Predefined routes are configured in `RouteAssignmentManager.cs`:

- **Mining Sites**: asteroid-mining-alpha, asteroid-mining-beta, ice-harvesting-delta
- **Markets**: theta-manufacturing-hub, orbus-landing-fields, varae-central-market
- **Stations**: duren-station, minerva-colonial-outpost

## Usage

### Starting the Service

```bash
cd src/AgentBehaviorService/AgentBehaviorService
dotnet run
```

The service runs on `https://localhost:5001` with Swagger UI available at `/swagger`.

### Automatic Ship Assignment

```csharp
// Get agent and ships from your data source
var agent = GetAgent("agent-1");
var getShipFunc = (string shipId) => GetShip(shipId);

// Assign all agent ships to optimal routes
var assignedCount = routeManager.AssignAgentShips(agent, getShipFunc);
```

### Manual Ship Assignment

```csharp
var assignment = new ShipRouteAssignment
{
    AgentId = "agent-1",
    ShipId = "ship-1",
    Route = new ShipRoute
    {
        Origin = "asteroid-mining-alpha",
        Destination = "theta-manufacturing-hub",
        RouteType = RouteType.Mining,
        EstimatedTravelTime = 45.0f,
        FuelCost = 25.0f
    },
    CargoType = "minerals"
};

var success = assignmentService.AssignShipToRoute(assignment);
```

## Message Flow

```
Agent Decision → Route Assignment → Ship Movement → Economic Flow
      ↓               ↓                  ↓              ↓
  Kafka Topic   Assignment Update   Grid Movement   Resource Transport
```

### Kafka Topics

- `space-trader-agent-decisions`: Agent decision messages
- `space-trader-agent-updates`: Agent status updates
- `space-trader-position-updates`: Ship position updates
- `space-trader-simulation-tick`: Simulation timing

## Testing

```bash
# Run all tests
cd src/AgentBehaviorService/AgentBehaviorService.Tests
dotnet test

# Test specific functionality
dotnet test --filter "ShipRouteAssignmentServiceTests"
```

## Development Status

- ✅ **Grid Coordinate Movement**: Implemented
- ✅ **Ship Route Assignments**: Implemented
- ✅ **Behavior Strategies**: Basic implementation
- ✅ **REST API**: Implemented
- ✅ **Unit Tests**: Comprehensive coverage
- 🔄 **Agent Fleet Integration**: In progress
- 📋 **Advanced Route Optimization**: Planned
- 📋 **Economic Feedback**: Planned

## Dependencies

- SpaceTrader.Messaging: Kafka messaging infrastructure
- SpaceTrader.WorldData: World state and configuration
- SpaceTrader.Common: Shared utilities
- DataGeneratorService: Agent and ship models
- Confluent.Kafka: Kafka client
- ASP.NET Core: REST API framework 
