# Space Trader Universe Service

The UniverseService maintains the authoritative state of the Duren System universe, including real-time positions of all celestial bodies, ships, agents, and dynamic universe events. It serves as the central coordination point for all spatial and temporal universe operations.

## Features

- **Universe State Management**: Authoritative tracking of all entities in the Duren System
- **Real-time Position Updates**: High-frequency position tracking for ships and dynamic objects
- **Movement Simulation**: Grid-based vector rally movement with fuel management
- **Spatial Queries**: Efficient location-based searches and proximity detection
- **Universe Events**: Asteroid movements, celestial phenomena, and environmental changes
- **Persistence**: State snapshots and recovery for universe continuity

## Prerequisites

- .NET 10.0 SDK
- Running Kafka instance (default: localhost:9092)
- Access to `SpaceTrader.WorldData` shared library
- DataGeneratorService (for initial universe state)
- Persistent storage (Redis/Database)

## Configuration

The service uses configuration from `SpaceTrader.WorldData`:

- `duren_system.json`: Initial celestial body positions and properties
- `ship_stats.json`: Ship movement capabilities and physics properties

Universe parameters:
- Physics simulation timestep (default: 100ms)
- Position update frequency (default: 1Hz)
- Spatial indexing grid size
- Persistence interval settings

## Usage

### Command Line Interface

```bash
# Start the universe service
dotnet run

# Run with enhanced physics simulation
dotnet run -- --physics-timestep 50 --high-precision

# Enable detailed position logging
dotnet run -- --log-level Debug --trace-movements
```

### Service Integration

The service automatically:
1. Loads initial universe state from DataGeneratorService
2. Maintains real-time entity positions
3. Processes movement commands from agents
4. Publishes position updates to other services
5. Handles universe events and phenomena

## Architecture

### Services

- **UniverseStateService**: Core universe state management
- **PhysicsSimulationService**: Movement and collision calculations
- **SpatialIndexingService**: Efficient location-based queries
- **PositionTrackingService**: Real-time position updates
- **EventProcessingService**: Universe event handling

### Models

- **UniverseSnapshot**: Complete universe state at a point in time
- **EntityPosition**: Position, velocity, and orientation data
- **SpatialGrid**: Efficient spatial indexing for proximity queries
- **UniverseEvent**: Dynamic events affecting universe state
- **MovementCommand**: Entity movement instructions

### Dependencies

- **SpaceTrader.WorldData**: Universe configuration and entity definitions
- **SpaceTrader.Messaging**: Inter-service communication
- **Redis/Database**: Universe state persistence

## Universe Systems

### Physics Simulation

```csharp
// Orbital mechanics for celestial bodies
public class OrbitalPhysics
{
    public Vector2D CalculateOrbitalVelocity(CelestialBody body, CelestialBody star)
    {
        var distance = Vector2D.Distance(body.Position, star.Position);
        var orbitalSpeed = Math.Sqrt(star.Mass * GravitationalConstant / distance);
        
        // Calculate perpendicular velocity vector
        var direction = (body.Position - star.Position).Normalized().Perpendicular();
        return direction * orbitalSpeed;
    }
}
```

### Spatial Indexing

- **Grid-based Partitioning**: Efficient spatial queries for large universe
- **Proximity Detection**: Fast neighbor finding for interactions
- **Movement Optimization**: Predictive position updates
- **Collision Avoidance**: Spatial conflict resolution

### Real-time Updates

- **Position Streaming**: Continuous position broadcast to subscribers
- **Delta Compression**: Efficient update transmission
- **Interpolation**: Smooth movement between update intervals
- **Prediction**: Client-side position estimation

## Integration with Space Trader

### Consumes From

- **DataGeneratorService**: Initial universe configuration
- **AgentBehaviorService**: Ship movement commands
- **TickService**: Time progression signals
- **EconomySimulationService**: Economic events affecting universe

### Publishes To

- **position-updates**: Real-time entity positions
- **universe-events**: Dynamic universe phenomena
- **collision-alerts**: Spatial conflict warnings
- **universe-snapshots**: Periodic state backups

## Message Formats

