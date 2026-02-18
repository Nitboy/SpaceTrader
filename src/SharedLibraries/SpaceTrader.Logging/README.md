# SpaceTrader.Logging

Enhanced shared logging library for SpaceTrader services with structured logging, audit trails, and performance metrics.

**Phase 8 Enhancement**: Comprehensive logging consolidation following CodeAIBehavior standards.

## Features

### 🎯 Core Logging Capabilities
- **Structured Logging**: JSON-formatted logs with rich metadata
- **Grid Movement Tracking**: Specialized logging for coordinate-based movement with fuel efficiency metrics
- **Economic Audit Trails**: Complete transaction logging for compliance and analysis
- **Performance Metrics**: Service performance tracking with throughput and memory usage
- **Security Auditing**: Authentication and authorization event logging
- **Health Monitoring**: Service health status and metrics tracking

### 🔧 Configuration Options
- **Multiple Output Formats**: Console, file, JSON, and structured text
- **Audit Log Separation**: Dedicated audit trails with extended retention
- **Performance Log Filtering**: High-frequency performance metrics in separate files
- **Environment-Aware**: Automatic environment detection and configuration
- **Async Logging**: High-performance async sinks for production scenarios

### 🎮 Game-Specific Features
- **Agent Decision Logging**: AI decision tracking with confidence metrics
- **Convoy Operations**: Fleet management and logistics tracking
- **Market Price Changes**: Economic event logging with percentage calculations
- **Tick Performance**: Simulation timing and synchronization metrics
- **ConsoleMonitorService Integration**: Real-time monitoring event support

## Quick Start

### Basic Setup

```csharp
using SpaceTrader.Logging;

// In Program.cs or Startup.cs
services.AddSpaceTraderLogging();

// Inject and use
public class MyService
{
    private readonly ISpaceTraderLogger _logger;
    
    public MyService(ISpaceTraderLogger logger)
    {
        _logger = logger;
    }
    
    public void DoSomething()
    {
        _logger.LogServicePerformance("MyService", "DoSomething", 
            TimeSpan.FromMilliseconds(150), true, throughput: 1000);
    }
}
```

### Advanced Configuration

```csharp
// With full configuration
services.AddSpaceTraderLogging(
    configuration: Configuration,
    enableJsonOutput: true,
    enableAuditLogging: true,
    enablePerformanceMetrics: true
);

// For testing scenarios
services.AddSpaceTraderTestLogging();

// For ConsoleMonitorService
services.AddSpaceTraderMonitoringLogging();

// For high-performance scenarios
services.AddSpaceTraderHighPerformanceLogging();
```

## Logging Methods

### Grid Movement Logging

```csharp
// Log ship movement with fuel efficiency tracking
_logger.LogGridMovement(
    shipId: "ship-001",
    from: new GridPosition(0, 0),
    to: new GridPosition(3, 4),
    fuelConsumed: 7,
    duration: TimeSpan.FromSeconds(2.5),
    movementType: "autopilot"
);

// Log velocity changes
_logger.LogVelocityChange(
    shipId: "ship-001",
    previousVelocity: new GridVelocity(1, 0),
    newVelocity: new GridVelocity(0, 1),
    reason: "course_correction",
    fuelCost: 2
);
```

### Economic Audit Logging

```csharp
// Log economic transactions
_logger.LogEconomicTransaction(
    transactionId: "tx-001",
    transactionType: "commodity_purchase",
    location: "Duren Station",
    amount: 1500.75m,
    currency: "credits",
    agentId: "agent-001",
    details: new { commodity = "water", quantity = 100 }
);

// Log market price changes
_logger.LogMarketPriceChange(
    commodityId: "water",
    locationId: "duren_station",
    previousPrice: 10.00m,
    newPrice: 12.50m,
    changeReason: "supply_shortage",
    timestamp: DateTime.UtcNow
);
```

### Performance Metrics

```csharp
// Log service performance
_logger.LogServicePerformance(
    serviceName: "UniverseService",
    operation: "ProcessMovement",
    duration: TimeSpan.FromMilliseconds(150),
    success: true,
    throughput: 1000,
    memoryUsage: 52428800 // 50MB
);

// Log simulation tick performance
_logger.LogTickPerformance(
    tickNumber: 12345,
    processingTime: TimeSpan.FromMilliseconds(25),
    synchronizedServices: 5,
    timeScale: 2.0
);
```

### Agent and AI Logging

```csharp
// Log agent decisions with confidence
_logger.LogAgentDecision(
    agentId: "agent-001",
    decision: "buy_water",
    context: new { location = "Duren", price = 100.50m },
    confidence: 0.85
);

// Log convoy operations
_logger.LogConvoyOperation(
    convoyId: "convoy-001",
    operation: "delivery",
    route: "Duren -> Belt Station",
    duration: TimeSpan.FromHours(2.5),
    success: true,
    metrics: new { cargo_delivered = 500, fuel_efficiency = 0.85 }
);
```

