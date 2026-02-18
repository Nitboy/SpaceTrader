using System.Text.Json;
using System.Text.Json.Serialization;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using SpaceTrader.Common;
using SpaceTrader.Messaging.Messages;
using SpaceTrader.Messaging.Topics;
using VisualizerService.Models;

namespace VisualizerService.Services;

/// <summary>
/// Enhanced visualizer service that uses SpaceTrader.Messaging infrastructure with grid coordinates.
/// Provides real-time visualization of the space trading universe with agent tracking.
/// </summary>
public class GridCoordinateVisualizerService : IDisposable
{
    private readonly IConsumer<string, string> _positionConsumer;
    private readonly IConsumer<string, string> _agentConsumer;
    private readonly IConsumer<string, string> _simulationConsumer;
    private readonly ILogger<GridCoordinateVisualizerService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    
    private Task _positionConsumerTask = Task.CompletedTask;
    private Task _agentConsumerTask = Task.CompletedTask;
    private Task _simulationConsumerTask = Task.CompletedTask;
    private CancellationTokenSource _cancellationTokenSource = new();
    
    // Universe state tracking
    private readonly object _stateLock = new();
    private readonly Dictionary<string, GridAssetPosition> _assetPositions = new();
    private readonly Dictionary<string, AgentVisualizationInfo> _agentInfo = new();
    private SimulationTickMessage? _currentTick;
    private readonly List<string> _recentEvents = new();
    
    // Visualization settings
    public bool ShowGrid { get; set; } = true;
    public bool ShowVelocityVectors { get; set; } = true;
    public bool ShowAgentPaths { get; set; } = true;
    public bool ShowFuelIndicators { get; set; } = true;
    public int ViewportWidth { get; set; } = 80;
    public int ViewportHeight { get; set; } = 40;
    public VisualizerService.Models.GridCoordinate CameraCenter { get; set; } = new(0, 0);
    public int ZoomLevel { get; set; } = 1;
    
    public event Action<Dictionary<string, GridAssetPosition>, List<AgentVisualizationInfo>, SimulationTickMessage?>? OnVisualizationUpdated;

    public GridCoordinateVisualizerService(
        IConsumer<string, string> positionConsumer,
        IConsumer<string, string> agentConsumer,
        IConsumer<string, string> simulationConsumer,
        ILogger<GridCoordinateVisualizerService> logger)
    {
        _positionConsumer = positionConsumer ?? throw new ArgumentNullException(nameof(positionConsumer));
        _agentConsumer = agentConsumer ?? throw new ArgumentNullException(nameof(agentConsumer));
        _simulationConsumer = simulationConsumer ?? throw new ArgumentNullException(nameof(simulationConsumer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
    }

    public void Start()
    {
        _logger.LogInformation("Starting Grid Coordinate Visualizer Service...");
        
        // Subscribe to relevant topics
        _positionConsumer.Subscribe(SpaceTraderTopics.PositionUpdates);
        _agentConsumer.Subscribe(SpaceTraderTopics.AgentUpdates);
        _simulationConsumer.Subscribe(new[] { 
            SpaceTraderTopics.SimulationTicks, 
            SpaceTraderTopics.TimeControlEvents 
        });

        _cancellationTokenSource = new CancellationTokenSource();
        
        // Start consumer tasks
        _positionConsumerTask = Task.Run(() => ConsumePositionUpdatesAsync(_cancellationTokenSource.Token));
        _agentConsumerTask = Task.Run(() => ConsumeAgentUpdatesAsync(_cancellationTokenSource.Token));
        _simulationConsumerTask = Task.Run(() => ConsumeSimulationMessagesAsync(_cancellationTokenSource.Token));
        
        _logger.LogInformation("Grid Coordinate Visualizer Service started successfully");
    }

    public void Stop()
    {
        _logger.LogInformation("Stopping Grid Coordinate Visualizer Service...");
        
        _cancellationTokenSource.Cancel();
        
        try
        {
            Task.WaitAll(
                new[] { _positionConsumerTask, _agentConsumerTask, _simulationConsumerTask }, 
                TimeSpan.FromSeconds(5));
        }
        catch (AggregateException ex)
        {
            _logger.LogWarning(ex, "Some consumer tasks did not complete gracefully");
        }
        
        _logger.LogInformation("Grid Coordinate Visualizer Service stopped");
    }

    private async Task ConsumePositionUpdatesAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var result = _positionConsumer.Consume(TimeSpan.FromMilliseconds(100));
                    if (result?.Message?.Value != null)
                    {
                        ProcessPositionUpdate(result.Topic, result.Message.Key, result.Message.Value);
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming position update message");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error processing position update");
                }
                
                await Task.Delay(10, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Position update consumer cancelled");
        }
        finally
        {
            _positionConsumer.Close();
        }
    }

    private async Task ConsumeAgentUpdatesAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var result = _agentConsumer.Consume(TimeSpan.FromMilliseconds(100));
                    if (result?.Message?.Value != null)
                    {
                        ProcessAgentUpdate(result.Topic, result.Message.Key, result.Message.Value);
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming agent update message");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error processing agent update");
                }
                
                await Task.Delay(10, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Agent update consumer cancelled");
        }
        finally
        {
            _agentConsumer.Close();
        }
    }

    private async Task ConsumeSimulationMessagesAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var result = _simulationConsumer.Consume(TimeSpan.FromMilliseconds(100));
                    if (result?.Message?.Value != null)
                    {
                        ProcessSimulationMessage(result.Topic, result.Message.Key, result.Message.Value);
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming simulation message");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error processing simulation message");
                }
                
                await Task.Delay(10, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Simulation message consumer cancelled");
        }
        finally
        {
            _simulationConsumer.Close();
        }
    }

    private void ProcessPositionUpdate(string topic, string? key, string messageValue)
    {
        try
        {
            var positionUpdate = JsonSerializer.Deserialize<PositionUpdateMessage>(messageValue, _jsonOptions);
            if (positionUpdate == null)
            {
                _logger.LogWarning("Failed to deserialize position update message");
                return;
            }

            lock (_stateLock)
            {
                var assetPosition = CreateOrUpdateAssetPosition(positionUpdate);
                _assetPositions[positionUpdate.Id] = assetPosition;
                
                // Add recent event
                AddRecentEvent($"{positionUpdate.Name} moved to {positionUpdate.GridPosition}");
            }

            // Trigger visualization update
            TriggerVisualizationUpdate();

            _logger.LogDebug("Updated position for {AssetName} at grid {GridPosition}", 
                positionUpdate.Name, positionUpdate.GridPosition);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse position update message: {Message}", messageValue);
        }
    }

    private void ProcessAgentUpdate(string topic, string? key, string messageValue)
    {
        try
        {
            var agentUpdate = JsonSerializer.Deserialize<AgentUpdateMessage>(messageValue, _jsonOptions);
            if (agentUpdate == null)
            {
                _logger.LogWarning("Failed to deserialize agent update message");
                return;
            }

            lock (_stateLock)
            {
                var agentInfo = CreateOrUpdateAgentInfo(agentUpdate);
                _agentInfo[agentUpdate.AgentId] = agentInfo;
                
                // Add recent event for important agent actions
                if (agentUpdate.UpdateType == "Decision" && agentUpdate.Decision != null)
                {
                    AddRecentEvent($"{agentUpdate.AgentName}: {agentUpdate.Decision.DecisionType} - {agentUpdate.Decision.Description}");
                }
            }

            // Trigger visualization update
            TriggerVisualizationUpdate();

            _logger.LogDebug("Updated agent {AgentName} info: {UpdateType}", 
                agentUpdate.AgentName, agentUpdate.UpdateType);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse agent update message: {Message}", messageValue);
        }
    }

    private void ProcessSimulationMessage(string topic, string? key, string messageValue)
    {
        try
        {
            if (topic == SpaceTraderTopics.SimulationTicks)
            {
                var tickMessage = JsonSerializer.Deserialize<SimulationTickMessage>(messageValue, _jsonOptions);
                if (tickMessage != null)
                {
                    lock (_stateLock)
                    {
                        _currentTick = tickMessage;
                    }
                    
                    // Trigger visualization update on each tick
                    TriggerVisualizationUpdate();
                    
                    _logger.LogDebug("Simulation tick #{TickNumber} at scale {TimeScale}x", 
                        tickMessage.TickNumber, tickMessage.TimeScale);
                }
            }
            else if (topic == SpaceTraderTopics.TimeControlEvents)
            {
                var timeControl = JsonSerializer.Deserialize<TimeControlMessage>(messageValue, _jsonOptions);
                if (timeControl != null)
                {
                    lock (_stateLock)
                    {
                        AddRecentEvent($"Time control: {timeControl.Action} by {timeControl.RequestedBy}");
                    }
                    
                    _logger.LogInformation("Time control event: {Action} requested by {RequestedBy}", 
                        timeControl.Action, timeControl.RequestedBy);
                }
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse simulation message: {Message}", messageValue);
        }
    }

    private GridAssetPosition CreateOrUpdateAssetPosition(PositionUpdateMessage update)
    {
        return new GridAssetPosition
        {
            Id = update.Id,
            Name = update.Name,
            Type = update.Type,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            GridPosition = update.GridPosition != null ? new VisualizerService.Models.GridCoordinate(update.GridPosition.X, update.GridPosition.Y) : null,
            GridVelocity = update.GridVelocity != null ? new VisualizerService.Models.GridVelocity(update.GridVelocity.X, update.GridVelocity.Y) : null,
            // Keep legacy coordinates for backwards compatibility
            Position = update.Position != null ? new Vector2D((float)update.Position.X, (float)update.Position.Y) : new Vector2D(),
            Velocity = update.Velocity != null ? new Vector2D((float)update.Velocity.X, (float)update.Velocity.Y) : new Vector2D(),
            ShipInfo = update.ShipInfo
        };
    }

    private AgentVisualizationInfo CreateOrUpdateAgentInfo(AgentUpdateMessage update)
    {
        var existing = _agentInfo.TryGetValue(update.AgentId, out var current) ? current : new AgentVisualizationInfo();
        
        return existing with
        {
            AgentId = update.AgentId,
            AgentName = update.AgentName,
            LastUpdateTime = DateTimeOffset.FromUnixTimeMilliseconds(update.Timestamp).DateTime,
            UpdateType = update.UpdateType,
            GridPosition = update.GridPosition != null ? new VisualizerService.Models.GridCoordinate(update.GridPosition.X, update.GridPosition.Y) : existing.GridPosition,
            Location = update.Location ?? existing.Location,
            Decision = update.Decision ?? existing.Decision,
            ShipInfo = update.ShipInfo ?? existing.ShipInfo,
            Faction = update.Faction ?? existing.Faction,
            Credits = update.Credits != 0 ? update.Credits : existing.Credits
        };
    }

    private void AddRecentEvent(string eventDescription)
    {
        _recentEvents.Add($"[{DateTime.Now:HH:mm:ss}] {eventDescription}");
        if (_recentEvents.Count > 10) // Keep only recent 10 events
        {
            _recentEvents.RemoveAt(0);
        }
    }

    private void TriggerVisualizationUpdate()
    {
        Dictionary<string, GridAssetPosition> positions;
        List<AgentVisualizationInfo> agents;
        SimulationTickMessage? tick;
        
        lock (_stateLock)
        {
            positions = new Dictionary<string, GridAssetPosition>(_assetPositions);
            agents = _agentInfo.Values.ToList();
            tick = _currentTick;
        }
        
        OnVisualizationUpdated?.Invoke(positions, agents, tick);
    }

    public Dictionary<string, GridAssetPosition> GetCurrentPositions()
    {
        lock (_stateLock)
        {
            return new Dictionary<string, GridAssetPosition>(_assetPositions);
        }
    }

    public List<AgentVisualizationInfo> GetCurrentAgents()
    {
        lock (_stateLock)
        {
            return _agentInfo.Values.ToList();
        }
    }

    public SimulationTickMessage? GetCurrentTick()
    {
        lock (_stateLock)
        {
            return _currentTick;
        }
    }

    public List<string> GetRecentEvents()
    {
        lock (_stateLock)
        {
            return new List<string>(_recentEvents);
        }
    }

    public void SetCamera(VisualizerService.Models.GridCoordinate center, int zoomLevel = 1)
    {
        CameraCenter = center;
        ZoomLevel = Math.Max(1, zoomLevel);
        _logger.LogDebug("Camera moved to {Center} with zoom {ZoomLevel}", center, ZoomLevel);
    }

    public void FollowAsset(string assetId)
    {
        lock (_stateLock)
        {
            if (_assetPositions.TryGetValue(assetId, out var asset) && asset.GridPosition != null)
            {
                SetCamera(asset.GridPosition, ZoomLevel);
                _logger.LogInformation("Following asset {AssetName} at {Position}", asset.Name, asset.GridPosition);
            }
        }
    }

    public void Dispose()
    {
        Stop();
        _positionConsumer?.Dispose();
        _agentConsumer?.Dispose();
        _simulationConsumer?.Dispose();
        _cancellationTokenSource?.Dispose();
    }
}

