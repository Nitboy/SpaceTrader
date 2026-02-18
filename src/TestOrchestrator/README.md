# Space Trader Test Orchestrator

The TestOrchestrator coordinates cross-service testing, system integration validation, and end-to-end scenario testing for the entire Space Trader distributed system. It manages service startup, data flow validation, and complex multi-service gameplay scenarios.

## Features

- **Cross-Service Integration Testing**: Validates interactions between all SpaceTrader services
- **Service Orchestration**: Manages startup order and dependency resolution
- **End-to-End Scenarios**: Complete gameplay simulations from universe creation to agent interactions
- **Performance Testing**: System-wide load testing and benchmarking
- **Infrastructure Management**: Kafka, Redis, and database setup for testing
- **Test Data Management**: Consistent test data across all scenarios

## Prerequisites

- .NET 10.0 SDK
- Docker (for infrastructure services)
- Kafka, Redis, and test databases
- All SpaceTrader services built and available

## Configuration

Test orchestration settings:
- Service startup timeouts and health check intervals
- Test data sets and scenario configurations
- Infrastructure connection strings
- Performance test parameters and thresholds

## Usage

### Command Line Interface

```bash
# Run all cross-service integration tests
dotnet test --filter Category=CrossService

# Run specific scenario tests
dotnet test --filter Category=Scenario

# Run performance tests
dotnet test --filter Category=Performance

# Run complete system validation
dotnet run -- --scenario complete-system-test --services all
```

### Test Categories

The orchestrator manages several test categories:

- **CrossService**: Multi-service interaction validation
- **SystemIntegration**: Full system integration tests
- **Performance**: Load testing and benchmarking
- **Scenario**: End-to-end gameplay simulations

## Architecture

### Services

- **ServiceOrchestrationService**: Manages service lifecycle and dependencies
- **TestScenarioService**: Executes complex multi-service scenarios
- **PerformanceTestService**: Load testing and performance validation
- **InfrastructureService**: Test environment setup and teardown
- **DataValidationService**: Cross-service data consistency verification

### Models

- **TestScenario**: Multi-step test scenario definition
- **ServiceDependency**: Service startup order and health requirements
- **PerformanceMetrics**: System-wide performance measurements
- **TestEnvironment**: Infrastructure configuration for testing
- **ScenarioResult**: Test execution results and validation data

### Dependencies

- **Docker.DotNet**: Container management for infrastructure
- **Confluent.Kafka**: Message flow validation
- **xUnit**: Test framework and assertions
- **All SpaceTrader Services**: Services under test

## Test Scenarios

### Complete System Scenario

```csharp
[Fact]
[Trait("Category", "CrossService")]
public async Task CompleteSystemScenario_ShouldExecuteFullGameplayLoop()
{
    // 1. Start infrastructure services
    await _orchestrator.StartInfrastructureAsync();
    
    // 2. Start SpaceTrader services in dependency order
    await _orchestrator.StartServicesAsync([
        "TickService",
        "DataGeneratorService", 
        "UniverseService",
        "EconomySimulationService",
        "AgentBehaviorService",
        "VisualizerService"
    ]);
    
    // 3. Generate initial universe
    await _orchestrator.TriggerUniverseGenerationAsync();
    
    // 4. Validate universe state propagation
    await _orchestrator.ValidateUniverseStateConsistencyAsync();
    
    // 5. Execute agent behaviors
    await _orchestrator.RunSimulationTicksAsync(100);
    
    // 6. Validate economic interactions
    await _orchestrator.ValidateEconomicFlowsAsync();
    
    // 7. Verify visualization updates
    await _orchestrator.ValidateVisualizationDataAsync();
    
    // 8. Cleanup
    await _orchestrator.StopAllServicesAsync();
}
```

### Trade Route Scenario

```csharp
[Fact]
[Trait("Category", "Scenario")]
public async Task TradeRouteScenario_ShouldCompleteCargoRun()
{
    // Setup: Agent at Varae with cargo space
    var agent = await _testData.CreateTestAgentAsync("test-trader", "Varae");
    
    // Action: Execute trade mission Varae -> Orbus
    var mission = new TradeMission
    {
        AgentId = agent.Id,
        Origin = "varae-central-market",
        Destination = "orbus-landing-fields",
        Cargo = "manufactured_goods",
        Quantity = 500
    };
    
    await _orchestrator.ExecuteTradeMissionAsync(mission);
    
    // Validation: Verify all service interactions
    await _orchestrator.ValidateAgentDecisionAsync(agent.Id, "trade_mission");
    await _orchestrator.ValidateUniverseMovementAsync(agent.Id);
    await _orchestrator.ValidateEconomicTransactionAsync(mission);
    await _orchestrator.ValidateVisualizationUpdateAsync(agent.Id);
}
```

