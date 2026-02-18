using System.Text.Json.Serialization;

namespace SpaceTrader.WorldData.Models;

/// <summary>
/// Complete Duren System data containing all canonical world information
/// </summary>
public record CompleteDurenSystemData(
    DurenSystemData System,
    DurenResourceProductionData ResourceProduction,
    FactionsAndGuildsData FactionsAndGuilds,
    AgentAssetsData AgentAssets,
    ShipStatsData ShipStats
);

/// <summary>
/// Root structure for the Duren System configuration
/// </summary>
public record DurenSystemData(
    [property: JsonPropertyName("system_name")] string SystemName,
    [property: JsonPropertyName("nodes")] List<SystemNode> Nodes,
    [property: JsonPropertyName("resources")] List<SystemResource> Resources,
    [property: JsonPropertyName("factions")] List<SystemFaction> Factions,
    [property: JsonPropertyName("corporations")] List<SystemCorporation> Corporations,
    [property: JsonPropertyName("guilds")] List<SystemGuild> Guilds
);

/// <summary>
/// Represents a celestial body or location in the Duren System
/// </summary>
public record SystemNode(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("tier")] string Tier,
    [property: JsonPropertyName("node_type")] string NodeType,
    [property: JsonPropertyName("coordinates")] NodeCoordinates Coordinates,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("distance_from_star")] object DistanceFromStar, // Can be string or float
    [property: JsonPropertyName("sub_nodes")] List<SubNode> SubNodes
);

/// <summary>
/// 3D coordinates and positioning information for system nodes
/// </summary>
public record NodeCoordinates(
    [property: JsonPropertyName("x")] float X,
    [property: JsonPropertyName("y")] float Y,
    [property: JsonPropertyName("x_min")] float? XMin = null,
    [property: JsonPropertyName("y_min")] float? YMin = null,
    [property: JsonPropertyName("x_max")] float? XMax = null,
    [property: JsonPropertyName("y_max")] float? YMax = null,
    [property: JsonPropertyName("radius_inner")] float? RadiusInner = null,
    [property: JsonPropertyName("radius_outer")] float? RadiusOuter = null
);

/// <summary>
/// Sub-locations within a system node (stations, facilities, etc.)
/// </summary>
public record SubNode(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("economic_value")] string EconomicValue,
    [property: JsonPropertyName("controlling_entity")] string ControllingEntity
);



/// <summary>
/// Resources available in the system
/// </summary>
public record SystemResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("primary_sources")] List<string> PrimarySources,
    [property: JsonPropertyName("processing_locations")] List<string> ProcessingLocations,
    [property: JsonPropertyName("economic_importance")] string EconomicImportance,
    [property: JsonPropertyName("price_volatility")] string PriceVolatility,
    [property: JsonPropertyName("convoy_priority")] string ConvoyPriority
);

/// <summary>
/// Political factions in the system
/// </summary>
public record SystemFaction(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("headquarters")] string Headquarters,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("leader")] string Leader
);

/// <summary>
/// Commercial corporations in the system
/// </summary>
public record SystemCorporation(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("headquarters")] string Headquarters,
    [property: JsonPropertyName("economic_focus")] string EconomicFocus,
    [property: JsonPropertyName("key_holdings")] List<string> KeyHoldings,
    [property: JsonPropertyName("market_strategy")] string MarketStrategy
);

/// <summary>
/// Trade guilds and professional organizations
/// </summary>
public record SystemGuild(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("headquarters")] string Headquarters,
    [property: JsonPropertyName("key_holdings")] List<string> KeyHoldings,
    [property: JsonPropertyName("economic_role")] string EconomicRole
); 