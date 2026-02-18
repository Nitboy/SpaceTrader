# Space Trader Service List

## Overview

The Space Trader system is composed of multiple microservices that work together to create a dynamic economic simulation game. Each service has specific responsibilities and communicates with others through Kafka messaging.

**Implementation Status Key:**
- ✅ **Complete**: Production-ready with full implementation
- 🔄 **In Progress**: Project structure complete, core features planned
- 📋 **Planned**: Future service, not yet implemented

## Service Definitions

### 1. UniverseService ✅ **COMPLETE**
**Purpose**: Grid-based movement simulation and spatial management of the game universe.

**🌟 Implemented Core Features**:
- **Grid-Based Movement**: Simplified coordinate system with fixed positions for major points
- **Vector Rally Mechanics**: Ships adjust velocity by ±1 per turn in X/Y directions  
- **Fuel Management**: Ship-type specific fuel costs for strategic movement planning
- **Strategic Route Planning**: Fuel-efficient path calculation with velocity management
- **Celestial Body Positioning**: Static coordinate system for all major universe locations
- **Real-time Position Updates**: Continuous position tracking with turn-based movement mechanics
- **Navigation Systems**: Grid-aware route planning and movement optimization
- **Time Coordination**: Integrated TimeCoordinationService for centralized tick management

**📊 Test Coverage**:
- Comprehensive xUnit test suite (15+ tests, 100% passing)
- Integration tests with grid movement scenarios
- Fuel efficiency validation tests
- Movement mechanics verification tests

**🔄 Current Implementation Status**:
- **Movement Engine**: ✅ Production-ready grid-based implementation
- **Data Loading**: ✅ JSON-based system and ship configuration loading
- **Kafka Integration**: ✅ Position updates published to `space-trader-position-updates`
- **Time Management**: ✅ Simulation tick coordination via `simulation-ticks`
- **Test Framework**: ✅ Complete test coverage with scenario validation

**📋 Service Infrastructure (In Progress)**:
- **REST API**: Universe queries, ship commands, navigation requests
- **PostgreSQL Integration**: Persistent universe state storage
- **Kafka Streaming**: Real-time position updates
- **Enhanced Kafka**: Full topic structure for universe events

**Persistence**:
- **Current**: JSON configuration files (system data, ship stats)
- **Planned**: PostgreSQL database for persistent universe state and ship tracking

**Kafka Topics**:
- **Produces**: 
  - `space-trader-position-updates` (ship and celestial body positions)
  - `simulation-ticks` (master clock with performance metrics)
  - `time-control-events` (pause/resume/scale changes)
- **Planned**:
  - Consumes: `ship-commands`, `navigation-requests`, `system-events`
  - Produces: `universe-updates`, `celestial-events`, `navigation-alerts`

**Service Communication**:
- **Current**: Kafka message publishing for position updates and time coordination
- **Planned**: REST API for universe queries, enhanced Kafka integration

### 2. ConsoleMonitorService ✅ **COMPLETE**
**Purpose**: Real-time console-based monitoring and debugging of SpaceTrader messages.

**🌟 Implemented Core Features**:
- **Rich Console Display**: Spectre.Console integration with color-coded message types
- **Message Type Parsing**: Intelligent parsing of position updates, ticks, market data, agent decisions
- **Real-time Statistics**: Live message counts, rates, and performance monitoring
- **Configurable Filtering**: Show/hide specific message types and topics via JSON configuration
- **Error Handling**: Graceful handling of malformed messages with fallback to generic display
- **Performance Monitoring**: High-throughput message processing (1000+ messages/second)

**📊 Test Coverage**:
- Comprehensive test suite with Unit, Integration, and Scenario tests
- Real Kafka integration tests with Testcontainers
- Complete gameplay scenario simulations (trading missions, combat, market crises)

**🔄 Alternative to Web Visualizer**:
- Lightweight console-based monitoring for development and debugging
- Minimal resource usage compared to web-based visualization
- Ideal for production monitoring and automated testing scenarios

**Responsibilities**:
- Real-time Kafka message consumption and display
- Message parsing and type-safe model conversion
- Statistics tracking and performance analysis
- Development and debugging support

**Kafka Topics**:
- **Consumes**:
  - `space-trader-position-updates` (ship positions and velocities)
  - `simulation-ticks` (master clock events with performance metrics)
  - `market-updates` (commodity price changes and supply/demand)
  - `agent-decisions` (AI decision processes with reasoning)
  - `time-control-events` (simulation speed changes and control)
  - All other SpaceTrader topics (with generic message handling)

