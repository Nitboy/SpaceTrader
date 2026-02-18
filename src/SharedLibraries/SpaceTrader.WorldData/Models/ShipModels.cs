using System.Text.Json.Serialization;

namespace SpaceTrader.WorldData.Models;

/// <summary>
/// Ship statistics data containing all vessel types and their specifications
/// </summary>
public record ShipStatsData(
    [property: JsonPropertyName("ship_types")] List<ShipType> ShipTypes
);

/// <summary>
/// Ship type with complete specifications
/// </summary>
public record ShipType(
    [property: JsonPropertyName("type_id")] string TypeId,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("base_stats")] ShipStats BaseStats,
    [property: JsonPropertyName("typical_cost")] object TypicalCost,
    [property: JsonPropertyName("upgrade_potential")] Dictionary<string, int>? UpgradePotential,
    [property: JsonPropertyName("manufacturer")] string Manufacturer
);

/// <summary>
/// Complete ship statistics including performance and capacity metrics
/// </summary>
public record ShipStats(
    [property: JsonPropertyName("hull")] int Hull,
    [property: JsonPropertyName("shields")] int Shields,
    [property: JsonPropertyName("cargo_capacity")] int CargoCapacity,
    [property: JsonPropertyName("fuel_capacity")] int FuelCapacity,
    [property: JsonPropertyName("crew_capacity")] int CrewCapacity,
    [property: JsonPropertyName("max_speed")] int MaxSpeed,
    [property: JsonPropertyName("acceleration")] int Acceleration,
    [property: JsonPropertyName("maneuverability")] int Maneuverability,
    [property: JsonPropertyName("sensor_range")] int SensorRange,
    [property: JsonPropertyName("jump_range")] int JumpRange,
    [property: JsonPropertyName("weapon_hardpoints")] int WeaponHardpoints,
    [property: JsonPropertyName("mining_yield")] int MiningYield
); 