using System.Text.Json.Serialization;

namespace VisualizerService.Models
{
    /// <summary>
    /// Grid position for assets in the Duren System
    /// </summary>
    public record GridPosition(int X, int Y);



    /// <summary>
    /// Static asset in the Duren System (planets, stations, asteroids)
    /// </summary>
    public record DurenSystemAsset(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("type")] string Type,  // Planet, Station, Asteroid - matches existing images
        [property: JsonPropertyName("position")] GridPosition Position,
        [property: JsonPropertyName("imagePath")] string? ImagePath = null
    );

    /// <summary>
    /// Ship in the Duren System
    /// </summary>
    public record Ship(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("shipType")] string ShipType,  // Use existing ship types from data
        [property: JsonPropertyName("position")] GridPosition Position,
        [property: JsonPropertyName("velocity")] Velocity Velocity,
        [property: JsonPropertyName("ownerId")] string? OwnerId = null
    );

    /// <summary>
    /// Complete state of the Duren System
    /// </summary>
    public class DurenSystemState
    {
        [JsonPropertyName("staticAssets")]
        public List<DurenSystemAsset> StaticAssets { get; set; } = new();  // Planets, stations, asteroids

        [JsonPropertyName("ships")]
        public List<Ship> Ships { get; set; } = new();

        [JsonPropertyName("lastUpdate")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("totalAssets")]
        public int TotalAssets => StaticAssets.Count + Ships.Count;

        [JsonPropertyName("shipCount")]
        public int ShipCount => Ships.Count;

        [JsonPropertyName("celestialBodies")]
        public int CelestialBodies => StaticAssets.Count(a => a.Type == "Planet" || a.Type == "Star");
    }

    /// <summary>
    /// Batch update for efficient SignalR broadcasting
    /// </summary>
    public record BatchUpdate(
        List<Ship> Ships,
        List<DurenSystemAsset> Assets,
        DateTime Timestamp
    );

    /// <summary>
    /// Statistics for batch update performance monitoring
    /// </summary>
    public record BatchUpdateStatistics
    {
        public long TotalBatchesSent { get; init; }
        public long TotalUpdatesProcessed { get; init; }
        public long TotalRetries { get; init; }
        public long TotalCompressedBatches { get; init; }
        public int PendingShipUpdates { get; init; }
        public int PendingAssetUpdates { get; init; }
        public int FailedBatches { get; init; }
        public DateTime LastBatchTime { get; init; }
        public DateTime LastHealthCheck { get; init; }
        public int ConsecutiveFailures { get; init; }
        public int BatchIntervalMs { get; init; }
        public int MaxBatchSize { get; init; }
        public int CurrentBatchSize { get; init; }
    }

    /// <summary>
    /// Hub statistics for monitoring and diagnostics
    /// </summary>
    public record HubStatistics(
        int ConnectedClients,
        int TotalMessagesSent,
        TimeSpan AverageConnectionDuration,
        DurenSystemState SystemState,
        BatchUpdateStatistics BatchUpdateStats
    );
} 