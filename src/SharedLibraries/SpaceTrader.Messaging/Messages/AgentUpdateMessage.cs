using System.Text.Json.Serialization;
using SpaceTrader.Common;

namespace SpaceTrader.Messaging.Messages;

/// <summary>
/// Agent update message published by AgentBehaviorService when agent state or decisions change.
/// Includes grid-based position data for the new movement system.
/// </summary>
public record AgentUpdateMessage
{
    /// <summary>
    /// Unique identifier for the agent
    /// </summary>
    [JsonPropertyName("agentId")]
    public string AgentId { get; init; } = string.Empty;

    /// <summary>
    /// Agent display name
    /// </summary>
    [JsonPropertyName("agentName")]
    public string AgentName { get; init; } = string.Empty;

    /// <summary>
    /// Timestamp when this update was generated (Unix milliseconds)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    /// <summary>
    /// Type of update (Decision, StateChange, LocationUpdate, etc.)
    /// </summary>
    [JsonPropertyName("updateType")]
    public string UpdateType { get; init; } = string.Empty;

    /// <summary>
    /// Agent's current grid position
    /// </summary>
    [JsonPropertyName("gridPosition")]
    public GridCoordinate? GridPosition { get; init; }

    /// <summary>
    /// Agent's current location name (Duren Star, Orbus Vicinity, Duren's Belt, etc.)
    /// </summary>
    [JsonPropertyName("location")]
    public string Location { get; init; } = string.Empty;

    /// <summary>
    /// Agent's current ship information
    /// </summary>
    [JsonPropertyName("shipInfo")]
    public AgentShipInfo? ShipInfo { get; init; }

    /// <summary>
    /// Agent's current mission information
    /// </summary>
    [JsonPropertyName("missionInfo")]
    public AgentMissionInfo? MissionInfo { get; init; }

    /// <summary>
    /// Agent decision details (if this is a decision update)
    /// </summary>
    [JsonPropertyName("decision")]
    public AgentDecision? Decision { get; init; }

    /// <summary>
    /// Agent's faction affiliation
    /// </summary>
    [JsonPropertyName("faction")]
    public string Faction { get; init; } = string.Empty;

    /// <summary>
    /// Agent's current credits/funds
    /// </summary>
    [JsonPropertyName("credits")]
    public decimal Credits { get; init; }

    /// <summary>
    /// Additional context data
    /// </summary>
    [JsonPropertyName("context")]
    public Dictionary<string, object>? Context { get; init; }
}

/// <summary>
/// Agent ship information for updates
/// </summary>
public record AgentShipInfo
{
    /// <summary>
    /// Ship unique identifier
    /// </summary>
    [JsonPropertyName("shipId")]
    public string ShipId { get; init; } = string.Empty;

    /// <summary>
    /// Ship name
    /// </summary>
    [JsonPropertyName("shipName")]
    public string ShipName { get; init; } = string.Empty;

    /// <summary>
    /// Ship type (Fighter, Freighter, etc.)
    /// </summary>
    [JsonPropertyName("shipType")]
    public ShipType ShipType { get; init; }

    /// <summary>
    /// Current fuel level
    /// </summary>
    [JsonPropertyName("fuel")]
    public int Fuel { get; init; }

    /// <summary>
    /// Current grid position of the ship
    /// </summary>
    [JsonPropertyName("gridPosition")]
    public GridCoordinate? GridPosition { get; init; }

    /// <summary>
    /// Current grid velocity of the ship
    /// </summary>
    [JsonPropertyName("gridVelocity")]
    public GridVelocity? GridVelocity { get; init; }

    /// <summary>
    /// Movement target (if any)
    /// </summary>
    [JsonPropertyName("target")]
    public GridCoordinate? Target { get; init; }

    /// <summary>
    /// Ship status (Active, Docked, OutOfFuel, etc.)
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;
}

/// <summary>
/// Agent mission information
/// </summary>
public record AgentMissionInfo
{
    /// <summary>
    /// Mission unique identifier
    /// </summary>
    [JsonPropertyName("missionId")]
    public string MissionId { get; init; } = string.Empty;

    /// <summary>
    /// Mission type (Trade, Exploration, Combat, etc.)
    /// </summary>
    [JsonPropertyName("missionType")]
    public string MissionType { get; init; } = string.Empty;

    /// <summary>
    /// Mission status (Active, Completed, Failed, etc.)
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Mission target location (grid coordinates)
    /// </summary>
    [JsonPropertyName("targetLocation")]
    public GridCoordinate? TargetLocation { get; init; }

    /// <summary>
    /// Mission target location name
    /// </summary>
    [JsonPropertyName("targetLocationName")]
    public string TargetLocationName { get; init; } = string.Empty;

    /// <summary>
    /// Mission progress (0.0 to 1.0)
    /// </summary>
    [JsonPropertyName("progress")]
    public double Progress { get; init; }

    /// <summary>
    /// Estimated mission completion time
    /// </summary>
    [JsonPropertyName("estimatedCompletion")]
    public DateTime? EstimatedCompletion { get; init; }
}

/// <summary>
/// Agent decision information
/// </summary>
public record AgentDecision
{
    /// <summary>
    /// Decision type (Move, Trade, Explore, etc.)
    /// </summary>
    [JsonPropertyName("decisionType")]
    public string DecisionType { get; init; } = string.Empty;

    /// <summary>
    /// Decision description
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// AI confidence in this decision (0.0 to 1.0)
    /// </summary>
    [JsonPropertyName("confidence")]
    public double Confidence { get; init; }

    /// <summary>
    /// Reasoning behind the decision
    /// </summary>
    [JsonPropertyName("reasoning")]
    public string Reasoning { get; init; } = string.Empty;

    /// <summary>
    /// Target of the decision (grid coordinates for movement decisions)
    /// </summary>
    [JsonPropertyName("target")]
    public GridCoordinate? Target { get; init; }

    /// <summary>
    /// Expected outcome or result
    /// </summary>
    [JsonPropertyName("expectedOutcome")]
    public string ExpectedOutcome { get; init; } = string.Empty;

    /// <summary>
    /// Decision parameters and context
    /// </summary>
    [JsonPropertyName("parameters")]
    public Dictionary<string, object>? Parameters { get; init; }
} 