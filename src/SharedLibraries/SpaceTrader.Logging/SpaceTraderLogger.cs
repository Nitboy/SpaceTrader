using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace SpaceTrader.Logging;

/// <summary>
/// Enhanced implementation of SpaceTrader logging with structured data support
/// Phase 8 enhancement with grid movement, audit logging, and performance metrics
/// </summary>
public class SpaceTraderLogger : ISpaceTraderLogger
{
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public SpaceTraderLogger(ILogger<SpaceTraderLogger> logger)
    {
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => _logger.BeginScope(state);
    public bool IsEnabled(LogLevel logLevel) => _logger.IsEnabled(logLevel);

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        _logger.Log(logLevel, eventId, state, exception, formatter);
    }

    public void LogAgentDecision(string agentId, string decision, object? context = null, double? confidence = null)
    {
        var logData = new
        {
            AgentId = agentId,
            Decision = decision,
            Context = context,
            Confidence = confidence,
            Timestamp = DateTime.UtcNow
        };

        _logger.LogInformation("[AGENT] {AgentId} decided: {Decision} | Confidence: {Confidence:P1} | Context: {Context}",
            agentId, decision, confidence ?? 0.0, SerializeContext(context));
    }

    public void LogGridMovement(string shipId, GridPosition from, GridPosition to, 
        int fuelConsumed, TimeSpan duration, string movementType = "standard")
    {
        var distance = Math.Abs(to.X - from.X) + Math.Abs(to.Y - from.Y); // Manhattan distance
        var efficiency = distance > 0 ? (double)fuelConsumed / distance : 0.0;

        _logger.LogInformation("[GRID_MOVEMENT] Ship {ShipId} moved from {FromPosition} to {ToPosition} | " +
            "Distance: {Distance} | Fuel: {FuelConsumed} | Efficiency: {Efficiency:F2} | Duration: {Duration}ms | Type: {MovementType}",
            shipId, from, to, distance, fuelConsumed, efficiency, duration.TotalMilliseconds, movementType);
    }

    public void LogVelocityChange(string shipId, GridVelocity previousVelocity, GridVelocity newVelocity, 
        string reason, int fuelCost)
    {
        _logger.LogInformation("[VELOCITY] Ship {ShipId} velocity changed from {PreviousVelocity} to {NewVelocity} | " +
            "Reason: {Reason} | Fuel cost: {FuelCost}",
            shipId, previousVelocity, newVelocity, reason, fuelCost);
    }

    public void LogEconomicTransaction(string transactionId, string transactionType, string location, 
        decimal amount, string currency, string? agentId = null, object? details = null)
    {
        _logger.LogInformation("[ECONOMIC_AUDIT] Transaction {TransactionId} | Type: {TransactionType} | " +
            "Location: {Location} | Amount: {Amount:C} {Currency} | Agent: {AgentId} | Details: {Details}",
            transactionId, transactionType, location, amount, currency, agentId ?? "system", SerializeContext(details));
    }

    public void LogMarketPriceChange(string commodityId, string locationId, decimal previousPrice, 
        decimal newPrice, string changeReason, DateTime timestamp)
    {
        var changePercent = previousPrice != 0 ? ((newPrice - previousPrice) / previousPrice) * 100 : 0;
        
        _logger.LogInformation("[MARKET_PRICE] {CommodityId} at {LocationId} | " +
            "Price: {PreviousPrice:C} → {NewPrice:C} ({ChangePercent:+0.00;-0.00;0.00}%) | " +
            "Reason: {ChangeReason} | Time: {Timestamp}",
            commodityId, locationId, previousPrice, newPrice, changePercent, changeReason, timestamp);
    }

    public void LogConvoyOperation(string convoyId, string operation, string route, 
        TimeSpan duration, bool success, object? metrics = null)
    {
        var level = success ? LogLevel.Information : LogLevel.Warning;
        _logger.Log(level, "[CONVOY] {ConvoyId} | Operation: {Operation} | Route: {Route} | " +
            "Duration: {Duration} | Success: {Success} | Metrics: {Metrics}",
            convoyId, operation, route, duration, success, SerializeContext(metrics));
    }

    public void LogServicePerformance(string serviceName, string operation, TimeSpan duration, 
        bool success = true, int? throughput = null, long? memoryUsage = null)
    {
        var level = success ? LogLevel.Information : LogLevel.Warning;
        _logger.Log(level, "[SERVICE_PERFORMANCE] {ServiceName}.{Operation} | " +
            "Duration: {Duration}ms | Success: {Success} | Throughput: {Throughput}/s | Memory: {MemoryUsage:N0} bytes",
            serviceName, operation, duration.TotalMilliseconds, success, throughput, memoryUsage);
    }

    public void LogTickPerformance(long tickNumber, TimeSpan processingTime, 
        int synchronizedServices, double timeScale)
    {
        _logger.LogDebug("[TICK_PERFORMANCE] Tick {TickNumber} | Processing: {ProcessingTime}ms | " +
            "Synced services: {SynchronizedServices} | Time scale: {TimeScale:F1}x",
            tickNumber, processingTime.TotalMilliseconds, synchronizedServices, timeScale);
    }

    public void LogHealthMetrics(string serviceName, HealthStatus status, 
        Dictionary<string, object>? metrics = null)
    {
        var level = status switch
        {
            HealthStatus.Healthy => LogLevel.Debug,
            HealthStatus.Warning => LogLevel.Warning,
            HealthStatus.Critical => LogLevel.Error,
            _ => LogLevel.Information
        };

        _logger.Log(level, "[HEALTH] {ServiceName} status: {Status} | Metrics: {Metrics}",
            serviceName, status, SerializeContext(metrics));
    }

    public void LogTestScenario(string testSuite, string testName, string phase, 
        bool success, object? data = null, TimeSpan? duration = null)
    {
        var level = success ? LogLevel.Information : LogLevel.Warning;
        _logger.Log(level, "[TEST_SCENARIO] {TestSuite}.{TestName} | Phase: {Phase} | " +
            "Success: {Success} | Duration: {Duration}ms | Data: {Data}",
            testSuite, testName, phase, success, duration?.TotalMilliseconds, SerializeContext(data));
    }

    public void LogSecurityEvent(string eventType, string? userId, string resource, 
        string action, bool authorized, string? reason = null)
    {
        var level = authorized ? LogLevel.Information : LogLevel.Warning;
        _logger.Log(level, "[SECURITY_AUDIT] {EventType} | User: {UserId} | Resource: {Resource} | " +
            "Action: {Action} | Authorized: {Authorized} | Reason: {Reason}",
            eventType, userId ?? "anonymous", resource, action, authorized, reason);
    }

    public void LogMonitoringEvent(string eventType, string source, object data, 
        LogLevel severity = LogLevel.Information)
    {
        _logger.Log(severity, "[MONITORING] {EventType} from {Source} | Data: {Data}",
            eventType, source, SerializeContext(data));
    }

    private string SerializeContext(object? context)
    {
        if (context == null) return "null";
        
        try
        {
            return JsonSerializer.Serialize(context, _jsonOptions);
        }
        catch
        {
            return context.ToString() ?? "null";
        }
    }
} 