/// <summary>
/// Enhanced asset position for grid coordinate visualization
/// </summary>
public record GridAssetPosition
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public long Timestamp { get; init; }
    
    // Primary grid coordinates
    public VisualizerService.Models.GridCoordinate? GridPosition { get; init; }
    public VisualizerService.Models.GridVelocity? GridVelocity { get; init; }
    
    // Legacy coordinates for fallback
    public Vector2D Position { get; init; } = new();
    public Vector2D Velocity { get; init; } = new();
    
    // Ship-specific information
    public ShipInfo? ShipInfo { get; init; }
    
    // Visualization properties
    public char Symbol => Type switch
    {
        "Ship" => '▲',
        "Planet" => '●',
        "Star" => '★',
        "Asteroid" => '∗',
        "Space Station" => '■',
        _ => '?'
    };
    
    public ConsoleColor GetColor() => Type switch
    {
        "Ship" => ConsoleColor.Cyan,
        "Planet" => ConsoleColor.Green,
        "Star" => ConsoleColor.Yellow,
        "Asteroid" => ConsoleColor.Gray,
        "Space Station" => ConsoleColor.Magenta,
        _ => ConsoleColor.White
    };
    
    public (int X, int Y) GetDisplayPosition()
    {
        if (GridPosition != null)
            return (GridPosition.X, GridPosition.Y);
        return ((int)Position.X, (int)Position.Y);
    }
    
    public (int X, int Y) GetDisplayVelocity()
    {
        if (GridVelocity != null)
            return (GridVelocity.X, GridVelocity.Y);
        return ((int)Velocity.X, (int)Velocity.Y);
    }
    
    public string GetFuelStatus()
    {
        if (ShipInfo == null) return "N/A";
        var percentage = (double)ShipInfo.Fuel / ShipInfo.MaxFuel;
        return percentage switch
        {
            > 0.75 => "Full",
            > 0.5 => "Good",
            > 0.25 => "Low",
            _ => "Critical"
        };
    }
}

/// <summary>
/// Agent information for visualization
/// </summary>
public record AgentVisualizationInfo
{
    public string AgentId { get; init; } = string.Empty;
    public string AgentName { get; init; } = string.Empty;
    public DateTime LastUpdateTime { get; init; } = DateTime.UtcNow;
    public string UpdateType { get; init; } = string.Empty;
    public VisualizerService.Models.GridCoordinate? GridPosition { get; init; }
    public string? Location { get; init; }
    public AgentDecision? Decision { get; init; }
    public AgentShipInfo? ShipInfo { get; init; }
    public string? Faction { get; init; }
    public decimal? Credits { get; init; }
    
    public string GetDisplayText()
    {
        var decision = Decision?.DecisionType ?? "Idle";
        var confidence = Decision?.Confidence > 0 ? $" ({Decision.Confidence:P0})" : "";
        return $"{AgentName}: {decision}{confidence}";
    }
    
    public ConsoleColor GetAgentColor() => Decision?.DecisionType switch
    {
        "Trade" => ConsoleColor.Green,
        "Mine" => ConsoleColor.Yellow,
        "Explore" => ConsoleColor.Blue,
        "Refuel" => ConsoleColor.Red,
        _ => ConsoleColor.White
    };
} 