using Confluent.Kafka;
using System.Text.Json;
using VisualizerService.Models;
using VisualizerService.Services;
using SpaceTrader.Messaging.Topics;
using System.Collections.Concurrent;

namespace VisualizerService.Services
{
    /// <summary>
    /// Enhanced Kafka consumer with structured message processing
    /// Step 3: Advanced message handling with batching and resilience
    /// </summary>
    public class KafkaConsumerBackgroundService : BackgroundService
    {
        private readonly ILogger<KafkaConsumerBackgroundService> _logger;
        private readonly DurenSystemDataService _durenSystemService;
        private readonly IConfiguration _configuration;
        private readonly Dictionary<string, Func<string, Task>> _messageHandlers;
        private readonly ConcurrentQueue<(string Topic, string Message, DateTime Timestamp)> _messageQueue = new();
        private readonly Timer _batchProcessingTimer;
        private readonly SemaphoreSlim _processingLock = new(1, 1);
        
        // Performance tracking
        private long _totalMessagesProcessed = 0;
        private long _totalProcessingErrors = 0;
        private readonly ConcurrentDictionary<string, long> _messageCountByTopic = new();
        private readonly ConcurrentDictionary<string, TimeSpan> _averageProcessingTimeByTopic = new();

        public KafkaConsumerBackgroundService(
            ILogger<KafkaConsumerBackgroundService> logger,
            DurenSystemDataService durenSystemService,
            IConfiguration configuration)
        {
            _logger = logger;
            _durenSystemService = durenSystemService;
            _configuration = configuration;
            
            // Initialize structured message handlers
            _messageHandlers = new Dictionary<string, Func<string, Task>>
            {
                [SpaceTraderTopics.PositionUpdates] = HandlePositionUpdate,
                [SpaceTraderTopics.AgentUpdates] = HandleAgentUpdate,
                [SpaceTraderTopics.SimulationTicks] = HandleSimulationTick,
                [SpaceTraderTopics.MarketUpdates] = HandleMarketUpdate
                // [SpaceTraderTopics.TimeControlEvents] = HandleTimeControl // Disabled for local/dev
            };

            // Initialize batch processing timer (process every 100ms)
            _batchProcessingTimer = new Timer(ProcessMessageBatch, null, TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(100));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _configuration.GetConnectionString("Kafka") ?? "localhost:9092",
                GroupId = "visualizer-service",
                AutoOffsetReset = AutoOffsetReset.Latest,
                EnableAutoCommit = true,
                StatisticsIntervalMs = 5000,
                SessionTimeoutMs = 30000,
                HeartbeatIntervalMs = 3000,
                MaxPollIntervalMs = 300000
            };

            var topics = _messageHandlers.Keys.ToArray();
            
            using var consumer = new ConsumerBuilder<Ignore, string>(config)
                .SetErrorHandler((_, e) => _logger.LogError("Kafka consumer error: {Error}", e.Reason))
                .SetStatisticsHandler((_, json) => LogKafkaStatistics(json))
                .Build();

