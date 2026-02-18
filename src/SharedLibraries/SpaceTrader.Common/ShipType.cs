using System.Text.Json.Serialization;

namespace SpaceTrader.Common;

/// <summary>
/// Enumeration of ship types with associated fuel cost characteristics.
/// Used for movement calculations and Kafka message classification.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ShipType
{
    /// <summary>
    /// Fast, agile fighter craft - Low fuel costs (1/2 fuel per thrust)
    /// </summary>
    Fighter,

    /// <summary>
    /// Fast interceptor - Low fuel costs (1/2 fuel per thrust)
    /// </summary>
    Interceptor,

    /// <summary>
    /// Standard cargo vessel - Medium fuel costs (2/3 fuel per thrust)
    /// </summary>
    Freighter,

    /// <summary>
    /// Mining and resource extraction ship - Medium fuel costs (2/3 fuel per thrust)
    /// </summary>
    Miner,

    /// <summary>
    /// Armed patrol vessel - Medium fuel costs (2/3 fuel per thrust)
    /// </summary>
    Gunship,

    /// <summary>
    /// Long-range exploration vessel - Medium fuel costs (2/3 fuel per thrust)
    /// </summary>
    Explorer,

    /// <summary>
    /// Personnel and small cargo transport - Medium fuel costs (2/3 fuel per thrust)
    /// </summary>
    Transport,

    /// <summary>
    /// Large cargo hauler - High fuel costs (3/4 fuel per thrust)
    /// </summary>
    Hauler,

    /// <summary>
    /// Heavy combat vessel - Very high fuel costs (4/6 fuel per thrust)
    /// </summary>
    Heavy,

    /// <summary>
    /// Large military destroyer - Very high fuel costs (4/6 fuel per thrust)
    /// </summary>
    Destroyer
}

/// <summary>
/// Extension methods for ShipType to get fuel costs and characteristics
/// </summary>
public static class ShipTypeExtensions
{
    /// <summary>
    /// Gets the fuel cost for single-axis thrust (±1 in X or Y)
    /// </summary>
    /// <param name="shipType">Type of ship</param>
    /// <returns>Fuel cost for single-axis thrust</returns>
    public static int GetSingleAxisFuelCost(this ShipType shipType)
    {
        return shipType switch
        {
            ShipType.Fighter => 1,
            ShipType.Interceptor => 1,
            ShipType.Freighter => 2,
            ShipType.Miner => 2,
            ShipType.Gunship => 2,
            ShipType.Explorer => 2,
            ShipType.Transport => 2,
            ShipType.Hauler => 3,
            ShipType.Heavy => 4,
            ShipType.Destroyer => 4,
            _ => 2 // Default medium cost
        };
    }

    /// <summary>
    /// Gets the fuel cost for dual-axis thrust (±1 in both X and Y)
    /// </summary>
    /// <param name="shipType">Type of ship</param>
    /// <returns>Fuel cost for dual-axis thrust</returns>
    public static int GetDualAxisFuelCost(this ShipType shipType)
    {
        return shipType switch
        {
            ShipType.Fighter => 2,
            ShipType.Interceptor => 2,
            ShipType.Freighter => 3,
            ShipType.Miner => 3,
            ShipType.Gunship => 3,
            ShipType.Explorer => 3,
            ShipType.Transport => 3,
            ShipType.Hauler => 4,
            ShipType.Heavy => 6,
            ShipType.Destroyer => 6,
            _ => 3 // Default medium cost
        };
    }

    /// <summary>
    /// Gets the fuel cost for the specified thrust maneuver
    /// </summary>
    /// <param name="shipType">Type of ship</param>
    /// <param name="thrustX">X-axis thrust (-1, 0, or +1)</param>
    /// <param name="thrustY">Y-axis thrust (-1, 0, or +1)</param>
    /// <returns>Fuel cost for the maneuver</returns>
    public static int GetFuelCost(this ShipType shipType, int thrustX, int thrustY)
    {
        // No thrust = no fuel cost
        if (thrustX == 0 && thrustY == 0)
            return 0;

        // Dual-axis thrust
        if (thrustX != 0 && thrustY != 0)
            return shipType.GetDualAxisFuelCost();

        // Single-axis thrust
        return shipType.GetSingleAxisFuelCost();
    }

    /// <summary>
    /// Gets the ship category for fuel efficiency grouping
    /// </summary>
    /// <param name="shipType">Type of ship</param>
    /// <returns>Fuel efficiency category</returns>
    public static string GetFuelEfficiencyCategory(this ShipType shipType)
    {
        return shipType switch
        {
            ShipType.Fighter or ShipType.Interceptor => "Light",
            ShipType.Freighter or ShipType.Miner or ShipType.Gunship 
                or ShipType.Explorer or ShipType.Transport => "Medium",
            ShipType.Hauler => "Heavy",
            ShipType.Heavy or ShipType.Destroyer => "Very Heavy",
            _ => "Medium"
        };
    }

    /// <summary>
    /// Gets the maximum fuel capacity for this ship type
    /// </summary>
    /// <param name="shipType">Type of ship</param>
    /// <returns>Maximum fuel capacity</returns>
    public static int GetMaxFuelCapacity(this ShipType shipType)
    {
        return shipType switch
        {
            ShipType.Fighter => 50,
            ShipType.Interceptor => 60,
            ShipType.Freighter => 100,
            ShipType.Miner => 80,
            ShipType.Gunship => 90,
            ShipType.Explorer => 120,
            ShipType.Transport => 110,
            ShipType.Hauler => 150,
            ShipType.Heavy => 200,
            ShipType.Destroyer => 250,
            _ => 100 // Default capacity
        };
    }
} 