# Service Integration for Duren System Economy

This document outlines which services need to be updated to incorporate the detailed economic structure of the Duren system.

## Implementation Status Update

### Completed Components

#### 1. EconomySimulationService Core Components
- ✅ **StorageFacility Model**: Implemented with security levels, capacity tracking, and specialized rates
- ✅ **StorageContract Model**: Implemented with contract duration, renewal, and specialized features
- ✅ **StorageFacilityManager**: Manages facility inventory and capacity reservation
- ✅ **StorageContractManager**: Handles contract creation, termination, and renewal with guild discounts
- ✅ **ConvoySchedule Model**: Implemented with arrival/departure dates and resource quotas
- ✅ **ConvoyManager**: Tracks convoy schedules and ships
- ✅ **ImportedGood Model**: Tracks goods imported by convoys with sale limitations
- ✅ **ConvoyMarketSimulator**: Implements dynamic pricing based on quota fulfillment
- ✅ **ForwardContract System**: Pre-convoy delivery contracts with penalties
- ✅ **EconomicEvent System**: Event generator and manager for convoy-related economic impacts
- ✅ **Price Cycle Simulation**: Market dynamics before, during, and after convoy visits

#### 2. Test Coverage
- ✅ **StorageContractManager Tests**: Contract creation, renewal, termination, and pricing
- ✅ **ConvoyMarketSimulator Tests**: Price dynamics, forward contracts, and market adjustments
- ✅ **Integration Tests**: Storage speculation, forward contracts, and convoy market cycles

### Pending Components

#### 1. Agent Behavior Service Integration
- 🔄 **StorageDecisionMaker**: Agent decisions for storage utilization
- 🔄 **ConvoyStrategyManager**: Agent strategies for convoy trading
- 🔄 **Forward Contract Behaviors**: Agent decision models for forward contracts

#### 2. Service Communication
- 📅 **Kafka Topics**: Resource markets, storage facilities, convoy events
- 📅 **Message Serialization**: Contract formats, event formats
- 📅 **Notification System**: Economic alerts and opportunities

#### 3. UniverseService Integration
- 📅 **Storage Facility Placement**: Physical location of facilities
- 📅 **Convoy Docking Points**: Location definition and capacity
- 📅 **Trade Route Representation**: Physical manifestation of routes

#### 4. VisualizerService Integration
- ✅ **Market Data Display**: Create UI elements for viewing market data
- ✅ **Trade Route Visualization**: Abstract continuous traffic with animation data
- 📅 **Convoy Schedule Display**: Timeline and opportunity visualization
- 📅 **Economic Data Overlays**: Market trend visualization

## Integration Points (Updated)

### Storage System Integration
```
┌─────────────────────┐      ┌───────────────────────┐
│ EconomySimulation   │      │ AgentBehavior         │
│ Service             │      │ Service               │
│                     │      │                       │
│  ┌─────────────┐    │      │  ┌───────────────┐   │
│  │StorageFacility│◄──┼──────┼──┤StorageDecision│   │
│  └─────────────┘    │      │  └───────────────┘   │
│  ┌─────────────┐    │      │  ┌───────────────┐   │
│  │StorageContract│◄─┼──────┼──┤StorageStrategy│   │
│  └─────────────┘    │      │  └───────────────┘   │
└─────────────────────┘      └───────────────────────┘
```

### Convoy System Integration
```
┌─────────────────────┐      ┌───────────────────────┐
│ EconomySimulation   │      │ AgentBehavior         │
│ Service             │      │ Service               │
│                     │      │                       │
│  ┌─────────────┐    │      │  ┌───────────────┐   │
│  │ConvoySchedule│◄──┼──────┼──┤ConvoyStrategy │   │
│  └─────────────┘    │      │  └───────────────┘   │
│  ┌─────────────┐    │      │  ┌───────────────┐   │
│  │ForwardContract│◄─┼──────┼──┤ContractBidding│   │
│  └─────────────┘    │      │  └───────────────┘   │
└─────────────────────┘      └───────────────────────┘
```

### Economic Event Integration
```
┌─────────────────────┐      ┌───────────────────────┐
│ EconomySimulation   │      │ UniverseService       │
│ Service             │      │                       │
│                     │      │                       │
│  ┌─────────────┐    │      │  ┌───────────────┐   │
│  │EconomicEvent │───┼──────┼─►│EventEffect    │   │
│  └─────────────┘    │      │  └───────────────┘   │
│  ┌─────────────┐    │      │  ┌───────────────┐   │
│  │EventGenerator│───┼──────┼─►│VisualEffect   │   │
│  └─────────────┘    │      │  └───────────────┘   │
└─────────────────────┘      └───────────────────────┘
```

