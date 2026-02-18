using Microsoft.AspNetCore.SignalR;
using VisualizerService.Models;
using VisualizerService.Services;
using System.Collections.Concurrent;

namespace VisualizerService.Hubs
{
    /// <summary>
    /// Enhanced SignalR hub for Duren System real-time updates
    /// Step 3: Advanced features with batching, monitoring, and resilience
    /// </summary>
    public class DurenSystemHub : Hub
    {
        private readonly ILogger<DurenSystemHub> _logger;
        private readonly DurenSystemDataService _systemService;
        private readonly BatchUpdateService _batchUpdateService;
        private static readonly ConcurrentDictionary<string, DateTime> _connectionTimes = new();
        private static readonly ConcurrentDictionary<string, int> _messagesSent = new();
        private static readonly ConcurrentDictionary<string, HubClientStats> _clientStats = new();

        public DurenSystemHub(
            ILogger<DurenSystemHub> logger, 
            DurenSystemDataService systemService,
            BatchUpdateService batchUpdateService)
        {
            _logger = logger;
            _systemService = systemService;
            _batchUpdateService = batchUpdateService;
        }

        #region Connection Management

        public override async Task OnConnectedAsync()
        {
            var connectionId = Context.ConnectionId;
            _connectionTimes[connectionId] = DateTime.UtcNow;
            _messagesSent[connectionId] = 0;
            _clientStats[connectionId] = new HubClientStats();
            
            await JoinDurenSystem();
            _logger.LogInformation("Client {ConnectionId} connected to Duren System Hub", connectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connectionId = Context.ConnectionId;
            var connectionDuration = _connectionTimes.TryRemove(connectionId, out var startTime) 
                ? DateTime.UtcNow - startTime 
                : TimeSpan.Zero;
            
            var messageCount = _messagesSent.TryRemove(connectionId, out var count) ? count : 0;
            var stats = _clientStats.TryRemove(connectionId, out var clientStats) ? clientStats : null;
            
            await LeaveDurenSystem();
            
            if (exception != null)
            {
                _logger.LogWarning(exception, 
                    "Client {ConnectionId} disconnected with error after {Duration:mm\\:ss}, sent {MessageCount} messages", 
                    connectionId, connectionDuration, messageCount);
            }
            else
            {
                _logger.LogInformation(
                    "Client {ConnectionId} disconnected cleanly after {Duration:mm\\:ss}, sent {MessageCount} messages, " +
                    "processed {BatchCount} batches, {UpdateCount} updates",
                    connectionId, connectionDuration, messageCount,
                    stats?.BatchesProcessed ?? 0, stats?.UpdatesProcessed ?? 0);
            }
            
            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinDurenSystem()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "duren-system");
            _logger.LogDebug("Client {ConnectionId} joined Duren System group", Context.ConnectionId);
            
            // Send current state to new client
            try
            {
                var currentState = _systemService.GetCurrentState();
                await Clients.Caller.SendAsync("SystemUpdated", currentState);
                IncrementMessageCount(Context.ConnectionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send initial system state to client {ConnectionId}", Context.ConnectionId);
            }
        }

        public async Task LeaveDurenSystem()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "duren-system");
            _logger.LogDebug("Client {ConnectionId} left Duren System group", Context.ConnectionId);
        }

        #endregion

        #region Broadcasting Methods

        public async Task BroadcastShipMovement(Ship ship)
        {
            try
            {
                await Clients.Group("duren-system").SendAsync("ShipMoved", ship);
                _logger.LogDebug("Broadcasted ship movement: {ShipId} to position ({X}, {Y})", 
                    ship.Id, ship.Position.X, ship.Position.Y);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to broadcast ship movement for {ShipId}", ship.Id);
            }
        }

