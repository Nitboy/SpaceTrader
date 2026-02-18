namespace TestOrchestrator.Infrastructure;

/// <summary>
/// Interface for orchestrating services during test scenarios
/// </summary>
public interface IServiceOrchestrator
{
    /// <summary>
    /// Start required services in dependency order
    /// </summary>
    Task StartServicesAsync(string[] serviceNames);
    
    /// <summary>
    /// Stop all running services
    /// </summary>
    Task StopAllServicesAsync();
    
    /// <summary>
    /// Check if a service is healthy and ready
    /// </summary>
    Task<bool> IsServiceHealthyAsync(string serviceName);
    
    /// <summary>
    /// Wait for a service to become healthy
    /// </summary>
    Task WaitForServiceHealthyAsync(string serviceName, TimeSpan timeout);
    
    /// <summary>
    /// Send a message to a Kafka topic
    /// </summary>
    Task PublishMessageAsync(string topic, string key, string message);
    
    /// <summary>
    /// Subscribe to a Kafka topic and return messages
    /// </summary>
    Task<List<string>> ConsumeMessagesAsync(string topic, TimeSpan timeout);
    
    /// <summary>
    /// Make HTTP request to a service
    /// </summary>
    Task<HttpResponseMessage> SendHttpRequestAsync(string serviceName, string endpoint, HttpMethod method, string? content = null);
    
    /// <summary>
    /// Get service metrics
    /// </summary>
    Task<Dictionary<string, object>> GetServiceMetricsAsync(string serviceName);
    
    /// <summary>
    /// Reset service state (clear data, restart if needed)
    /// </summary>
    Task ResetServiceStateAsync(string serviceName);
} 