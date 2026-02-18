# SpaceTrader.WorldData Shared Library

The SpaceTrader.WorldData library provides the canonical source of truth for all world data in the Space Trader simulation. It contains embedded JSON resources with complete Duren System configuration and strongly-typed models for consistent data access across all services.

## Features

- **Canonical World Data**: Single source of truth for all universe configuration
- **Embedded Resources**: JSON files embedded in the library for reliable access
- **Strongly-Typed Models**: C# 13 records with proper JSON serialization
- **Async Loading**: Efficient asynchronous data loading methods
- **Data Validation**: Built-in validation for data consistency
- **Cross-Service Compatibility**: Used by all SpaceTrader services

## Data Sources

The library contains the complete canonical Duren System data:

### System Configuration
- **duren_system.json**: Complete system layout with planets, stations, and trade routes
- **duren_resource_production.json**: Resource production sites and material categories
- **factions_and_guilds.json**: Political entities and their relationships
- **agent_assets.json**: Canonical agents and their starting assets
- **ship_stats.json**: Ship specifications and capabilities

### Documentation
- **agents.md**: Detailed agent descriptions and background stories

## Usage

### Installation

Add project reference to your service:

```xml
<ItemGroup>
  <ProjectReference Include="..\..\SharedLibraries\SpaceTrader.WorldData\SpaceTrader.WorldData.csproj" />
</ItemGroup>
```

### Basic Usage

```csharp
using SpaceTrader.WorldData.Configuration;
using SpaceTrader.WorldData.Models;

// Load complete world data
var worldData = await WorldDataLoader.LoadCompleteWorldDataAsync();

// Access system information
Console.WriteLine($"System: {worldData.System.SystemName}");
Console.WriteLine($"Planets: {worldData.System.Nodes.Count(n => n.Type == "Planet")}");

// Access agents
foreach (var agent in worldData.AgentAssets.Agents)
{
    Console.WriteLine($"Agent: {agent.Name} ({agent.Affiliation})");
}

// Access ship types
var fighterShips = worldData.ShipStats.ShipTypes
    .Where(s => s.Category == "fighter")
    .ToList();
```

### Individual Data Loading

```csharp
// Load specific data sets
var systemData = await WorldDataLoader.LoadSystemDataAsync();
var resourceData = await WorldDataLoader.LoadResourceProductionDataAsync();
var factionsData = await WorldDataLoader.LoadFactionsDataAsync();
var agentData = await WorldDataLoader.LoadAgentAssetsDataAsync();
var shipData = await WorldDataLoader.LoadShipStatsDataAsync();
```

## Data Models

### System Data

```csharp
public record DurenSystemData(
    string SystemName,
    List<SystemNode> Nodes,
    List<TradeRoute> TradeRoutes,
    List<SystemResource> Resources,
    List<SystemFaction> Factions,
    List<SystemCorporation> Corporations,
    List<SystemGuild> Guilds
);

public record SystemNode(
    string Name,
    string Type,
    string Tier,
    NodeCoordinates Coordinates,
    string Description,
    List<SubNode> SubNodes
);
```

### Economic Data

```csharp
public record DurenResourceProductionData(
    MaterialCategories Materials,
    List<ProductionSite> ProductionSites
);

public record Material(
    string Id,
    string Name,
    string Category,
    int ValuePerUnit,
    float WeightPerUnit,
    float VolumePerUnit,
    string Description
);
```

### Agent Data

```csharp
public record AgentAssetsData(
    List<AgentAsset> Agents
);

public record AgentAsset(
    string Id,
    string Name,
    string Affiliation,
    List<Asset> Assets
);
```

### Ship Data

```csharp
public record ShipStatsData(
    List<ShipType> ShipTypes
);

public record ShipType(
    string TypeId,
    string Name,
    string Category,
    string Description,
    ShipStats BaseStats,
    int TypicalCost
);
```

## Canonical Data

### Duren System Layout

The library contains the official Duren System configuration:

- **Duren Star**: Central star of the system
- **Orbus**: Rocky mining planet with early colonies
- **Varae**: Habitable planet with the main city and markets
- **Keltren**: Volcanic planet with dangerous but valuable mining
- **Duren's Belt**: Asteroid belt with mining claims and pirate activity
- **Station Theta**: Major space station
- **Orbital Relay-3**: Communication and navigation relay

### Canonical Agents

Four main player characters are defined:

- **Milo Grant**: Trader affiliated with the Traders Guild
- **Tena Vale**: Independent explorer and surveyor
- **Dr. Maren Lusk**: Scientist with research vessel
- **Jon "Jugg" Irel**: Security specialist and convoy escort

### Economic Entities

Major factions and corporations:

- **The Duren Authority**: System government
- **Traders Guild**: Commercial trading organization
- **Miners Guild**: Mining and extraction specialists
- **Helix Terra**: Major terraforming corporation
- **Voxacore Systems**: Technology and infrastructure
- **Stratiron Heavy**: Heavy industry and mining
- **Redspire Ventures**: High-risk mining operations

