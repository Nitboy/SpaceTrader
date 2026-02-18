using System.Text.Json.Serialization;

namespace SpaceTrader.Messaging.Messages;

/// <summary>
/// Time control message published by UniverseService when simulation time controls are used.
/// Notifies all services of time scale changes, pause/resume events, etc.
/// </summary>
public record TimeControlMessage
{
    /// <summary>
    /// Unique identifier for this control event
    /// </summary>
    [JsonPropertyName("controlId")]
    public string ControlId { get; init; } = string.Empty;

    /// <summary>
    /// Type of control action (start, stop, pause, resume, scale_change)
    /// </summary>
    [JsonPropertyName("action")]
    public string Action { get; init; } = string.Empty;

    /// <summary>
    /// Service or user that requested this control action
    /// </summary>
    [JsonPropertyName("requestedBy")]
    public string RequestedBy { get; init; } = string.Empty;

    /// <summary>
    /// Reason or description for this control action
    /// </summary>
    [JsonPropertyName("reason")]
    public string Reason { get; init; } = string.Empty;

    /// <summary>
    /// Previous time scale before this change
    /// </summary>
    [JsonPropertyName("previousTimeScale")]
    public double PreviousTimeScale { get; init; }

    /// <summary>
    /// New time scale after this change
    /// </summary>
    [JsonPropertyName("newTimeScale")]
    public double NewTimeScale { get; init; }

    /// <summary>
    /// Whether simulation is currently paused
    /// </summary>
    [JsonPropertyName("isPaused")]
    public bool IsPaused { get; init; }

    /// <summary>
    /// Current simulation tick when this control was applied
    /// </summary>
    [JsonPropertyName("simulationTick")]
    public long SimulationTick { get; init; }

    /// <summary>
    /// Simulation time when this control was applied
    /// </summary>
    [JsonPropertyName("simulationTime")]
    public DateTime SimulationTime { get; init; }

    /// <summary>
    /// Real-world time when this control was applied
    /// </summary>
    [JsonPropertyName("realTime")]
    public DateTime RealTime { get; init; }

    /// <summary>
    /// Timestamp when this message was published (Unix milliseconds)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    /// <summary>
    /// Additional parameters for the control action
    /// </summary>
    [JsonPropertyName("parameters")]
    public Dictionary<string, object>? Parameters { get; init; }

    /// <summary>
    /// Expected effects or warnings about this control action
    /// </summary>
    [JsonPropertyName("effects")]
    public List<string>? Effects { get; init; }
}

/// <summary>
/// Time control action types
/// </summary>
public static class TimeControlActions
{
    /// <summary>
    /// Simulation is starting
    /// </summary>
    public const string Start = "start";

    /// <summary>
    /// Simulation is stopping
    /// </summary>
    public const string Stop = "stop";

    /// <summary>
    /// Simulation is being paused
    /// </summary>
    public const string Pause = "pause";

    /// <summary>
    /// Simulation is being resumed
    /// </summary>
    public const string Resume = "resume";

    /// <summary>
    /// Time scale is being changed
    /// </summary>
    public const string ScaleChange = "scale_change";

    /// <summary>
    /// Emergency stop requested
    /// </summary>
    public const string EmergencyStop = "emergency_stop";

    /// <summary>
    /// Time synchronization checkpoint
    /// </summary>
    public const string Checkpoint = "checkpoint";
} 