```json
// Position Update
{
  "entityId": "stellar-fortune",
  "entityType": "ship",
  "position": {
    "x": 15.7,
    "y": 8.3,
    "z": 0.0
  },
  "velocity": {
    "x": 2.1,
    "y": -0.8,
    "z": 0.0
  },
  "orientation": 45.5,
  "timestamp": "2024-01-01T00:00:00.100Z"
}

// Universe Event
{
  "eventId": "asteroid-drift-belt-sector-3",
  "eventType": "celestial_movement",
  "description": "Asteroid cluster drifting into shipping lane",
  "location": {
    "region": "durens-belt",
    "coordinates": {...}
  },
  "severity": "moderate",
  "duration": "ongoing",
  "affectedEntities": ["trade-route-alpha", "mining-claim-7"],
  "timestamp": "2024-01-01T00:00:00Z"
}

// Movement Command
{
  "commandId": "move-cmd-12345",
  "entityId": "stellar-fortune",
  "agentId": "milo-grant",
  "movementType": "direct_route",
  "destination": {
    "x": 5.0,
    "y": -30.0,
    "z": 0.0
  },
  "maxSpeed": 15.0,
  "arrivalTime": "2024-01-01T04:30:00Z",
  "pathfinding": "safe_route"
}

// Universe Snapshot
{
  "snapshotId": "universe-snapshot-1704067200",
  "timestamp": "2024-01-01T00:00:00Z",
  "entities": [
    {
      "id": "duren-star",
      "type": "star",
      "position": {...},
      "properties": {...}
    }
  ],
  "activeEvents": [...],
  "systemMetrics": {
    "totalEntities": 1247,
    "activeShips": 23,
    "updateFrequency": "1.02Hz"
  }
}
```

## Universe Features

### Dynamic Environment

- **Asteroid Drift**: Belt objects slowly change position over time
- **Orbital Mechanics**: Planets follow realistic orbital paths
- **Solar Wind**: Affects ship performance near the star
- **Gravitational Effects**: Large bodies influence ship trajectories

### Collision System

```csharp
public class CollisionDetection
{
    public bool CheckCollisionPotential(Entity entity1, Entity entity2, TimeSpan lookahead)
    {
        var futurePos1 = entity1.Position + entity1.Velocity * lookahead.TotalSeconds;
        var futurePos2 = entity2.Position + entity2.Velocity * lookahead.TotalSeconds;
        
        var distance = Vector2D.Distance(futurePos1, futurePos2);
        var combinedRadius = entity1.Radius + entity2.Radius;
        
        return distance < combinedRadius;
    }
}
```

### Pathfinding

- **A* Algorithm**: Optimal route calculation around obstacles
- **Risk Assessment**: Route safety evaluation based on threat data
- **Dynamic Recalculation**: Real-time path adjustment for moving obstacles
- **Multi-waypoint Planning**: Complex route optimization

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

# Scenario tests (universe simulations)
dotnet test --filter Category=Scenario

# All tests
dotnet test
```

### Project Structure

```
UniverseService/
├── UniverseService/                # Main service
│   ├── Services/                   # Business logic
│   │   ├── UniverseStateService.cs
│   │   ├── PhysicsSimulationService.cs
│   │   └── SpatialIndexingService.cs
│   ├── Models/                     # Domain models
│   │   ├── UniverseSnapshot.cs
│   │   ├── EntityPosition.cs
│   │   └── SpatialGrid.cs
│   ├── Physics/                    # Physics calculations
│   │   ├── OrbitalMechanics.cs
│   │   └── CollisionDetection.cs
│   └── Infrastructure/             # Persistence and messaging
└── UniverseService.Tests/         # Test suite
    ├── Unit/                       # Unit tests
    ├── Integration/               # Integration tests
    └── Scenario/                  # Universe scenario tests
```

## Performance Considerations

### Optimization Strategies

- **Spatial Partitioning**: Grid-based indexing for O(1) spatial queries
- **Update Batching**: Efficient bulk position updates
- **Delta Compression**: Minimize network traffic
- **Predictive Caching**: Pre-calculate likely future states

### Scalability

- **Horizontal Scaling**: Distribute universe regions across instances
- **Event Sourcing**: Replay universe state from event log
- **Snapshot Recovery**: Fast startup from persisted state
- **Load Balancing**: Distribute compute load across nodes

## CodeAIBehavior Compliance

This service follows all CodeAIBehavior guidelines:
- ✅ Clean architecture with physics-aware design
- ✅ Dependency injection for all services
- ✅ Comprehensive test coverage including physics scenarios
- ✅ JSON-driven configuration for universe parameters
- ✅ Async/await patterns for all operations
- ✅ Immutable records for position data
- ✅ High-performance spatial indexing and collision detection 
