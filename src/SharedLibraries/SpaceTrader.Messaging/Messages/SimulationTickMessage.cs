using System.Text.Json.Serialization;

namespace SpaceTrader.Messaging.Messages;

/// <summary>
/// Simulation tick message published by UniverseService TimeCoordinationService.
/// Provides master clock synchronization across all SpaceTrader services.
/// </summary>
public record SimulationTickMessage
{
    /// <summary>
    /// Unique identifier for this tick
    /// </summary>
    [JsonPropertyName("tickId")]
    public string TickId { get; init; } = string.Empty;

    /// <summary>
    /// Sequential tick number since simulation start
    /// </summary>
    [JsonPropertyName("tickNumber")]
    public long TickNumber { get; init; }

    /// <summary>
    /// Simulation time (adjusted for time scale)
    /// </summary>
    [JsonPropertyName("simulationTime")]
    public DateTime SimulationTime { get; init; }

    /// <summary>
    /// Real-world time when this tick was generated
    /// </summary>
    [JsonPropertyName("realTime")]
    public DateTime RealTime { get; init; }

    /// <summary>
    /// Current simulation time scale (1.0 = real-time, >1.0 = accelerated)
    /// </summary>
    [JsonPropertyName("timeScale")]
    public double TimeScale { get; init; }

    /// <summary>
    /// Delta time for this tick (typically 1.0 second simulation time)
    /// </summary>
    [JsonPropertyName("deltaTime")]
    public double DeltaTime { get; init; }

    /// <summary>
    /// Performance metrics for this tick
    /// </summary>
    [JsonPropertyName("performance")]
    public TickPerformanceInfo Performance { get; init; } = new();

    /// <summary>
    /// Events scheduled to trigger on this tick
    /// </summary>
    [JsonPropertyName("scheduledEvents")]
    public List<ScheduledEventInfo> ScheduledEvents { get; init; } = new();

    /// <summary>
    /// Timestamp when this message was published (Unix milliseconds)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }
}

/// <summary>
/// Performance information for tick processing
/// </summary>
public record TickPerformanceInfo
{
    /// <summary>
    /// Time taken to process this tick
    /// </summary>
    [JsonPropertyName("processingLatency")]
    public TimeSpan ProcessingLatency { get; init; }

    /// <summary>
    /// Time taken to distribute tick messages
    /// </summary>
    [JsonPropertyName("distributionLatency")]
    public TimeSpan DistributionLatency { get; init; }

    /// <summary>
    /// Number of services synchronized on this tick
    /// </summary>
    [JsonPropertyName("serviceSyncCount")]
    public int ServiceSyncCount { get; init; }

    /// <summary>
    /// Memory usage during tick processing (bytes)
    /// </summary>
    [JsonPropertyName("memoryUsage")]
    public long? MemoryUsage { get; init; }

    /// <summary>
    /// CPU usage percentage during tick processing
    /// </summary>
    [JsonPropertyName("cpuUsage")]
    public double? CpuUsage { get; init; }
}

/// <summary>
/// Information about events scheduled for this tick
/// </summary>
public record ScheduledEventInfo
{
    /// <summary>
    /// Unique identifier for the event
    /// </summary>
    [JsonPropertyName("eventId")]
    public string EventId { get; init; } = string.Empty;

    /// <summary>
    /// Time when this event should trigger
    /// </summary>
    [JsonPropertyName("triggerTime")]
    public DateTime TriggerTime { get; init; }

    /// <summary>
    /// Services that should receive this event
    /// </summary>
    [JsonPropertyName("targetServices")]
    public List<string> TargetServices { get; init; } = new();

    /// <summary>
    /// Event data payload
    /// </summary>
    [JsonPropertyName("eventData")]
    public Dictionary<string, object> EventData { get; init; } = new();

    /// <summary>
    /// Event type or category
    /// </summary>
    [JsonPropertyName("eventType")]
    public string EventType { get; init; } = string.Empty;

    /// <summary>
    /// Priority level for event processing
    /// </summary>
    [JsonPropertyName("priority")]
    public int Priority { get; init; }
} 