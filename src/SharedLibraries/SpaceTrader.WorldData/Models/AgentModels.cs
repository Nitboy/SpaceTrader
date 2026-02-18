using System.Text.Json.Serialization;

namespace SpaceTrader.WorldData.Models;

/// <summary>
/// Agent assets data containing all player characters and their possessions
/// </summary>
public record AgentAssetsData(
    [property: JsonPropertyName("agents")] List<AgentAsset> Agents
);

/// <summary>
/// Individual agent with their assets and affiliations
/// </summary>
public record AgentAsset(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("affiliation")] string Affiliation,
    [property: JsonPropertyName("assets")] List<Asset> Assets
);

/// <summary>
/// Asset owned by an agent (ships, equipment, etc.)
/// </summary>
public record Asset(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("ship_type_id")] string? ShipTypeId,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("location")] string Location,
    [property: JsonPropertyName("custom_features")] List<string>? CustomFeatures
); 