## Service Orchestration

### Startup Sequence

```csharp
public class ServiceStartupOrchestrator
{
    private readonly Dictionary<string, ServiceDependency> _dependencies = new()
    {
        ["TickService"] = new ServiceDependency { Dependencies = [], StartupTimeout = TimeSpan.FromSeconds(30) },
        ["DataGeneratorService"] = new ServiceDependency { Dependencies = ["TickService"], StartupTimeout = TimeSpan.FromSeconds(45) },
        ["UniverseService"] = new ServiceDependency { Dependencies = ["DataGeneratorService"], StartupTimeout = TimeSpan.FromSeconds(30) },
        ["EconomySimulationService"] = new ServiceDependency { Dependencies = ["UniverseService"], StartupTimeout = TimeSpan.FromSeconds(30) },
        ["AgentBehaviorService"] = new ServiceDependency { Dependencies = ["EconomySimulationService"], StartupTimeout = TimeSpan.FromSeconds(30) },
        ["VisualizerService"] = new ServiceDependency { Dependencies = ["UniverseService"], StartupTimeout = TimeSpan.FromSeconds(20) }
    };
    
    public async Task StartServicesInOrderAsync()
    {
        var startupOrder = TopologicalSort(_dependencies);
        
        foreach (var serviceName in startupOrder)
        {
            await StartServiceAsync(serviceName);
            await WaitForServiceHealthyAsync(serviceName);
        }
    }
}
```

### Health Monitoring

```csharp
public class ServiceHealthMonitor
{
    public async Task<bool> IsServiceHealthyAsync(string serviceName)
    {
        try
        {
            var healthEndpoint = $"http://localhost:{GetServicePort(serviceName)}/health";
            var response = await _httpClient.GetAsync(healthEndpoint);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
    
    public async Task WaitForServiceHealthyAsync(string serviceName, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow.Add(timeout);
        
        while (DateTime.UtcNow < deadline)
        {
            if (await IsServiceHealthyAsync(serviceName))
                return;
                
            await Task.Delay(TimeSpan.FromSeconds(1));
        }
        
        throw new TimeoutException($"Service {serviceName} did not become healthy within {timeout}");
    }
}
```

## Performance Testing

### Load Testing

```csharp
[Fact]
[Trait("Category", "Performance")]
public async Task LoadTest_ShouldHandleHighAgentActivity()
{
    // Setup: 100 agents with various behaviors
    var agents = await _testData.CreateTestAgentsAsync(100);
    
    // Load: Simulate high activity for 10 minutes
    var loadTest = new LoadTestScenario
    {
        Duration = TimeSpan.FromMinutes(10),
        AgentActions = new[]
        {
            new AgentAction { Type = "trade_mission", Frequency = TimeSpan.FromSeconds(30) },
            new AgentAction { Type = "mining_operation", Frequency = TimeSpan.FromMinutes(2) },
            new AgentAction { Type = "exploration", Frequency = TimeSpan.FromMinutes(5) }
        }
    };
    
    var results = await _performanceTest.ExecuteLoadTestAsync(loadTest);
    
    // Validation: Performance thresholds
    Assert.True(results.AverageResponseTime < TimeSpan.FromMilliseconds(500));
    Assert.True(results.ErrorRate < 0.01); // Less than 1% errors
    Assert.True(results.ThroughputPerSecond > 100); // Minimum throughput
}
```

### Stress Testing

```csharp
[Fact]
[Trait("Category", "Performance")]
public async Task StressTest_ShouldMaintainStabilityUnderLoad()
{
    // Gradually increase load until system limits
    var stressTest = new StressTestScenario
    {
        InitialLoad = 10,
        MaxLoad = 1000,
        LoadIncrement = 50,
        IncrementInterval = TimeSpan.FromMinutes(2),
        StabilityThreshold = TimeSpan.FromSeconds(1)
    };
    
    var results = await _performanceTest.ExecuteStressTestAsync(stressTest);
    
    // Find breaking point and validate graceful degradation
    Assert.True(results.MaxStableLoad >= 500); // Minimum capacity requirement
    Assert.True(results.GracefulDegradation); // No catastrophic failures
}
```

## Data Validation

