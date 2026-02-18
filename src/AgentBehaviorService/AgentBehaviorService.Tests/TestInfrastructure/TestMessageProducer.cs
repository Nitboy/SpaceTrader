using SpaceTrader.Messaging.Messages;
using SpaceTrader.Messaging.Producers;

namespace AgentBehaviorService.Tests.Integration;

/// <summary>
/// Test implementation of message producer for integration testing
/// </summary>
public class TestMessageProducer : IMessageProducer
{
    private readonly List<AgentUpdateMessage> _publishedAgentUpdates = new();
    private readonly List<PositionUpdateMessage> _publishedPositionUpdates = new();
    private readonly List<SimulationTickMessage> _publishedTickMessages = new();
    private readonly List<TimeControlMessage> _publishedTimeControlMessages = new();

    public async Task PublishPositionUpdateAsync(PositionUpdateMessage message, string? key = null)
    {
        _publishedPositionUpdates.Add(message);
        await Task.CompletedTask;
    }

    public async Task PublishAgentUpdateAsync(AgentUpdateMessage message, string? key = null)
    {
        _publishedAgentUpdates.Add(message);
        await Task.CompletedTask;
    }

    public async Task PublishSimulationTickAsync(SimulationTickMessage message, string? key = null)
    {
        _publishedTickMessages.Add(message);
        await Task.CompletedTask;
    }

    public async Task PublishTimeControlAsync(TimeControlMessage message, string? key = null)
    {
        _publishedTimeControlMessages.Add(message);
        await Task.CompletedTask;
    }

    // Additional interface methods (simplified for testing)
    public async Task PublishMessageAsync<T>(string topic, T message, string? key = null) where T : class
    {
        await Task.CompletedTask; // No-op for testing
    }

    public async Task PublishBatchAsync<T>(string topic, IEnumerable<(T message, string? key)> messages) where T : class
    {
        await Task.CompletedTask; // No-op for testing
    }

    public void Flush(TimeSpan timeout)
    {
        // No-op for testing
    }

    public bool IsValidTopic(string topic)
    {
        return true; // Accept all topics for testing
    }

    public string[] GetRelevantTopics()
    {
        return new[] { "agent-updates", "position-updates", "simulation-ticks", "time-control" };
    }

    // Test helper methods
    public List<AgentUpdateMessage> GetPublishedAgentUpdates() => _publishedAgentUpdates.ToList();
    public List<PositionUpdateMessage> GetPublishedPositionUpdates() => _publishedPositionUpdates.ToList();
    public List<SimulationTickMessage> GetPublishedTickMessages() => _publishedTickMessages.ToList();
    public List<TimeControlMessage> GetPublishedTimeControlMessages() => _publishedTimeControlMessages.ToList();

    public void ClearPublishedMessages()
    {
        _publishedAgentUpdates.Clear();
        _publishedPositionUpdates.Clear();
        _publishedTickMessages.Clear();
        _publishedTimeControlMessages.Clear();
    }

    public void Dispose()
    {
        // No-op for testing
    }
} 