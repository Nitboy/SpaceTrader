using Microsoft.Extensions.Logging;

namespace SpaceTrader.Logging;

/// <summary>
/// Enhanced logging interface for SpaceTrader services
/// Provides structured logging for grid movement, economic audit trails, and performance metrics
/// Phase 8 enhancement following CodeAIBehavior consolidation patterns
/// </summary>
public interface ISpaceTraderLogger : ILogger
{
    /// <summary>
    /// Log an agent decision with context and confidence metrics
    /// </summary>
    void LogAgentDecision(string agentId, string decision, object? context = null, double? confidence = null);

    /// <summary>
    /// Log a grid-based movement event with fuel efficiency tracking
    /// </summary>
    void LogGridMovement(string shipId, GridPosition from, GridPosition to, 
        int fuelConsumed, TimeSpan duration, string movementType = "standard");

    /// <summary>
    /// Log velocity changes in the grid system
    /// </summary>
    void LogVelocityChange(string shipId, GridVelocity previousVelocity, GridVelocity newVelocity, 
        string reason, int fuelCost);

    /// <summary>
    /// Log an economic transaction for audit purposes
    /// </summary>
    void LogEconomicTransaction(string transactionId, string transactionType, string location, 
        decimal amount, string currency, string? agentId = null, object? details = null);

    /// <summary>
    /// Log market price changes with historical context
    /// </summary>
    void LogMarketPriceChange(string commodityId, string locationId, decimal previousPrice, 
        decimal newPrice, string changeReason, DateTime timestamp);

    /// <summary>
    /// Log convoy operations and performance
    /// </summary>
    void LogConvoyOperation(string convoyId, string operation, string route, 
        TimeSpan duration, bool success, object? metrics = null);

    /// <summary>
    /// Log service performance metrics with detailed context
    /// </summary>
    void LogServicePerformance(string serviceName, string operation, TimeSpan duration, 
        bool success = true, int? throughput = null, long? memoryUsage = null);

    /// <summary>
    /// Log simulation tick performance and synchronization
    /// </summary>
    void LogTickPerformance(long tickNumber, TimeSpan processingTime, 
        int synchronizedServices, double timeScale);

    /// <summary>
    /// Log system health metrics
    /// </summary>
    void LogHealthMetrics(string serviceName, HealthStatus status, 
        Dictionary<string, object>? metrics = null);

    /// <summary>
    /// Log testing scenario events with enhanced context
    /// </summary>
    void LogTestScenario(string testSuite, string testName, string phase, 
        bool success, object? data = null, TimeSpan? duration = null);

    /// <summary>
    /// Log security events and audit trails
    /// </summary>
    void LogSecurityEvent(string eventType, string? userId, string resource, 
        string action, bool authorized, string? reason = null);

    /// <summary>
    /// Log real-time monitoring events for ConsoleMonitorService integration
    /// </summary>
    void LogMonitoringEvent(string eventType, string source, object data, 
        LogLevel severity = LogLevel.Information);
}

/// <summary>
/// Grid position for structured movement logging
/// </summary>
public record GridPosition(int X, int Y)
{
    public override string ToString() => $"({X},{Y})";
}

/// <summary>
/// Grid velocity for movement tracking
/// </summary>
public record GridVelocity(int DeltaX, int DeltaY)
{
    public override string ToString() => $"velocity({DeltaX},{DeltaY})";
}

/// <summary>
/// Health status enumeration for service monitoring
/// </summary>
public enum HealthStatus
{
    Healthy,
    Warning,
    Critical,
    Unknown
} 