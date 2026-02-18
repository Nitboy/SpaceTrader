# Economy and Agent Loop with Hauler Mechanics

This document describes how the economy simulation and agent behavior services interact in a continuous loop, with special focus on the hauler mechanics that connect production and consumption sites.

## Core Loop Overview

```
┌─────────────────┐        ┌───────────────────┐        ┌──────────────────┐
│                 │        │                   │        │                  │
│ Production Site │◄──────►│ Hauler Transport  │◄──────►│ Consumption Site │
│                 │        │                   │        │                  │
└─────────────────┘        └───────────────────┘        └──────────────────┘
        ▲                           ▲                           ▲
        │                           │                           │
        │                           │                           │
        ▼                           ▼                           ▼
┌─────────────────┐        ┌───────────────────┐        ┌──────────────────┐
│                 │        │                   │        │                  │
│ AgentBehavior   │◄──────►│ EconomySimulation │◄──────►│ UniverseService  │
│                 │        │                   │        │                  │
└─────────────────┘        └───────────────────┘        └──────────────────┘
```

## Storage Capacity and Production Mechanics

### Production Site Lifecycle

1. **Production Phase**:
   - Site produces resources at the defined rate per cycle
   - Resources accumulate in the site's storage

2. **Storage Management**:
   - When storage reaches `warning_threshold` (typically 75-80%):
     - Site generates a hauler request
     - Priority is set based on controlling entity and resource value
   - When storage reaches `critical_threshold` (typically 90-95%):
     - Site follows the defined `overflow_behavior`
     - Most sites will halt production until storage is freed

3. **Request Fulfillment**:
   - Hauler arrives at the production site
   - Loading time is applied (typically 2-3 hours)
   - Materials are transferred from site storage to hauler cargo
   - Production can resume or continue at normal rate

### Consumption Site Lifecycle

1. **Consumption Phase**:
   - Site consumes resources at the defined rate per cycle
   - Resources are removed from the site's storage

2. **Storage Management**:
   - When storage drops below `minimum_threshold` (typically 20-25%):
     - Site generates a hauler request
     - Priority is set based on consumption needs
   - When storage drops below `critical_threshold` (typically 10%):
     - Site follows the defined `shortage_behavior`
     - Most sites will reduce production until resources arrive

3. **Request Fulfillment**:
   - Hauler arrives at the consumption site
   - Unloading time is applied (typically 1-2 hours)
   - Materials are transferred from hauler cargo to site storage
   - Consumption can resume or continue at normal rate

## Service Interactions

### EconomySimulationService Responsibilities

1. **Storage Management**:
   - Tracks current storage levels at all sites
   - Applies production and consumption rates to storage levels
   - Triggers appropriate behaviors when thresholds are reached

2. **Hauler Request Generation**:
   - Creates hauler requests when sites reach thresholds
   - Assigns priority based on multiple factors:
     - Controlling entity's influence
     - Resource value and rarity
     - Site's production/consumption importance
     - Current system-wide economic needs

3. **Price Dynamics**:
   - Adjusts prices based on supply/demand imbalances
   - Increases prices when consumption sites have shortages
   - Decreases prices when production sites have surplus

### AgentBehaviorService Responsibilities

1. **Hauler Assignment**:
   - Evaluates all pending hauler requests
   - Assigns available haulers based on:
     - Request priority
     - Hauler type and capacity
     - Controlling entity preferences
     - Distance and fuel efficiency
   - Generates transport orders for assigned haulers

2. **Independent Trader Behavior**:
   - Simulates independent haulers seeking profitable routes
   - Analyzes price differentials between sites
   - Creates speculative transport routes when profitable

3. **Corporation Strategy**:
   - Implements different strategies for each corporation:
     - Voxacore prioritizes maintaining stable supply chains
     - Stratiron prioritizes moving high-volume resources
     - Redspire focuses on high-value, high-risk routes
     - Helix Terra balances efficiency and sustainability

### UniverseService Integration

1. **Spatial Considerations**:
   - Calculates actual travel times based on distances
   - Handles navigation between sites
   - Accounts for system topology in route planning

2. **Event Generation**:
   - Creates random events affecting hauler operations:
     - Pirate attacks on valuable shipments
     - Equipment failures on longer routes
     - Traffic congestion at popular destinations

## Implementation Flow

### 1. Economy Cycle (EconomySimulationService)

