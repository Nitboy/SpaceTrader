using System.Text.Json.Serialization;

namespace AgentBehaviorService.Models;

/// <summary>
/// Represents a ship assigned to a specific route by an agent
/// </summary>
public class ShipRouteAssignment
{
    [JsonPropertyName("assignment_id")]
    public string AssignmentId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("agent_id")]
    public required string AgentId { get; set; }

    [JsonPropertyName("ship_id")]
    public required string ShipId { get; set; }

    [JsonPropertyName("route")]
    public required ShipRoute Route { get; set; }

    [JsonPropertyName("assignment_date")]
    public DateTime AssignmentDate { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("status")]
    public ShipAssignmentStatus Status { get; set; } = ShipAssignmentStatus.Active;

    [JsonPropertyName("cargo_type")]
    public required string CargoType { get; set; }

    [JsonPropertyName("last_updated")]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Represents a simple route between two locations
/// </summary>
public class ShipRoute
{
    [JsonPropertyName("route_id")]
    public string RouteId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("origin")]
    public required string Origin { get; set; }

    [JsonPropertyName("destination")]
    public required string Destination { get; set; }

    [JsonPropertyName("route_type")]
    public RouteType RouteType { get; set; }

    [JsonPropertyName("estimated_travel_time")]
    public float EstimatedTravelTime { get; set; }

    [JsonPropertyName("fuel_cost")]
    public float FuelCost { get; set; }

    [JsonPropertyName("priority")]
    public RoutePriority Priority { get; set; } = RoutePriority.Normal;
}

/// <summary>
/// Ship assignment status
/// </summary>
public enum ShipAssignmentStatus
{
    Active,
    Paused,
    Completed,
    Cancelled
}

/// <summary>
/// Types of routes
/// </summary>
public enum RouteType
{
    Mining,      // Mining site to market
    Supply,      // Market to station/colony
    Hauling,     // General cargo transport
    Fuel         // Fuel delivery
}

/// <summary>
/// Route priority levels
/// </summary>
public enum RoutePriority
{
    Low,
    Normal,
    High,
    Critical
} 