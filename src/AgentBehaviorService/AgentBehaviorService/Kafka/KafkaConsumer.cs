using System;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using AgentBehaviorService.Models;

namespace AgentBehaviorService.Kafka
{
    public class KafkaConsumer : IDisposable
    {
        private readonly IConsumer<string, string> _universeConsumer;
        private readonly IConsumer<string, string> _shipsConsumer;
        private readonly IConsumer<string, string> _agentsConsumer;
        private readonly IConsumer<string, string> _celestialBodiesConsumer;
        private readonly ILogger<KafkaConsumer> _logger;
        private Task? _consumeTask;
        private CancellationTokenSource? _cancellationTokenSource;
        private readonly string _bootstrapServers;
        private readonly string _universeTopic;
        private readonly string _shipsTopic;
        private readonly string _agentsTopic;
        private readonly string _celestialBodiesTopic;
        private readonly string _groupId;
        private UniverseState _currentState;

        public KafkaConsumer(
            string bootstrapServers,
            string universeTopic,
            string shipsTopic,
            string agentsTopic,
            string celestialBodiesTopic,
            string groupId,
            ILogger<KafkaConsumer> logger)
        {
            _bootstrapServers = bootstrapServers;
            _universeTopic = universeTopic;
            _shipsTopic = shipsTopic;
            _agentsTopic = agentsTopic;
            _celestialBodiesTopic = celestialBodiesTopic;
            _groupId = groupId;
            _logger = logger;
            _currentState = new UniverseState();

            // Configure consumers
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Latest,
                EnableAutoCommit = true
            };

            _universeConsumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
            _shipsConsumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
            _agentsConsumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
            _celestialBodiesConsumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        }

        public void Start()
        {
            _logger.LogInformation("Starting Kafka consumers...");
            
            _universeConsumer.Subscribe(_universeTopic);
            _shipsConsumer.Subscribe(_shipsTopic);
            _agentsConsumer.Subscribe(_agentsTopic);
            _celestialBodiesConsumer.Subscribe(_celestialBodiesTopic);

            _cancellationTokenSource = new CancellationTokenSource();
            _consumeTask = Task.Run(() => ConsumeMessagesAsync(_cancellationTokenSource.Token));
            
            _logger.LogInformation("Kafka consumers started.");
        }

        public void Stop()
        {
            _logger.LogInformation("Stopping Kafka consumers...");
            _cancellationTokenSource?.Cancel();
            _consumeTask?.Wait(TimeSpan.FromSeconds(5));
            _logger.LogInformation("Kafka consumers stopped.");
        }

        private async Task ConsumeMessagesAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // Consume universe updates
                        var universeResult = _universeConsumer.Consume(TimeSpan.FromMilliseconds(100));
                        if (universeResult != null)
                        {
                            _logger.LogDebug($"Consumed universe update: {universeResult.Message.Key}");
                            try
                            {
                                var universe = JsonConvert.DeserializeObject<Universe>(universeResult.Message.Value);
                                if (universe != null)
                                {
                                    UpdateUniverse(universe);
                                }
                            }
                            catch (JsonException ex)
                            {
                                _logger.LogError(ex, "Error deserializing universe update");
                            }
                        }

                        // Consume ship updates
                        var shipsResult = _shipsConsumer.Consume(TimeSpan.FromMilliseconds(100));
                        if (shipsResult != null)
                        {
                            _logger.LogDebug($"Consumed ship update: {shipsResult.Message.Key}");
                            try
                            {
                                var ship = JsonConvert.DeserializeObject<Ship>(shipsResult.Message.Value);
                                if (ship != null)
                                {
                                    UpdateShip(ship);
                                }
                            }
                            catch (JsonException ex)
                            {
                                _logger.LogError(ex, "Error deserializing ship update");
                            }
                        }

                        // Consume agent updates
                        var agentsResult = _agentsConsumer.Consume(TimeSpan.FromMilliseconds(100));
                        if (agentsResult != null)
                        {
                            _logger.LogDebug($"Consumed agent update: {agentsResult.Message.Key}");
                            try
                            {
                                var agent = JsonConvert.DeserializeObject<Agent>(agentsResult.Message.Value);
                                if (agent != null)
                                {
                                    UpdateAgent(agent);
                                }
                            }
                            catch (JsonException ex)
                            {
                                _logger.LogError(ex, "Error deserializing agent update");
                            }
                        }

                        // Consume celestial body updates
                        var celestialBodiesResult = _celestialBodiesConsumer.Consume(TimeSpan.FromMilliseconds(100));
                        if (celestialBodiesResult != null)
                        {
                            _logger.LogDebug($"Consumed celestial body update: {celestialBodiesResult.Message.Key}");
                            try
                            {
                                var celestialBody = JsonConvert.DeserializeObject<CelestialBody>(celestialBodiesResult.Message.Value);
                                if (celestialBody != null)
                                {
                                    UpdateCelestialBody(celestialBody);
                                }
                            }
                            catch (JsonException ex)
                            {
                                _logger.LogError(ex, "Error deserializing celestial body update");
                            }
                        }

                        // Yield to other tasks
                        await Task.Delay(10, cancellationToken);
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Error consuming message");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when cancellation is requested
                _logger.LogInformation("Consumption task was cancelled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in consume loop");
            }
            finally
            {
                _universeConsumer.Close();
                _shipsConsumer.Close();
                _agentsConsumer.Close();
                _celestialBodiesConsumer.Close();
            }
        }

        private void UpdateUniverse(Universe universe)
        {
            lock (_currentState)
            {
                _currentState.Id = universe.Id;
                _currentState.Tick = universe.Tick;
                _currentState.SimulationSpeed = universe.SimulationSpeed;
                _currentState.LastUpdated = DateTime.UtcNow;
            }
        }

        private void UpdateShip(Ship ship)
        {
            lock (_currentState)
            {
                _currentState.Ships[ship.Id] = ship;
                _currentState.LastUpdated = DateTime.UtcNow;
            }
        }

        private void UpdateAgent(Agent agent)
        {
            lock (_currentState)
            {
                _currentState.Agents[agent.Id] = agent;
                _currentState.LastUpdated = DateTime.UtcNow;
            }
        }

        private void UpdateCelestialBody(CelestialBody celestialBody)
        {
            lock (_currentState)
            {
                _currentState.CelestialBodies[celestialBody.Id] = celestialBody;
                _currentState.LastUpdated = DateTime.UtcNow;
            }
        }

        public UniverseState GetCurrentState()
        {
            lock (_currentState)
            {
                // Return a deep copy to avoid concurrency issues
                var state = new UniverseState
                {
                    Id = _currentState.Id,
                    Tick = _currentState.Tick,
                    SimulationSpeed = _currentState.SimulationSpeed,
                    LastUpdated = _currentState.LastUpdated
                };

                foreach (var kvp in _currentState.Ships)
                {
                    state.Ships[kvp.Key] = kvp.Value;
                }

                foreach (var kvp in _currentState.Agents)
                {
                    state.Agents[kvp.Key] = kvp.Value;
                }

                foreach (var kvp in _currentState.CelestialBodies)
                {
                    state.CelestialBodies[kvp.Key] = kvp.Value;
                }

                return state;
            }
        }

        public void Dispose()
        {
            Stop();
            _universeConsumer?.Dispose();
            _shipsConsumer?.Dispose();
            _agentsConsumer?.Dispose();
            _celestialBodiesConsumer?.Dispose();
            _cancellationTokenSource?.Dispose();
        }
    }
} 