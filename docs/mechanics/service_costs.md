# Service Cost System for Duren Economy

This document outlines the service cost structure for the Duren system economy, covering the expenses involved in the resource supply chain including hauling, refining, processing, and storage.

## 1. Hauling Services

### Base Cost Calculation
Hauling costs are primarily calculated based on:
- Distance (in AU or system jumps)
- Cargo volume/weight
- Security level of the route

### Formula
```
HaulingCost = BaseRate * Distance * (1 + VolumeMultiplier) * SecurityFactor
```

### Rate Structure

| Service Type | Base Rate (Credits/AU) | Volume Multiplier (per 100 units) | Description |
|--------------|------------------------|-----------------------------------|-------------|
| Standard | 25 | 0.1 | Regular shipping, 3-5 day delivery |
| Express | 50 | 0.15 | Prioritized shipping, 1-2 day delivery |
| Bulk | 15 | 0.05 | Large cargo volumes, 5-7 day delivery |
| Secure | 40 | 0.2 | Armed escort, secure shipping lanes |

### Security Multipliers

| Route Security | Multiplier | Description |
|----------------|------------|-------------|
| High | 1.0 | Well-patrolled space lanes, minimal risk |
| Medium | 1.2 | Standard security, occasional pirate activity |
| Low | 1.5 | Limited patrols, known pirate territory |
| Dangerous | 2.0 | Lawless zones, high pirate activity |

### Faction Discounts/Premiums

| Faction | Modifier | Notes |
|---------|----------|-------|
| Stratiron Heavy | -10% | Owns large hauler fleet |
| Voxacore Systems | -15% | Specializes in logistics |
| Spacer Brotherhood | -5% | Independent hauler collective |
| Miners Guild | +5% | Limited transport capacity |
| Bounty Hunters Guild | +10% | Security surcharge |

### Bulk Discounts
- 5% discount for shipments over 1,000 units
- 10% discount for shipments over 5,000 units
- 15% discount for shipments over 10,000 units

## 2. Refining Services

### Base Cost Calculation
Refining costs are calculated based on:
- Resource type
- Resource quantity
- Refining efficiency desired
- Facility technology level

### Formula
```
RefiningCost = BaseRate * Quantity * EfficiencyMultiplier * TechLevelDiscount
```

### Rate Structure

| Resource Category | Base Rate (Credits/Unit) | Description |
|-------------------|--------------------------|-------------|
| Common Minerals | 2 | Iron, copper, aluminum |
| Uncommon Minerals | 5 | Titanium, silver, nickel |
| Rare Minerals | 12 | Gold, platinum, palladium |
| Exotic Minerals | 25 | Rare earth elements, quantum materials |
| Gases | 3 | Hydrogen, helium, nitrogen |
| Organics | 4 | Carbon compounds, biomatter |

### Efficiency Multipliers

| Efficiency Level | Yield % | Multiplier | Description |
|------------------|---------|------------|-------------|
| Basic | 75% | 0.8 | Low-grade refining, significant waste |
| Standard | 85% | 1.0 | Industry-standard processing |
| Premium | 92% | 1.3 | High-grade refining, minimal waste |
| Ultra | 98% | 1.8 | Almost perfect refining, negligible waste |

### Technology Level Discounts

| Facility Tech Level | Discount | Description |
|---------------------|----------|-------------|
| Level 1 (Basic) | 0% | Outdated equipment, slow processing |
| Level 2 (Standard) | 5% | Common technology, average speed |
| Level 3 (Advanced) | 10% | Modern facilities, efficient processing |
| Level 4 (Cutting-edge) | 15% | Latest technology, highly automated |

### Faction Specializations

| Faction | Specialized Resources | Discount |
|---------|------------------------|----------|
| Helix Terra | Organics, Gases | -20% |
| Stratiron Heavy | Common Minerals | -15% |
| Redspire Ventures | Rare & Exotic Minerals | -10% |
| Voxacore Systems | All refining | -5% |

## 3. Processing Services

### Base Cost Calculation
Processing costs (converting refined materials to components/goods) are calculated based on:
- Component complexity
- Resource inputs
- Production quantity
- Facility specialization

### Formula
```
ProcessingCost = BaseRate * ComplexityMultiplier * Quantity * SpecializationDiscount
```

### Rate Structure

| Component Type | Base Rate (Credits/Unit) | Description |
|----------------|--------------------------|-------------|
| Basic Components | 10 | Simple parts, minimal processing |
| Standard Components | 25 | Average complexity parts |
| Advanced Components | 50 | Complex mechanisms, precision required |
| High-Tech Components | 100 | Cutting-edge technology, specialized equipment |