```csharp
// Pseudocode for economy cycle
foreach (var site in productionSites)
{
    // Apply production
    var producedResources = CalculateProduction(site);
    
    // Check if storage has capacity
    if (CanStoreResources(site, producedResources))
    {
        // Add to storage
        AddToStorage(site, producedResources);
        
        // Check if warning threshold reached
        if (IsStorageNearCapacity(site))
        {
            // Generate hauler request
            GenerateHaulerRequest(site, RequestType.Pickup);
        }
        
        // Check if critical threshold reached
        if (IsStorageCritical(site))
        {
            ApplyOverflowBehavior(site);
        }
    }
    else
    {
        // Cannot produce more until storage is freed
        HaltProduction(site);
    }
}

foreach (var site in consumptionSites)
{
    // Check if resources available
    if (HasSufficientResources(site))
    {
        // Apply consumption
        var consumedResources = CalculateConsumption(site);
        RemoveFromStorage(site, consumedResources);
        
        // Check if minimum threshold reached
        if (IsStorageLow(site))
        {
            // Generate hauler request
            GenerateHaulerRequest(site, RequestType.Delivery);
        }
        
        // Check if critical threshold reached
        if (IsStorageCritical(site))
        {
            ApplyShortageBehavior(site);
        }
    }
    else
    {
        // Cannot consume more until resources arrive
        ReduceConsumption(site);
    }
}
```

### 2. Agent Cycle (AgentBehaviorService)

```csharp
// Pseudocode for hauler assignment
var haulerRequests = GetPendingHaulerRequests();
var availableHaulers = GetAvailableHaulers();

// Sort requests by priority
haulerRequests = haulerRequests.OrderByDescending(r => r.Priority);

foreach (var request in haulerRequests)
{
    // Find suitable hauler
    var hauler = FindSuitableHauler(availableHaulers, request);
    
    if (hauler != null)
    {
        // Assign hauler
        AssignHaulerToRequest(hauler, request);
        
        // Generate transport order
        var order = CreateTransportOrder(hauler, request);
        
        // Send to UniverseService for execution
        SendOrderToUniverseService(order);
        
        // Remove hauler from available pool
        availableHaulers.Remove(hauler);
    }
}

// Process independent traders
foreach (var independentHauler in GetIndependentHaulers())
{
    var profitableRoute = FindProfitableRoute(independentHauler);
    
    if (profitableRoute != null)
    {
        var order = CreateSpeculativeOrder(independentHauler, profitableRoute);
        SendOrderToUniverseService(order);
    }
}
```

### 3. Universe Execution (UniverseService)

```csharp
// Pseudocode for transport execution
foreach (var transportOrder in activeTransportOrders)
{
    switch (transportOrder.State)
    {
        case TransportState.TravelingToPickup:
            UpdateTravelProgress(transportOrder);
            if (HasReachedPickupLocation(transportOrder))
            {
                BeginLoadingCargo(transportOrder);
            }
            break;
            
        case TransportState.Loading:
            UpdateLoadingProgress(transportOrder);
            if (IsLoadingComplete(transportOrder))
            {
                BeginTravelToDelivery(transportOrder);
            }
            break;
            
        case TransportState.TravelingToDelivery:
            UpdateTravelProgress(transportOrder);
            if (HasReachedDeliveryLocation(transportOrder))
            {
                BeginUnloadingCargo(transportOrder);
            }
            break;
            
        case TransportState.Unloading:
            UpdateUnloadingProgress(transportOrder);
            if (IsUnloadingComplete(transportOrder))
            {
                CompleteTransportOrder(transportOrder);
            }
            break;
    }
    
    // Check for random events
    if (ShouldGenerateRandomEvent(transportOrder))
    {
        GenerateRandomEvent(transportOrder);
    }
}
```

## Event Communication

### Key Kafka Topics

1. **hauler-requests**
   - Production/consumption sites publish requests
   - AgentBehaviorService subscribes to process requests

2. **hauler-assignments**
   - AgentBehaviorService publishes assignments
   - EconomySimulationService and UniverseService subscribe

3. **storage-status**
   - Sites publish current storage levels
   - EconomySimulationService and VisualizerService subscribe

4. **transport-events**
   - UniverseService publishes transport progress and events
   - All services subscribe for relevant updates

## Key Performance Indicators

1. **System Health Metrics**:
   - Production-to-consumption ratio
   - Hauler utilization percentage
   - Average request fulfillment time
   - Number of production halts due to storage constraints

2. **Economic Indicators**:
   - Price volatility by resource type
   - Resource scarcity by location
   - Corporate profit margins
   - Trade volume by route

3. **Player Impact Opportunities**:
   - Identifying critical shortages for profit
   - Exploiting price differentials between locations
   - Offering hauling services to underserved routes
   - Disrupting competitor supply chains

## Implementation Timeline

1. **Phase 1**: Storage capacity simulation
   - Implement storage tracking for all sites
   - Add threshold behaviors
   - Test production/consumption balance

2. **Phase 2**: Hauler request system
   - Implement request generation logic
   - Create priority calculation
   - Test request flow

3. **Phase 3**: Transport execution
   - Implement hauler assignment logic
   - Create transport state machine
   - Test complete loop

4. **Phase 4**: Economic effects
   - Implement price dynamics based on storage levels
   - Add market effects of transportation bottlenecks
   - Test economic balance 