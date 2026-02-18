using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace UniverseService.Services;

/// <summary>
/// Provides centralized time management and coordination for the Universe Service
/// Integrated from former TickService following CodeAIBehavior consolidation patterns
/// </summary>
public interface ITimeCoordinationService
{
    /// <summary>
    /// Starts time coordination with specified configuration
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Stops time coordination gracefully
    /// </summary>
    Task StopAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the current simulation tick
    /// </summary>
    SimulationTick CurrentTick { get; }
    
    /// <summary>
    /// Pauses simulation time progression
    /// </summary>
    Task PauseSimulationAsync();
    
    /// <summary>
    /// Resumes simulation with optional time scale
    /// </summary>
    Task ResumeSimulationAsync(double timeScale = 1.0);
    
    /// <summary>
    /// Sets simulation time scale (1.0 = real-time, >1.0 = accelerated)
    /// </summary>
    Task SetTimeScaleAsync(double timeScale);
}

public class TimeCoordinationService : ITimeCoordinationService
{
    private readonly ILogger<TimeCoordinationService> _logger;
    private readonly IProducer<string, string> _producer;
    private readonly string _tickTopic = "simulation-ticks";
    private readonly string _timeControlTopic = "time-control-events";
    
    private Timer? _tickTimer;
    private long _tickNumber = 0;
    private double _timeScale = 1.0;
    private bool _isPaused = false;
    private DateTime _simulationStartTime = DateTime.UtcNow;
    private readonly object _lockObject = new();

    public SimulationTick CurrentTick { get; private set; }

    public TimeCoordinationService(ILogger<TimeCoordinationService> logger, IProducer<string, string> producer)
    {
        _logger = logger;
        _producer = producer;
        CurrentTick = CreateInitialTick();
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting TimeCoordinationService with time scale {TimeScale}", _timeScale);
        
        _simulationStartTime = DateTime.UtcNow;
        _tickNumber = 0;
        
        // Start tick timer - default 1 second intervals
        var tickInterval = TimeSpan.FromSeconds(1.0 / _timeScale);
        _tickTimer = new Timer(ProcessTick, null, TimeSpan.Zero, tickInterval);
        
        await PublishTimeControlEvent("start", "Starting time coordination");
        
        _logger.LogInformation("TimeCoordinationService started successfully");
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Stopping TimeCoordinationService");
        
        _tickTimer?.Dispose();
        _tickTimer = null;
        
        await PublishTimeControlEvent("stop", "Stopping time coordination");
        
        _logger.LogInformation("TimeCoordinationService stopped");
    }

    public async Task PauseSimulationAsync()
    {
        lock (_lockObject)
        {
            _isPaused = true;
        }
        
        _logger.LogInformation("Simulation paused at tick {TickNumber}", _tickNumber);
        await PublishTimeControlEvent("pause", $"Simulation paused at tick {_tickNumber}");
    }

    public async Task ResumeSimulationAsync(double timeScale = 1.0)
    {
        await SetTimeScaleAsync(timeScale);
        
        lock (_lockObject)
        {
            _isPaused = false;
        }
        
        _logger.LogInformation("Simulation resumed with time scale {TimeScale}", timeScale);
        await PublishTimeControlEvent("resume", $"Simulation resumed with time scale {timeScale}");
    }

    public async Task SetTimeScaleAsync(double timeScale)
    {
        if (timeScale <= 0)
            throw new ArgumentException("Time scale must be positive", nameof(timeScale));
            
        var previousScale = _timeScale;
        
        lock (_lockObject)
        {
            _timeScale = timeScale;
        }
        
        // Update timer interval
        if (_tickTimer != null && !_isPaused)
        {
            var tickInterval = TimeSpan.FromSeconds(1.0 / _timeScale);
            _tickTimer.Change(TimeSpan.Zero, tickInterval);
        }
        
        _logger.LogInformation("Time scale changed from {PreviousScale} to {NewScale}", previousScale, timeScale);
        await PublishTimeControlEvent("scale_change", $"Time scale changed to {timeScale}");
    }

