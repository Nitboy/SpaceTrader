using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using VisualizerService.Models;

namespace VisualizerService.Services
{
    public class KafkaConsumerService
    {
        private readonly ConsumerConfig _config;
        private readonly string _topic;
        private readonly Dictionary<string, AssetPosition> _currentPositions = new Dictionary<string, AssetPosition>();
        private IConsumer<Ignore, string>? _consumer;
        private Task? _consumeTask;
        private CancellationTokenSource? _cancellationTokenSource;
        
        public event Action<Dictionary<string, AssetPosition>>? OnPositionsUpdated;
        
        public KafkaConsumerService(string bootstrapServers, string topic, string groupId)
        {
            _topic = topic;
            _config = new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Latest,
                EnableAutoCommit = true
            };
        }
        
        public Task StartAsync()
        {
            if (_consumeTask != null)
            {
                throw new InvalidOperationException("Consumer service is already running");
            }
            
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;
            
            _consumer = new ConsumerBuilder<Ignore, string>(_config).Build();
            _consumer.Subscribe(_topic);
            
            Console.WriteLine($"Started Kafka consumer for topic: {_topic}");
            
            _consumeTask = Task.Run(() => ConsumeMessagesAsync(cancellationToken), cancellationToken);
            return Task.CompletedTask;
        }
        
        public async Task StopAsync()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                
                try
                {
                    if (_consumeTask != null)
                    {
                        await _consumeTask;
                    }
                }
                catch (OperationCanceledException)
                {
                    // This is expected
                }
                finally
                {
                    _consumer?.Close();
                    _consumer?.Dispose();
                    _consumer = null;
                    _consumeTask = null;
                    _cancellationTokenSource = null;
                }
                
                Console.WriteLine("Kafka consumer stopped");
            }
        }
        
        public Dictionary<string, AssetPosition> GetCurrentPositions()
        {
            return new Dictionary<string, AssetPosition>(_currentPositions);
        }
        
        private Task ConsumeMessagesAsync(CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        try
                        {
                            var consumeResult = _consumer?.Consume(cancellationToken);
                            
                            if (consumeResult != null)
                            {
                                ProcessMessage(consumeResult.Message.Value);
                            }
                        }
                        catch (ConsumeException ex)
                        {
                            Console.WriteLine($"Error consuming message: {ex.Error.Reason}");
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // This is expected when cancellation is requested
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in consumer loop: {ex}");
                }
            }, cancellationToken);
        }
        
        private void ProcessMessage(string message)
        {
            try
            {
                // Parse the message as a universe state update
                var update = System.Text.Json.JsonSerializer.Deserialize<UniverseStateUpdate>(message);
                
                if (update != null)
                {
                    bool updated = false;
                    
                    // Process ship positions
                    if (update.Ships != null)
                    {
                        foreach (var ship in update.Ships)
                        {
                            if (ship.Id != null)
                            {
                                var assetPosition = new AssetPosition
                                {
                                    Id = ship.Id,
                                    Name = ship.Name ?? "Unknown Ship",
                                    Type = "Ship",
                                    Mass = ship.Mass,
                                    Radius = ship.Radius,
                                    OwnerName = ship.OwnerName,
                                    OwnerFaction = ship.OwnerFaction
                                };

                                // Check for grid coordinates first (new system)
                                if (ship.GridPosition != null)
                                {
                                    assetPosition.GridPosition = new GridCoordinate(ship.GridPosition.X, ship.GridPosition.Y);
                                    assetPosition.GridVelocity = ship.GridVelocity != null 
                                        ? new GridVelocity(ship.GridVelocity.X, ship.GridVelocity.Y) 
                                        : new GridVelocity();
                                }
                                else
                                {
                                    // Fallback to legacy Vector2D coordinates
                                    assetPosition.Position = new Vector2D(ship.Position?.X ?? 0, ship.Position?.Y ?? 0);
                                    assetPosition.Velocity = new Vector2D(ship.Velocity?.X ?? 0, ship.Velocity?.Y ?? 0);
                                }

                                _currentPositions[ship.Id] = assetPosition;
                                updated = true;
                            }
                        }
                    }
                    
                    // Process celestial bodies
                    if (update.CelestialBodies != null)
                    {
                        foreach (var body in update.CelestialBodies)
                        {
                            if (body.Id != null)
                            {
                                string type = "Planet";
                                if (body.Type?.Equals("Star", StringComparison.OrdinalIgnoreCase) == true)
                                {
                                    type = "Star";
                                }
                                else if (body.Type?.Equals("Asteroid", StringComparison.OrdinalIgnoreCase) == true)
                                {
                                    type = "Asteroid";
                                }
                                else if (body.Type?.Equals("Station", StringComparison.OrdinalIgnoreCase) == true)
                                {
                                    type = "Space Station";
                                }
                                
                                _currentPositions[body.Id] = new AssetPosition
                                {
                                    Id = body.Id,
                                    Name = body.Name ?? "Unknown Body",
                                    Type = type,
                                    Position = new Vector2D(body.Position?.X ?? 0, body.Position?.Y ?? 0),
                                    Velocity = new Vector2D(body.Velocity?.X ?? 0, body.Velocity?.Y ?? 0),
                                    Mass = body.Mass,
                                    Radius = body.Radius,
                                    ImageKey = body.ImageKey
                                };
                                updated = true;
                            }
                        }
                    }
                    
                    // Notify subscribers if positions were updated
                    if (updated)
                    {
                        OnPositionsUpdated?.Invoke(new Dictionary<string, AssetPosition>(_currentPositions));
                    }
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Console.WriteLine($"Error deserializing message: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing message: {ex.Message}");
            }
        }
        
        // Classes for deserializing Kafka messages
        private class UniverseStateUpdate
        {
            public List<ShipState>? Ships { get; set; }
            public List<CelestialBodyState>? CelestialBodies { get; set; }
        }
        
        private class ShipState
        {
            public string? Id { get; set; }
            public string? Name { get; set; }
            public PositionData? Position { get; set; }
            public VelocityData? Velocity { get; set; }
            // New grid-based properties
            public GridPositionData? GridPosition { get; set; }
            public GridVelocityData? GridVelocity { get; set; }
            public float Mass { get; set; }
            public float Radius { get; set; }
            public string? OwnerName { get; set; }
            public string? OwnerFaction { get; set; }
        }
        
        private class CelestialBodyState
        {
            public string? Id { get; set; }
            public string? Name { get; set; }
            public string? Type { get; set; }
            public PositionData? Position { get; set; }
            public VelocityData? Velocity { get; set; }
            public float Mass { get; set; }
            public float Radius { get; set; }
            public string? ImageKey { get; set; }
        }
        
        private class PositionData
        {
            public float X { get; set; }
            public float Y { get; set; }
        }
        
        private class VelocityData
        {
            public float X { get; set; }
            public float Y { get; set; }
        }

        private class GridPositionData
        {
            public int X { get; set; }
            public int Y { get; set; }
        }

        private class GridVelocityData
        {
            public int X { get; set; }
            public int Y { get; set; }
        }
    }
} 