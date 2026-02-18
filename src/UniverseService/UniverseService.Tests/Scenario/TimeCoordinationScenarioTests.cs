using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using UniverseService.Services;
using UniverseService.Tests.Integration.Kafka;
using System.Text.Json;

namespace UniverseService.Tests.Scenario;

/// <summary>
/// Scenario tests for TimeCoordinationService simulating real gameplay sequences
/// Tests complete time management workflows and edge cases
/// </summary>
[Trait("Category", "Scenario")]
public class TimeCoordinationScenarioTests : IAsyncDisposable
{
    private readonly TestKafkaProducer _testProducer;
    private readonly Mock<ILogger<TimeCoordinationService>> _loggerMock;
    
    public TimeCoordinationScenarioTests()
    {
        _testProducer = new TestKafkaProducer();
        _loggerMock = new Mock<ILogger<TimeCoordinationService>>();
    }

    [Fact]
    public async Task Scenario_NormalSimulationRun_ShouldProduceConsistentTicks()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        _loggerMock.Object.LogInformation("Starting normal simulation run scenario");
        
        // Act - Simulate a 3-second normal simulation run
        await service.StartAsync();
        await Task.Delay(3100); // Allow for 3+ ticks
        await service.StopAsync();
        
        // Assert
        var tickMessages = _testProducer.GetMessagesForTopic("simulation-ticks");
        Assert.True(tickMessages.Count >= 3, $"Expected at least 3 ticks, got {tickMessages.Count}");
        
