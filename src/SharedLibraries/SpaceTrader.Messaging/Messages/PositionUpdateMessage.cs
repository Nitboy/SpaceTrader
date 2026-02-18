using System.Text.Json.Serialization;
using SpaceTrader.Common;

namespace SpaceTrader.Messaging.Messages;

/// <summary>
/// Position update message published by UniverseService when ship or asset positions change.
/// Supports both legacy Vector2D coordinates and new grid-based coordinates for smooth transition.
/// </summary>
public record PositionUpdateMessage
{
    /// <summary>
    /// Unique identifier for the asset
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Display name of the asset
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Type of asset (Ship, Planet, Station, Asteroid, etc.)
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// Timestamp when this update was generated (Unix milliseconds)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    /// <summary>
    /// Simulation tick number when this update occurred
    /// </summary>
    [JsonPropertyName("simulationTick")]
    public long SimulationTick { get; init; }

    /// <summary>
    /// Simulation time when this update occurred
    /// </summary>
    [JsonPropertyName("simulationTime")]
    public DateTime SimulationTime { get; init; }

    /// <summary>
    /// Grid-based position (new movement system)
    /// </summary>
    [JsonPropertyName("gridPosition")]
    public GridCoordinate? GridPosition { get; init; }

    /// <summary>
    /// Grid-based velocity (new movement system)
    /// </summary>
    [JsonPropertyName("gridVelocity")]
    public GridVelocity? GridVelocity { get; init; }

    /// <summary>
    /// Legacy Vector2D position for backwards compatibility
    /// Will be deprecated in future versions
    /// </summary>
    [JsonPropertyName("position")]
    public LegacyPosition? Position { get; init; }

    /// <summary>
    /// Legacy Vector2D velocity for backwards compatibility
    /// Will be deprecated in future versions
    /// </summary>
    [JsonPropertyName("velocity")]
    public LegacyVelocity? Velocity { get; init; }

    /// <summary>
    /// Ship-specific information (only present for ship assets)
    /// </summary>
    [JsonPropertyName("shipInfo")]
    public ShipInfo? ShipInfo { get; init; }

    /// <summary>
    /// Additional metadata about the asset
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; init; }
}

/// <summary>
/// Ship-specific information included in position updates
/// </summary>
public record ShipInfo
{
    /// <summary>
    /// Type of ship (Fighter, Freighter, Hauler, etc.)
    /// </summary>
    [JsonPropertyName("shipType")]
    public ShipType ShipType { get; init; }

    /// <summary>
    /// Current fuel level
    /// </summary>
    [JsonPropertyName("fuel")]
    public int Fuel { get; init; }

    /// <summary>
    /// Maximum fuel capacity
    /// </summary>
    [JsonPropertyName("maxFuel")]
    public int MaxFuel { get; init; }

    /// <summary>
    /// Current movement mode (Autopilot, Manual, Drifting, etc.)
    /// </summary>
    [JsonPropertyName("movementMode")]
    public string MovementMode { get; init; } = string.Empty;

    /// <summary>
    /// Target destination (if on autopilot)
    /// </summary>
    [JsonPropertyName("destination")]
    public GridCoordinate? Destination { get; init; }

    /// <summary>
    /// Ship owner/captain name
    /// </summary>
    [JsonPropertyName("owner")]
    public string Owner { get; init; } = string.Empty;

    /// <summary>
    /// Faction affiliation
    /// </summary>
    [JsonPropertyName("faction")]
    public string Faction { get; init; } = string.Empty;

    /// <summary>
    /// Current ship status (Active, Docked, OutOfFuel, etc.)
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Fuel efficiency rating for this ship
    /// </summary>
    [JsonPropertyName("fuelEfficiency")]
    public string FuelEfficiency { get; init; } = string.Empty;

    /// <summary>
    /// Current cargo manifest (if applicable)
    /// </summary>
    [JsonPropertyName("cargo")]
    public List<CargoItem>? Cargo { get; init; }
}

/// <summary>
/// Cargo item information
/// </summary>
public record CargoItem
{
    /// <summary>
    /// Type of cargo
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// Quantity of cargo
    /// </summary>
    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }

    /// <summary>
    /// Source location where cargo was loaded
    /// </summary>
    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    /// <summary>
    /// Destination for this cargo
    /// </summary>
    [JsonPropertyName("destination")]
    public string Destination { get; init; } = string.Empty;
}

/// <summary>
/// Legacy position format for backwards compatibility
/// </summary>
public record LegacyPosition
{
    [JsonPropertyName("x")]
    public double X { get; init; }

    [JsonPropertyName("y")]
    public double Y { get; init; }
}

/// <summary>
/// Legacy velocity format for backwards compatibility
/// </summary>
public record LegacyVelocity
{
    [JsonPropertyName("x")]
    public double X { get; init; }

    [JsonPropertyName("y")]
    public double Y { get; init; }
} 