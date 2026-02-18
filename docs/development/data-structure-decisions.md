# Data Structure Design Decisions

This document explains the approach taken to resolve JSON/model mismatches in the SpaceTrader project and provides guidance for future data modeling.

## Problem Summary

The original codebase had mismatches between JSON data structure and C# model expectations:

1. **JSON had objects with named keys** → **Models expected arrays/lists**
2. **JSON had mixed data types** → **Models expected single types**
3. **Duplicate JSON files** in different locations

## Solution Approach: Dictionary over Array

**Decision: We chose to update models to use `Dictionary<string, T>` instead of converting JSON to arrays.**

### Why Dictionary Instead of Array?

#### JSON Object Structure (Current):
```json
{
  "production_sites": {
    "orbus": { 
      "site_name": "Epsilon Mine Complex",
      "controlling_entity": "HelixTerra",
      "production_rate": { "IronOre": 150, "CopperOre": 120 }
    },
    "keltren": { 
      "site_name": "Magma Tap Facility",
      "controlling_entity": "RedspireVentures", 
      "production_rate": { "IronOre": 60, "RareEarthMinerals": 90 }
    }
  }
}
```

#### Model (Updated):
```csharp
public record DurenResourceProductionData(
    [property: JsonPropertyName("production_sites")] 
    Dictionary<string, ProductionSite> ProductionSites
);
```

### Advantages of Dictionary Approach

1. **Natural Key Access**: `data.ProductionSites["orbus"]` is more intuitive than searching arrays
2. **Performance**: O(1) lookups vs O(n) array searches
3. **Semantic Meaning**: Keys like "orbus", "keltren" have meaning - they're location identifiers
4. **JSON Preservation**: Maintains the natural JSON structure without transformation
5. **Extensibility**: Easy to add new locations without breaking existing code

### Alternative: Array Approach (Not Chosen)

If we had chosen the array approach:

```json
{
  "production_sites": [
    {
      "site_id": "orbus",
      "site_name": "Epsilon Mine Complex",
      "controlling_entity": "HelixTerra"
    }
  ]
}
```

```csharp
public record DurenResourceProductionData(
    [property: JsonPropertyName("production_sites")] 
    List<ProductionSite> ProductionSites
);

public record ProductionSite(
    [property: JsonPropertyName("site_id")] string SiteId,
    // ... other properties
);
```

**Disadvantages of Array Approach:**
- Requires adding explicit ID fields to all objects
- Forces JSON restructuring (breaking existing tools/documentation)
- Slower lookups requiring LINQ: `sites.First(s => s.SiteId == "orbus")`
- More verbose access patterns

## Specific Fixes Applied

### 1. Fleet Data Structure
**Problem**: JSON had `{"Hauler": 3, "Freighter": 2}`, model expected `List<string>`

**Solution**:
```csharp
// Before
[property: JsonPropertyName("transport")] List<string> Transport

// After  
[property: JsonPropertyName("transport")] Dictionary<string, int>? Transport
```

**Benefit**: Natural representation of ship type → quantity mapping

### 2. Mixed Data Types - Ship Costs
**Problem**: Most ships had integer costs, but one had `"Not for sale - Guild issued"`

**Solution**:
```csharp
// Before
[property: JsonPropertyName("typical_cost")] int TypicalCost

// After
[property: JsonPropertyName("typical_cost")] object TypicalCost
```

**Usage Pattern**:
```csharp
var cost = ship.TypicalCost switch
{
    int intValue => intValue,
    string strValue => strValue,
    _ => "Unknown"
};
```

### 3. File Organization
**Problem**: Duplicate JSON files in `docs/world/` and `src/SharedLibraries/SpaceTrader.WorldData/Data/`

**Solution**: 
- **SpaceTrader.WorldData** (Shared Library): Static world/game data
  - `duren_system.json` - Universe structure
  - `factions_and_guilds.json` - Political entities  
  - `ship_stats.json` - Ship specifications
  - `agent_assets.json` - Starting conditions

- **EconomySimulationService**: Economic configuration
  - `production-chains.json` - Manufacturing processes
  - `trade-routes.json` - Economic relationships

## Guidelines for Future Data Modeling

### 1. When to Use Dictionary vs Array

**Use Dictionary when:**
- Natural key-value relationships exist
- Keys have semantic meaning (`"orbus"`, `"keltren"`)
- Frequent lookups by key are needed
- Data represents mappings or configurations

**Use Array when:**
- Order matters
- No natural unique keys exist
- Processing all items sequentially
- Simple lists of values

### 2. Handling Mixed Data Types

**Approach 1: Union Types (C# 13+)**
```csharp
[property: JsonPropertyName("cost")] int | string Cost
```

**Approach 2: Object Type with Pattern Matching**
```csharp
[property: JsonPropertyName("cost")] object Cost

// Usage
var displayCost = ship.Cost switch
{
    int value => $"${value:N0}",
    string text => text,
    _ => "Unknown"
};
```

**Approach 3: Separate Optional Fields**
```csharp
[property: JsonPropertyName("cost")] int? NumericCost,
[property: JsonPropertyName("cost_text")] string? TextCost
```

### 3. Data Location Guidelines

- **SharedLibraries/SpaceTrader.WorldData**: Static game world data (ships, factions, universe)
- **{Service}/Configuration/Data/**: Service-specific configuration data
- **Never duplicate**: Use project references to share data between services

### 4. JSON Schema Validation

Consider adding JSON Schema files for validation:
```json
{
  "type": "object",
  "properties": {
    "production_sites": {
      "type": "object",
      "patternProperties": {
        "^[a-z_]+$": {
          "$ref": "#/definitions/ProductionSite"
        }
      }
    }
  }
}
```

## Testing Strategy

1. **Data Loading Tests**: Verify JSON deserializes correctly
2. **Data Validation Tests**: Check for required fields and valid relationships  
3. **Performance Tests**: Ensure efficient data access patterns
4. **Schema Tests**: Validate JSON structure matches expectations

## Results

After applying these fixes:
- ✅ All `SpaceTrader.WorldData.Tests` pass (8/8)
- ✅ No JSON deserialization errors
- ✅ Efficient data access patterns
- ✅ No duplicate data files
- ✅ Clear service ownership of data

The dictionary-based approach provides a good balance of performance, maintainability, and alignment with the natural JSON structure. 