**Service Communication**:
- Kafka consumer for all SpaceTrader message streams
- No message production (read-only monitoring)
- Health checks for Kafka connectivity

**Note**: The shared logging library is available at `SharedLibraries/SpaceTrader.Logging` for service-level logging integration.

### 3. TestOrchestrator ✅ **COMPLETE**
**Purpose**: Coordinates cross-service testing, system integration validation, and end-to-end scenario testing.

**🌟 Implemented Core Features**:
- **Cross-Service Integration Testing**: Validates interactions between all SpaceTrader services
- **Service Orchestration**: Manages startup order and dependency resolution for testing
- **End-to-End Scenarios**: Complete gameplay simulations from universe creation to agent interactions
- **Performance Testing**: System-wide load testing and benchmarking
- **Infrastructure Management**: Kafka, Redis, and database setup for testing environments
- **Test Data Management**: Consistent test data coordination across all test scenarios

**📊 Test Categories**:
- **CrossService**: Multi-service interaction validation
- **SystemIntegration**: Full system integration tests
- **Performance**: Load testing and benchmarking
- **Scenario**: End-to-end gameplay simulations

**✅ Complete Implementation**:
- **Service Lifecycle Management**: Automated startup/shutdown orchestration
- **Health Monitoring**: Service health checks and dependency validation
- **Scenario Framework**: Complex multi-service test scenario execution
- **Performance Metrics**: System-wide performance measurement and validation

**Service Dependencies**:
- Manages startup order: TickService → DataGeneratorService → UniverseService → EconomyService → AgentService → VisualizerService
- Health check validation for all managed services
- Infrastructure setup (Kafka, Redis, databases)

**Service Communication**:
- REST API calls to service health endpoints
- Kafka topic monitoring for integration validation
- Docker container management for infrastructure services

### 4. EconomySimulationService 🔄 **IN PROGRESS**
**Purpose**: Simulates the economic systems of the game world.

**📋 Planned Responsibilities**:
- Resource production simulation
- Storage management and inventory tracking
- Market price calculations and supply/demand modeling
- Trade route generation and optimization
- Convoy and hauler management

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with test framework
- **Core Services**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Database Layer**: 📋 Planned

**Persistence**:
- **Planned**: PostgreSQL database
  - Market prices and historical data
  - Storage levels and capacity tracking
  - Trade routes and economic flow data
  - Production statistics and trends

**Kafka Topics**:
- **Planned Consumes**:
  - `agent-trading-requests`
  - `storage-updates`
  - `production-updates`
- **Planned Produces**:
  - `market-updates`
  - `price-changes`
  - `storage-availability`
  - `convoy-schedule`
  - `trade-opportunities`

**Service Communication**:
- **Planned**: REST API for market queries and economic data
- **Planned**: Kafka for real-time economic updates and trade events

### 5. AgentBehaviorService 🔄 **IN PROGRESS**
**Purpose**: Manages NPC and player agent behavior, AI decision-making, and autonomous actions.

**📋 Planned Responsibilities**:
- Agent state management and decision trees
- Trading decisions and route optimization
- NPC behavior simulation and faction interactions
- Mission generation and contract creation
- Agent persistence and historical tracking

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with test framework
- **AI Decision Engine**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Behavior Models**: 📋 Planned

**Persistence**:
- **Planned**: PostgreSQL database
  - Agent states and decision history
  - Trading patterns and preferences
  - Faction standings and reputation
  - Mission completion tracking

**Kafka Topics**:
- **Planned Consumes**:
  - `market-updates`
  - `price-changes`
  - `trade-opportunities`
  - `universe-updates`
- **Planned Produces**:
  - `agent-trading-requests`
  - `agent-decisions`
  - `mission-offerings`
  - `agent-movements`

**Service Communication**:
- **Planned**: Kafka for real-time agent behavior and decision events
- **Planned**: REST API for agent queries and behavior configuration

### 6. VisualizerService 🔄 **IN PROGRESS**
**Purpose**: Provides web-based visualization of game state and economic data.

