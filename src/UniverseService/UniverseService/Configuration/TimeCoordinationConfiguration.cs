namespace UniverseService.Configuration;

/// <summary>
/// Configuration settings for time coordination service
/// </summary>
public class TimeCoordinationConfiguration
{
    public const string SectionName = "TimeCoordination";
    
    /// <summary>
    /// Base tick interval in milliseconds (default: 1000ms = 1 second)
    /// </summary>
    public int TickIntervalMs { get; set; } = 1000;
    
    /// <summary>
    /// Default time scale multiplier (1.0 = real-time, >1.0 = accelerated)
    /// </summary>
    public double DefaultTimeScale { get; set; } = 1.0;
    
    /// <summary>
    /// Maximum allowed time scale for safety
    /// </summary>
    public double MaxTimeScale { get; set; } = 1000.0;
    
    /// <summary>
    /// Whether to start the service in paused state
    /// </summary>
    public bool StartPaused { get; set; } = false;
    
    /// <summary>
    /// Kafka topic name for simulation ticks
    /// </summary>
    public string TickTopic { get; set; } = "simulation-ticks";
    
    /// <summary>
    /// Kafka topic name for time control events
    /// </summary>
    public string TimeControlTopic { get; set; } = "time-control-events";
    
    /// <summary>
    /// Enable high-precision timing for time-critical operations
    /// </summary>
    public bool HighPrecisionTiming { get; set; } = true;
    
    /// <summary>
    /// Performance monitoring settings
    /// </summary>
    public PerformanceMonitoringSettings Performance { get; set; } = new();
}

/// <summary>
/// Performance monitoring configuration
/// </summary>
public class PerformanceMonitoringSettings
{
    /// <summary>
    /// Enable performance metrics collection
    /// </summary>
    public bool Enabled { get; set; } = true;
    
    /// <summary>
    /// Metrics reporting interval in seconds
    /// </summary>
    public int ReportingIntervalSeconds { get; set; } = 60;
    
    /// <summary>
    /// Maximum acceptable processing latency in milliseconds
    /// </summary>
    public int MaxProcessingLatencyMs { get; set; } = 100;
    
    /// <summary>
    /// Warning threshold for latency in milliseconds
    /// </summary>
    public int LatencyWarningThresholdMs { get; set; } = 50;
} 