# SpaceTrader System Overview

## Game Concept

SpaceTrader is a space-based economic simulation game where players navigate a dynamic universe centered around resource extraction, trading, manufacturing, and factional politics. Set in the Duren system frontier, players can engage in various activities including mining, trading, hauling, bounty hunting, or faction allegiance while responding to a living economy that reacts to player and NPC actions.

## Core Game Systems

### 1. Economic System
- **Resource Generation**: Various planets, asteroids, and stations produce different materials
- **Dynamic Markets**: Prices fluctuate based on supply, demand, and economic events
- **Economic Flows**: Direct agent ship operations moving resources between nodes
- **Storage Mechanics**: Production sites have limited storage capacity, requiring hauler transport
- **Corporate Influence**: Megacorporations control various economic nodes and influence markets

### 2. Faction System
- **Power Groups**: Various factions including The Duren Authority, four megacorporations, and four guilds
- **Reputation Mechanics**: Player standing with each faction affects available missions and privileges
- **Territory Control**: Factions exert influence over specific areas of the system
- **Fleet Operations**: Each faction operates ship fleets that carry out economic and military activities

### 3. Ship System
- **Ship Types**: Various specialized vessels for different roles (hauling, mining, combat, etc.)
- **Customization**: Upgradable components and systems for each ship
- **Storage and Cargo**: Each ship has limited cargo capacity and specialized storage
- **Grid-based Movement**: Ships move on fixed coordinate grid using vector rally mechanics
- **Fuel Management**: Strategic fuel consumption varies by ship type and maneuver

### 4. Agent Behavior System
- **NPC Decision Making**: AI-controlled ships and factions make economic and strategic decisions
- **Missions and Contracts**: Generated based on economic needs and faction interests
- **Dynamic Events**: Random and scripted events that affect the game world

## Microservice Architecture

The game is built using a microservice architecture where each major system is handled by a dedicated service that communicates with others through Kafka messaging.

```
┌─────────────────────┐     ┌─────────────────────┐     ┌─────────────────────┐
│                     │     │                     │     │                     │
│  UniverseService    │◄───►│ EconomySimulation   │◄───►│ AgentBehavior       │
│    ✅ Complete      │     │    Service          │     │     Service         │
│                     │     │   🔄 In Progress    │     │   🔄 In Progress    │
└─────────────────────┘     └─────────────────────┘     └─────────────────────┘
          ▲                           ▲                           ▲
          │                           │                           │
          ▼                           ▼                           ▼
┌─────────────────────┐     ┌─────────────────────┐     ┌─────────────────────┐
│                     │     │                     │     │                     │
│ VisualizerService   │◄───►│ ConsoleMonitor      │◄───►│ DataGenerator       │
│   🔄 In Progress    │     │    Service          │     │    Service          │
│                     │     │   ✅ Complete       │     │   🔄 In Progress    │
└─────────────────────┘     └─────────────────────┘     └─────────────────────┘
          ▲                           ▲                           
          │                           │                           
          ▼                           ▼                           
┌─────────────────────┐     ┌─────────────────────┐              
│                     │     │                     │              
│ TestOrchestrator    │◄───►│ SharedLibraries     │              
│   ✅ Complete       │     │   ✅ Complete       │              
│                     │     │                     │              
└─────────────────────┘     └─────────────────────┘              
```

### 1. UniverseService ✅ **COMPLETE**
**Responsibility**: Maintains the spatial state and movement simulation of the game universe

**🌟 Implemented - Grid Movement System**:
- **Static Coordinate System**: Fixed X,Y grid positions for all major points of interest
- **Vector Rally Movement**: Ships adjust velocity by ±1 per turn in X and/or Y directions
- **Fuel Management**: Ship-type specific fuel costs for thrust maneuvers
- **Strategic Navigation**: Route planning with fuel efficiency considerations
- **Duren's Belt Dynamics**: Special ring region with variable positions within boundaries
- **Real-time Tracking**: Continuous position updates with turn-based movement mechanics
- **Time Coordination**: Integrated TimeCoordinationService for centralized tick management