**📋 Planned Responsibilities**:
- Market visualization and economic dashboards
- Trade route visualization and flow analysis
- Resource flow visualization and supply chain tracking
- Economic data charts and historical trends
- Real-time universe map and ship positions

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with assets and test framework
- **Web Interface**: 📋 Planned (React-based)
- **Kafka Integration**: 📋 Planned
- **Visualization Engine**: 📋 Planned

**Persistence**:
- **Planned**: In-memory cache for visualization data
- **Planned**: Temporary storage for historical chart data

**Kafka Topics**:
- **Planned Consumes**:
  - `space-trader-position-updates`
  - `market-updates`
  - `price-changes`
  - `trade-opportunities`
  - `agent-decisions`
  - `universe-updates`
- **Planned Produces**:
  - `visualization-updates`
  - `ui-events`

**Service Communication**:
- **Planned**: WebSocket for real-time visualization updates
- **Planned**: REST API for visualization data and configuration
- **Planned**: Kafka for event-driven updates

### 7. DataGeneratorService 🔄 **IN PROGRESS**
**Purpose**: Generates and manages test and development data for the entire system.

**📋 Planned Responsibilities**:
- Test data generation and scenario creation
- Development data seeding for all services
- Data validation and consistency checking
- Scenario generation for integration testing
- Data cleanup and environment reset

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with test framework
- **Data Generation Engine**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Database Seeding**: 📋 Planned

**Persistence**:
- **Planned**: PostgreSQL database
  - Generated data templates and schemas
  - Test scenarios and configurations
  - Data validation rules and constraints

**Kafka Topics**:
- **Planned Consumes**:
  - `data-generation-requests`
  - `test-scenario-requests`
- **Planned Produces**:
  - `data-generation-complete`
  - `data-validation-results`
  - `test-data-ready`

**Service Communication**:
- **Planned**: REST API for data generation requests and status
- **Planned**: Kafka for generation status updates and completion events

### 8. SharedLibraries ✅ **COMPLETE**
**Purpose**: Common functionality and models shared across all SpaceTrader services.

**🌟 Implemented Components**:
- **SpaceTrader.Common**: Core shared models, utilities, and constants
- **SpaceTrader.Messaging**: Kafka integration, message serialization, and topic management
- **SpaceTrader.Logging**: Centralized logging infrastructure with structured logging
- **SpaceTrader.WorldData**: Universe data models, configuration loading, and game constants
- **SpaceTrader.TestHelpers**: Testing utilities, mocks, and integration test helpers

**✅ Complete Implementation**:
- **Full Test Coverage**: Comprehensive test suites for all components
- **Production Ready**: Currently used by all active services
- **Standardized APIs**: Consistent interfaces and patterns across the system
- **Documentation**: Complete API documentation and usage examples

**Dependencies**:
- Used by all services for common functionality
- Provides consistent messaging patterns and data models
- Centralizes configuration and logging approaches

## Communication Patterns

### Synchronous Communication
- REST APIs for CRUD operations and service queries
- WebSocket connections for real-time client notifications (planned)

### Asynchronous Communication
- **Kafka**: Primary inter-service communication mechanism
  - Event-driven updates and real-time messaging
  - Message queues for background task coordination
  - Event sourcing for state change tracking

### Current Data Flow
1. **UniverseService** publishes position updates and simulation ticks
2. **ConsoleMonitorService** consumes and displays all messages for monitoring
3. **TestOrchestrator** coordinates integration testing scenarios
4. Services use **SharedLibraries** for consistent messaging and logging
5. All inter-service communication flows through Kafka topics

### Planned Data Flow
1. Services publish domain events to appropriate Kafka topics
2. Subscribing services process events asynchronously for loose coupling
3. Real-time updates stream through Kafka with minimal latency
4. State changes persist to PostgreSQL databases per service
5. Queries use REST APIs for direct data access when needed

## Deployment Considerations

### Scaling
- Horizontal scaling design for all services
- Stateless architecture where possible for easy scaling
- Database sharding strategies for high-volume services
- Caching layers for frequently accessed data

### Monitoring
- **Centralized Logging**: SpaceTrader.Logging for all services
- **Real-time Monitoring**: ConsoleMonitorService for development
- **Performance Metrics**: Built into TestOrchestrator for benchmarking
- **Health Checks**: Integrated health endpoints for all services
- **Alert System**: Planned integration with monitoring tools

### Security
- Service-to-service authentication (planned)
- API authentication and authorization (planned)
- Data encryption for sensitive information (planned)
- Audit logging for compliance and debugging (planned) 