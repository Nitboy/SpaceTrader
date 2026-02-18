namespace ConsoleMonitorService.Configuration;

/// <summary>
/// Main configuration for ConsoleMonitorService
/// Follows CodeAIBehavior patterns with JSON-driven configuration
/// </summary>
public class ConsoleMonitorConfiguration
{
    public const string SectionName = "ConsoleMonitorService";
    
    /// <summary>
    /// Kafka connection and consumption settings
    /// </summary>
    public KafkaConfiguration Kafka { get; set; } = new();
    
    /// <summary>
    /// Topics to subscribe to with their configurations
    /// </summary>
    public Dictionary<string, TopicConfiguration> Topics { get; set; } = new();
    
    /// <summary>
    /// Display and formatting settings
    /// </summary>
    public DisplayConfiguration Display { get; set; } = new();
    
    /// <summary>
    /// Debug and logging settings
    /// </summary>
    public DebugConfiguration Debug { get; set; } = new();
}

/// <summary>
/// Kafka-specific configuration settings
/// </summary>
public class KafkaConfiguration
{
    /// <summary>
    /// Kafka bootstrap servers
    /// </summary>
    public string BootstrapServers { get; set; } = "localhost:9092";
    
    /// <summary>
    /// Consumer group ID for this console monitor instance
    /// </summary>
    public string GroupId { get; set; } = "spacetrader-console-monitor";
    
    /// <summary>
    /// Auto offset reset behavior
    /// </summary>
    public Confluent.Kafka.AutoOffsetReset AutoOffsetReset { get; set; } = Confluent.Kafka.AutoOffsetReset.Latest;
    
    /// <summary>
    /// Consumer timeout in milliseconds
    /// </summary>
    public int ConsumeTimeoutMs { get; set; } = 1000;
    
    /// <summary>
    /// Maximum retry attempts for failed operations
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;
    
    /// <summary>
    /// Retry delay in milliseconds
    /// </summary>
    public int RetryDelayMs { get; set; } = 1000;
}

/// <summary>
/// Topic-specific configuration
/// </summary>
public class TopicConfiguration
{
    /// <summary>
    /// Whether to consume messages from this topic
    /// </summary>
    public bool Enabled { get; set; } = true;
    
    /// <summary>
    /// Display name for the topic
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;
    
    /// <summary>
    /// Expected message format (json, text, binary)
    /// </summary>
    public string MessageFormat { get; set; } = "json";
    
    /// <summary>
    /// Priority level for display (1-10, higher = more important)
    /// </summary>
    public int Priority { get; set; } = 5;
    
    /// <summary>
    /// Color theme for console display
    /// </summary>
    public string ColorTheme { get; set; } = "default";
}

/// <summary>
/// Display and formatting configuration
/// </summary>
public class DisplayConfiguration
{
    /// <summary>
    /// Enable message filtering
    /// </summary>
    public bool EnableFiltering { get; set; } = false;
    
    /// <summary>
    /// Topics to include in filtering (empty = all topics)
    /// </summary>
    public List<string> TopicFilters { get; set; } = new();
    
    /// <summary>
    /// Show position update messages
    /// </summary>
    public bool ShowPositionUpdates { get; set; } = true;
    
    /// <summary>
    /// Show simulation tick messages
    /// </summary>
    public bool ShowSimulationTicks { get; set; } = true;
    
    /// <summary>
    /// Show market update messages
    /// </summary>
    public bool ShowMarketUpdates { get; set; } = true;
    
    /// <summary>
    /// Show agent decision messages
    /// </summary>
    public bool ShowAgentDecisions { get; set; } = true;
    
    /// <summary>
    /// Show time control messages
    /// </summary>
    public bool ShowTimeControl { get; set; } = true;
    
    /// <summary>
    /// Show generic/unknown messages
    /// </summary>
    public bool ShowGenericMessages { get; set; } = true;
    
    /// <summary>
    /// Show detailed reasoning for agent decisions
    /// </summary>
    public bool ShowDetailedReasons { get; set; } = false;
    
    /// <summary>
    /// Show real-time statistics
    /// </summary>
    public bool ShowStatistics { get; set; } = true;
    
    /// <summary>
    /// Statistics update interval in seconds
    /// </summary>
    public int StatisticsIntervalSeconds { get; set; } = 10;
    
    /// <summary>
    /// Show help information on startup
    /// </summary>
    public bool ShowHelp { get; set; } = true;
    
    /// <summary>
    /// Maximum number of messages to display per second (rate limiting)
    /// </summary>
    public int MaxMessagesPerSecond { get; set; } = 100;
    
    /// <summary>
    /// Console buffer size in lines
    /// </summary>
    public int ConsoleBufferSize { get; set; } = 1000;
}

/// <summary>
/// Debug and logging configuration
/// </summary>
public class DebugConfiguration
{
    /// <summary>
    /// Log raw Kafka messages for debugging
    /// </summary>
    public bool LogRawMessages { get; set; } = false;
    
    /// <summary>
    /// Log Kafka consumer statistics
    /// </summary>
    public bool LogKafkaStatistics { get; set; } = false;
    
    /// <summary>
    /// Log parsing errors in detail
    /// </summary>
    public bool LogParsingErrors { get; set; } = true;
    
    /// <summary>
    /// Save messages to file for analysis
    /// </summary>
    public bool SaveMessagesToFile { get; set; } = false;
    
    /// <summary>
    /// File path for saved messages
    /// </summary>
    public string SaveFilePath { get; set; } = "logs/messages.json";
    
    /// <summary>
    /// Enable performance profiling
    /// </summary>
    public bool EnableProfiling { get; set; } = false;
    
    /// <summary>
    /// Profiling sample rate (0.0 to 1.0)
    /// </summary>
    public double ProfilingSampleRate { get; set; } = 0.1;
} 