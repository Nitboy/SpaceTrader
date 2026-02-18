using System.Text.Json;
using Microsoft.Extensions.Logging;
using ConsoleMonitorService.Models;

namespace ConsoleMonitorService.Services;

/// <summary>
/// Service for parsing raw Kafka messages into typed SpaceTrader messages
/// Follows CodeAIBehavior patterns with dependency injection and pure functions
/// </summary>
public interface IMessageParserService
{
    /// <summary>
    /// Parses a raw Kafka message into a typed SpaceTrader message
    /// </summary>
    SpaceTraderMessage ParseMessage(string topic, string key, string value, DateTime timestamp);
    
    /// <summary>
    /// Gets supported topic patterns for parsing
    /// </summary>
    IEnumerable<string> GetSupportedTopics();
}

public class MessageParserService : IMessageParserService
{
    private readonly ILogger<MessageParserService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    
    private readonly Dictionary<string, Func<string, string, string, DateTime, SpaceTraderMessage>> _topicParsers;

    public MessageParserService(ILogger<MessageParserService> logger)
    {
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        _topicParsers = new Dictionary<string, Func<string, string, string, DateTime, SpaceTraderMessage>>
        {
            ["space-trader-position-updates"] = ParsePositionUpdate,
            ["simulation-ticks"] = ParseSimulationTick,
            ["time-control-events"] = ParseTimeControl,
            ["market-updates"] = ParseMarketUpdate,
            ["agent-decisions"] = ParseAgentDecision,
            ["agent-actions"] = ParseAgentDecision,
            ["price-changes"] = ParseMarketUpdate,
            ["trade-opportunities"] = ParseMarketUpdate
        };
    }

    public SpaceTraderMessage ParseMessage(string topic, string key, string value, DateTime timestamp)
    {
        try
        {
            if (_topicParsers.TryGetValue(topic, out var parser))
            {
                return parser(topic, key, value, timestamp);
            }
            
            // Try pattern matching for unknown topics
            return ParseGenericMessage(topic, key, value, timestamp);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse message from topic {Topic}, key {Key}. Using generic parser.", topic, key);
            return ParseGenericMessage(topic, key, value, timestamp);
        }
    }

    public IEnumerable<string> GetSupportedTopics()
    {
        return _topicParsers.Keys;
    }

    private PositionUpdateMessage ParsePositionUpdate(string topic, string key, string value, DateTime timestamp)
    {
        using var document = JsonDocument.Parse(value);
        var root = document.RootElement;
        
        return new PositionUpdateMessage
        {
            Topic = topic,
            Key = key,
            Timestamp = timestamp,
            RawValue = value,
            ParsedData = JsonSerializer.Deserialize<Dictionary<string, object>>(value, _jsonOptions) ?? new(),
            AssetId = GetStringProperty(root, "id"),
            AssetName = GetStringProperty(root, "name"),
            AssetType = GetStringProperty(root, "type"),
            
            // NEW: Parse grid coordinates (primary format)
            GridPosition = ParseGridCoordinate(root, "gridPosition"),
            GridVelocity = ParseGridVelocity(root, "gridVelocity"),
            
            // Legacy coordinates for backwards compatibility
            Position = ParseVector2D(root, "position"),
            Velocity = ParseVector2D(root, "velocity"),
            
            SimulationTick = GetLongProperty(root, "simulationTick"),
            SimulationTime = GetDateTimeProperty(root, "simulationTime"),
            
            // Parse ship information if present
            ShipInfo = ParseShipInfo(root)
        };
    }

    private SimulationTickMessage ParseSimulationTick(string topic, string key, string value, DateTime timestamp)
    {
        using var document = JsonDocument.Parse(value);
        var root = document.RootElement;
        
        return new SimulationTickMessage
        {
            Topic = topic,
            Key = key,
            Timestamp = timestamp,
            RawValue = value,
            ParsedData = JsonSerializer.Deserialize<Dictionary<string, object>>(value, _jsonOptions) ?? new(),
            TickId = GetStringProperty(root, "tickId"),
            TickNumber = GetLongProperty(root, "tickNumber"),
            SimulationTime = GetDateTimeProperty(root, "simulationTime"),
            RealTime = GetDateTimeProperty(root, "realTime"),
            TimeScale = GetDoubleProperty(root, "timeScale"),
            DeltaTime = GetDoubleProperty(root, "deltaTime"),
            ProcessingLatency = TimeSpan.FromMilliseconds(GetNestedDoubleProperty(root, "performance", "processingLatency")),
            ScheduledEvents = GetScheduledEvents(root)
        };
    }

