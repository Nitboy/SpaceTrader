using System.Text.Json;
using Confluent.Kafka;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SpaceTrader.Common;
using SpaceTrader.Messaging.Messages;
using SpaceTrader.Messaging.Producers;
using SpaceTrader.Messaging.Consumers;
using SpaceTrader.Messaging.Topics;
using Xunit;

namespace SpaceTrader.Messaging.Tests.Integration;

[Trait("Category", "Integration")]
public class MessageFlowIntegrationTests : IDisposable
{
    private readonly Mock<IProducer<string, string>> _mockKafkaProducer;
    private readonly Mock<IConsumer<string, string>> _mockKafkaConsumer;
    private readonly Mock<ILogger<MessageProducer>> _mockProducerLogger;
    private readonly Mock<ILogger<MessageConsumer>> _mockConsumerLogger;
    private readonly MessageProducer _messageProducer;
    private readonly MessageConsumer _messageConsumer;
    private readonly List<Message<string, string>> _producedMessages;

    public MessageFlowIntegrationTests()
    {
        _mockKafkaProducer = new Mock<IProducer<string, string>>();
        _mockKafkaConsumer = new Mock<IConsumer<string, string>>();
        _mockProducerLogger = new Mock<ILogger<MessageProducer>>();
        _mockConsumerLogger = new Mock<ILogger<MessageConsumer>>();
        _producedMessages = new List<Message<string, string>>();

        // Setup producer mock to capture messages
        _mockKafkaProducer
            .Setup(p => p.ProduceAsync(It.IsAny<string>(), It.IsAny<Message<string, string>>(), It.IsAny<CancellationToken>()))
            .Returns<string, Message<string, string>, CancellationToken>((topic, message, ct) =>
            {
                _producedMessages.Add(message);
                return Task.FromResult(new DeliveryResult<string, string>
                {
                    Topic = topic,
                    Partition = new Partition(0),
                    Offset = new Offset(_producedMessages.Count - 1),
                    Message = message
                });
            });

        _messageProducer = new MessageProducer(_mockKafkaProducer.Object, _mockProducerLogger.Object);
        _messageConsumer = new MessageConsumer(_mockKafkaConsumer.Object, _mockConsumerLogger.Object);
    }

    [Fact]
    public async Task PublishPositionUpdate_WithGridCoordinates_ProducesCorrectMessage()
    {
        // Arrange
        var positionUpdate = new PositionUpdateMessage
        {
            Id = "ship-test-001",
            Name = "Integration Test Ship",
            Type = "Ship",
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            SimulationTick = 100,
            SimulationTime = DateTime.UtcNow,
            GridPosition = new GridCoordinate(25, 30),
            GridVelocity = new GridVelocity(3, -2),
            Position = new LegacyPosition { X = 25.5, Y = 30.2 },
            Velocity = new LegacyVelocity { X = 3.1, Y = -2.3 },
            ShipInfo = new ShipInfo
            {
                ShipType = ShipType.Explorer,
                Fuel = 80,
                MaxFuel = 120,
                MovementMode = "Autopilot",
                Destination = new GridCoordinate(50, 60),
                Owner = "Test Explorer",
                Faction = "Research Guild",
                Status = "Traveling",
                FuelEfficiency = "Medium"
            }
        };

        // Act
        await _messageProducer.PublishPositionUpdateAsync(positionUpdate);

        // Assert
        _producedMessages.Should().HaveCount(1);
        
        var producedMessage = _producedMessages[0];
        producedMessage.Key.Should().Be("ship-test-001");
        
        // Verify headers
        var messageTypeHeader = producedMessage.Headers.FirstOrDefault(h => h.Key == "MessageType");
        messageTypeHeader.Should().NotBeNull();
        var messageType = System.Text.Encoding.UTF8.GetString(messageTypeHeader.GetValueBytes());
        messageType.Should().Be("PositionUpdateMessage");
        
        var versionHeader = producedMessage.Headers.FirstOrDefault(h => h.Key == "GridCoordinateVersion");
        versionHeader.Should().NotBeNull();
        var version = System.Text.Encoding.UTF8.GetString(versionHeader.GetValueBytes());
        version.Should().Be("2.0");

        // Verify JSON content
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var deserializedMessage = JsonSerializer.Deserialize<PositionUpdateMessage>(producedMessage.Value, jsonOptions);
        
        deserializedMessage.Should().NotBeNull();
        deserializedMessage!.GridPosition.Should().NotBeNull();
        deserializedMessage.GridPosition!.X.Should().Be(25);
        deserializedMessage.GridPosition.Y.Should().Be(30);
        deserializedMessage.GridVelocity!.X.Should().Be(3);
        deserializedMessage.GridVelocity.Y.Should().Be(-2);
        deserializedMessage.ShipInfo!.ShipType.Should().Be(ShipType.Explorer);
    }