## Updated Kafka Topics

### 1. Storage Facility Updates
- **Topic**: `storage-facilities`
- **Status**: 🔄 Designed, awaiting implementation
- **Schema**:
  ```json
  {
    "facilityId": "string",
    "availableCapacity": "integer",
    "utilizationRate": "decimal",
    "ratesByType": {
      "Standard": "decimal",
      "Premium": "decimal"
    }
  }
  ```

### 2. Convoy Schedule Updates
- **Topic**: `convoy-schedules`
- **Status**: 🔄 Designed, awaiting implementation
- **Schema**:
  ```json
  {
    "convoyId": "string",
    "arrivalDate": "datetime",
    "departureDate": "datetime",
    "dockingLocations": ["string"],
    "purchaseQuotas": [
      {
        "resourceId": "string",
        "targetAmount": "integer",
        "basePrice": "decimal"
      }
    ]
  }
  ```

### 3. Economic Events
- **Topic**: `economic-events`
- **Status**: 🔄 Designed, awaiting implementation
- **Schema**:
  ```json
  {
    "eventId": "string",
    "eventType": "string",
    "startDate": "datetime",
    "endDate": "datetime",
    "magnitude": "decimal",
    "affectedLocations": ["string"],
    "affectedResources": ["string"]
  }
  ```

### 4. Storage Contract Operations
- **Topic**: `storage-contracts`
- **Status**: 🔄 Designed, awaiting implementation
- **Schema**:
  ```json
  {
    "operationType": "string", // "create", "renew", "terminate"
    "contractId": "string",
    "clientId": "string",
    "facilityId": "string",
    "resourceId": "string",
    "amount": "integer",
    "durationDays": "integer"
  }
  ```

## Next Steps

1. **Complete Agent Behavior Integration**: Implement agent decision-making around storage and convoy trading opportunities
2. **Implement Kafka Message System**: Set up the message infrastructure for inter-service communication
3. **Create Visualization Components**: Develop UI elements for storage management and convoy schedules
4. **Extend Test Coverage**: Add agent behavior and inter-service communication tests
5. **Finalize Documentation**: Update all documentation with final design decisions

## Affected Services

### 1. EconomySimulationService

This service requires the most significant updates to incorporate the detailed economic structure:

