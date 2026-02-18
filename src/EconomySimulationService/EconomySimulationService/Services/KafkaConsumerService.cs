using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using EconomySimulationService.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EconomySimulationService.Services
{
    /// <summary>
    /// Service responsible for consuming Kafka messages and raising events for processed messages.
    /// </summary>
    public class KafkaConsumerService : IDisposable
    {
        private readonly ILogger<KafkaConsumerService> _logger;
        private readonly string _bootstrapServers;
        private readonly string _groupId;
        private readonly string _celestialBodiesTopic;
        private readonly string _shipsTopic;
        private readonly string _agentsTopic;
        private readonly string _tradeTopic;
        private readonly IConsumer<string, string> _consumer;
        private Task? _consumeTask;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _disposed;

        public KafkaConsumerService(
            ILogger<KafkaConsumerService> logger,
            string bootstrapServers,
            string groupId,
            string celestialBodiesTopic,
            string shipsTopic,
            string agentsTopic,
            string tradeTopic)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _bootstrapServers = bootstrapServers ?? throw new ArgumentNullException(nameof(bootstrapServers));
            _groupId = groupId ?? throw new ArgumentNullException(nameof(groupId));
            _celestialBodiesTopic = celestialBodiesTopic ?? throw new ArgumentNullException(nameof(celestialBodiesTopic));
            _shipsTopic = shipsTopic ?? throw new ArgumentNullException(nameof(shipsTopic));
            _agentsTopic = agentsTopic ?? throw new ArgumentNullException(nameof(agentsTopic));
            _tradeTopic = tradeTopic ?? throw new ArgumentNullException(nameof(tradeTopic));

            var config = new ConsumerConfig
            {
                BootstrapServers = _bootstrapServers,
                GroupId = _groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();
            _consumer.Subscribe(new[] { _celestialBodiesTopic, _shipsTopic, _agentsTopic, _tradeTopic });

            _logger.LogInformation($"Kafka consumer initialized for group {_groupId}");
        }

        public event EventHandler<CelestialBodyEventArgs>? CelestialBodyUpdated;
        public event EventHandler<ShipEventArgs>? ShipUpdated;
        public event EventHandler<AgentEventArgs>? AgentUpdated;
        public event EventHandler<TradeEventArgs>? TradeExecuted;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Kafka consumer");
            _cancellationTokenSource = new CancellationTokenSource();
            _consumeTask = ConsumeMessages(_cancellationTokenSource.Token);
            await Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping Kafka consumer");
            _cancellationTokenSource?.Cancel();

            if (_consumeTask != null)
            {
                try
                {
                    await _consumeTask.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error waiting for consume task to complete");
                }
            }

            _consumer.Close();
            _logger.LogInformation("Kafka consumer stopped");
        }

        private async Task ConsumeMessages(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting message consumption loop");

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = _consumer.Consume(TimeSpan.FromMilliseconds(100));
                        if (consumeResult != null)
                        {
                            await ProcessMessage(consumeResult);
                            _consumer.StoreOffset(consumeResult);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Error consuming message");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Unexpected error in consume loop");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Consumption loop cancelled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in consumption loop");
            }
        }

        private Task ProcessMessage(ConsumeResult<string, string> consumeResult)
        {
            try
            {
                var topic = consumeResult.Topic;
                var key = consumeResult.Message.Key;
                var value = consumeResult.Message.Value;

                _logger.LogDebug($"Processing message from topic {topic} with key {key}");

                if (topic == _celestialBodiesTopic)
                {
                    var celestialBody = JsonConvert.DeserializeObject<CelestialBody>(value);
                    if (celestialBody != null)
                    {
                        CelestialBodyUpdated?.Invoke(this, new CelestialBodyEventArgs(celestialBody));
                    }
                }
                else if (topic == _shipsTopic)
                {
                    var ship = JsonConvert.DeserializeObject<Ship>(value);
                    if (ship != null)
                    {
                        ShipUpdated?.Invoke(this, new ShipEventArgs(ship));
                    }
                }
                else if (topic == _agentsTopic)
                {
                    var agent = JsonConvert.DeserializeObject<Agent>(value);
                    if (agent != null)
                    {
                        AgentUpdated?.Invoke(this, new AgentEventArgs(agent));
                    }
                }
                else if (topic == _tradeTopic)
                {
                    var trade = JsonConvert.DeserializeObject<Trade>(value);
                    if (trade != null)
                    {
                        TradeExecuted?.Invoke(this, new TradeEventArgs(trade));
                    }
                }

                return Task.CompletedTask;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, $"Error deserializing message from topic {consumeResult.Topic}");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing message from topic {consumeResult.Topic}");
                return Task.CompletedTask;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource?.Dispose();
                _consumer?.Dispose();
            }

            _disposed = true;
        }
    }

    public class CelestialBodyEventArgs : EventArgs
    {
        public CelestialBody CelestialBody { get; }

        public CelestialBodyEventArgs(CelestialBody celestialBody)
        {
            CelestialBody = celestialBody;
        }
    }

    public class ShipEventArgs : EventArgs
    {
        public Ship Ship { get; }

        public ShipEventArgs(Ship ship)
        {
            Ship = ship;
        }
    }

    public class AgentEventArgs : EventArgs
    {
        public Agent Agent { get; }

        public AgentEventArgs(Agent agent)
        {
            Agent = agent;
        }
    }

    public class TradeEventArgs : EventArgs
    {
        public Trade Trade { get; }

        public TradeEventArgs(Trade trade)
        {
            Trade = trade;
        }
    }

    public class Trade
    {
        [JsonProperty("id")]
        public required string Id { get; set; }

        [JsonProperty("agent_id")]
        public required string AgentId { get; set; }

        [JsonProperty("ship_id")]
        public required string ShipId { get; set; }

        [JsonProperty("market_id")]
        public required string MarketId { get; set; }

        [JsonProperty("resource_id")]
        public required string ResourceId { get; set; }

        [JsonProperty("quantity")]
        public float Quantity { get; set; }

        [JsonProperty("price_per_unit")]
        public int PricePerUnit { get; set; }

        [JsonProperty("is_buy")]
        public bool IsBuy { get; set; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [JsonProperty("total_value")]
        public int TotalValue => (int)(PricePerUnit * Quantity);
    }
} 