using TestOrchestrator.Infrastructure;

namespace TestOrchestrator.Scenarios;

/// <summary>
/// Base interface for cross-service test scenarios
/// </summary>
public interface ITestScenario
{
    /// <summary>
    /// Unique identifier for the scenario
    /// </summary>
    string ScenarioId { get; }
    
    /// <summary>
    /// Human-readable name for the scenario
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Description of what this scenario tests
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Services required for this scenario
    /// </summary>
    string[] RequiredServices { get; }
    
    /// <summary>
    /// Expected duration for the scenario
    /// </summary>
    TimeSpan ExpectedDuration { get; }
    
    /// <summary>
    /// Setup the scenario with initial data and configuration
    /// </summary>
    Task SetupAsync(IServiceOrchestrator orchestrator);
    
    /// <summary>
    /// Execute the main scenario logic
    /// </summary>
    Task<ScenarioResult> ExecuteAsync(IServiceOrchestrator orchestrator);
    
    /// <summary>
    /// Validate the scenario results
    /// </summary>
    Task<ValidationResult> ValidateAsync(IServiceOrchestrator orchestrator, ScenarioResult result);
    
    /// <summary>
    /// Cleanup scenario resources
    /// </summary>
    Task CleanupAsync(IServiceOrchestrator orchestrator);
}

/// <summary>
/// Result of scenario execution
/// </summary>
public record ScenarioResult
{
    public string ScenarioId { get; init; } = string.Empty;
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public TimeSpan Duration => EndTime - StartTime;
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public Dictionary<string, object> Metrics { get; init; } = new();
    public List<string> LogEntries { get; init; } = new();
}

/// <summary>
/// Result of scenario validation
/// </summary>
public record ValidationResult
{
    public bool IsValid { get; init; }
    public List<string> Errors { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
    public Dictionary<string, object> ValidationMetrics { get; init; } = new();
} 