#### Required Updates:
- **Resource Definitions**: Add all resource types from the Duren system (minerals, metals, rare earth elements, etc.)
- **Market Structure**: Configure markets at each major node (Orbus, Keltren, Varae, Duren's Belt, Station Theta, Orbital Relay-3)
- **Trade Routes**: Implement the 5 primary material flows identified in the Duren system
- **Corporate Influence**: Model the economic behavior of the 4 megacorps (Stratiron Heavy, Voxacore Systems, Helix Terra, Redspire Ventures)
- **Guild Effects**: Implement the economic roles of the 4 guilds (Miners Guild, Traders Guild, Bounty Hunters Guild, Spacer Brotherhood)
- **Monthly Convoy**: Implement the cyclical economic event of the Imperial Commerce Fleet
- **Storage System**: Model the complex network of warehousing facilities with varying costs and capabilities

#### Implementation Details:
- **ResourceManager**: Needs to load resource definitions with their sources, processing locations, and volatility
- **MarketManager**: Must initialize markets at each location with appropriate sub-nodes and their economic sites
- **TradeRouteManager**: Should create the defined trade routes with their properties and material flows
- **StorageManager**: New component to handle the various storage facilities and their economics
- **ConvoySystem**: New component to simulate the monthly arrival/departure of the interstellar convoy
- **FuelSystem**: Needs special configuration for fuel resources and their production/consumption points

### 2. UniverseService

The UniverseService needs to be aware of the physical structure of the economic nodes:

#### Required Updates:
- **Node Definitions**: Add all economic sites to each celestial body (mines, facilities, markets, etc.)
- **Physical Placement**: Ensure trade routes have appropriate physical representation
- **Asset Types**: Create asset definitions for economic structures (mines, refineries, etc.)
- **Convoy Docking Points**: Define the three convoy docking locations and their properties

#### Implementation Details:
- Update celestial body models to include economic sub-nodes:
  - Orbus: Epsilon Mine Complex, Generator Grid Alpha, Landing Fields, Modular Colony
  - Keltren: Magma Tap Facility, Hardened Generators, Emergency Shuttle Network, etc.
  - Varae: Central Market, Manufacturing District, Agricultural Zone, etc.
  - Duren's Belt: Claim Fields, Prospector Zone, Relay Network, Mobile Refinery, etc.
  - Station Theta: Central Market, Customs Authority, Embassy Row, etc.
  - Orbital Relay-3: Signal Array, Monitoring Center, Small-Scale Refinery, etc.
- Ensure navigation systems account for trade routes
- Create asset representations for all economic facilities
- Model the storage facilities with their physical characteristics

### 3. AgentBehaviorService

The agent behavior service needs to incorporate economic decision-making based on the detailed structure:

#### Required Updates:
- **Corporate Agent Behavior**: Implement specific behaviors for agents of each megacorp
  - Stratiron Heavy: Focus on asteroid mining and heavy equipment
  - Voxacore Systems: Logistics, transportation, and refining focus
  - Helix Terra: Sustainable resource extraction and biotech
  - Redspire Ventures: High-risk mining and security services
- **Guild Agent Behavior**: Create behaviors for guild representatives
  - Miners Guild: Claim certification, labor mediation, safety enforcement
  - Traders Guild: Market regulation, price information, fair trade certification
  - Bounty Hunters Guild: Contract enforcement, security provision
  - Spacer Brotherhood: Emergency services, independent shipping, support for small operators
- **Convoy-Related Behavior**: Implement behavioral changes during convoy presence
- **Storage Strategy Behaviors**: Add behaviors for utilizing the warehousing infrastructure

#### Implementation Details:
- Update agent behavior models to include economic goals
- Create specialized behaviors for different economic roles
- Implement decision trees for economic actions (mining, trading, storage)
- Configure reputation effects with different economic entities
- Add cyclical behaviors based on the convoy schedule

### 4. VisualizerService

The visualizer needs to represent the economic structure:

#### Required Updates:
- **Economic Node Visualization**: Create visual representations for all economic sites
- **Resource Flow Visualization**: Show resource movement along the 5 primary material flows
- **Market Data Display**: Create UI elements for viewing market data
- **Corporate Control Visualization**: Show territorial control by the 4 megacorps
- **Storage Facility Display**: Visualize the warehousing infrastructure
- **Convoy Visualization**: Special visualization for convoy arrival/departure events

#### Implementation Details:
- Add visual assets for all economic structures
- Implement resource flow animations along trade routes
- Create economic data overlays for market information
- Add filtering by controlling entity (corp, guild, faction)
- Develop special visual effects for convoy events
- Create storage capacity and pricing visualizations

## Integration Points

### Universe to Economy Integration
- **Event Flow**: UniverseService → EconomySimulationService
- **Data**: Location updates, destruction/creation of assets
- **Format**: Kafka messages with celestial body and asset updates

### Economy to Agent Integration
- **Event Flow**: EconomySimulationService → AgentBehaviorService
- **Data**: Market prices, resource availability, trade route profitability, convoy schedule
- **Format**: Kafka messages with market and trade data

### Economy to Visualizer Integration
- **Event Flow**: EconomySimulationService → VisualizerService
- **Data**: Economic status, market data, resource flows, storage utilization, trade route animation data
- **Format**: Kafka messages with economic visualization data

### Storage System Integration
- **Event Flow**: EconomySimulationService ↔ All other services
- **Data**: Storage availability, pricing, inventory levels
- **Format**: Kafka messages with storage facility updates

## Technical Implementation Requirements

### Data Model Extensions

1. **Resource Model**:
```csharp
public class Resource
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public List<string> PrimarySources { get; set; }
    public List<string> ProcessingLocations { get; set; }
    public string EconomicImportance { get; set; }
    public string PriceVolatility { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsHazardous { get; set; }
    public bool IsRegulated { get; set; }
    // Additional properties...
}
```

2. **Economic Site Model**:
```csharp
public class EconomicSite
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Description { get; set; }
    public string ParentLocation { get; set; }
    public string EconomicValue { get; set; }
    public string ControllingEntity { get; set; }
    public List<string> ProducedResources { get; set; }
    public List<string> ConsumedResources { get; set; }
    // Additional properties...
}
```

3. **Trade Route Model**:
```csharp
public class TradeRoute
{
    public string Id { get; set; }
    public string Name { get; set; }
    public List<string> Path { get; set; }
    public List<string> Goods { get; set; }
    public string Volume { get; set; }
    public string Security { get; set; }
    public string ControllingEntity { get; set; }
    public decimal RiskFactor { get; set; }
    public decimal TravelTime { get; set; }
    // Additional properties...
}
```

4. **Storage Facility Model**:
```csharp
public class StorageFacility
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public int Capacity { get; set; }
    public string SecurityLevel { get; set; }
    public string OwnershipType { get; set; }
    public string Specialization { get; set; }
    public Dictionary<string, decimal> StorageRates { get; set; }
    public List<string> AvailableServices { get; set; }
    // Additional properties...
}
```

5. **Convoy Model**:
```csharp
public class Convoy
{
    public string Id { get; set; }
    public string Name { get; set; }
    public DateTime ArrivalDate { get; set; }
    public DateTime DepartureDate { get; set; }
    public List<string> DockingPoints { get; set; }
    public Dictionary<string, decimal> BuyRates { get; set; }
    public Dictionary<string, int> ExportQuotas { get; set; }
    public List<string> ImportedGoods { get; set; }
    // Additional properties...
}
```

### Kafka Topics

1. **Economic Site Updates**:
   - Topic: `economic-sites`
   - Producer: EconomySimulationService
   - Consumers: UniverseService, AgentBehaviorService, VisualizerService

2. **Resource Market Data**:
   - Topic: `resource-markets`
   - Producer: EconomySimulationService
   - Consumers: AgentBehaviorService, VisualizerService

3. **Trade Route Status**:
   - Topic: `trade-routes`
   - Producer: EconomySimulationService
   - Consumers: UniverseService, AgentBehaviorService, VisualizerService

4. **Corporate Economic Actions**:
   - Topic: `corporate-actions`
   - Producer: AgentBehaviorService
   - Consumers: EconomySimulationService, VisualizerService

5. **Storage Facility Updates**:
   - Topic: `storage-facilities`
   - Producer: EconomySimulationService
   - Consumers: UniverseService, AgentBehaviorService, VisualizerService

6. **Convoy Events**:
   - Topic: `convoy-events`
   - Producer: EconomySimulationService
   - Consumers: UniverseService, AgentBehaviorService, VisualizerService

## Implementation Plan

1. **Phase 1**: Update data models in all services
   - Add economic site models
   - Extend celestial body models
   - Implement resource definitions
   - Create storage facility models
   - Develop convoy system models

2. **Phase 2**: Implement EconomySimulationService updates
   - Configure resources and markets for all Duren sites
   - Implement the 5 primary material flows
   - Set up the 4 megacorp influence models
   - Implement the monthly convoy system
   - Create the storage facility network

3. **Phase 3**: Update AgentBehaviorService
   - Implement economic decision-making for corporations and guilds
   - Create convoy-aware behaviors
   - Develop storage utilization strategies

4. **Phase 4**: Update UniverseService
   - Add physical representation of all economic sites
   - Update navigation for trade routes
   - Implement convoy docking locations

5. **Phase 5**: Update VisualizerService
   - Add economic visualization features for all sites
   - Implement market data displays
   - Create convoy event visualizations
   - Develop storage facility visualizations

## Conclusion

Implementing the detailed economic structure of the Duren system requires coordinated updates across multiple services. The EconomySimulationService will handle the core economic logic, while the other services will integrate this data into their respective domains. By following this integration plan, we can create a rich, interconnected economic system that accurately reflects the Duren system's frontier economy with its focus on resource extraction, corporate competition, guild influence, and the critical monthly convoy cycle.

### New: Trade Route Visualization Approach

We've implemented an abstracted approach to trade route visualization that simulates continuous traffic without modeling individual ships. The integration between EconomySimulationService and VisualizerService works as follows:

1. **Data Generation**:
   - EconomySimulationService calculates trade volumes, significant resources, and flow directions
   - MarketVisualizationProvider generates TradeRouteAnimationData with properties like speed, density, and resource flows
   - TradeRouteVisualizationHelper provides styling and rendering guidance

2. **Data Streaming**:
   - Trade route animation data is streamed to VisualizerService via Kafka
   - Updates are sent when significant changes occur in trade volumes or patterns
   - Real-time updates reflect economic shifts in the system

3. **Visualization Implementation**:
   - VisualizerService renders routes using line styles based on security level
   - Animation particles represent resource flow along routes
   - Direction and speed indicate resource flow direction and volume
   - Tooltips show detailed information about trade routes and resources

4. **User Interaction**:
   - Users can hover over routes to see detailed information
   - Filtering options allow focusing on specific resources or trade volumes
   - Clicking on routes reveals additional economic data and opportunities

This approach balances the need for visually engaging representation with performance considerations, providing a rich visualization of the economic connectivity without the overhead of simulating individual ships. 