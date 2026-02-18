using System.Text.Json;
using System.Text.Json.Serialization;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using SpaceTrader.Messaging.Messages;
using SpaceTrader.Messaging.Topics;

namespace SpaceTrader.Messaging.Producers;

/// <summary>
/// Standardized Kafka message producer for SpaceTrader services.
/// Handles grid coordinate serialization and ensures consistent message formatting.
/// </summary>
public class MessageProducer : IMessageProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<MessageProducer> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    private bool _disposed = false;

    public MessageProducer(IProducer<string, string> producer, ILogger<MessageProducer> logger)
    {
        _producer = producer ?? throw new ArgumentNullException(nameof(producer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    /// <summary>
    /// Publishes a position update message with grid coordinate support
    /// </summary>
    public async Task PublishPositionUpdateAsync(PositionUpdateMessage message, string? key = null)
    {
        await PublishMessageAsync(SpaceTraderTopics.PositionUpdates, message, key ?? message.Id);
    }

    /// <summary>
    /// Publishes an agent update message with grid coordinate support
    /// </summary>
    public async Task PublishAgentUpdateAsync(AgentUpdateMessage message, string? key = null)
    {
        await PublishMessageAsync(SpaceTraderTopics.AgentUpdates, message, key ?? message.AgentId);
    }

    /// <summary>
    /// Publishes a simulation tick message
    /// </summary>
    public async Task PublishSimulationTickAsync(SimulationTickMessage message, string? key = null)
    {
        await PublishMessageAsync(SpaceTraderTopics.SimulationTicks, message, key ?? message.TickId);
    }

    /// <summary>
    /// Publishes a time control message
    /// </summary>
    public async Task PublishTimeControlAsync(TimeControlMessage message, string? key = null)
    {
        await PublishMessageAsync(SpaceTraderTopics.TimeControlEvents, message, key ?? message.ControlId);
    }

    /// <summary>
    /// Publishes a generic message to the specified topic
    /// </summary>
    public async Task PublishMessageAsync<T>(string topic, T message, string? key = null)
        where T : class
    {
        ThrowIfDisposed();

        try
        {
            var messageJson = JsonSerializer.Serialize(message, _jsonOptions);
            var kafkaMessage = new Message<string, string>
            {
                Key = key,
                Value = messageJson,
                Timestamp = new Timestamp(DateTime.UtcNow),
                Headers = new Headers()
            };

            kafkaMessage.Headers.Add("MessageType", System.Text.Encoding.UTF8.GetBytes(typeof(T).Name));
            kafkaMessage.Headers.Add("ProducerService", System.Text.Encoding.UTF8.GetBytes(GetServiceName()));
            kafkaMessage.Headers.Add("GridCoordinateVersion", System.Text.Encoding.UTF8.GetBytes("2.0"));

            var deliveryReport = await _producer.ProduceAsync(topic, kafkaMessage);
            
            _logger.LogDebug("Published message to {Topic} with key {Key} at partition {Partition}, offset {Offset}", 
                topic, key, deliveryReport.Partition, deliveryReport.Offset);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(ex, "Failed to publish message to topic {Topic} with key {Key}: {ErrorReason}", 
                topic, key, ex.Error.Reason);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to serialize message for topic {Topic}: {ErrorMessage}", 
                topic, ex.Message);
            throw new InvalidOperationException($"Failed to serialize message for topic {topic}", ex);
        }
    }

    /// <summary>
    /// Publishes multiple messages in a batch for better performance
    /// </summary>
    public async Task PublishBatchAsync<T>(string topic, IEnumerable<(T message, string? key)> messages)
        where T : class
    {
        ThrowIfDisposed();

        var tasks = messages.Select(async msg =>
        {
            try
            {
                await PublishMessageAsync(topic, msg.message, msg.key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish batch message to {Topic} with key {Key}", topic, msg.key);
                throw;
            }
        });

        await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Flushes any pending messages
    /// </summary>
    public void Flush(TimeSpan timeout = default)
    {
        ThrowIfDisposed();
        
        var flushTimeout = timeout == default ? TimeSpan.FromSeconds(30) : timeout;
        _producer.Flush(flushTimeout);
        
        _logger.LogDebug("Flushed pending messages with timeout {Timeout}", flushTimeout);
    }

    /// <summary>
    /// Gets the current service name for message headers
    /// </summary>
    private string GetServiceName()
    {
        // Try to get service name from environment or assembly
        var serviceName = Environment.GetEnvironmentVariable("SERVICE_NAME") 
            ?? System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name 
            ?? "Unknown";
        
        return serviceName;
    }

    /// <summary>
    /// Validates that a topic name is recognized
    /// </summary>
    public bool IsValidTopic(string topic)
    {
        return SpaceTraderTopics.GetAllTopics().Contains(topic);
    }

    /// <summary>
    /// Gets all topics relevant to the current service
    /// </summary>
    public string[] GetRelevantTopics()
    {
        var serviceName = GetServiceName();
        return SpaceTraderTopics.GetTopicsForService(serviceName);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(MessageProducer));
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                Flush();
                _producer?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing MessageProducer");
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}

/// <summary>
/// Interface for SpaceTrader message producer
/// </summary>
public interface IMessageProducer : IDisposable
{
    Task PublishPositionUpdateAsync(PositionUpdateMessage message, string? key = null);
    Task PublishAgentUpdateAsync(AgentUpdateMessage message, string? key = null);
    Task PublishSimulationTickAsync(SimulationTickMessage message, string? key = null);
    Task PublishTimeControlAsync(TimeControlMessage message, string? key = null);
    Task PublishMessageAsync<T>(string topic, T message, string? key = null) where T : class;
    Task PublishBatchAsync<T>(string topic, IEnumerable<(T message, string? key)> messages) where T : class;
    void Flush(TimeSpan timeout = default);
    bool IsValidTopic(string topic);
    string[] GetRelevantTopics();
} 