**✅ Implemented Infrastructure**:
- **REST API**: Service endpoints for universe queries and ship commands
- **Persistence Layer**: JSON-based configuration loading for system and ship data
- **Kafka Integration**: Publishing `space-trader-position-updates` and `simulation-ticks`
- **Test Coverage**: Comprehensive xUnit test suite (15+ tests, 100% passing)

**📋 Planned Enhancements**:
- **PostgreSQL Integration**: Persistent universe state storage
- **Random Events**: Equipment failures, navigation hazards, and system anomalies
- **Resource Node Management**: Mining operations and resource extraction sites

**Current Kafka Integration**:
- Publishes: `space-trader-position-updates`, `simulation-ticks`, `time-control-events`
- Planned: `universe-updates`, `movement-events`, `navigation-alerts`

### 2. EconomySimulationService 🔄 **IN PROGRESS**
**Responsibility**: Simulates the economic systems of the game world

**📋 Planned Features**:
- **Resource Production**: Simulates resource generation at production sites
- **Storage Management**: Tracks inventory levels at all economic nodes
- **Market Dynamics**: Calculates prices based on supply and demand
- **Production Chains**: Manages transformation of resources into products
- **Agent Fleet Operations**: Models economic flow through agent ship movements between nodes
- **Hauler Request System**: Generates transport needs when storage thresholds are reached

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with test framework
- **Core Services**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Database Layer**: 📋 Planned

**Key Interfaces**:
- Publishes: market prices, storage levels, hauler requests, economic events
- Consumes: trade actions, production changes, hauler assignments

### 3. AgentBehaviorService 🔄 **IN PROGRESS**
**Responsibility**: Controls AI behavior for NPCs and factions

**📋 Planned Features**:
- **Decision Making**: Determines actions for NPC ships and factions
- **Route Planning**: Selects optimal routes for NPC haulers and traders
- **Corporate Strategy**: Implements different economic strategies for each corporation
- **Guild Behavior**: Models guild-specific activities and responses
- **Mission Generation**: Creates missions and contracts based on economic needs
- **Conflict Resolution**: Handles NPC interactions and conflicts

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with test framework
- **AI Decision Engine**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Behavior Models**: 📋 Planned

**Key Interfaces**:
- Publishes: agent decisions, mission offerings, hauler assignments
- Consumes: economic data, faction relations, universe events

### 4. VisualizerService 🔄 **IN PROGRESS**
**Responsibility**: Handles the visual representation of the game world

**📋 Planned Features**:
- **UI Components**: Manages game interface elements
- **Map Rendering**: Displays the universe map with relevant information
- **Economic Visualizations**: Shows market data, trade flows, and resource information
- **Ship Displays**: Renders ships and their movements
- **Event Notifications**: Visualizes game events and alerts

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with assets and test framework
- **Web Interface**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Visualization Engine**: 📋 Planned

**Key Interfaces**:
- Publishes: UI updates, visual events
- Consumes: game state data from all other services

### 5. ConsoleMonitorService ✅ **COMPLETE**
**Responsibility**: Real-time console-based monitoring and debugging of SpaceTrader messages

**🌟 Implemented Features**:
- **Rich Console Display**: Spectre.Console integration with color-coded message types
- **Message Type Parsing**: Intelligent parsing of position updates, ticks, market data, agent decisions
- **Real-time Statistics**: Live message counts, rates, and performance monitoring
- **Configurable Filtering**: Show/hide specific message types and topics via JSON configuration
- **Error Handling**: Graceful handling of malformed messages with fallback to generic display
- **Performance Monitoring**: High-throughput message processing (1000+ messages/second)

**✅ Complete Implementation**:
- **Kafka Consumer**: Real-time consumption of all SpaceTrader topics
- **Test Coverage**: Comprehensive test suite with Unit, Integration, and Scenario tests
- **Production Ready**: Lightweight alternative to web-based visualization

**Key Interfaces**:
- Consumes: All SpaceTrader Kafka topics (read-only monitoring)
- No message production - monitoring only

### 6. DataGeneratorService 🔄 **IN PROGRESS**
**Responsibility**: Generates and manages test and development data

**📋 Planned Features**:
- **Test Data Generation**: Creates consistent test scenarios and data sets
- **Development Data Seeding**: Populates services with initial game state
- **Data Validation**: Ensures data consistency across services
- **Scenario Generation**: Creates complex test scenarios for integration testing

