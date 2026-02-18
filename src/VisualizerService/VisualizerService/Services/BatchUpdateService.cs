using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.IO.Compression;
using System.Text.Json;
using VisualizerService.Hubs;
using VisualizerService.Models;

namespace VisualizerService.Services
{
    /// <summary>
    /// Service for batching and efficiently broadcasting updates to SignalR clients
    /// Step 3: Performance optimization through update batching
    /// </summary>
    public class BatchUpdateService : IDisposable
    {
        private readonly ILogger<BatchUpdateService> _logger;
        private readonly IHubContext<DurenSystemHub> _hubContext;
        private readonly Timer _batchTimer;
        private readonly SemaphoreSlim _batchLock = new(1, 1);
        private readonly Timer _healthCheckTimer;
        
        // Batch collections
        private readonly ConcurrentQueue<Ship> _pendingShipUpdates = new();
        private readonly ConcurrentQueue<DurenSystemAsset> _pendingAssetUpdates = new();
        private readonly ConcurrentDictionary<string, Ship> _latestShipStates = new();
        private readonly ConcurrentDictionary<string, DurenSystemAsset> _latestAssetStates = new();
        private readonly ConcurrentQueue<BatchUpdate> _failedBatches = new();
        
        // Configuration
        private readonly int _batchIntervalMs;
        private readonly int _maxBatchSize;
        private readonly int _maxRetries;
        private readonly int _compressionThreshold;
        private readonly int _healthCheckIntervalMs;
        
        // Statistics
        private long _totalBatchesSent = 0;
        private long _totalUpdatesProcessed = 0;
        private long _totalRetries = 0;
        private long _totalCompressedBatches = 0;
        private DateTime _lastBatchTime = DateTime.UtcNow;
        private DateTime _lastHealthCheck = DateTime.UtcNow;
        private int _consecutiveFailures = 0;

        public BatchUpdateService(
            ILogger<BatchUpdateService> logger,
            IHubContext<DurenSystemHub> hubContext,
            IConfiguration configuration)
        {
            _logger = logger;
            _hubContext = hubContext;
            
            // Configuration with defaults
            _batchIntervalMs = configuration.GetValue("BatchUpdate:IntervalMs", 250); // 4 times per second
            _maxBatchSize = configuration.GetValue("BatchUpdate:MaxBatchSize", 100);
            _maxRetries = configuration.GetValue("BatchUpdate:MaxRetries", 3);
            _compressionThreshold = configuration.GetValue("BatchUpdate:CompressionThreshold", 50);
            _healthCheckIntervalMs = configuration.GetValue("BatchUpdate:HealthCheckIntervalMs", 60000); // 1 minute
            
            // Start batch processing timer
            _batchTimer = new Timer(ProcessBatch, null, 
                TimeSpan.FromMilliseconds(_batchIntervalMs), 
                TimeSpan.FromMilliseconds(_batchIntervalMs));
            
            // Start health check timer
            _healthCheckTimer = new Timer(PerformHealthCheck, null,
                TimeSpan.FromMilliseconds(_healthCheckIntervalMs),
                TimeSpan.FromMilliseconds(_healthCheckIntervalMs));
            
            _logger.LogInformation("BatchUpdateService started with {IntervalMs}ms interval, max batch size {MaxBatchSize}", 
                _batchIntervalMs, _maxBatchSize);
        }

        #region Public Methods