            try
            {
                consumer.Subscribe(topics);
                _logger.LogInformation("Kafka consumer started, subscribed to topics: {Topics}", string.Join(", ", topics));

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = consumer.Consume(stoppingToken);
                        if (consumeResult?.Message?.Value != null)
                        {
                            // Queue message for batch processing
                            _messageQueue.Enqueue((consumeResult.Topic, consumeResult.Message.Value, DateTime.UtcNow));
                            
                            // Track message count by topic
                            _messageCountByTopic.AddOrUpdate(consumeResult.Topic, 1, (key, value) => value + 1);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka consume error: {Error}", ex.Error.Reason);
                        Interlocked.Increment(ref _totalProcessingErrors);
                        
                        // Wait before retrying on consume errors
                        await Task.Delay(1000, stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Unexpected error in Kafka consumer");
                        Interlocked.Increment(ref _totalProcessingErrors);
                        await Task.Delay(5000, stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in Kafka consumer");
            }
            finally
            {
                try
                {
                    consumer.Close();
                    _logger.LogInformation("Kafka consumer closed");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error closing Kafka consumer");
                }
            }
        }

        private async void ProcessMessageBatch(object? state)
        {
            if (_messageQueue.IsEmpty || !await _processingLock.WaitAsync(10))
                return;

            try
            {
                var batch = new List<(string Topic, string Message, DateTime Timestamp)>();
                
                // Dequeue up to 50 messages for batch processing
                while (batch.Count < 50 && _messageQueue.TryDequeue(out var message))
                {
                    batch.Add(message);
                }

                if (batch.Count == 0)
                    return;

                // Group messages by topic for efficient processing
                var messagesByTopic = batch.GroupBy(m => m.Topic).ToList();
                
                foreach (var topicGroup in messagesByTopic)
                {
                    var topic = topicGroup.Key;
                    var messages = topicGroup.ToList();
                    
                    if (_messageHandlers.TryGetValue(topic, out var handler))
                    {
                        var startTime = DateTime.UtcNow;
                        
                        try
                        {
                            // Process messages in parallel for better performance
                            var tasks = messages.Select(m => ProcessSingleMessage(handler, m.Message, topic));
                            await Task.WhenAll(tasks);
                            
                            var processingTime = DateTime.UtcNow - startTime;
                            UpdateAverageProcessingTime(topic, processingTime);
                            
                            _logger.LogDebug("Processed {MessageCount} {Topic} messages in {ProcessingTime}ms", 
                                messages.Count, topic, processingTime.TotalMilliseconds);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error processing batch for topic {Topic}", topic);
                            Interlocked.Add(ref _totalProcessingErrors, messages.Count);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("No handler found for topic: {Topic}", topic);
                    }
                }
            }
            finally
            {
                _processingLock.Release();
            }
        }

        private async Task ProcessSingleMessage(Func<string, Task> handler, string message, string topic)
        {
            try
            {
                await handler(message);
                Interlocked.Increment(ref _totalMessagesProcessed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message from topic {Topic}: {Message}", topic, message);
                Interlocked.Increment(ref _totalProcessingErrors);
            }
        }

        #region Message Handlers

        private async Task HandlePositionUpdate(string message)
        {
            try
            {
                var positionData = JsonSerializer.Deserialize<Dictionary<string, AssetPosition>>(message);
                if (positionData != null)
                {
                    await _durenSystemService.UpdateAssetPositions(positionData);
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize position update: {Message}", message);
            }
        }

        private Task HandleAgentUpdate(string message)
        {
            try
            {
                var agentData = JsonSerializer.Deserialize<Dictionary<string, object>>(message);
                if (agentData != null)
                {
                    _logger.LogDebug("Received agent update: {AgentCount} agents", agentData.Count);
                    // TODO: Process agent updates when agent model is defined
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize agent update: {Message}", message);
            }
            return Task.CompletedTask;
        }

        private Task HandleSimulationTick(string message)
        {
            try
            {
                var tickData = JsonSerializer.Deserialize<Dictionary<string, object>>(message);
                if (tickData != null)
                {
                    _logger.LogDebug("Received simulation tick: {TickData}", tickData);
                    // TODO: Process simulation tick data
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize simulation tick: {Message}", message);
            }
            return Task.CompletedTask;
        }

        private Task HandleMarketUpdate(string message)
        {
            try
            {
                var marketData = JsonSerializer.Deserialize<Dictionary<string, object>>(message);
                if (marketData != null)
                {
                    _logger.LogDebug("Received market update: {MarketData}", marketData);
                    // TODO: Process market updates when market model is defined
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize market update: {Message}", message);
            }
            return Task.CompletedTask;
        }

        #endregion

        #region Performance Monitoring

        private void LogKafkaStatistics(string json)
        {
            try
            {
                _logger.LogDebug("Kafka statistics: {Statistics}", json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging Kafka statistics");
            }
        }

        private void UpdateAverageProcessingTime(string topic, TimeSpan processingTime)
        {
            _averageProcessingTimeByTopic.AddOrUpdate(topic, processingTime, (key, existing) =>
            {
                // Simple moving average
                return TimeSpan.FromTicks((existing.Ticks + processingTime.Ticks) / 2);
            });
        }

        public KafkaConsumerStatistics GetStatistics()
        {
            return new KafkaConsumerStatistics
            {
                TotalMessagesProcessed = _totalMessagesProcessed,
                TotalProcessingErrors = _totalProcessingErrors,
                MessageCountByTopic = new Dictionary<string, long>(_messageCountByTopic),
                AverageProcessingTimeByTopic = new Dictionary<string, TimeSpan>(_averageProcessingTimeByTopic),
                QueuedMessageCount = _messageQueue.Count
            };
        }

        #endregion

        public override void Dispose()
        {
            _batchProcessingTimer?.Dispose();
            _processingLock?.Dispose();
            base.Dispose();
        }
    }

    /// <summary>
    /// Statistics for Kafka consumer performance monitoring
    /// </summary>
    public record KafkaConsumerStatistics
    {
        public long TotalMessagesProcessed { get; init; }
        public long TotalProcessingErrors { get; init; }
        public Dictionary<string, long> MessageCountByTopic { get; init; } = new();
        public Dictionary<string, TimeSpan> AverageProcessingTimeByTopic { get; init; } = new();
        public int QueuedMessageCount { get; init; }
    }
} 