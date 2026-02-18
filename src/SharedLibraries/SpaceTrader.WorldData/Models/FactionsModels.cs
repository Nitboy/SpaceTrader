using System.Text.Json.Serialization;

namespace SpaceTrader.WorldData.Models;

/// <summary>
/// Factions and guilds data for the Duren System
/// </summary>
public record FactionsAndGuildsData(
    [property: JsonPropertyName("factions")] List<FactionData> Factions,
    [property: JsonPropertyName("corporations")] List<CorporationData> Corporations,
    [property: JsonPropertyName("guilds")] List<GuildData> Guilds
);

/// <summary>
/// Political faction with fleet assets
/// </summary>
public record FactionData(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("headquarters")] string Headquarters,
    [property: JsonPropertyName("leader")] string Leader,
    [property: JsonPropertyName("fleet")] FleetData Fleet
);

/// <summary>
/// Commercial corporation with business interests
/// </summary>
public record CorporationData(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("headquarters")] string Headquarters,
    [property: JsonPropertyName("leader")] string Leader,
    [property: JsonPropertyName("fleet")] FleetData Fleet
);

/// <summary>
/// Professional guild or organization
/// </summary>
public record GuildData(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("headquarters")] string Headquarters,
    [property: JsonPropertyName("leader")] string Leader,
    [property: JsonPropertyName("fleet")] FleetData Fleet
);

/// <summary>
/// Fleet composition data categorized by function
/// </summary>
public record FleetData(
    [property: JsonPropertyName("transport")] Dictionary<string, int>? Transport,
    [property: JsonPropertyName("industrial")] Dictionary<string, int>? Industrial,
    [property: JsonPropertyName("security")] Dictionary<string, int>? Security,
    [property: JsonPropertyName("scientific")] Dictionary<string, int>? Scientific,
    [property: JsonPropertyName("special")] Dictionary<string, int>? Special,
    [property: JsonPropertyName("military")] Dictionary<string, int>? Military,
    [property: JsonPropertyName("support")] Dictionary<string, int>? Support,
    [property: JsonPropertyName("flagship")] FlagshipData? Flagship
);

/// <summary>
/// Flagship vessel data with special features
/// </summary>
public record FlagshipData(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("captain")] string Captain,
    [property: JsonPropertyName("special_features")] List<string> SpecialFeatures
); 