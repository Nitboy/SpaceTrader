using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using SpaceTrader.Common;
using SpaceTrader.Messaging.Messages;
using SpaceTrader.Messaging.Producers;
using SpaceTrader.Messaging.Topics;
using AgentBehaviorService.Models;

namespace AgentBehaviorService.Services;

/// <summary>
/// Service for handling grid coordinate messages using the new SpaceTrader.Messaging infrastructure.
/// Replaces the legacy Kafka consumer with type-safe message handling.
/// </summary>
public class GridCoordinateMessageService : IDisposable
{
    private readonly IConsumer<string, string> _positionConsumer;
    private readonly IConsumer<string, string> _simulationConsumer;
    private readonly IMessageProducer _messageProducer;
    private readonly ILogger<GridCoordinateMessageService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    
    private Task _positionConsumerTask = Task.CompletedTask;
    private Task _simulationConsumerTask = Task.CompletedTask;
    private CancellationTokenSource _cancellationTokenSource = new();
    
    // Current universe state with grid coordinates
    private readonly object _stateLock = new();
    private readonly Dictionary<string, PositionUpdateMessage> _currentPositions = new();
    private readonly Dictionary<string, AgentState> _agentStates = new();
    private SimulationTickMessage? _currentTick;

    public GridCoordinateMessageService(
        IConsumer<string, string> positionConsumer,
        IConsumer<string, string> simulationConsumer,
        IMessageProducer messageProducer,
        ILogger<GridCoordinateMessageService> logger)
    {
        _positionConsumer = positionConsumer ?? throw new ArgumentNullException(nameof(positionConsumer));
        _simulationConsumer = simulationConsumer ?? throw new ArgumentNullException(nameof(simulationConsumer));
        _messageProducer = messageProducer ?? throw new ArgumentNullException(nameof(messageProducer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
    }

    public void Start()
    {
        _logger.LogInformation("Starting Grid Coordinate Message Service...");
        
        // Subscribe to relevant topics
        _positionConsumer.Subscribe(SpaceTraderTopics.PositionUpdates);
        _simulationConsumer.Subscribe(new[] { 
            SpaceTraderTopics.SimulationTicks, 
            SpaceTraderTopics.TimeControlEvents 
        });

        _cancellationTokenSource = new CancellationTokenSource();
        
        // Start consumer tasks
        _positionConsumerTask = Task.Run(() => ConsumePositionUpdatesAsync(_cancellationTokenSource.Token));
        _simulationConsumerTask = Task.Run(() => ConsumeSimulationMessagesAsync(_cancellationTokenSource.Token));
        
        _logger.LogInformation("Grid Coordinate Message Service started successfully");
    }

    public void Stop()
    {
        _logger.LogInformation("Stopping Grid Coordinate Message Service...");
        
        _cancellationTokenSource.Cancel();
        
        try
        {
            Task.WaitAll(
                new[] { _positionConsumerTask, _simulationConsumerTask }, 
                TimeSpan.FromSeconds(5));
        }
        catch (AggregateException ex)
        {
            _logger.LogWarning(ex, "Some consumer tasks did not complete gracefully");
        }
        
        _logger.LogInformation("Grid Coordinate Message Service stopped");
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
                        await ProcessPositionUpdateAsync(result.Topic, result.Message.Key, result.Message.Value);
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
                        await ProcessSimulationMessageAsync(result.Topic, result.Message.Key, result.Message.Value);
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

    private async Task ProcessPositionUpdateAsync(string topic, string? key, string messageValue)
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
                _currentPositions[positionUpdate.Id] = positionUpdate;
            }

            // Log ship movements with grid coordinates
            if (positionUpdate.Type == "Ship" && positionUpdate.GridPosition != null)
            {
                _logger.LogDebug(
                    "Ship position update: {ShipName} at grid {GridPosition} with velocity {GridVelocity}", 
                    positionUpdate.Name, 
                    positionUpdate.GridPosition, 
                    positionUpdate.GridVelocity);

                // Check if this is an agent's ship and update agent state
                await UpdateAgentShipPositionAsync(positionUpdate);
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse position update message: {Message}", messageValue);
        }
    }

    private Task ProcessSimulationMessageAsync(string topic, string? key, string messageValue)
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
                    
                    _logger.LogDebug("Simulation tick #{TickNumber} at scale {TimeScale}x", 
                        tickMessage.TickNumber, tickMessage.TimeScale);
                }
            }
            else if (topic == SpaceTraderTopics.TimeControlEvents)
            {
                var timeControl = JsonSerializer.Deserialize<TimeControlMessage>(messageValue, _jsonOptions);
                if (timeControl != null)
                {
                    _logger.LogInformation("Time control event: {Action} requested by {RequestedBy}", 
                        timeControl.Action, timeControl.RequestedBy);
                }
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse simulation message: {Message}", messageValue);
        }
        return Task.CompletedTask;
    }

    private async Task UpdateAgentShipPositionAsync(PositionUpdateMessage positionUpdate)
    {
        // Find agents that control this ship
        var agentsToUpdate = new List<string>();
        
        lock (_stateLock)
        {
            foreach (var (agentId, agentState) in _agentStates)
            {
                if (agentState.ShipId == positionUpdate.Id)
                {
                    agentsToUpdate.Add(agentId);
                }
            }
        }

        // Update agent states and publish agent updates
        foreach (var agentId in agentsToUpdate)
        {
            await PublishAgentPositionUpdateAsync(agentId, positionUpdate);
        }
    }

    public async Task PublishAgentDecisionAsync(string agentId, AgentDecision decision)
    {
        try
        {
            var agentUpdate = new AgentUpdateMessage
            {
                AgentId = agentId,
                AgentName = GetAgentName(agentId),
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                UpdateType = "Decision",
                GridPosition = GetAgentGridPosition(agentId),
                Location = GetAgentLocation(agentId),
                Decision = decision,
                Faction = GetAgentFaction(agentId),
                Credits = GetAgentCredits(agentId)
            };

            await _messageProducer.PublishAgentUpdateAsync(agentUpdate, agentId);
            
            _logger.LogInformation("Published agent decision: {AgentName} -> {DecisionType} with confidence {Confidence:P0}", 
                agentUpdate.AgentName, decision.DecisionType, decision.Confidence);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish agent decision for agent {AgentId}", agentId);
        }
    }

    private async Task PublishAgentPositionUpdateAsync(string agentId, PositionUpdateMessage shipPosition)
    {
        try
        {
            var agentUpdate = new AgentUpdateMessage
            {
                AgentId = agentId,
                AgentName = GetAgentName(agentId),
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                UpdateType = "LocationUpdate",
                GridPosition = shipPosition.GridPosition,
                Location = GetAgentLocation(agentId),
                ShipInfo = CreateAgentShipInfo(shipPosition),
                Faction = GetAgentFaction(agentId),
                Credits = GetAgentCredits(agentId)
            };

            await _messageProducer.PublishAgentUpdateAsync(agentUpdate, agentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish agent position update for agent {AgentId}", agentId);
        }
    }

    private AgentShipInfo? CreateAgentShipInfo(PositionUpdateMessage shipPosition)
    {
        if (shipPosition.ShipInfo == null) return null;

        return new AgentShipInfo
        {
            ShipId = shipPosition.Id,
            ShipName = shipPosition.Name,
            ShipType = shipPosition.ShipInfo.ShipType,
            Fuel = shipPosition.ShipInfo.Fuel,
            GridPosition = shipPosition.GridPosition,
            GridVelocity = shipPosition.GridVelocity,
            Target = shipPosition.ShipInfo.Destination,
            Status = shipPosition.ShipInfo.Status
        };
    }

    // Helper methods for getting agent information
    private string GetAgentName(string agentId) => $"Agent-{agentId}";
    private string GetAgentLocation(string agentId) => "Duren System"; // TODO: Calculate from grid position
    private string GetAgentFaction(string agentId) => "Independent"; // TODO: Get from agent state
    private decimal GetAgentCredits(string agentId) => 10000m; // TODO: Get from agent state

    private GridCoordinate? GetAgentGridPosition(string agentId)
    {
        lock (_stateLock)
        {
            if (_agentStates.TryGetValue(agentId, out var agentState) && 
                _currentPositions.TryGetValue(agentState.ShipId, out var shipPosition))
            {
                return shipPosition.GridPosition;
            }
        }
        return null;
    }

    public void RegisterAgent(string agentId, string shipId)
    {
        lock (_stateLock)
        {
            _agentStates[agentId] = new AgentState 
            { 
                AgentId = agentId, 
                ShipId = shipId 
            };
        }
        
        _logger.LogInformation("Registered agent {AgentId} with ship {ShipId}", agentId, shipId);
    }

    public PositionUpdateMessage? GetShipPosition(string shipId)
    {
        lock (_stateLock)
        {
            return _currentPositions.TryGetValue(shipId, out var position) ? position : null;
        }
    }

    public SimulationTickMessage? GetCurrentTick()
    {
        lock (_stateLock)
        {
            return _currentTick;
        }
    }

    public IEnumerable<PositionUpdateMessage> GetAllShipPositions()
    {
        lock (_stateLock)
        {
            return _currentPositions.Values
                .Where(p => p.Type == "Ship")
                .ToList();
        }
    }

    public void Dispose()
    {
        Stop();
        _positionConsumer?.Dispose();
        _simulationConsumer?.Dispose();
        _messageProducer?.Dispose();
        _cancellationTokenSource?.Dispose();
    }
}

/// <summary>
/// Represents the state of an agent in the system
/// </summary>
public record AgentState
{
    public string AgentId { get; init; } = string.Empty;
    public string ShipId { get; init; } = string.Empty;
    public decimal Credits { get; init; } = 10000m;
    public string Faction { get; init; } = "Independent";
    public string CurrentMission { get; init; } = "None";
} 