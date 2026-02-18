using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using VisualizerService.Hubs;
using VisualizerService.Models;

namespace VisualizerService.Services;

public class UniverseDataService
{
    private readonly IHubContext<UniverseHub> _hubContext;
    private readonly ILogger<UniverseDataService> _logger;
    private readonly ConcurrentDictionary<string, AssetPosition> _assetPositions = new();
    private DateTime _lastUpdateTime = DateTime.UtcNow;

    public UniverseDataService(IHubContext<UniverseHub> hubContext, ILogger<UniverseDataService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public void UpdateAssetPositions(Dictionary<string, AssetPosition> positions)
    {
        foreach (var (key, position) in positions)
        {
            _assetPositions.AddOrUpdate(key, position, (_, _) => position);
        }
        
        _lastUpdateTime = DateTime.UtcNow;
        
        // Broadcast to all connected clients
        _ = Task.Run(async () =>
        {
            try
            {
                await _hubContext.Clients.Group("Universe").SendAsync("UniverseUpdated", GetCurrentUniverseState());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error broadcasting universe update");
            }
        });
    }

    public UniverseState GetCurrentUniverseState()
    {
        var positions = _assetPositions.Values.ToList();
        
        return new UniverseState
        {
            Assets = positions,
            LastUpdate = _lastUpdateTime,
            TotalAssets = positions.Count,
            Ships = positions.Count(p => p.Type == "Ship"),
            CelestialBodies = positions.Count(p => p.Type != "Ship")
        };
    }

    public int GetTotalAssetCount() => _assetPositions.Count;
    public int GetShipCount() => _assetPositions.Values.Count(p => p.Type == "Ship");
    public int GetCelestialBodyCount() => _assetPositions.Values.Count(p => p.Type != "Ship");
    public DateTime GetLastUpdateTime() => _lastUpdateTime;
} 