    private TimeControlMessage ParseTimeControl(string topic, string key, string value, DateTime timestamp)
    {
        using var document = JsonDocument.Parse(value);
        var root = document.RootElement;
        
        return new TimeControlMessage
        {
            Topic = topic,
            Key = key,
            Timestamp = timestamp,
            RawValue = value,
            ParsedData = JsonSerializer.Deserialize<Dictionary<string, object>>(value, _jsonOptions) ?? new(),
            ControlId = GetStringProperty(root, "controlId"),
            Action = GetStringProperty(root, "action"),
            RequestedBy = GetStringProperty(root, "requestedBy"),
            Reason = GetStringProperty(root, "reason"),
            PreviousTimeScale = GetDoubleProperty(root, "previousTimeScale"),
            NewTimeScale = GetDoubleProperty(root, "newTimeScale")
        };
    }

    private MarketUpdateMessage ParseMarketUpdate(string topic, string key, string value, DateTime timestamp)
    {
        using var document = JsonDocument.Parse(value);
        var root = document.RootElement;
        
        return new MarketUpdateMessage
        {
            Topic = topic,
            Key = key,
            Timestamp = timestamp,
            RawValue = value,
            ParsedData = JsonSerializer.Deserialize<Dictionary<string, object>>(value, _jsonOptions) ?? new(),
            MarketId = GetStringProperty(root, "marketId") ?? GetStringProperty(root, "locationId"),
            MarketName = GetStringProperty(root, "marketName") ?? GetStringProperty(root, "location"),
            Commodity = GetStringProperty(root, "commodity"),
            Price = GetDecimalProperty(root, "price"),
            PreviousPrice = GetDecimalProperty(root, "previousPrice"),
            Supply = GetIntProperty(root, "supply"),
            Demand = GetIntProperty(root, "demand"),
            PriceMovement = CalculatePriceMovement(GetDecimalProperty(root, "price"), GetDecimalProperty(root, "previousPrice"))
        };
    }

    private AgentDecisionMessage ParseAgentDecision(string topic, string key, string value, DateTime timestamp)
    {
        using var document = JsonDocument.Parse(value);
        var root = document.RootElement;
        
        return new AgentDecisionMessage
        {
            Topic = topic,
            Key = key,
            Timestamp = timestamp,
            RawValue = value,
            ParsedData = JsonSerializer.Deserialize<Dictionary<string, object>>(value, _jsonOptions) ?? new(),
            AgentId = GetStringProperty(root, "agentId"),
            AgentName = GetStringProperty(root, "agentName") ?? GetStringProperty(root, "agentId"),
            Decision = GetStringProperty(root, "decision") ?? GetStringProperty(root, "action"),
            Reasoning = GetStringProperty(root, "reasoning") ?? GetStringProperty(root, "reason"),
            Context = GetNestedDictionary(root, "context"),
            Confidence = GetDoubleProperty(root, "confidence"),
            DecisionTime = TimeSpan.FromMilliseconds(GetDoubleProperty(root, "decisionTimeMs"))
        };
    }

    private GenericMessage ParseGenericMessage(string topic, string key, string value, DateTime timestamp)
    {
        Dictionary<string, object> parsedData;
        string messageType = "Raw";
        
        try
        {
            parsedData = JsonSerializer.Deserialize<Dictionary<string, object>>(value, _jsonOptions) ?? new();
            messageType = "JSON";
        }
        catch
        {
            parsedData = new Dictionary<string, object> { ["rawValue"] = value };
        }
        
        return new GenericMessage
        {
            Topic = topic,
            Key = key,
            Timestamp = timestamp,
            RawValue = value,
            ParsedData = parsedData,
            MessageType = messageType
        };
    }

