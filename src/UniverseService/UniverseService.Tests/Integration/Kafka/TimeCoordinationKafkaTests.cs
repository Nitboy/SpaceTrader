using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Confluent.Kafka;
using UniverseService.Services;
using System.Text.Json;
using System.Collections.Concurrent;

namespace UniverseService.Tests.Integration.Kafka;

/// <summary>
/// Integration tests for TimeCoordinationService Kafka message flows
/// Tests real message publishing and consumption patterns
/// </summary>
[Trait("Category", "Integration")]
public class TimeCoordinationKafkaTests : IAsyncDisposable
{
    private readonly TestKafkaProducer _testProducer;
    private readonly Mock<ILogger<TimeCoordinationService>> _loggerMock;
    
    public TimeCoordinationKafkaTests()
    {
        _testProducer = new TestKafkaProducer();
        _loggerMock = new Mock<ILogger<TimeCoordinationService>>();
    }

    [Fact]
    public async Task StartAsync_ShouldPublishTimeControlStartEvent()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        // Act
        await service.StartAsync();
        await Task.Delay(100); // Allow time for event publishing
        await service.StopAsync();
        
        // Assert
        var timeControlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        Assert.NotEmpty(timeControlMessages);
        
        var startMessage = timeControlMessages.FirstOrDefault(m => m.Value.Contains("start"));
        Assert.NotNull(startMessage);
        
        var controlEvent = JsonSerializer.Deserialize<TimeControlEvent>(startMessage.Value, 
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        Assert.Equal("start", controlEvent!.Action);
        Assert.Equal("universe-service", controlEvent.RequestedBy);
    }

    [Fact]
    public async Task SimulationTicks_ShouldBePublishedRegularly()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        // Act
        await service.StartAsync();
        await Task.Delay(1500); // Wait for at least one tick
        await service.StopAsync();
        
        // Assert
        var tickMessages = _testProducer.GetMessagesForTopic("simulation-ticks");
        Assert.NotEmpty(tickMessages);
        
        // Verify tick message structure
        var firstTick = tickMessages.First();
        var simulationTick = JsonSerializer.Deserialize<SimulationTick>(firstTick.Value, 
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
        Assert.NotNull(simulationTick);
        Assert.True(simulationTick.TickNumber > 0);
        Assert.Equal(1.0, simulationTick.TimeScale);
        Assert.True(simulationTick.DeltaTime > 0);
        Assert.NotEmpty(simulationTick.TickId);
    }

    [Fact]
    public async Task PauseSimulation_ShouldPublishPauseEvent()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        await service.StartAsync();
        
        // Act
        await service.PauseSimulationAsync();
        await service.StopAsync();
        
        // Assert
        var timeControlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        var pauseMessage = timeControlMessages.FirstOrDefault(m => m.Value.Contains("pause"));
        Assert.NotNull(pauseMessage);
        
        var controlEvent = JsonSerializer.Deserialize<TimeControlEvent>(pauseMessage.Value, 
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        Assert.Equal("pause", controlEvent!.Action);
    }

    [Fact]
    public async Task SetTimeScale_ShouldPublishScaleChangeEvent()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        await service.StartAsync();
        
        // Act
        await service.SetTimeScaleAsync(5.0);
        await service.StopAsync();
        
        // Assert
        var timeControlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        var scaleChangeMessage = timeControlMessages.FirstOrDefault(m => m.Value.Contains("scale_change"));
        Assert.NotNull(scaleChangeMessage);
        
        var controlEvent = JsonSerializer.Deserialize<TimeControlEvent>(scaleChangeMessage.Value, 
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        Assert.Equal("scale_change", controlEvent!.Action);
        Assert.Contains("5", controlEvent.Reason);
    }

    [Fact]
    public async Task MessageKeys_ShouldBeConsistentlyFormatted()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        // Act
        await service.StartAsync();
        await Task.Delay(1200); // Wait for multiple ticks
        await service.StopAsync();
        
        // Assert
        var tickMessages = _testProducer.GetMessagesForTopic("simulation-ticks");
        Assert.NotEmpty(tickMessages);
        
        foreach (var message in tickMessages)
        {
            // Verify key is tick number as string
            Assert.True(long.TryParse(message.Key, out var tickNumber));
            Assert.True(tickNumber > 0);
            
            // Verify message contains matching tick number
            var tick = JsonSerializer.Deserialize<SimulationTick>(message.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            Assert.Equal(tickNumber, tick!.TickNumber);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _testProducer.DisposeAsync();
    }
}

/// <summary>
/// Test implementation of Kafka producer that captures messages for verification
/// </summary>
public class TestKafkaProducer : IProducer<string, string>
{
    private readonly ConcurrentDictionary<string, List<Message<string, string>>> _messagesByTopic = new();
    private bool _disposed = false;

    public Handle Handle => new Handle();
    public string Name => "test-producer";

    public int AddBrokers(string brokers) => 1;

    public void Dispose()
    {
        _disposed = true;
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }

    public int Flush(TimeSpan timeout) => 0;
    public void Flush(CancellationToken cancellationToken = default) { }

    public int Poll(TimeSpan timeout) => 0;

    public void Produce(string topic, Message<string, string> message, Action<DeliveryReport<string, string>>? deliveryHandler = null)
    {
        if (_disposed) return;
        
        _messagesByTopic.AddOrUpdate(topic, 
            new List<Message<string, string>> { message },
            (key, list) => { list.Add(message); return list; });
            
        // Simulate successful delivery
        deliveryHandler?.Invoke(new DeliveryReport<string, string>
        {
            Topic = topic,
            Partition = 0,
            Offset = 0,
            Message = message,
            Status = PersistenceStatus.Persisted
        });
    }

    public void Produce(TopicPartition topicPartition, Message<string, string> message, Action<DeliveryReport<string, string>>? deliveryHandler = null)
    {
        Produce(topicPartition.Topic, message, deliveryHandler);
    }

    public async Task<DeliveryResult<string, string>> ProduceAsync(string topic, Message<string, string> message, CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(TestKafkaProducer));
        
        Produce(topic, message);
        
        return new DeliveryResult<string, string>
        {
            Topic = topic,
            Partition = 0,
            Offset = 0,
            Message = message,
            Status = PersistenceStatus.Persisted,
            TopicPartitionOffset = new TopicPartitionOffset(topic, 0, 0)
        };
    }

    public async Task<DeliveryResult<string, string>> ProduceAsync(TopicPartition topicPartition, Message<string, string> message, CancellationToken cancellationToken = default)
    {
        return await ProduceAsync(topicPartition.Topic, message, cancellationToken);
    }

    public List<Message<string, string>> GetMessagesForTopic(string topic)
    {
        return _messagesByTopic.TryGetValue(topic, out var messages) ? new List<Message<string, string>>(messages) : new List<Message<string, string>>();
    }

    public void InitTransactions(TimeSpan timeout) { }
    public void BeginTransaction() { }
    public void CommitTransaction(TimeSpan timeout) { }
    public void CommitTransaction() { }
    public void AbortTransaction(TimeSpan timeout) { }
    public void AbortTransaction() { }
    public void SendOffsetsToTransaction(IEnumerable<TopicPartitionOffset> offsets, IConsumerGroupMetadata groupMetadata, TimeSpan timeout) { }
    public void SetSaslCredentials(string username, string password) { }
} 