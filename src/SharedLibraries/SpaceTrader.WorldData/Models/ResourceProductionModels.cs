using System.Text.Json.Serialization;

namespace SpaceTrader.WorldData.Models;

/// <summary>
/// Resource production data for the Duren System
/// </summary>
public record DurenResourceProductionData(
    [property: JsonPropertyName("materials")] MaterialCategories Materials,
    [property: JsonPropertyName("production_sites")] Dictionary<string, ProductionSite> ProductionSites
);

/// <summary>
/// Materials organized by rarity category
/// </summary>
public record MaterialCategories(
    [property: JsonPropertyName("common")] List<Material> Common,
    [property: JsonPropertyName("uncommon")] List<Material> Uncommon,
    [property: JsonPropertyName("rare")] List<Material> Rare,
    [property: JsonPropertyName("exotic")] List<Material> Exotic
);

/// <summary>
/// Material resource with economic properties
/// </summary>
public record Material(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("value_per_unit")] int ValuePerUnit,
    [property: JsonPropertyName("weight_per_unit")] float WeightPerUnit,
    [property: JsonPropertyName("volume_per_unit")] float VolumePerUnit,
    [property: JsonPropertyName("description")] string Description
);

/// <summary>
/// Production facility generating materials
/// </summary>
public record ProductionSite(
    [property: JsonPropertyName("site_name")] string SiteName,
    [property: JsonPropertyName("controlling_entity")] string ControllingEntity,
    [property: JsonPropertyName("production_rate")] Dictionary<string, int> ProductionRate
); 