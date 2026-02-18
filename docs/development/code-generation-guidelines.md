# Code Generation Guidelines for SpaceTrader

This document contains guidelines for generating clean, production-ready C# code for the SpaceTrader distributed simulation game.

After each change build. If Build fails, fix and rebuild. 
Then Run tests. If tests fails. fix and rebuild and retest.
Be persistent.
Finally write a short report of changes made and suggested next steps.

## Architecture Overview

The architecture is based on microservices communicating via Kafka.

## Code Quality & Structure

### Requirements
- Use C# 13+ syntax and idioms
- Use .NET 10+ (unless otherwise specified)
- Organize code by domain feature, not just technical role (e.g., group Agent, Universe, Tick, etc.)
- Apply SOLID principles
- All Kafka messages should be defined as immutable records
- Logic should be pure and testable, separated from transport/infrastructure concerns
- Inject all dependencies (e.g., IRandomSource, ITimeProvider, IUniverseSnapshot)
- Follow naming conventions and file layout that aligns with clean architecture
- Do not hard code data in code, always put it into json files
- YAGNI
- KISS
- DRY

## Service Structure & Organization

### Folder Structure
Each service follows this consistent structure:

```
src/
├── ServiceNameService/                    # Main service directory
│   ├── ServiceNameService/               # Core service implementation
│   │   ├── Controllers/                  # REST API controllers
│   │   ├── Services/                     # Business logic services
│   │   ├── Models/                       # Domain models and DTOs
│   │   ├── Infrastructure/               # Kafka, DB, external integrations
│   │   ├── Configuration/               # Service configuration classes
│   │   ├── Program.cs                   # Service entry point
│   │   └── ServiceNameService.csproj    # Project file
│   │
│   ├── ServiceNameService.Tests/        # Service-specific tests
│   │   ├── Unit/                        # Unit tests by domain
│   │   │   ├── Services/               # Test business logic
│   │   │   ├── Models/                 # Test domain models
│   │   │   └── Controllers/            # Test API controllers
│   │   ├── Integration/                 # Integration tests
│   │   │   ├── Kafka/                  # Message flow tests
│   │   │   ├── Database/               # Data persistence tests
│   │   │   └── Api/                    # End-to-end API tests
│   │   ├── Scenario/                    # Scenario simulation tests
│   │   │   ├── GameplayScenarios/      # Real gameplay sequences
│   │   │   └── BusinessWorkflows/      # Complete business processes
│   │   └── ServiceNameService.Tests.csproj
│   │
│   └── README.md                        # Service documentation
│
├── TestOrchestrator/                     # Cross-service testing
│   ├── TestOrchestrator/                # Main orchestrator
│   │   ├── Scenarios/                   # Multi-service scenarios
│   │   ├── Infrastructure/              # Test infrastructure setup
│   │   ├── Fixtures/                    # Shared test data and fixtures
│   │   └── TestOrchestrator.csproj
│   │
│   └── TestOrchestrator.Tests/          # Orchestrator tests
│       ├── CrossService/                # Tests spanning multiple services
│       ├── SystemIntegration/           # Full system integration tests
│       └── PerformanceTests/            # Load and performance tests
│
└── SharedLibraries/                      # Shared components
    ├── SpaceTrader.Common/              # Common models and utilities
    ├── SpaceTrader.Messaging/           # Kafka message definitions
    └── SpaceTrader.TestHelpers/         # Shared test utilities
```

### Naming Conventions
- **Services**: `{DomainName}Service` (e.g., `UniverseService`, `EconomySimulationService`)
- **Test Projects**: `{ServiceName}.Tests` 
- **Shared Libraries**: `SpaceTrader.{ComponentName}`
- **Test Categories**: `Unit`, `Integration`, `Scenario`, `CrossService`, `Performance`

### Test Organization
- **Unit Tests**: Fast, isolated, no external dependencies
- **Integration Tests**: Single service with real dependencies (Kafka, DB)
- **Scenario Tests**: Single service simulating real gameplay sequences
- **CrossService Tests**: Multiple services working together (TestOrchestrator)
- **Performance Tests**: Load testing and benchmarks (TestOrchestrator)

### TestOrchestrator Responsibilities
- **Service Coordination**: Start/stop services in correct order
- **Infrastructure Setup**: Kafka, databases, shared resources
- **Cross-Service Scenarios**: End-to-end gameplay simulations
- **Integration Validation**: Verify service interactions
- **Performance Testing**: System-wide load and stress testing
- **Environment Management**: Test isolation and cleanup

## Testing Requirements

### Test Framework
Use xUnit for all testing.

For every feature or service, include:

#### Unit Tests
- Test core logic (e.g., decision-making, validation, route-finding)
- Use fake inputs and assertions on return values
- Do not require Kafka or external state

#### Integration Tests
- Simulate the flow of Kafka messages through the service
- Use Kafka test harness or in-memory test doubles
- Assert that expected messages were published/subscribed correctly

#### Scenario Simulation Tests
- Simulate real gameplay-like sequences (e.g., "Trader travels to Mars and sells Water")
- Use small universe snapshots and a sequence of ticks/events
- Log or assert agent state transitions and actions taken
- Can be run locally as part of CI

## Build + Test Instructions

### Build all services
```bash
dotnet build
```

### Service-level testing
```bash
dotnet test --filter Category=Unit
dotnet test --filter Category=Integration  
dotnet test --filter Category=Scenario
```

### Cross-service testing (TestOrchestrator) (do not run unless explicitly specified.)
```bash
dotnet test TestOrchestrator --filter Category=CrossService
dotnet test TestOrchestrator --filter Category=Performance
```

### Run all tests
```bash
dotnet test
```

Use `[Trait("Category", "...")]` attributes to label tests accordingly.
Test categories: Unit, Integration, Scenario, CrossService, Performance

If test fails, fix and rebuild and retest. Be persistent.

## Documentation Requirements

### README.md
1. Review the readme of the service changed
2. Update the doc to match the changes

### CHANGELOG.md
1. Create or update a changelog.md file for the service
2. Append details of the changes 