### Complexity Multipliers

| Complexity Level | Multiplier | Description |
|------------------|------------|-------------|
| Simple | 1.0 | Single-step processes |
| Moderate | 1.2 | 2-3 step processes |
| Complex | 1.5 | 4-5 step processes, precision required |
| Very Complex | 2.0 | Multi-stage processes, specialized equipment |
| Experimental | 3.0 | Cutting-edge technology, highly specialized |

### Facility Specialization Discounts

| Specialization Match | Discount | Description |
|----------------------|----------|-------------|
| Perfect Match | 20% | Facility specialized for exact component |
| Good Match | 10% | Facility suited for component category |
| Adequate Match | 5% | General facility with some specialization |
| No Match | 0% | Generic facility, no specialization benefit |

### Bulk Order Discounts
- 5% discount for orders of 100+ units
- 10% discount for orders of 500+ units
- 15% discount for orders of 1,000+ units

## 4. Storage Services

### Base Cost Calculation
Storage costs are calculated based on:
- Storage space required (units)
- Duration (days)
- Security level
- Special handling requirements

### Formula
```
StorageCost = BaseRate * Units * Duration * SecurityMultiplier * SpecialHandlingMultiplier
```

### Rate Structure

| Storage Type | Base Rate (Credits/Unit/Day) | Description |
|--------------|------------------------------|-------------|
| Standard | 0.5 | Basic warehousing |
| Secure | 0.8 | Enhanced security measures |
| Climate-Controlled | 1.0 | Temperature and humidity control |
| Hazardous Materials | 1.5 | Special containment for dangerous goods |
| Perishable | 1.2 | Preservation systems for degradable items |

### Security Level Multipliers

| Security Level | Multiplier | Description |
|----------------|------------|-------------|
| Basic | 1.0 | Standard locks and occasional patrols |
| Enhanced | 1.3 | Security personnel and surveillance |
| High | 1.6 | Advanced security systems, 24/7 guards |
| Maximum | 2.0 | Military-grade security, restricted access |

### Location-Based Modifiers

| Location | Modifier | Description |
|----------|----------|-------------|
| Orbital Stations | +20% | Premium for space-based storage |
| Major Hub | +10% | Higher demand in central locations |
| Industrial Zone | -5% | Abundant storage capacity |
| Remote Outpost | -15% | Lower demand, higher vacancy |
| Dangerous Region | -25% | Significant risk discount |

### Duration Discounts
- 5% discount for 30+ day contracts
- 10% discount for 90+ day contracts
- 15% discount for 180+ day contracts
- 20% discount for 365+ day contracts

### Guild Membership Benefits
- Traders Guild: 15% discount on all storage
- Miners Guild: 10% discount on ore and mineral storage
- Spacer Brotherhood: 5% discount on all storage

## 5. Market Factors Affecting Service Costs

### Convoy Schedule Impact
- Hauling costs increase by 5-20% in the week before convoy arrival
- Processing costs increase by 10-15% due to increased demand
- Storage costs increase by 10-25% near convoy docking locations

### Resource Scarcity
- Refining costs increase by 5-30% for resources below 25% of normal availability
- Processing costs increase by 10-20% when key inputs are scarce

### Regional Conflicts
- All service costs increase by 15-50% in conflict zones
- Security surcharges double in active conflict areas

### Economic Events
- Market crashes can reduce service costs by 10-30%
- Technological breakthroughs can permanently reduce processing costs for specific items
- Trade embargoes can increase cross-region hauling costs by 50-200%

## 6. Implementation Details

### ServiceCostManager API
The `ServiceCostManager` will expose the following methods:

```csharp
// Calculate hauling cost between two locations
decimal CalculateHaulingCost(string originId, string destinationId, string resourceId, int quantity, string serviceLevel);

// Calculate refining cost for a resource
decimal CalculateRefiningCost(string resourceId, int quantity, string facilityId, decimal efficiencyLevel);

// Calculate processing cost for component production
decimal CalculateProcessingCost(string componentId, int quantity, string facilityId);

// Calculate storage cost
decimal CalculateStorageCost(string resourceId, int quantity, int durationDays, string facilityId, string storageType);

// Get available service providers
List<ServiceProvider> GetServiceProviders(string serviceType, string locationId);

// Get current service rate modifiers
Dictionary<string, decimal> GetRateModifiers(string serviceType, string locationId);
``` 