    [Fact]
    public async Task PublishAgentUpdate_WithGridCoordinates_ProducesCorrectMessage()
    {
        // Arrange
        var agentUpdate = new AgentUpdateMessage
        {
            AgentId = "agent-001",
            AgentName = "Test AI Agent",
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            UpdateType = "Decision",
            GridPosition = new GridCoordinate(15, 20),
            Location = "Duren's Belt",
            ShipInfo = new AgentShipInfo
            {
                ShipId = "ship-agent-001",
                ShipName = "AI Trader",
                ShipType = ShipType.Freighter,
                Fuel = 95,
                GridPosition = new GridCoordinate(15, 20),
                GridVelocity = new GridVelocity(1, 1),
                Target = new GridCoordinate(25, 30),
                Status = "Active"
            },
            Decision = new AgentDecision
            {
                DecisionType = "Move",
                Description = "Moving to trading post",
                Confidence = 0.85,
                Reasoning = "Optimal fuel efficiency route calculated",
                Target = new GridCoordinate(25, 30),
                ExpectedOutcome = "Arrive at destination in 12 turns"
            },
            Faction = "Independent Traders",
            Credits = 15000.50m
        };

        // Act
        await _messageProducer.PublishAgentUpdateAsync(agentUpdate);

        // Assert
        _producedMessages.Should().HaveCount(1);
        
        var producedMessage = _producedMessages[0];
        producedMessage.Key.Should().Be("agent-001");

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var deserializedMessage = JsonSerializer.Deserialize<AgentUpdateMessage>(producedMessage.Value, jsonOptions);
        
        deserializedMessage.Should().NotBeNull();
        deserializedMessage!.GridPosition!.X.Should().Be(15);
        deserializedMessage.GridPosition.Y.Should().Be(20);
        deserializedMessage.ShipInfo!.ShipType.Should().Be(ShipType.Freighter);
        deserializedMessage.Decision!.Target!.X.Should().Be(25);
        deserializedMessage.Decision.Target.Y.Should().Be(30);
        deserializedMessage.Decision.Confidence.Should().Be(0.85);
    }