        public async Task BroadcastSystemUpdate(DurenSystemState state)
        {
            try
            {
                await Clients.Group("duren-system").SendAsync("SystemUpdated", state);
                _logger.LogDebug("Broadcasted system update with {AssetCount} total assets, {ShipCount} ships", 
                    state.TotalAssets, state.ShipCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to broadcast system update");
            }
        }

        public async Task BroadcastAssetAdded(DurenSystemAsset asset)
        {
            try
            {
                await Clients.Group("duren-system").SendAsync("AssetAdded", asset);
                _logger.LogDebug("Broadcasted asset added: {AssetId} ({AssetType})", asset.Id, asset.Type);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to broadcast asset addition for {AssetId}", asset.Id);
            }
        }

        public async Task BroadcastBatchUpdate(BatchUpdate batchUpdate)
        {
            try
            {
                await Clients.Group("duren-system").SendAsync("BatchUpdate", batchUpdate);
                _logger.LogDebug("Broadcasted batch update with {ShipCount} ships, {AssetCount} assets", 
                    batchUpdate.Ships.Count, batchUpdate.Assets.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to broadcast batch update");
            }
        }

        #endregion

        #region Client Request Handlers

        [HubMethodName("RequestSystemState")]
        public async Task RequestSystemState()
        {
            try
            {
                var currentState = _systemService.GetCurrentState();
                await Clients.Caller.SendAsync("SystemUpdated", currentState);
                IncrementMessageCount(Context.ConnectionId);
                _logger.LogDebug("Sent system state to client {ConnectionId}", Context.ConnectionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send system state to client {ConnectionId}", Context.ConnectionId);
                await Clients.Caller.SendAsync("Error", "Failed to retrieve system state");
            }
        }

        [HubMethodName("RequestShipInfo")]
        public async Task RequestShipInfo(string shipId)
        {
            try
            {
                var ship = _systemService.GetShip(shipId);
                if (ship != null)
                {
                    await Clients.Caller.SendAsync("ShipInfo", ship);
                    IncrementMessageCount(Context.ConnectionId);
                    _logger.LogDebug("Sent ship info for {ShipId} to client {ConnectionId}", shipId, Context.ConnectionId);
                }
                else
                {
                    await Clients.Caller.SendAsync("Error", $"Ship {shipId} not found");
                    _logger.LogWarning("Client {ConnectionId} requested info for unknown ship: {ShipId}", 
                        Context.ConnectionId, shipId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send ship info for {ShipId} to client {ConnectionId}", 
                    shipId, Context.ConnectionId);
                await Clients.Caller.SendAsync("Error", "Failed to retrieve ship information");
            }
        }

        [HubMethodName("RequestAssetInfo")]
        public async Task RequestAssetInfo(string assetId)
        {
            try
            {
                var asset = _systemService.GetAsset(assetId);
                if (asset != null)
                {
                    await Clients.Caller.SendAsync("AssetInfo", asset);
                    IncrementMessageCount(Context.ConnectionId);
                    _logger.LogDebug("Sent asset info for {AssetId} to client {ConnectionId}", assetId, Context.ConnectionId);
                }
                else
                {
                    await Clients.Caller.SendAsync("Error", $"Asset {assetId} not found");
                    _logger.LogWarning("Client {ConnectionId} requested info for unknown asset: {AssetId}", 
                        Context.ConnectionId, assetId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send asset info for {AssetId} to client {ConnectionId}", 
                    assetId, Context.ConnectionId);
                await Clients.Caller.SendAsync("Error", "Failed to retrieve asset information");
            }
        }

        [HubMethodName("Ping")]
        public async Task Ping()
        {
            try
            {
                await Clients.Caller.SendAsync("Pong", DateTime.UtcNow);
                _logger.LogDebug("Responded to ping from client {ConnectionId}", Context.ConnectionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to respond to ping from client {ConnectionId}", Context.ConnectionId);
            }
        }

        [HubMethodName("GetHubStats")]
        public async Task GetHubStats()
        {
            try
            {
                var stats = new HubStatistics(
                    ConnectedClients: _connectionTimes.Count,
                    TotalMessagesSent: _messagesSent.Values.Sum(),
                    AverageConnectionDuration: _connectionTimes.Values.Any() 
                        ? TimeSpan.FromTicks((long)_connectionTimes.Values.Select(t => (DateTime.UtcNow - t).Ticks).Average())
                        : TimeSpan.Zero,
                    SystemState: _systemService.GetCurrentState(),
                    BatchUpdateStats: _batchUpdateService.GetStatistics()
                );

                await Clients.Caller.SendAsync("HubStats", stats);
                IncrementMessageCount(Context.ConnectionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send hub statistics to client {ConnectionId}", Context.ConnectionId);
                await Clients.Caller.SendAsync("Error", "Failed to retrieve hub statistics");
            }
        }

        #endregion

        #region Helper Methods

        private void IncrementMessageCount(string connectionId)
        {
            _messagesSent.AddOrUpdate(connectionId, 1, (key, value) => value + 1);
        }

        public static int GetConnectedClientCount() => _connectionTimes.Count;
        
        public static int GetTotalMessagesSent() => _messagesSent.Values.Sum();

        #endregion
    }

    /// <summary>
    /// Statistics for individual client connections
    /// </summary>
    public class HubClientStats
    {
        public int BatchesProcessed { get; set; }
        public int UpdatesProcessed { get; set; }
        public DateTime LastUpdateTime { get; set; }
    }
} 