    // Helper methods for safe property extraction
    private string GetStringProperty(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.String 
            ? prop.GetString() ?? string.Empty 
            : string.Empty;
    }

    private long GetLongProperty(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var prop) && prop.TryGetInt64(out var value) 
            ? value 
            : 0;
    }

    private int GetIntProperty(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var prop) && prop.TryGetInt32(out var value) 
            ? value 
            : 0;
    }

    private double GetDoubleProperty(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var prop) && prop.TryGetDouble(out var value) 
            ? value 
            : 0.0;
    }

    private decimal GetDecimalProperty(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var prop) && prop.TryGetDecimal(out var value) 
            ? value 
            : 0m;
    }

    private DateTime GetDateTimeProperty(JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var prop))
        {
            if (prop.ValueKind == JsonValueKind.String && DateTime.TryParse(prop.GetString(), out var dateTime))
                return dateTime;
            if (prop.TryGetInt64(out var unixMs))
                return DateTimeOffset.FromUnixTimeMilliseconds(unixMs).DateTime;
        }
        return DateTime.MinValue;
    }

    private double GetNestedDoubleProperty(JsonElement element, string parentProperty, string childProperty)
    {
        return element.TryGetProperty(parentProperty, out var parent) 
            ? GetDoubleProperty(parent, childProperty) 
            : 0.0;
    }

    private GridCoordinate? ParseGridCoordinate(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var prop) || prop.ValueKind == JsonValueKind.Null)
            return null;
            
        var x = GetIntProperty(prop, "x");
        var y = GetIntProperty(prop, "y");
        
        return new GridCoordinate { X = x, Y = y };
    }

    private GridVelocity? ParseGridVelocity(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var prop) || prop.ValueKind == JsonValueKind.Null)
            return null;
            
        var x = GetIntProperty(prop, "x");
        var y = GetIntProperty(prop, "y");
        
        return new GridVelocity { X = x, Y = y };
    }

    private ShipInformation? ParseShipInfo(JsonElement element)
    {
        if (!element.TryGetProperty("shipInfo", out var shipInfo) || shipInfo.ValueKind == JsonValueKind.Null)
            return null;
            
        return new ShipInformation
        {
            ShipType = GetStringProperty(shipInfo, "shipType"),
            Fuel = GetIntProperty(shipInfo, "fuel"),
            MaxFuel = GetIntProperty(shipInfo, "maxFuel"),
            MovementMode = GetStringProperty(shipInfo, "movementMode"),
            Destination = ParseGridCoordinate(shipInfo, "destination"),
            Owner = GetStringProperty(shipInfo, "owner"),
            Faction = GetStringProperty(shipInfo, "faction"),
            Status = GetStringProperty(shipInfo, "status"),
            FuelEfficiency = GetStringProperty(shipInfo, "fuelEfficiency")
        };
    }

    private Vector2D ParseVector2D(JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var positionElement))
        {
            return new Vector2D
            {
                X = GetDoubleProperty(positionElement, "x"),
                Y = GetDoubleProperty(positionElement, "y")
            };
        }
        return new Vector2D();
    }

    private List<string> GetScheduledEvents(JsonElement element)
    {
        if (element.TryGetProperty("scheduledEvents", out var eventsElement) && 
            eventsElement.ValueKind == JsonValueKind.Array)
        {
            return eventsElement.EnumerateArray()
                .Where(e => e.TryGetProperty("eventId", out var _))
                .Select(e => GetStringProperty(e, "eventId"))
                .ToList();
        }
        return new List<string>();
    }

    private Dictionary<string, object> GetNestedDictionary(JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var nestedElement))
        {
            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, object>>(nestedElement.GetRawText(), _jsonOptions) ?? new();
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }
        return new Dictionary<string, object>();
    }

    private string CalculatePriceMovement(decimal currentPrice, decimal previousPrice)
    {
        if (previousPrice == 0) return "NEW";
        if (currentPrice > previousPrice) return "UP";
        if (currentPrice < previousPrice) return "DOWN";
        return "STABLE";
    }
} 