## Data Validation

The library includes comprehensive validation:

```csharp
// Verify data consistency between files
var worldData = await WorldDataLoader.LoadCompleteWorldDataAsync();

// Check that agent ship types exist in ship stats
var shipTypeIds = worldData.ShipStats.ShipTypes.Select(s => s.TypeId).ToHashSet();
foreach (var agent in worldData.AgentAssets.Agents)
{
    foreach (var asset in agent.Assets.Where(a => a.ShipTypeId != null))
    {
        if (!shipTypeIds.Contains(asset.ShipTypeId!))
        {
            throw new InvalidDataException($"Agent {agent.Name} has invalid ship type: {asset.ShipTypeId}");
        }
    }
}
```

## Architecture

### Project Structure

```
SpaceTrader.WorldData/
├── Data/                           # Embedded JSON resources
│   ├── duren_system.json
│   ├── duren_resource_production.json
│   ├── factions_and_guilds.json
│   ├── agent_assets.json
│   ├── ship_stats.json
│   └── agents.md
├── Models/                         # Data structure classes
│   ├── DurenSystemModels.cs
│   ├── ResourceProductionModels.cs
│   ├── FactionsModels.cs
│   ├── AgentModels.cs
│   └── ShipModels.cs
├── Configuration/
│   └── WorldDataLoader.cs          # Embedded resource loader
└── SpaceTrader.WorldData.csproj
```

### Dependencies

- **System.Text.Json**: JSON serialization and deserialization
- **.NET 10.0**: Modern C# features and performance

## Testing

The library includes comprehensive unit tests:

```bash
# Run all tests
dotnet test src/SharedLibraries/SpaceTrader.WorldData.Tests/

# Run specific test categories
dotnet test --filter Category=Unit
```

### Test Coverage

- **Data Loading**: Verify all JSON files load correctly
- **Model Validation**: Ensure data structure integrity
- **Cross-Reference Validation**: Check data consistency between files
- **Error Handling**: Test invalid data scenarios

## Integration Examples

### DataGeneratorService Integration

```csharp
public class UniverseGeneratorService
{
    public async Task<Universe> GenerateCanonicalDurenSystemAsync()
    {
        var worldData = await WorldDataLoader.LoadCompleteWorldDataAsync();
        
        var universe = new Universe(worldData.System.SystemName, "Canonical Duren System");
        
        // Create celestial bodies from configuration
        foreach (var node in worldData.System.Nodes)
        {
            var celestialBody = CreateCelestialBodyFromNode(node);
            universe.AddCelestialBody(celestialBody);
        }
        
        return universe;
    }
}
```

### EconomySimulationService Integration

```csharp
public class MarketSimulationService
{
    public async Task InitializeMarketsAsync()
    {
        var worldData = await WorldDataLoader.LoadCompleteWorldDataAsync();
        
        // Initialize production facilities
        foreach (var site in worldData.ResourceProduction.ProductionSites)
        {
            var facility = new ProductionFacility(site.SiteName, site.ControllingEntity);
            facility.SetProductionRates(site.ProductionRate);
            _facilities.Add(facility);
        }
        
        // Initialize markets
        foreach (var node in worldData.System.Nodes.Where(n => n.SubNodes.Any(s => s.Type == "Market")))
        {
            var market = new Market(node.Name);
            _markets.Add(market);
        }
    }
}
```

## Versioning and Updates

### Data Updates

When updating world data:

1. **Modify JSON files** in the `Data/` directory
2. **Update models** if structure changes
3. **Run tests** to verify data consistency
4. **Update version** in project file
5. **Update dependent services** as needed

### Breaking Changes

- Model structure changes require dependent service updates
- New data fields should be optional with default values
- Deprecated fields should be marked as obsolete before removal

## Performance Considerations

### Embedded Resources

- JSON files are embedded in the assembly for reliable access
- Data is loaded once per application lifetime
- Memory usage is optimized with immutable records
- Async loading prevents blocking operations

### Caching Strategy

```csharp
public static class WorldDataCache
{
    private static CompleteDurenSystemData? _cachedWorldData;
    
    public static async Task<CompleteDurenSystemData> GetWorldDataAsync()
    {
        if (_cachedWorldData == null)
        {
            _cachedWorldData = await WorldDataLoader.LoadCompleteWorldDataAsync();
        }
        return _cachedWorldData;
    }
}
```

## CodeAIBehavior Compliance

This library follows all CodeAIBehavior guidelines:
- ✅ Modern C# 13 syntax with records and pattern matching
- ✅ Immutable data structures for thread safety
- ✅ Async/await patterns for all I/O operations
- ✅ Comprehensive unit test coverage
- ✅ Clean architecture with separation of concerns
- ✅ JSON-driven configuration (no hardcoded data)
- ✅ Embedded resources for reliable data access 