    [Fact]
    public async Task PublishBatch_MultiplePositionUpdates_ProducesAllMessages()
    {
        // Arrange
        var messages = new List<(PositionUpdateMessage message, string? key)>
        {
            (new PositionUpdateMessage
            {
                Id = "ship-001",
                Name = "Batch Ship 1",
                Type = "Ship",
                GridPosition = new GridCoordinate(10, 10),
                GridVelocity = new GridVelocity(1, 0)
            }, "ship-001"),
            (new PositionUpdateMessage
            {
                Id = "ship-002",
                Name = "Batch Ship 2",
                Type = "Ship",
                GridPosition = new GridCoordinate(20, 20),
                GridVelocity = new GridVelocity(0, 1)
            }, "ship-002"),
            (new PositionUpdateMessage
            {
                Id = "planet-001",
                Name = "Test Planet",
                Type = "Planet",
                GridPosition = new GridCoordinate(0, 0),
                GridVelocity = new GridVelocity(0, 0)
            }, "planet-001")
        };

        // Act
        await _messageProducer.PublishBatchAsync(SpaceTraderTopics.PositionUpdates, messages);

        // Assert
        _producedMessages.Should().HaveCount(3);
        _producedMessages[0].Key.Should().Be("ship-001");
        _producedMessages[1].Key.Should().Be("ship-002");
        _producedMessages[2].Key.Should().Be("planet-001");

        // Verify all messages have grid coordinates
        foreach (var producedMessage in _producedMessages)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var deserializedMessage = JsonSerializer.Deserialize<PositionUpdateMessage>(producedMessage.Value, jsonOptions);
            
            deserializedMessage.Should().NotBeNull();
            deserializedMessage!.GridPosition.Should().NotBeNull();
        }
    }

    [Fact]
    public void MessageProducer_ValidateTopics_ReturnsCorrectResults()
    {
        // Act & Assert
        _messageProducer.IsValidTopic(SpaceTraderTopics.PositionUpdates).Should().BeTrue();
        _messageProducer.IsValidTopic(SpaceTraderTopics.AgentUpdates).Should().BeTrue();
        _messageProducer.IsValidTopic(SpaceTraderTopics.SimulationTicks).Should().BeTrue();
        _messageProducer.IsValidTopic("invalid-topic").Should().BeFalse();
    }

    [Fact]
    public void MessageProducer_GetRelevantTopics_ReturnsTopics()
    {
        // Act
        var topics = _messageProducer.GetRelevantTopics();

        // Assert
        topics.Should().NotBeEmpty();
        topics.Should().Contain(SpaceTraderTopics.ServiceHealth);
        topics.Should().Contain(SpaceTraderTopics.ErrorEvents);
    }

    [Fact]
    public async Task SimulationTick_WithPerformanceMetrics_SerializesCorrectly()
    {
        // Arrange
        var simulationTick = new SimulationTickMessage
        {
            TickId = "tick-001",
            TickNumber = 1000,
            SimulationTime = DateTime.UtcNow,
            RealTime = DateTime.UtcNow,
            TimeScale = 2.5,
            DeltaTime = 1.0,
            Performance = new TickPerformanceInfo
            {
                ProcessingLatency = TimeSpan.FromMilliseconds(15.5),
                DistributionLatency = TimeSpan.FromMilliseconds(5.2),
                ServiceSyncCount = 6,
                MemoryUsage = 1024 * 1024 * 128, // 128 MB
                CpuUsage = 25.7
            },
            ScheduledEvents = new List<ScheduledEventInfo>
            {
                new()
                {
                    EventId = "event-001",
                    TriggerTime = DateTime.UtcNow.AddSeconds(1),
                    TargetServices = new List<string> { "UniverseService", "AgentBehaviorService" },
                    EventType = "MovementUpdate",
                    Priority = 1
                }
            },
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        // Act
        await _messageProducer.PublishSimulationTickAsync(simulationTick);

        // Assert
        _producedMessages.Should().HaveCount(1);
        
        var producedMessage = _producedMessages[0];
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var deserializedMessage = JsonSerializer.Deserialize<SimulationTickMessage>(producedMessage.Value, jsonOptions);
        
        deserializedMessage.Should().NotBeNull();
        deserializedMessage!.TickNumber.Should().Be(1000);
        deserializedMessage.TimeScale.Should().Be(2.5);
        deserializedMessage.Performance.ServiceSyncCount.Should().Be(6);
        deserializedMessage.ScheduledEvents.Should().HaveCount(1);
        deserializedMessage.ScheduledEvents[0].EventType.Should().Be("MovementUpdate");
    }

    [Fact]
    public async Task TimeControl_WithScaleChange_SerializesCorrectly()
    {
        // Arrange
        var timeControl = new TimeControlMessage
        {
            ControlId = "control-001",
            Action = "scale_change",
            RequestedBy = "TestOrchestrator",
            Reason = "Performance testing",
            PreviousTimeScale = 1.0,
            NewTimeScale = 5.0,
            IsPaused = false,
            SimulationTick = 500,
            SimulationTime = DateTime.UtcNow,
            RealTime = DateTime.UtcNow,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Parameters = new Dictionary<string, object>
            {
                ["maxScale"] = 10.0,
                ["reason"] = "automated_testing"
            },
            Effects = new List<string>
            {
                "Simulation will run 5x faster",
                "Increased CPU usage expected"
            }
        };

        // Act
        await _messageProducer.PublishTimeControlAsync(timeControl);

        // Assert
        _producedMessages.Should().HaveCount(1);
        
        var producedMessage = _producedMessages[0];
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var deserializedMessage = JsonSerializer.Deserialize<TimeControlMessage>(producedMessage.Value, jsonOptions);
        
        deserializedMessage.Should().NotBeNull();
        deserializedMessage!.Action.Should().Be("scale_change");
        deserializedMessage.PreviousTimeScale.Should().Be(1.0);
        deserializedMessage.NewTimeScale.Should().Be(5.0);
        deserializedMessage.Effects.Should().HaveCount(2);
        deserializedMessage.Parameters.Should().ContainKey("maxScale");
    }

    public void Dispose()
    {
        _messageProducer?.Dispose();
        _messageConsumer?.Dispose();
    }
} 