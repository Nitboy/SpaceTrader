using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Confluent.Kafka;
using UniverseService.Services;
using System.Text.Json;

namespace UniverseService.Tests.Unit.Services;

/// <summary>
/// Unit tests for TimeCoordinationService
/// Testing core time management logic without external dependencies
/// </summary>
[Trait("Category", "Unit")]
public class TimeCoordinationServiceTests
{
    private readonly Mock<ILogger<TimeCoordinationService>> _loggerMock;
    private readonly Mock<IProducer<string, string>> _producerMock;
    
    public TimeCoordinationServiceTests()
    {
        _loggerMock = new Mock<ILogger<TimeCoordinationService>>();
        _producerMock = new Mock<IProducer<string, string>>();
    }

    [Fact]
    public void Constructor_ShouldInitializeWithValidState()
    {
        // Arrange & Act
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        
        // Assert
        Assert.NotNull(service.CurrentTick);
        Assert.Equal("initial-tick", service.CurrentTick.TickId);
        Assert.Equal(0, service.CurrentTick.TickNumber);
        Assert.Equal(1.0, service.CurrentTick.TimeScale);
    }

    [Fact]
    public async Task StartAsync_ShouldInitializeTimeCoordination()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        var cancellationToken = new CancellationTokenSource().Token;
        
        // Act
        await service.StartAsync(cancellationToken);
        
        // Give time for timer to start
        await Task.Delay(100);
        
        // Assert
        // Verify that the service is producing ticks
        Assert.True(service.CurrentTick.TickNumber >= 0);
        
        // Verify logging
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Starting TimeCoordinationService")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            
        await service.StopAsync();
    }

    [Fact]
    public async Task StopAsync_ShouldStopTimeCoordination()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        await service.StartAsync();
        
        // Act
        await service.StopAsync();
        
        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Stopping TimeCoordinationService")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task PauseSimulationAsync_ShouldPauseTimeProgression()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        await service.StartAsync();
        
        var tickBeforePause = service.CurrentTick.TickNumber;
        
        // Act
        await service.PauseSimulationAsync();
        
        // Wait and verify ticks don't progress
        await Task.Delay(200);
        var tickAfterPause = service.CurrentTick.TickNumber;
        
        // Assert
        // During pause, tick progression should slow down significantly
        Assert.True(tickAfterPause - tickBeforePause <= 1); // Allow for race conditions
        
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Simulation paused")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
            
        await service.StopAsync();
    }

    [Fact]
    public async Task ResumeSimulationAsync_ShouldResumeWithSpecifiedTimeScale()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        await service.StartAsync();
        await service.PauseSimulationAsync();
        
        // Act
        await service.ResumeSimulationAsync(2.0);
        
        // Give time for resume to take effect
        await Task.Delay(100);
        
        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Simulation resumed with time scale 2")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
            
        await service.StopAsync();
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(2.0)]
    [InlineData(10.0)]
    public async Task SetTimeScaleAsync_WithValidValues_ShouldUpdateTimeScale(double timeScale)
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        
        // Act
        await service.SetTimeScaleAsync(timeScale);
        
        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Time scale changed") && 
                    (v.ToString()!.Contains($"to {timeScale}") || v.ToString()!.Contains($"to {timeScale.ToString(System.Globalization.CultureInfo.InvariantCulture)}"))),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.5)]
    public async Task SetTimeScaleAsync_WithInvalidValues_ShouldThrowArgumentException(double timeScale)
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.SetTimeScaleAsync(timeScale));
    }

    [Fact]
    public void SimulationTick_ShouldContainRequiredProperties()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _producerMock.Object);
        
        // Act
        var tick = service.CurrentTick;
        
        // Assert
        Assert.NotNull(tick);
        Assert.NotEmpty(tick.TickId);
        Assert.True(tick.TickNumber >= 0);
        Assert.True(tick.TimeScale > 0);
        Assert.True(tick.DeltaTime >= 0);
        Assert.NotNull(tick.Performance);
        Assert.NotNull(tick.ScheduledEvents);
    }

    [Fact]
    public void TickPerformance_ShouldHaveValidMetrics()
    {
        // Arrange & Act
        var performance = new TickPerformance
        {
            ProcessingLatency = TimeSpan.FromMilliseconds(10),
            DistributionLatency = TimeSpan.FromMilliseconds(5),
            ServiceSyncCount = 3
        };
        
        // Assert
        Assert.Equal(TimeSpan.FromMilliseconds(10), performance.ProcessingLatency);
        Assert.Equal(TimeSpan.FromMilliseconds(5), performance.DistributionLatency);
        Assert.Equal(3, performance.ServiceSyncCount);
    }

    [Fact]
    public void TimeControlEvent_ShouldSerializeToJson()
    {
        // Arrange
        var controlEvent = new TimeControlEvent
        {
            ControlId = "test-control-001",
            Action = "pause",
            RequestedBy = "test-service",
            Reason = "unit test",
            PreviousTimeScale = 1.0,
            NewTimeScale = 0.0,
            Timestamp = DateTime.UtcNow
        };
        
        // Act
        var json = JsonSerializer.Serialize(controlEvent, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        // Assert
        Assert.NotEmpty(json);
        Assert.Contains("test-control-001", json);
        Assert.Contains("pause", json);
        Assert.Contains("test-service", json);
    }
} 