using VisualizerService.Models;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace VisualizerService.Services
{
    /// <summary>
    /// Simplified data service for the Duren System only
    /// Follows KISS principle - single system, simple operations
    /// </summary>
    public class DurenSystemDataService
    {
        private readonly ILogger<DurenSystemDataService> _logger;
        private readonly IHubContext<Hubs.DurenSystemHub>? _hubContext;
        private readonly BatchUpdateService? _batchUpdateService;
        private DurenSystemState _currentState = new();
        private readonly ConcurrentDictionary<string, Ship> _ships = new();
        private readonly ConcurrentDictionary<string, DurenSystemAsset> _staticAssets = new();

        public DurenSystemDataService(
            ILogger<DurenSystemDataService> logger, 
            IHubContext<Hubs.DurenSystemHub>? hubContext = null,
            BatchUpdateService? batchUpdateService = null)
        {
            _logger = logger;
            _hubContext = hubContext;
            _batchUpdateService = batchUpdateService;
            InitializeDefaultAssets();
        }

        // Simple data access for single system
        public DurenSystemState GetCurrentState()
        {
            _currentState.Ships = _ships.Values.ToList();
            _currentState.StaticAssets = _staticAssets.Values.ToList();
            _currentState.LastUpdate = DateTime.UtcNow;
            return _currentState;
        }

        public IEnumerable<DurenSystemAsset> GetStaticAssets() => _staticAssets.Values;

        public IEnumerable<Ship> GetShips() => _ships.Values;

        public Ship? GetShip(string shipId) => _ships.GetValueOrDefault(shipId);

        public DurenSystemAsset? GetAsset(string assetId) => _staticAssets.GetValueOrDefault(assetId);

        // Real-time updates
        public event EventHandler<DurenSystemState>? SystemUpdated;
        public event EventHandler<Ship>? ShipMoved;
        public event EventHandler<DurenSystemAsset>? AssetAdded;

        public void UpdateShipPosition(string shipId, GridPosition newPosition, Velocity? newVelocity = null)
        {
            if (_ships.TryGetValue(shipId, out var ship))
            {
                var updatedShip = ship with 
                { 
                    Position = newPosition,
                    Velocity = newVelocity ?? ship.Velocity
                };
                
                _ships[shipId] = updatedShip;
                ShipMoved?.Invoke(this, updatedShip);
                
                _logger.LogDebug("Updated ship {ShipId} position to ({X}, {Y})", shipId, newPosition.X, newPosition.Y);
            }
            else
            {
                _logger.LogWarning("Attempted to update position for unknown ship: {ShipId}", shipId);
            }
        }

        public async Task AddOrUpdateShip(Ship ship)
        {
            _ships[ship.Id] = ship;
            ShipMoved?.Invoke(this, ship);
            
            // Use batch update service if available, otherwise direct SignalR
            if (_batchUpdateService != null)
            {
                _batchUpdateService.QueueShipUpdate(ship);
            }
            else if (_hubContext != null)
            {
                await _hubContext.Clients.Group("duren-system").SendAsync("ShipMoved", ship);
            }
            
            _logger.LogDebug("Added/updated ship: {ShipId} ({ShipType})", ship.Id, ship.ShipType);
        }

        public async Task AddStaticAsset(DurenSystemAsset asset)
        {
            _staticAssets[asset.Id] = asset;
            AssetAdded?.Invoke(this, asset);
            
            // Use batch update service if available, otherwise direct SignalR
            if (_batchUpdateService != null)
            {
                _batchUpdateService.QueueAssetUpdate(asset);
            }
            else if (_hubContext != null)
            {
                await _hubContext.Clients.Group("duren-system").SendAsync("AssetAdded", asset);
            }
            
            _logger.LogDebug("Added static asset: {AssetId} ({AssetType})", asset.Id, asset.Type);
        }

        public void RemoveShip(string shipId)
        {
            if (_ships.TryRemove(shipId, out var removedShip))
            {
                _logger.LogDebug("Removed ship: {ShipId}", shipId);
            }
        }

        // Statistics for UI
        public int GetTotalAssetCount() => _ships.Count + _staticAssets.Count;
        public int GetShipCount() => _ships.Count;
        public int GetCelestialBodyCount() => _staticAssets.Values.Count(a => a.Type == "Planet" || a.Type == "Star");
        public DateTime GetLastUpdateTime() => _currentState.LastUpdate;

        private void InitializeDefaultAssets()
        {
            // Add the Duren Star at center
            var durenStar = new DurenSystemAsset(
                Id: "duren-star",
                Name: "Duren",
                Type: "Star",
                Position: new GridPosition(0, 0),
                ImagePath: "/images/star.png"
            );
            
            // Use synchronous version during initialization (no SignalR context yet)
            _staticAssets[durenStar.Id] = durenStar;
            AssetAdded?.Invoke(this, durenStar);

            _logger.LogInformation("Initialized Duren System with default assets");
        }

        // Process legacy asset position updates from Kafka
        public async Task UpdateAssetPositions(Dictionary<string, AssetPosition> assetPositions)
        {
            foreach (var (assetId, assetPosition) in assetPositions)
            {
                // Convert legacy AssetPosition to our new models
                var gridPos = new GridPosition((int)assetPosition.Position.X, (int)assetPosition.Position.Y);
                var velocity = new Velocity { X = assetPosition.Velocity.X, Y = assetPosition.Velocity.Y };

                // Check if it's a ship or static asset
                if (assetPosition.Type == "Ship")
                {
                    var ship = new Ship(
                        Id: assetId,
                        Name: assetPosition.Name,
                        ShipType: assetPosition.Type,
                        Position: gridPos,
                        Velocity: velocity,
                        OwnerId: assetPosition.OwnerName
                    );
                    await AddOrUpdateShip(ship);
                }
                else
                {
                    var asset = new DurenSystemAsset(
                        Id: assetId,
                        Name: assetPosition.Name,
                        Type: assetPosition.Type,
                        Position: gridPos,
                        ImagePath: GetImagePathForType(assetPosition.Type)
                    );
                    await AddStaticAsset(asset);
                }
            }

            // Notify that the system has been updated
            var currentState = GetCurrentState();
            SystemUpdated?.Invoke(this, currentState);
            
            // Broadcast to SignalR clients
            if (_hubContext != null)
            {
                await _hubContext.Clients.Group("duren-system").SendAsync("SystemUpdated", currentState);
            }
        }

        private static string GetImagePathForType(string assetType) => assetType.ToLower() switch
        {
            "planet" => "/images/planet.png",
            "station" => "/images/station.png",
            "asteroid" => "/images/asteroid.png",
            "star" => "/images/star.png",
            _ => "/images/unknown.png"
        };
    }
} 