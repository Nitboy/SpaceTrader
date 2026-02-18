using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ConsoleMonitorService.Services;
using ConsoleMonitorService.Models;
using System.Text.Json;

namespace ConsoleMonitorService.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class MessageParserServiceTests
{
    private readonly Mock<ILogger<MessageParserService>> _mockLogger;
    private readonly MessageParserService _parserService;

    public MessageParserServiceTests()
    {
        _mockLogger = new Mock<ILogger<MessageParserService>>();
        _parserService = new MessageParserService(_mockLogger.Object);
    }

    [Fact]
    public void ParseMessage_WithPositionUpdateTopic_ReturnsPositionUpdateMessage()
    {
        // Arrange
        var topic = "space-trader-position-updates";
        var key = "ship-001";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new
        {
            id = "ship-001",
            name = "Merchant Vessel Alpha",
            type = "Hauler",
            position = new { x = 100.5, y = 250.3 },
            velocity = new { x = 5.2, y = -3.1 },
            simulationTick = 12345L,
            simulationTime = timestamp.ToString("O")
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<PositionUpdateMessage>();
        var positionMessage = (PositionUpdateMessage)result;
        
        positionMessage.Topic.Should().Be(topic);
        positionMessage.Key.Should().Be(key);
        positionMessage.AssetId.Should().Be("ship-001");
        positionMessage.AssetName.Should().Be("Merchant Vessel Alpha");
        positionMessage.AssetType.Should().Be("Hauler");
        positionMessage.Position.X.Should().Be(100.5);
        positionMessage.Position.Y.Should().Be(250.3);
        positionMessage.Velocity.X.Should().Be(5.2);
        positionMessage.Velocity.Y.Should().Be(-3.1);
        positionMessage.SimulationTick.Should().Be(12345L);
    }

    [Fact]
    public void ParseMessage_WithSimulationTickTopic_ReturnsSimulationTickMessage()
    {
        // Arrange
        var topic = "simulation-ticks";
        var key = "tick-12345";
        var timestamp = DateTime.UtcNow;
        var simulationTime = timestamp.AddSeconds(-1);
        var value = JsonSerializer.Serialize(new
        {
            tickId = "tick-12345",
            tickNumber = 12345L,
            simulationTime = simulationTime.ToString("O"),
            realTime = timestamp.ToString("O"),
            timeScale = 2.5,
            deltaTime = 0.1,
            performance = new { processingLatency = 15.5 },
            scheduledEvents = new[]
            {
                new { eventId = "market-update-001" },
                new { eventId = "agent-decision-002" }
            }
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<SimulationTickMessage>();
        var tickMessage = (SimulationTickMessage)result;
        
        tickMessage.Topic.Should().Be(topic);
        tickMessage.Key.Should().Be(key);
        tickMessage.TickId.Should().Be("tick-12345");
        tickMessage.TickNumber.Should().Be(12345L);
        tickMessage.TimeScale.Should().Be(2.5);
        tickMessage.DeltaTime.Should().Be(0.1);
        tickMessage.ProcessingLatency.Should().Be(TimeSpan.FromMilliseconds(15.5));
        tickMessage.ScheduledEvents.Should().Contain("market-update-001");
        tickMessage.ScheduledEvents.Should().Contain("agent-decision-002");
    }

    [Fact]
    public void ParseMessage_WithMarketUpdateTopic_ReturnsMarketUpdateMessage()
    {
        // Arrange
        var topic = "market-updates";
        var key = "mars-water-001";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new
        {
            marketId = "mars-001",
            marketName = "Mars Central Exchange",
            commodity = "Water",
            price = 125.50m,
            previousPrice = 120.00m,
            supply = 1500,
            demand = 2000
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<MarketUpdateMessage>();
        var marketMessage = (MarketUpdateMessage)result;
        
        marketMessage.Topic.Should().Be(topic);
        marketMessage.Key.Should().Be(key);
        marketMessage.MarketId.Should().Be("mars-001");
        marketMessage.MarketName.Should().Be("Mars Central Exchange");
        marketMessage.Commodity.Should().Be("Water");
        marketMessage.Price.Should().Be(125.50m);
        marketMessage.PreviousPrice.Should().Be(120.00m);
        marketMessage.Supply.Should().Be(1500);
        marketMessage.Demand.Should().Be(2000);
        marketMessage.PriceMovement.Should().Be("UP");
    }

    [Fact]
    public void ParseMessage_WithAgentDecisionTopic_ReturnsAgentDecisionMessage()
    {
        // Arrange
        var topic = "agent-decisions";
        var key = "agent-trader-001";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new
        {
            agentId = "agent-trader-001",
            agentName = "Merchant Bot Alpha",
            decision = "BuyWater",
            reasoning = "High demand on Mars, low supply, profit margin 23%",
            context = new { currentLocation = "Earth", targetLocation = "Mars", cargo = "Empty" },
            confidence = 0.85,
            decisionTimeMs = 250.5
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<AgentDecisionMessage>();
        var agentMessage = (AgentDecisionMessage)result;
        
        agentMessage.Topic.Should().Be(topic);
        agentMessage.Key.Should().Be(key);
        agentMessage.AgentId.Should().Be("agent-trader-001");
        agentMessage.AgentName.Should().Be("Merchant Bot Alpha");
        agentMessage.Decision.Should().Be("BuyWater");
        agentMessage.Reasoning.Should().Be("High demand on Mars, low supply, profit margin 23%");
        agentMessage.Confidence.Should().Be(0.85);
        agentMessage.DecisionTime.Should().Be(TimeSpan.FromMilliseconds(250.5));
        agentMessage.Context.Should().ContainKey("currentLocation");
    }

    [Fact]
    public void ParseMessage_WithTimeControlTopic_ReturnsTimeControlMessage()
    {
        // Arrange
        var topic = "time-control-events";
        var key = "control-001";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new
        {
            controlId = "control-001",
            action = "scale_change",
            requestedBy = "TestOrchestrator",
            reason = "Performance testing at 10x speed",
            previousTimeScale = 1.0,
            newTimeScale = 10.0
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<TimeControlMessage>();
        var timeMessage = (TimeControlMessage)result;
        
        timeMessage.Topic.Should().Be(topic);
        timeMessage.Key.Should().Be(key);
        timeMessage.ControlId.Should().Be("control-001");
        timeMessage.Action.Should().Be("scale_change");
        timeMessage.RequestedBy.Should().Be("TestOrchestrator");
        timeMessage.Reason.Should().Be("Performance testing at 10x speed");
        timeMessage.PreviousTimeScale.Should().Be(1.0);
        timeMessage.NewTimeScale.Should().Be(10.0);
    }

    [Fact]
    public void ParseMessage_WithUnknownTopic_ReturnsGenericMessage()
    {
        // Arrange
        var topic = "unknown-topic";
        var key = "test-key";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new { testData = "test value", number = 42 });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<GenericMessage>();
        var genericMessage = (GenericMessage)result;
        
        genericMessage.Topic.Should().Be(topic);
        genericMessage.Key.Should().Be(key);
        genericMessage.MessageType.Should().Be("JSON");
        genericMessage.ParsedData.Should().ContainKey("testData");
    }

    [Fact]
    public void ParseMessage_WithInvalidJson_ReturnsGenericMessageWithRawValue()
    {
        // Arrange
        var topic = "test-topic";
        var key = "test-key";
        var timestamp = DateTime.UtcNow;
        var value = "This is not valid JSON!";

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<GenericMessage>();
        var genericMessage = (GenericMessage)result;
        
        genericMessage.Topic.Should().Be(topic);
        genericMessage.Key.Should().Be(key);
        genericMessage.MessageType.Should().Be("Raw");
        genericMessage.RawValue.Should().Be(value);
        genericMessage.ParsedData.Should().ContainKey("rawValue");
    }

    [Fact]
    public void ParseMessage_WithMalformedPositionData_GracefullyHandlesMissingFields()
    {
        // Arrange
        var topic = "space-trader-position-updates";
        var key = "incomplete-ship";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new
        {
            id = "incomplete-ship",
            // Missing name, type, position, velocity, etc.
            simulationTick = 100L
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<PositionUpdateMessage>();
        var positionMessage = (PositionUpdateMessage)result;
        
        positionMessage.AssetId.Should().Be("incomplete-ship");
        positionMessage.AssetName.Should().BeEmpty();
        positionMessage.AssetType.Should().BeEmpty();
        positionMessage.Position.X.Should().Be(0);
        positionMessage.Position.Y.Should().Be(0);
        positionMessage.SimulationTick.Should().Be(100L);
    }

    [Fact]
    public void ParseMessage_WithExceptionDuringParsing_LogsWarningAndReturnsGenericMessage()
    {
        // Arrange
        var topic = "space-trader-position-updates";
        var key = "error-test";
        var timestamp = DateTime.UtcNow;
        var value = "{ \"malformed\": json }"; // Invalid JSON

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<GenericMessage>();
        
        // Verify warning was logged
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to parse message")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void GetSupportedTopics_ReturnsExpectedTopicList()
    {
        // Act
        var supportedTopics = _parserService.GetSupportedTopics().ToList();

        // Assert
        supportedTopics.Should().Contain("space-trader-position-updates");
        supportedTopics.Should().Contain("simulation-ticks");
        supportedTopics.Should().Contain("time-control-events");
        supportedTopics.Should().Contain("market-updates");
        supportedTopics.Should().Contain("agent-decisions");
        supportedTopics.Should().Contain("agent-actions");
        supportedTopics.Should().Contain("price-changes");
        supportedTopics.Should().Contain("trade-opportunities");
        supportedTopics.Should().HaveCountGreaterThan(5);
    }

    [Theory]
    [InlineData(100.0, 90.0, "UP")]
    [InlineData(90.0, 100.0, "DOWN")]
    [InlineData(100.0, 100.0, "STABLE")]
    [InlineData(100.0, 0.0, "NEW")]
    public void ParseMessage_MarketUpdate_CalculatesPriceMovementCorrectly(decimal currentPrice, decimal previousPrice, string expectedMovement)
    {
        // Arrange
        var topic = "market-updates";
        var key = "test-market";
        var timestamp = DateTime.UtcNow;
        var value = JsonSerializer.Serialize(new
        {
            marketId = "test-market",
            commodity = "TestCommodity",
            price = currentPrice,
            previousPrice = previousPrice
        });

        // Act
        var result = _parserService.ParseMessage(topic, key, value, timestamp);

        // Assert
        result.Should().BeOfType<MarketUpdateMessage>();
        var marketMessage = (MarketUpdateMessage)result;
        marketMessage.PriceMovement.Should().Be(expectedMovement);
    }
} 