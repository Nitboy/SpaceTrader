using System;
using System.Threading;
using System.Threading.Tasks;
using DataGeneratorService.Infrastructure;
using DataGeneratorService.Models;

namespace DataGeneratorService.Services
{
    public class UniverseSimulationService
    {
        private readonly KafkaProducerService _kafkaProducer;
        private readonly UniverseGeneratorService _universeGenerator;
        private Universe? _universe;
        private Timer? _simulationTimer;
        private readonly TimeSpan _tickInterval;
        private readonly float _simulationTimeStep;
        private readonly object _lockObject = new object();
        private bool _isRunning;

        public UniverseSimulationService(
            KafkaProducerService kafkaProducer,
            UniverseGeneratorService universeGenerator,
            TimeSpan tickInterval,
            float simulationTimeStep = 0.1f)
        {
            _kafkaProducer = kafkaProducer ?? throw new ArgumentNullException(nameof(kafkaProducer));
            _universeGenerator = universeGenerator ?? throw new ArgumentNullException(nameof(universeGenerator));
            _tickInterval = tickInterval;
            _simulationTimeStep = simulationTimeStep;
        }

        public async Task InitializeAsync(int traderCount = 5, int minerCount = 3, int explorerCount = 2, int securityCount = 3)
        {
            _universe = await _universeGenerator.GenerateCanonicalDurenSystemAsync();
            _universeGenerator.PopulateWithAgents(_universe, traderCount, minerCount, explorerCount, securityCount);
            Console.WriteLine($"Canonical Duren system initialized with {_universe.CelestialBodies.Count} celestial bodies, {_universe.Ships.Count} ships, and {_universe.Agents.Count} agents.");
        }

        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            if (_isRunning)
            {
                Console.WriteLine("Simulation is already running.");
                return;
            }

            if (_universe == null)
            {
                Console.WriteLine("Universe not initialized. Initializing with default values...");
                await InitializeAsync();
            }

            _isRunning = true;
            Console.WriteLine("Starting universe simulation...");

            // Publish initial state
            await _kafkaProducer.PublishAllUpdatesAsync(_universe!);

            // Start simulation timer
            _simulationTimer = new Timer(
                async _ => await SimulationTickAsync(),
                null,
                TimeSpan.Zero,
                _tickInterval);

            Console.WriteLine($"Simulation started with tick interval of {_tickInterval.TotalMilliseconds}ms");
        }

        public void Stop()
        {
            if (!_isRunning)
            {
                Console.WriteLine("Simulation is not running.");
                return;
            }

            _simulationTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            _simulationTimer?.Dispose();
            _simulationTimer = null;
            _isRunning = false;
            Console.WriteLine("Simulation stopped.");
        }

        private async Task SimulationTickAsync()
        {
            lock (_lockObject)
            {
                // Update universe state
                _universe!.UpdatePositions(_simulationTimeStep);

                // Update ship behaviors (simplified for now)
                UpdateShipBehaviors();
            }

            // Publish updates
            await _kafkaProducer.PublishAllUpdatesAsync(_universe!);
        }

        private void UpdateShipBehaviors()
        {
            // Simple behavior: move ships towards random destinations using grid coordinates
            foreach (var ship in _universe!.Ships)
            {
                if (ship.Status == ShipStatus.Idle && _universe!.Tick % 50 == 0) // More frequent decisions
                {
                    // Find a random celestial body as destination
                    var celestialBodies = _universe!.CelestialBodies;
                    if (celestialBodies.Count > 0)
                    {
                        var randomIndex = new Random().Next(celestialBodies.Count);
                        var destination = celestialBodies[randomIndex];
                        
                        // Set destination
                        ship.DestinationId = destination.Id;
                        ship.Status = ShipStatus.Moving;
                    }
                }
                
                // If ship has a destination, move towards it using grid coordinates
                if (!string.IsNullOrEmpty(ship.DestinationId) && ship.Status != ShipStatus.Idle && ship.Status != ShipStatus.OutOfFuel)
                {
                    var destination = _universe!.GetCelestialBodyById(ship.DestinationId);
                    if (destination != null)
                    {
                        // Convert celestial body position to grid coordinates
                        var targetGrid = new GridCoordinate(
                            (int)Math.Round(destination.Position.X),
                            (int)Math.Round(destination.Position.Y)
                        );
                        
                        ship.MoveTowards(targetGrid);
                    }
                }
                
                // Update ship position based on velocity
                ship.UpdatePosition();
            }
        }

        public Universe? GetCurrentState()
        {
            lock (_lockObject)
            {
                return _universe;
            }
        }
    }
} 