### Health and Security

```csharp
// Log health metrics
_logger.LogHealthMetrics(
    serviceName: "EconomySimulationService",
    status: HealthStatus.Warning,
    metrics: new Dictionary<string, object>
    {
        { "cpu_usage", 75.5 },
        { "memory_usage", 0.8 },
        { "error_rate", 0.02 }
    }
);

// Log security events
_logger.LogSecurityEvent(
    eventType: "unauthorized_access",
    userId: "user-001",
    resource: "admin_panel",
    action: "view",
    authorized: false,
    reason: "insufficient_permissions"
);
```

### Testing and Monitoring

```csharp
// Log test scenarios
_logger.LogTestScenario(
    testSuite: "GridMovementTests",
    testName: "FuelEfficiencyTest",
    phase: "execution",
    success: true,
    data: new { expected_fuel = 10, actual_fuel = 10 },
    duration: TimeSpan.FromSeconds(1.2)
);

// Log monitoring events (for ConsoleMonitorService)
_logger.LogMonitoringEvent(
    eventType: "kafka_message_received",
    source: "ConsoleMonitorService",
    data: new { topic = "position-updates", message_count = 150 },
    severity: LogLevel.Debug
);
```

## Log File Organization

The enhanced logging system creates organized log files:

```
logs/
├── spacetrader-YYYYMMDD.log          # Main application logs
├── spacetrader-YYYYMMDD.json         # JSON format logs (if enabled)
├── audit/
│   └── audit-YYYYMMDD.log            # Economic and security audit trails
├── performance/
│   └── performance-YYYYMMDDHH.log    # Performance metrics (hourly)
├── tests/
│   └── spacetrader-test-YYYYMMDD.log # Test execution logs
├── monitoring/
│   └── monitoring-YYYYMMDDHH.log     # Real-time monitoring logs
└── highperf/
    └── spacetrader-YYYYMMDDHH.json   # High-performance async logs
```

## Configuration

### appsettings.json Example

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/spacetrader-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithProcessId"]
  }
}
```

## Integration Examples

### UniverseService Integration

```csharp
public class UniverseService
{
    private readonly ISpaceTraderLogger _logger;
    
    public async Task ProcessShipMovement(Ship ship, GridPosition destination)
    {
        var startTime = DateTime.UtcNow;
        var startPosition = ship.Position;
        
        try
        {
            var fuelConsumed = await MoveShip(ship, destination);
            var duration = DateTime.UtcNow - startTime;
            
            _logger.LogGridMovement(
                ship.Id, 
                startPosition, 
                destination, 
                fuelConsumed, 
                duration,
                ship.MovementType
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to move ship {ShipId}", ship.Id);
        }
    }
}
```

### EconomySimulationService Integration

```csharp
public class MarketService
{
    private readonly ISpaceTraderLogger _logger;
    
    public async Task ProcessTransaction(Transaction transaction)
    {
        _logger.LogEconomicTransaction(
            transaction.Id,
            transaction.Type,
            transaction.Location,
            transaction.Amount,
            transaction.Currency,
            transaction.AgentId,
            transaction.Details
        );
        
        // Update market prices and log changes
        var priceChange = await UpdateMarketPrices(transaction);
        if (priceChange != null)
        {
            _logger.LogMarketPriceChange(
                priceChange.CommodityId,
                priceChange.LocationId,
                priceChange.PreviousPrice,
                priceChange.NewPrice,
                priceChange.Reason,
                DateTime.UtcNow
            );
        }
    }
}
```

## Best Practices

### 1. Use Appropriate Log Levels
- **Debug**: Tick performance, detailed movement tracking
- **Information**: Agent decisions, successful operations
- **Warning**: Failed operations, security violations
- **Error**: Exceptions, critical failures

### 2. Include Context
Always provide relevant context in log messages:
```csharp
_logger.LogAgentDecision(agentId, decision, new { 
    location = currentLocation,
    availableFunds = agent.Credits,
    marketConditions = GetMarketSummary()
}, confidence);
```

### 3. Performance Considerations
- Use async logging for high-throughput scenarios
- Filter performance logs to separate files
- Consider log retention policies for large deployments

### 4. Security and Compliance
- Never log sensitive data (passwords, tokens)
- Use audit logging for compliance requirements
- Implement log rotation and retention policies

## Testing

Run the comprehensive test suite:

```bash
# Unit tests
dotnet test --filter Category=Unit

# Integration tests
dotnet test --filter Category=Integration

# All tests
dotnet test
```

## Version History

- **v2.0.0**: Phase 8 enhancement with structured logging, audit trails, and performance metrics
- **v1.0.0**: Initial release with basic logging functionality

## Dependencies

- .NET 10.0+
- Serilog 4.0+
- Microsoft.Extensions.Logging 9.0+
- Microsoft.Extensions.Configuration 9.0+

## License

Part of the SpaceTrader project. See main project license for details. 