        // Verify tick sequence is monotonic
        var tickNumbers = tickMessages
            .Select(m => JsonSerializer.Deserialize<SimulationTick>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Select(t => t!.TickNumber)
            .OrderBy(n => n)
            .ToList();
            
        for (int i = 1; i < tickNumbers.Count; i++)
        {
            Assert.True(tickNumbers[i] > tickNumbers[i-1], 
                $"Tick sequence not monotonic: {tickNumbers[i-1]} -> {tickNumbers[i]}");
        }
        
        // Verify consistent time scale
        var timeScales = tickMessages
            .Select(m => JsonSerializer.Deserialize<SimulationTick>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Select(t => t!.TimeScale)
            .Distinct()
            .ToList();
            
        Assert.Single(timeScales);
        Assert.Equal(1.0, timeScales.First());
        
        _loggerMock.Object.LogInformation("Normal simulation run completed successfully with {TickCount} ticks", tickMessages.Count);
    }

    [Fact]
    public async Task Scenario_DebuggingSession_PauseResumeWorkflow()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        _loggerMock.Object.LogInformation("Starting debugging session scenario: pause/resume workflow");
        
        // Act - Simulate debugging session with pause/resume
        await service.StartAsync();
        await Task.Delay(1100); // Let it run normally
        
        var ticksBeforePause = _testProducer.GetMessagesForTopic("simulation-ticks").Count;
        _loggerMock.Object.LogInformation("Pausing for debugging after {TickCount} ticks", ticksBeforePause);
        
        await service.PauseSimulationAsync();
        await Task.Delay(1000); // Pause for 1 second
        
        var ticksDuringPause = _testProducer.GetMessagesForTopic("simulation-ticks").Count;
        
        _loggerMock.Object.LogInformation("Resuming with 2x speed after debugging");
        await service.ResumeSimulationAsync(2.0);
        await Task.Delay(1100); // Run at 2x speed
        
        await service.StopAsync();
        
        // Assert
        var finalTickCount = _testProducer.GetMessagesForTopic("simulation-ticks").Count;
        
        // During pause, tick count should not increase significantly
        Assert.True(ticksDuringPause - ticksBeforePause <= 1, 
            $"Too many ticks during pause: {ticksDuringPause - ticksBeforePause}");
        
        // After resume, should have more ticks
        Assert.True(finalTickCount > ticksDuringPause,
            $"No ticks after resume: {finalTickCount} vs {ticksDuringPause}");
        
        // Verify control events
        var controlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        var actions = controlMessages
            .Select(m => JsonSerializer.Deserialize<TimeControlEvent>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Select(e => e!.Action)
            .ToList();
            
        Assert.Contains("start", actions);
        Assert.Contains("pause", actions);
        Assert.Contains("resume", actions);
        Assert.Contains("stop", actions);
        
        _loggerMock.Object.LogInformation("Debugging session completed: {FinalTickCount} total ticks", finalTickCount);
    }

    [Fact]
    public async Task Scenario_AcceleratedTesting_HighSpeedSimulation()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        _loggerMock.Object.LogInformation("Starting accelerated testing scenario: 10x speed simulation");
        
        // Act - Simulate accelerated testing at 10x speed
        await service.StartAsync();
        await service.SetTimeScaleAsync(10.0);
        await Task.Delay(1100); // Should get ~10 ticks in 1.1 seconds
        await service.StopAsync();
        
        // Assert
        var tickMessages = _testProducer.GetMessagesForTopic("simulation-ticks");
        
        // At 10x speed, should get more ticks than normal
        Assert.True(tickMessages.Count >= 8, 
            $"Expected at least 8 ticks at 10x speed, got {tickMessages.Count}");
        
        // Verify time scale in messages
        var timeScales = tickMessages
            .Skip(1) // Skip first tick which might still be at 1x
            .Select(m => JsonSerializer.Deserialize<SimulationTick>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Select(t => t!.TimeScale)
            .ToList();
            
        Assert.True(timeScales.All(ts => ts == 10.0), 
            $"Not all ticks at 10x speed: {string.Join(", ", timeScales)}");
        
        // Verify scale change event
        var controlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        var scaleChangeEvent = controlMessages
            .Select(m => JsonSerializer.Deserialize<TimeControlEvent>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .FirstOrDefault(e => e!.Action == "scale_change");
            
        Assert.NotNull(scaleChangeEvent);
        Assert.Equal(10.0, scaleChangeEvent.NewTimeScale);
        
        _loggerMock.Object.LogInformation("Accelerated testing completed: {TickCount} ticks at 10x speed", tickMessages.Count);
    }

    [Fact]
    public async Task Scenario_ServiceRestart_ShouldMaintainConsistency()
    {
        // Arrange & Act - Simulate service restart during operation
        _loggerMock.Object.LogInformation("Starting service restart scenario");
        
        var service1 = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        await service1.StartAsync();
        await Task.Delay(1100);
        var ticksFromFirstService = _testProducer.GetMessagesForTopic("simulation-ticks").Count;
        await service1.StopAsync();
        
        _loggerMock.Object.LogInformation("First service stopped after {TickCount} ticks, restarting", ticksFromFirstService);
        
        // Restart with new service instance
        var service2 = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        await service2.StartAsync();
        await Task.Delay(1100);
        await service2.StopAsync();
        
        // Assert
        var allTickMessages = _testProducer.GetMessagesForTopic("simulation-ticks");
        var allControlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        
        // Should have ticks from both services
        Assert.True(allTickMessages.Count > ticksFromFirstService,
            $"No new ticks after restart: {allTickMessages.Count} vs {ticksFromFirstService}");
        
        // Should have start/stop events for both services
        var startEvents = allControlMessages
            .Select(m => JsonSerializer.Deserialize<TimeControlEvent>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Count(e => e!.Action == "start");
            
        var stopEvents = allControlMessages
            .Select(m => JsonSerializer.Deserialize<TimeControlEvent>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Count(e => e!.Action == "stop");
            
        Assert.Equal(2, startEvents);
        Assert.Equal(2, stopEvents);
        
        _loggerMock.Object.LogInformation("Service restart scenario completed: {TotalTicks} total ticks", allTickMessages.Count);
    }

    [Fact]
    public async Task Scenario_MultipleTimeScaleChanges_ShouldHandleGracefully()
    {
        // Arrange
        var service = new TimeCoordinationService(_loggerMock.Object, _testProducer);
        
        _loggerMock.Object.LogInformation("Starting multiple time scale changes scenario");
        
        // Act - Rapidly change time scales
        await service.StartAsync();
        
        var timeScales = new[] { 2.0, 5.0, 1.0, 10.0, 0.5, 1.0 };
        foreach (var scale in timeScales)
        {
            await service.SetTimeScaleAsync(scale);
            await Task.Delay(300); // Short delay between changes
        }
        
        await service.StopAsync();
        
        // Assert
        var controlMessages = _testProducer.GetMessagesForTopic("time-control-events");
        var scaleChangeEvents = controlMessages
            .Select(m => JsonSerializer.Deserialize<TimeControlEvent>(m.Value, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }))
            .Where(e => e!.Action == "scale_change")
            .ToList();
            
        Assert.Equal(timeScales.Length, scaleChangeEvents.Count);
        
        for (int i = 0; i < timeScales.Length; i++)
        {
            Assert.Equal(timeScales[i], scaleChangeEvents[i].NewTimeScale);
        }
        
        // Verify that ticks were still produced throughout
        var tickMessages = _testProducer.GetMessagesForTopic("simulation-ticks");
        Assert.NotEmpty(tickMessages);
        
        _loggerMock.Object.LogInformation("Multiple time scale changes completed: {ChangeCount} changes, {TickCount} ticks", 
            timeScales.Length, tickMessages.Count);
    }

    public async ValueTask DisposeAsync()
    {
        await _testProducer.DisposeAsync();
    }
} 