**🔄 Implementation Status**:
- **Project Structure**: ✅ Complete with test framework
- **Data Generation Engine**: 📋 Planned
- **Kafka Integration**: 📋 Planned
- **Database Seeding**: 📋 Planned

**Key Interfaces**:
- Publishes: data generation events, validation results
- Consumes: data generation requests

### 7. TestOrchestrator ✅ **COMPLETE**
**Responsibility**: Coordinates cross-service testing, system integration validation, and end-to-end scenario testing

**🌟 Implemented Features**:
- **Cross-Service Integration Testing**: Validates interactions between all SpaceTrader services
- **Service Orchestration**: Manages startup order and dependency resolution for testing
- **End-to-End Scenarios**: Complete gameplay simulations from universe creation to agent interactions
- **Performance Testing**: System-wide load testing and benchmarking
- **Infrastructure Management**: Kafka, Redis, and database setup for testing environments
- **Test Data Management**: Consistent test data coordination across all test scenarios

**✅ Complete Implementation**:
- **Service Lifecycle Management**: Automated startup/shutdown orchestration
- **Health Monitoring**: Service health checks and dependency validation
- **Scenario Framework**: Complex multi-service test scenario execution
- **Performance Metrics**: System-wide performance measurement and validation

**Test Categories**:
- **CrossService**: Multi-service interaction validation
- **SystemIntegration**: Full system integration tests
- **Performance**: Load testing and benchmarking
- **Scenario**: End-to-end gameplay simulations

### 8. SharedLibraries ✅ **COMPLETE**
**Responsibility**: Common functionality and models shared across all services

**🌟 Implemented Components**:
- **SpaceTrader.Common**: Core shared models and utilities
- **SpaceTrader.Messaging**: Kafka integration and message handling
- **SpaceTrader.Logging**: Centralized logging infrastructure
- **SpaceTrader.WorldData**: Universe data models and configuration
- **SpaceTrader.TestHelpers**: Testing utilities and mocks

**✅ Complete Implementation**:
- **Full Test Coverage**: Comprehensive test suites for all components
- **Production Ready**: Used by all active services
- **Standardized APIs**: Consistent interfaces across the system

## Inter-Service Communication

### Kafka Topics

#### ✅ Currently Implemented
1. **space-trader-position-updates**
   - Real-time ship and celestial body positions
   - Velocity and movement data
   - Published by: UniverseService
   - Consumed by: ConsoleMonitorService, other services

2. **simulation-ticks**
   - Master clock synchronization
   - Time progression events with performance metrics
   - Published by: UniverseService (TimeCoordinationService)
   - Consumed by: All services requiring time synchronization

3. **time-control-events**
   - Simulation pause/resume/speed control
   - Debugging and testing time manipulation
   - Published by: UniverseService
   - Consumed by: All services

#### 📋 Planned Topics
4. **universe-updates**
   - Coordinate state changes in the universe
   - Navigation events and alerts
   - Ship command processing results

5. **economic-updates**
   - Market prices and trends
   - Resource production rates
   - Storage levels and capacities

6. **hauler-logistics**
   - Hauler requests from production sites
   - Transport assignments
   - Cargo loading/unloading events

7. **agent-decisions**
   - NPC ship actions and reasoning
   - AI decision processes
   - Mission generation and assignments

8. **market-updates**
   - Real-time commodity price changes
   - Supply and demand fluctuations
   - Economic event notifications

9. **data-generation-events**
   - Test data creation notifications
   - Development seeding completion
   - Validation results and reports

## Current System Flow (Development/Testing)

### Real-time Monitoring Flow
1. **UniverseService** generates and publishes position updates and simulation ticks
2. **ConsoleMonitorService** consumes and displays all system messages in real-time
3. **TestOrchestrator** coordinates multi-service integration testing scenarios
4. Services communicate through Kafka messaging with centralized logging

### Planned Player Experience Flow
1. Player connects to game through **VisualizerService** web interface
2. Player issues commands (e.g., trade, travel, mine):
   - **UniverseService** handles movement using vector rally system with fuel costs
   - **EconomySimulationService** updates economic state and market conditions
   - **AgentBehaviorService** generates NPC reactions and mission opportunities