    private async void ProcessTick(object? state)
    {
        if (_isPaused) return;
        
        var tick = CreateTick();
        CurrentTick = tick;
        
        try
        {
            await PublishTick(tick);
            _logger.LogDebug("Published tick {TickNumber} - Simulation time: {SimulationTime}", 
                tick.TickNumber, tick.SimulationTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish tick {TickNumber}", tick.TickNumber);
        }
    }

    private SimulationTick CreateTick()
    {
        lock (_lockObject)
        {
            _tickNumber++;
            
            var realTime = DateTime.UtcNow;
            var elapsedReal = realTime - _simulationStartTime;
            var simulationTime = _simulationStartTime.AddTicks((long)(elapsedReal.Ticks * _timeScale));
            
            return new SimulationTick
            {
                TickId = $"tick-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}-{_tickNumber:D3}",
                TickNumber = _tickNumber,
                SimulationTime = simulationTime,
                RealTime = realTime,
                TimeScale = _timeScale,
                DeltaTime = 1.0, // 1 second simulation time per tick
                Performance = new TickPerformance
                {
                    ProcessingLatency = TimeSpan.FromMilliseconds(1), // Minimal for universe service
                    DistributionLatency = TimeSpan.Zero,
                    ServiceSyncCount = 1
                }
            };
        }
    }

    private SimulationTick CreateInitialTick()
    {
        return new SimulationTick
        {
            TickId = "initial-tick",
            TickNumber = 0,
            SimulationTime = DateTime.UtcNow,
            RealTime = DateTime.UtcNow,
            TimeScale = 1.0,
            DeltaTime = 0.0,
            Performance = new TickPerformance()
        };
    }

    private async Task PublishTick(SimulationTick tick)
    {
        var message = JsonSerializer.Serialize(tick, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        await _producer.ProduceAsync(_tickTopic, new Message<string, string>
        {
            Key = tick.TickNumber.ToString(),
            Value = message
        });
    }

    private async Task PublishTimeControlEvent(string action, string reason)
    {
        var controlEvent = new TimeControlEvent
        {
            ControlId = $"time-ctrl-{action}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
            Action = action,
            RequestedBy = "universe-service",
            Reason = reason,
            PreviousTimeScale = _timeScale,
            NewTimeScale = _timeScale,
            Timestamp = DateTime.UtcNow
        };
        
        var message = JsonSerializer.Serialize(controlEvent, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        await _producer.ProduceAsync(_timeControlTopic, new Message<string, string>
        {
            Key = controlEvent.ControlId,
            Value = message
        });
    }
}

/// <summary>
/// Represents a simulation time tick with metadata
/// </summary>
public record SimulationTick
{
    public string TickId { get; init; } = string.Empty;
    public long TickNumber { get; init; }
    public DateTime SimulationTime { get; init; }
    public DateTime RealTime { get; init; }
    public double TimeScale { get; init; }
    public double DeltaTime { get; init; }
    public TickPerformance Performance { get; init; } = new();
    public List<ScheduledEvent> ScheduledEvents { get; init; } = new();
}

/// <summary>
/// Performance metrics for tick processing
/// </summary>
public record TickPerformance
{
    public TimeSpan ProcessingLatency { get; init; }
    public TimeSpan DistributionLatency { get; init; }
    public int ServiceSyncCount { get; init; }
}

/// <summary>
/// Time control event for simulation flow management
/// </summary>
public record TimeControlEvent
{
    public string ControlId { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string RequestedBy { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public double PreviousTimeScale { get; init; }
    public double NewTimeScale { get; init; }
    public DateTime Timestamp { get; init; }
}

/// <summary>
/// Scheduled event triggered at specific simulation time
/// </summary>
public record ScheduledEvent
{
    public string EventId { get; init; } = string.Empty;
    public DateTime TriggerTime { get; init; }
    public List<string> TargetServices { get; init; } = new();
    public Dictionary<string, object> EventData { get; init; } = new();
} 