        /// <summary>
        /// Queue a ship update for batching
        /// </summary>
        public void QueueShipUpdate(Ship ship)
        {
            try
            {
                _latestShipStates[ship.Id] = ship;
                _pendingShipUpdates.Enqueue(ship);
                Interlocked.Increment(ref _totalUpdatesProcessed);
                
                _logger.LogTrace("Queued ship update: {ShipId}", ship.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error queuing ship update for {ShipId}", ship.Id);
            }
        }

        /// <summary>
        /// Queue an asset update for batching
        /// </summary>
        public void QueueAssetUpdate(DurenSystemAsset asset)
        {
            try
            {
                _latestAssetStates[asset.Id] = asset;
                _pendingAssetUpdates.Enqueue(asset);
                Interlocked.Increment(ref _totalUpdatesProcessed);
                
                _logger.LogTrace("Queued asset update: {AssetId}", asset.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error queuing asset update for {AssetId}", asset.Id);
            }
        }

        /// <summary>
        /// Force immediate batch processing (for testing or urgent updates)
        /// </summary>
        public async Task FlushBatch()
        {
            await Task.Run(() => ProcessBatch(null));
        }

        /// <summary>
        /// Get current batch statistics
        /// </summary>
        public BatchUpdateStatistics GetStatistics()
        {
            return new BatchUpdateStatistics
            {
                TotalBatchesSent = _totalBatchesSent,
                TotalUpdatesProcessed = _totalUpdatesProcessed,
                TotalRetries = _totalRetries,
                TotalCompressedBatches = _totalCompressedBatches,
                PendingShipUpdates = _pendingShipUpdates.Count,
                PendingAssetUpdates = _pendingAssetUpdates.Count,
                FailedBatches = _failedBatches.Count,
                LastBatchTime = _lastBatchTime,
                LastHealthCheck = _lastHealthCheck,
                ConsecutiveFailures = _consecutiveFailures,
                BatchIntervalMs = _batchIntervalMs,
                MaxBatchSize = _maxBatchSize,
                CurrentBatchSize = CalculateOptimalBatchSize()
            };
        }

        #endregion

        #region Private Methods

        private int CalculateOptimalBatchSize()
        {
            var clientCount = DurenSystemHub.GetConnectedClientCount();
            if (clientCount == 0) return _maxBatchSize;
            
            // Adjust batch size based on client count
            // More clients = smaller batches to reduce per-client latency
            return Math.Max(10, Math.Min(_maxBatchSize, _maxBatchSize / (int)Math.Sqrt(clientCount)));
        }

        private void ProcessBatch(object? state)
        {
            // Fire and forget async logic
            Task.Run(ProcessBatchCore);
        }

        private async Task ProcessBatchCore()
        {
            if (!await _batchLock.WaitAsync(10))
            {
                _logger.LogTrace("Batch processing already in progress, skipping");
                return;
            }

            try
            {
                var startTime = DateTime.UtcNow;
                var optimalBatchSize = CalculateOptimalBatchSize();
                var ships = new List<Ship>();
                var assets = new List<DurenSystemAsset>();

                // Process failed batches first
                if (_failedBatches.TryDequeue(out var failedBatch))
                {
                    ships.AddRange(failedBatch.Ships);
                    assets.AddRange(failedBatch.Assets);
                    Interlocked.Increment(ref _totalRetries);
                }

                // Collect unique ship updates (latest state only)
                var processedShipIds = new HashSet<string>();
                while (ships.Count < optimalBatchSize && _pendingShipUpdates.TryDequeue(out var ship))
                {
                    if (!processedShipIds.Contains(ship.Id))
                    {
                        // Use latest state for this ship
                        if (_latestShipStates.TryGetValue(ship.Id, out var latestShip))
                        {
                            ships.Add(latestShip);
                            processedShipIds.Add(ship.Id);
                        }
                    }
                }

                // Collect unique asset updates (latest state only)
                var processedAssetIds = new HashSet<string>();
                while (assets.Count < optimalBatchSize && _pendingAssetUpdates.TryDequeue(out var asset))
                {
                    if (!processedAssetIds.Contains(asset.Id))
                    {
                        // Use latest state for this asset
                        if (_latestAssetStates.TryGetValue(asset.Id, out var latestAsset))
                        {
                            assets.Add(latestAsset);
                            processedAssetIds.Add(asset.Id);
                        }
                    }
                }

                // Send batch if we have updates
                if (ships.Count > 0 || assets.Count > 0)
                {
                    var batchUpdate = new BatchUpdate(ships, assets, DateTime.UtcNow);
                    
                    try
                    {
                        // Compress large batches
                        if (ships.Count + assets.Count >= _compressionThreshold)
                        {
                            var compressedBatch = CompressBatch(batchUpdate);
                            await _hubContext.Clients.Group("duren-system").SendAsync("CompressedBatchUpdate", compressedBatch);
                            Interlocked.Increment(ref _totalCompressedBatches);
                        }
                        else
                        {
                            await _hubContext.Clients.Group("duren-system").SendAsync("BatchUpdate", batchUpdate);
                        }
                        
                        Interlocked.Increment(ref _totalBatchesSent);
                        _lastBatchTime = DateTime.UtcNow;
                        _consecutiveFailures = 0;
                        
                        var processingTime = DateTime.UtcNow - startTime;
                        _logger.LogDebug("Sent batch update: {ShipCount} ships, {AssetCount} assets in {ProcessingTime}ms",
                            ships.Count, assets.Count, processingTime.TotalMilliseconds);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending batch update");
                        _consecutiveFailures++;
                        
                        // Re-queue failed updates for retry if under max retries
                        if (_consecutiveFailures <= _maxRetries)
                        {
                            _failedBatches.Enqueue(batchUpdate);
                        }
                        else
                        {
                            // Re-queue individual updates for next batch
                            foreach (var ship in ships)
                                _pendingShipUpdates.Enqueue(ship);
                            foreach (var asset in assets)
                                _pendingAssetUpdates.Enqueue(asset);
                        }
                    }
                }
                else
                {
                    _logger.LogTrace("No pending updates to batch");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in batch processing");
            }
            finally
            {
                _batchLock.Release();
            }
        }

        private byte[] CompressBatch(BatchUpdate batch)
        {
            var json = JsonSerializer.Serialize(batch);
            using var memoryStream = new MemoryStream();
            using (var gzipStream = new GZipStream(memoryStream, CompressionLevel.Fastest))
            using (var writer = new StreamWriter(gzipStream))
            {
                writer.Write(json);
            }
            return memoryStream.ToArray();
        }

        private void PerformHealthCheck(object? state)
        {
            try
            {
                var stats = GetStatistics();
                _lastHealthCheck = DateTime.UtcNow;

                // Log health metrics
                _logger.LogInformation(
                    "BatchUpdateService health check: {TotalBatches} batches, {TotalUpdates} updates, " +
                    "{PendingShips} pending ships, {PendingAssets} pending assets, {FailedBatches} failed batches, " +
                    "{ConsecutiveFailures} consecutive failures",
                    stats.TotalBatchesSent,
                    stats.TotalUpdatesProcessed,
                    stats.PendingShipUpdates,
                    stats.PendingAssetUpdates,
                    stats.FailedBatches,
                    stats.ConsecutiveFailures);

                // Alert on high failure rate
                if (stats.ConsecutiveFailures >= _maxRetries)
                {
                    _logger.LogWarning("High failure rate detected: {ConsecutiveFailures} consecutive failures", 
                        stats.ConsecutiveFailures);
                }

                // Alert on large pending queues
                if (stats.PendingShipUpdates + stats.PendingAssetUpdates > _maxBatchSize * 2)
                {
                    _logger.LogWarning("Large pending update queue: {TotalPending} updates", 
                        stats.PendingShipUpdates + stats.PendingAssetUpdates);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during health check");
            }
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            _batchTimer?.Dispose();
            _healthCheckTimer?.Dispose();
            _batchLock?.Dispose();
            
            _logger.LogInformation(
                "BatchUpdateService disposed. Final stats: {TotalBatches} batches, {TotalUpdates} updates, " +
                "{TotalRetries} retries, {TotalCompressed} compressed batches",
                _totalBatchesSent, _totalUpdatesProcessed, _totalRetries, _totalCompressedBatches);
        }

        #endregion
    }
} 