3. Results are communicated back through Kafka messaging
4. **VisualizerService** updates the display to show outcomes
5. **ConsoleMonitorService** provides real-time system monitoring

## Movement System Notes

- Ships move on a static X,Y coordinate grid with fixed positions for all major points
- Movement uses "vector rally" mechanics: adjust velocity ±1 per turn in X/Y directions
- Fuel costs vary by ship type (Fighter: 1-2 fuel, Heavy: 4-6 fuel per maneuver)
- Strategic fuel management is essential for long-distance travel
- Duren's Belt is the only dynamic region with variable positions within ring boundaries

## Implementation Technologies

- **Backend Services**: C# .NET microservices
- **Message Broker**: Apache Kafka
- **Data Storage**: SQL and NoSQL databases depending on service needs
- **Frontend**: Web-based dashboard with React
- **Deployment**: Docker containerization for each service
- **Documentation**: Markdown files in repository

## Deployment Architecture

```
┌───────────────────────────────────────────────────────────┐
│                                                           │
│                  Kubernetes Cluster                       │
│                                                           │
│   ┌─────────┐   ┌─────────┐   ┌─────────┐   ┌─────────┐   │
│   │Universe │   │ Economy │   │  Agent  │   │Visualizer│   │
│   │ Service │   │ Service │   │ Service │   │ Service │   │
│   └─────────┘   └─────────┘   └─────────┘   └─────────┘   │
│                                                           │
│   ┌─────────┐   ┌─────────┐   ┌─────────┐   ┌─────────┐   │
│   │ Player  │   │ Faction │   │  Kafka  │   │ Database│   │
│   │ Service │   │ Service │   │  Broker │   │ Cluster │   │
│   └─────────┘   └─────────┘   └─────────┘   └─────────┘   │
│                                                           │
└───────────────────────────────────────────────────────────┘
```

## Game Loop Overview

1. **Economic Cycle** (EconomySimulationService):
   - Production sites generate resources
   - Storage fills up and triggers hauler requests
   - Markets update prices based on supply/demand
   - Consumption sites use resources

2. **Transport Cycle** (AgentBehaviorService + UniverseService):
   - Hauler requests are prioritized by the economy simulation
   - Available ships are assigned to routes with optimal fuel efficiency
   - Ships move through grid coordinates using vector rally movement system
   - Fuel costs vary by ship type and maneuver complexity affecting route planning
   - Loading/unloading occurs at fixed coordinate destinations

3. **Agent Cycle** (AgentBehaviorService):
   - NPCs make economic decisions
   - Factions implement strategies
   - Missions and contracts are generated
   - Events occur based on world state

4. **Player Cycle** (PlayerService):
   - Player commands are processed
   - Player state is updated
   - Reputation changes are calculated
   - Mission progress is tracked

## Development Roadmap

### ✅ **Phase 1 - Foundation (Complete)**
- **UniverseService**: Grid-based movement system with fuel management
- **ConsoleMonitorService**: Real-time system monitoring and debugging
- **TestOrchestrator**: Cross-service integration testing framework
- **SharedLibraries**: Common functionality and messaging infrastructure

### 🔄 **Phase 2 - Core Systems (In Progress)**
- **EconomySimulationService**: Market dynamics and resource production
- **AgentBehaviorService**: AI decision-making and NPC behavior
- **VisualizerService**: Web-based game visualization
- **DataGeneratorService**: Test data generation and seeding

### 📋 **Phase 3 - Game Features (Planned)**
- **Enhanced Economics**: Complex supply chains and market events
- **Player Integration**: Player accounts, progression, and mission systems
- **Faction Dynamics**: Political simulation and territory control
- **Advanced AI**: Strategic NPC behavior and emergent gameplay

### 📋 **Phase 4 - Expansion (Future)**
- **Multiple Star Systems**: Extended universe beyond Duren system
- **Player-Owned Facilities**: Stations, mining operations, and manufacturing
- **Faction Leadership**: Player-controlled factions and diplomatic systems
- **Advanced Ship Systems**: Customization, upgrades, and specialized roles 