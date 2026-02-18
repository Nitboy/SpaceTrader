using System.Text.Json;
using System.Text.Json.Serialization;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using SpaceTrader.Messaging.Messages;
using SpaceTrader.Messaging.Topics;

namespace SpaceTrader.Messaging.Consumers;

/// <summary>
/// Standardized Kafka message consumer for SpaceTrader services.
/// Handles grid coordinate deserialization and provides type-safe message handling.
/// </summary>
public class MessageConsumer : IMessageConsumer, IDisposable
{
    private readonly IConsumer<string, string> _consumer;
    private readonly ILogger<MessageConsumer> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly Dictionary<string, Func<string, string, string, Task>> _messageHandlers;
    private bool _disposed = false;
    private Task? _consumeTask;

    public MessageConsumer(IConsumer<string, string> consumer, ILogger<MessageConsumer> logger)
    {
        _consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cancellationTokenSource = new CancellationTokenSource();
        _messageHandlers = new Dictionary<string, Func<string, string, string, Task>>();
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    /// <summary>
    /// Subscribes to topics and starts consuming messages
    /// </summary>
    public async Task StartAsync(IEnumerable<string> topics)
    {
        ThrowIfDisposed();

        var topicList = topics.ToList();
        
        // Validate topics
        var invalidTopics = topicList.Where(t => !SpaceTraderTopics.GetAllTopics().Contains(t)).ToList();
        if (invalidTopics.Any())
        {
            _logger.LogWarning("Invalid topics requested: {InvalidTopics}", string.Join(", ", invalidTopics));
        }

        _consumer.Subscribe(topicList);
        _logger.LogInformation("Subscribed to topics: {Topics}", string.Join(", ", topicList));

        _consumeTask = Task.Run(async () => await ConsumeLoop(_cancellationTokenSource.Token));
        
        await Task.Delay(100); // Give consumer a moment to start
    }

    /// <summary>
    /// Registers a handler for position update messages
    /// </summary>
    public void OnPositionUpdate(Func<PositionUpdateMessage, Task> handler)
    {
        RegisterMessageHandler<PositionUpdateMessage>(SpaceTraderTopics.PositionUpdates, handler);
    }

    /// <summary>
    /// Registers a handler for agent update messages
    /// </summary>
    public void OnAgentUpdate(Func<AgentUpdateMessage, Task> handler)
    {
        RegisterMessageHandler<AgentUpdateMessage>(SpaceTraderTopics.AgentUpdates, handler);
    }

    /// <summary>
    /// Registers a handler for simulation tick messages
    /// </summary>
    public void OnSimulationTick(Func<SimulationTickMessage, Task> handler)
    {
        RegisterMessageHandler<SimulationTickMessage>(SpaceTraderTopics.SimulationTicks, handler);
    }

    /// <summary>
    /// Registers a handler for time control messages
    /// </summary>
    public void OnTimeControl(Func<TimeControlMessage, Task> handler)
    {
        RegisterMessageHandler<TimeControlMessage>(SpaceTraderTopics.TimeControlEvents, handler);
    }

    /// <summary>
    /// Registers a generic message handler for a specific topic
    /// </summary>
    public void OnMessage<T>(string topic, Func<T, Task> handler) where T : class
    {
        RegisterMessageHandler<T>(topic, handler);
    }

    /// <summary>
    /// Registers a raw message handler that receives topic, key, and value
    /// </summary>
    public void OnRawMessage(string topic, Func<string, string, string, Task> handler)
    {
        _messageHandlers[topic] = handler;
        _logger.LogDebug("Registered raw message handler for topic {Topic}", topic);
    }

    /// <summary>
    /// Stops consuming messages
    /// </summary>
    public async Task StopAsync()
    {
        if (_disposed) return;

        _logger.LogInformation("Stopping message consumer");
        
        _cancellationTokenSource.Cancel();
        
        if (_consumeTask != null)
        {
            try
            {
                await _consumeTask;
            }
            catch (OperationCanceledException)
            {
                // Expected when cancelling
            }
        }

        _consumer.Close();
        _logger.LogInformation("Message consumer stopped");
    }

    private void RegisterMessageHandler<T>(string topic, Func<T, Task> handler) where T : class
    {
        _messageHandlers[topic] = async (topicName, key, value) =>
        {
            try
            {
                var message = JsonSerializer.Deserialize<T>(value, _jsonOptions);
                if (message != null)
                {
                    await handler(message);
                }
                else
                {
                    _logger.LogWarning("Failed to deserialize message from topic {Topic} with key {Key}", topicName, key);
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize {MessageType} from topic {Topic} with key {Key}", 
                    typeof(T).Name, topicName, key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling {MessageType} from topic {Topic} with key {Key}", 
                    typeof(T).Name, topicName, key);
            }
        };

        _logger.LogDebug("Registered typed message handler for {MessageType} on topic {Topic}", typeof(T).Name, topic);
    }

    private async Task ConsumeLoop(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(cancellationToken);
                    
                    if (consumeResult?.Message != null)
                    {
                        await ProcessMessage(consumeResult);
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming message: {ErrorReason}", ex.Error.Reason);
                    
                    if (ex.Error.IsFatal)
                    {
                        _logger.LogCritical("Fatal Kafka error, stopping consumer");
                        break;
                    }
                }
                catch (OperationCanceledException)
                {
                    // Expected during shutdown
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error in consume loop");
                    await Task.Delay(1000, cancellationToken); // Brief delay before retrying
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected during shutdown
        }
        finally
        {
            _logger.LogDebug("Consume loop ended");
        }
    }

    private async Task ProcessMessage(ConsumeResult<string, string> consumeResult)
    {
        var topic = consumeResult.Topic;
        var key = consumeResult.Message.Key ?? "";
        var value = consumeResult.Message.Value ?? "";

        _logger.LogTrace("Processing message from topic {Topic} with key {Key}", topic, key);

        // Check if we have a handler for this topic
        if (_messageHandlers.TryGetValue(topic, out var handler))
        {
            try
            {
                await handler(topic, key, value);
                
                // Commit offset after successful processing
                _consumer.Commit(consumeResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message from topic {Topic} with key {Key}", topic, key);
                // Don't commit offset on error - message will be reprocessed
            }
        }
        else
        {
            _logger.LogDebug("No handler registered for topic {Topic}, skipping message", topic);
            _consumer.Commit(consumeResult); // Still commit to avoid reprocessing
        }
    }

    /// <summary>
    /// Gets statistics about message consumption
    /// </summary>
    public ConsumerStatistics GetStatistics()
    {
        ThrowIfDisposed();
        return new ConsumerStatistics
        {
            AssignedPartitions = _consumer.Assignment?.Count ?? 0,
            ConsumerGroupId = _consumer.Name,
            RegisteredHandlers = _messageHandlers.Count,
            IsSubscribed = _consumer.Subscription?.Any() == true
        };
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(MessageConsumer));
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                _cancellationTokenSource.Cancel();
                _consumeTask?.Wait(TimeSpan.FromSeconds(5));
                _consumer?.Dispose();
                _cancellationTokenSource?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing MessageConsumer");
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}

/// <summary>
/// Interface for SpaceTrader message consumer
/// </summary>
public interface IMessageConsumer : IDisposable
{
    Task StartAsync(IEnumerable<string> topics);
    Task StopAsync();
    void OnPositionUpdate(Func<PositionUpdateMessage, Task> handler);
    void OnAgentUpdate(Func<AgentUpdateMessage, Task> handler);
    void OnSimulationTick(Func<SimulationTickMessage, Task> handler);
    void OnTimeControl(Func<TimeControlMessage, Task> handler);
    void OnMessage<T>(string topic, Func<T, Task> handler) where T : class;
    void OnRawMessage(string topic, Func<string, string, string, Task> handler);
    ConsumerStatistics GetStatistics();
}

/// <summary>
/// Statistics about message consumer state
/// </summary>
public record ConsumerStatistics
{
    public int AssignedPartitions { get; init; }
    public string ConsumerGroupId { get; init; } = string.Empty;
    public int RegisteredHandlers { get; init; }
    public bool IsSubscribed { get; init; }
} 