### Cross-Service Consistency

```csharp
public class CrossServiceDataValidator
{
    public async Task ValidateUniverseStateConsistencyAsync()
    {
        // Get universe state from multiple services
        var universeServiceState = await _universeService.GetUniverseStateAsync();
        var visualizerState = await _visualizerService.GetDisplayedEntitiesAsync();
        var economyState = await _economyService.GetEconomicEntitiesAsync();
        
        // Validate consistency
        foreach (var agent in universeServiceState.Agents)
        {
            // Agent should be visible in visualizer
            Assert.Contains(visualizerState.Entities, e => e.Id == agent.Id);
            
            // Agent should have economic profile
            Assert.Contains(economyState.EconomicActors, a => a.AgentId == agent.Id);
        }
    }
    
    public async Task ValidateMessageFlowAsync()
    {
        // Monitor Kafka topics for message consistency
        var messageValidator = new KafkaMessageValidator();
        
        // Trigger agent action
        await _agentService.ExecuteAgentActionAsync("test-agent", "trade_mission");
        
        // Validate message propagation
        await messageValidator.ExpectMessageAsync("agent-decisions", TimeSpan.FromSeconds(5));
        await messageValidator.ExpectMessageAsync("universe-updates", TimeSpan.FromSeconds(10));
        await messageValidator.ExpectMessageAsync("economic-transactions", TimeSpan.FromSeconds(15));
    }
}
```

## Development

### Building

```bash
dotnet build
```

### Running Tests

```bash
# All orchestrator tests
dotnet test

# Cross-service integration tests
dotnet test --filter Category=CrossService

# System integration tests
dotnet test --filter Category=SystemIntegration

# Performance tests
dotnet test --filter Category=Performance

# Specific scenario
dotnet test --filter "FullName~TradeRouteScenario"
```

### Project Structure

```
TestOrchestrator/
├── TestOrchestrator/               # Main orchestrator
│   ├── Scenarios/                  # Multi-service scenarios
│   │   ├── CompleteSystemScenario.cs
│   │   ├── TradeRouteScenario.cs
│   │   └── EconomicSimulationScenario.cs
│   ├── Infrastructure/             # Test infrastructure setup
│   │   ├── ServiceOrchestrator.cs
│   │   ├── KafkaTestHarness.cs
│   │   └── DatabaseTestSetup.cs
│   ├── Fixtures/                   # Shared test data and fixtures
│   │   ├── TestDataGenerator.cs
│   │   └── ServiceFixtures.cs
│   └── TestOrchestrator.csproj
└── TestOrchestrator.Tests/        # Orchestrator tests
    ├── CrossService/               # Tests spanning multiple services
    ├── SystemIntegration/          # Full system integration tests
    └── PerformanceTests/           # Load and performance tests
```

## Infrastructure Management

### Docker Compose for Testing

```yaml
version: '3.8'
services:
  kafka-test:
    image: confluentinc/cp-kafka:latest
    environment:
      KAFKA_ZOOKEEPER_CONNECT: zookeeper-test:2181
      KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://localhost:9092
    ports:
      - "9092:9092"
      
  redis-test:
    image: redis:alpine
    ports:
      - "6379:6379"
      
  postgres-test:
    image: postgres:13
    environment:
      POSTGRES_DB: spacetrader_test
      POSTGRES_USER: test
      POSTGRES_PASSWORD: test
    ports:
      - "5432:5432"
```

### Environment Setup

```csharp
public class TestEnvironmentManager
{
    public async Task SetupTestEnvironmentAsync()
    {
        // Start infrastructure containers
        await _dockerService.StartContainerAsync("kafka-test");
        await _dockerService.StartContainerAsync("redis-test");
        await _dockerService.StartContainerAsync("postgres-test");
        
        // Wait for services to be ready
        await WaitForKafkaReadyAsync();
        await WaitForRedisReadyAsync();
        await WaitForPostgresReadyAsync();
        
        // Initialize test data
        await _testDataService.InitializeTestDatabaseAsync();
        await _testDataService.CreateKafkaTopicsAsync();
    }
}
```

## CodeAIBehavior Compliance

This orchestrator follows all CodeAIBehavior guidelines:
- ✅ Clean architecture with test-focused design
- ✅ Dependency injection for all test services
- ✅ Comprehensive test coverage across all categories
- ✅ Configuration-driven test scenarios
- ✅ Async/await patterns for all operations
- ✅ Cross-service integration validation
- ✅ Performance testing and monitoring capabilities 
