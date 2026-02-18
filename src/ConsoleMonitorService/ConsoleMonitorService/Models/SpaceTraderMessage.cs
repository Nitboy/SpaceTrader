using System.Text.Json;

namespace ConsoleMonitorService.Models;

/// <summary>
/// Base record for all SpaceTrader Kafka messages
/// Immutable record following CodeAIBehavior standards
/// </summary>
public abstract record SpaceTraderMessage
{
    public string Topic { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string RawValue { get; init; } = string.Empty;
    public Dictionary<string, object> ParsedData { get; init; } = new();
}

/// <summary>
/// Position update message from UniverseService
/// Updated to support both grid coordinates and legacy Vector2D format
/// </summary>
public record PositionUpdateMessage : SpaceTraderMessage
{
    public string AssetId { get; init; } = string.Empty;
    public string AssetName { get; init; } = string.Empty;
    public string AssetType { get; init; } = string.Empty;
    
    // NEW: Grid-based coordinates (primary format)
    public GridCoordinate? GridPosition { get; init; }
    public GridVelocity? GridVelocity { get; init; }
    
    // Legacy Vector2D coordinates (backwards compatibility)
    public Vector2D Position { get; init; } = new();
    public Vector2D Velocity { get; init; } = new();
    
    public long SimulationTick { get; init; }
    public DateTime SimulationTime { get; init; }
    
    // Enhanced ship information (for ship assets)
    public ShipInformation? ShipInfo { get; init; }
}

/// <summary>
/// Simulation tick message from TimeCoordinationService
/// </summary>
public record SimulationTickMessage : SpaceTraderMessage
{
    public string TickId { get; init; } = string.Empty;
    public long TickNumber { get; init; }
    public DateTime SimulationTime { get; init; }
    public DateTime RealTime { get; init; }
    public double TimeScale { get; init; }
    public double DeltaTime { get; init; }
    public TimeSpan ProcessingLatency { get; init; }
    public List<string> ScheduledEvents { get; init; } = new();
}

/// <summary>
/// Market update message from EconomySimulationService
/// </summary>
public record MarketUpdateMessage : SpaceTraderMessage
{
    public string MarketId { get; init; } = string.Empty;
    public string MarketName { get; init; } = string.Empty;
    public string Commodity { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public decimal PreviousPrice { get; init; }
    public int Supply { get; init; }
    public int Demand { get; init; }
    public string PriceMovement { get; init; } = string.Empty;
}

/// <summary>
/// Agent decision message from AgentBehaviorService
/// </summary>
public record AgentDecisionMessage : SpaceTraderMessage
{
    public string AgentId { get; init; } = string.Empty;
    public string AgentName { get; init; } = string.Empty;
    public string Decision { get; init; } = string.Empty;
    public string Reasoning { get; init; } = string.Empty;
    public Dictionary<string, object> Context { get; init; } = new();
    public double Confidence { get; init; }
    public TimeSpan DecisionTime { get; init; }
}

/// <summary>
/// Time control event message
/// </summary>
public record TimeControlMessage : SpaceTraderMessage
{
    public string ControlId { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string RequestedBy { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public double PreviousTimeScale { get; init; }
    public double NewTimeScale { get; init; }
}

/// <summary>
/// Generic message for unknown or unstructured messages
/// </summary>
public record GenericMessage : SpaceTraderMessage
{
    public string MessageType { get; init; } = "Unknown";
}

/// <summary>
/// 2D vector for position and velocity data (legacy format)
/// </summary>
public record Vector2D
{
    public double X { get; init; }
    public double Y { get; init; }
    
    public override string ToString() => $"({X:F2}, {Y:F2})";
}

/// <summary>
/// Grid coordinate for the new grid-based movement system
/// </summary>
public record GridCoordinate
{
    public int X { get; init; }
    public int Y { get; init; }
    
    public override string ToString() => $"({X}, {Y})";
}

/// <summary>
/// Grid velocity for the new grid-based movement system
/// </summary>
public record GridVelocity
{
    public int X { get; init; }
    public int Y { get; init; }
    
    public int Magnitude => Math.Abs(X) + Math.Abs(Y);
    
    public override string ToString() => $"velocity({X}, {Y})";
}

/// <summary>
/// Ship information included in position updates
/// </summary>
public record ShipInformation
{
    public string ShipType { get; init; } = string.Empty;
    public int Fuel { get; init; }
    public int MaxFuel { get; init; }
    public string MovementMode { get; init; } = string.Empty;
    public GridCoordinate? Destination { get; init; }
    public string Owner { get; init; } = string.Empty;
    public string Faction { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string FuelEfficiency { get; init; } = string.Empty;
}

/// <summary>
/// Message statistics for monitoring
/// </summary>
public record MessageStatistics
{
    public string Topic { get; init; } = string.Empty;
    public int MessageCount { get; init; }
    public DateTime FirstMessage { get; init; }
    public DateTime LastMessage { get; init; }
    public TimeSpan Duration => LastMessage - FirstMessage;
    public double MessagesPerSecond => Duration.TotalSeconds > 0 ? MessageCount / Duration.TotalSeconds : 0;
    public Dictionary<string, int> MessageTypes { get; init; } = new();
} 