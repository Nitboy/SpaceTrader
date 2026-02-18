using System;
using System.IO;
using System.Numerics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using UniverseService.Models;
using UniverseService.Services;
using UniverseService.Configuration;
using UniverseService.Controllers;

namespace UniverseService
{
    class Program
    {
        private static readonly string _topicPositionUpdates = "space-trader-position-updates";
        private static readonly string _bootstrapServers = "localhost:9092";
        private static readonly string _systemDataPath = "docs/world/duren_system.json";
        private static readonly string _shipTypesPath = "docs/world/ship_stats.json";
        private static readonly int _updateIntervalMs = 1000; // Update every second

        static async Task Main(string[] args)
        {
            Console.WriteLine("Space Trader Universe Service with Integrated Time Coordination");
            
            // Build configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .AddCommandLine(args)
                .Build();

            // Setup dependency injection
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            
            var serviceProvider = services.BuildServiceProvider();
            
            // Setup logging
            var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Starting Universe Service with Time Coordination");

            try
            {
                // Initialize universe state
                var universeState = await InitializeUniverseState(logger);
                if (universeState == null)
                {
                    logger.LogError("Failed to initialize universe state");
                    return;
                }

                // Initialize ship factory and add example ships
                var shipFactory = await InitializeShipFactory(logger);
                if (shipFactory != null)
                {
                    AddExampleShips(universeState, shipFactory);
                    SetupShipAutopilotDemo(universeState);
                }

                // Start time coordination service
                var timeCoordinationService = serviceProvider.GetRequiredService<ITimeCoordinationService>();
                
                // Create universe simulator
                var shipMovementLogger = serviceProvider.GetRequiredService<ILogger<ShipMovementController>>();
                var simulator = new UniverseSimulator(universeState, shipMovementLogger);
                var producer = serviceProvider.GetRequiredService<IProducer<string, string>>();

                // Setup cancellation
                var cts = new CancellationTokenSource();
                Console.CancelKeyPress += (_, e) => {
                    e.Cancel = true;
                    cts.Cancel();
                    logger.LogInformation("Universe Service shutting down...");
                };

                // Start time coordination
                await timeCoordinationService.StartAsync(cts.Token);

                // Main simulation loop - now synchronized with time coordination
                await RunSimulationLoop(simulator, producer, timeCoordinationService, universeState, logger, cts.Token);

                // Stop time coordination
                await timeCoordinationService.StopAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fatal error in Universe Service");
            }
            
            logger.LogInformation("Universe Service stopped");
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Add configuration
            services.Configure<TimeCoordinationConfiguration>(
                configuration.GetSection(TimeCoordinationConfiguration.SectionName));

            // Add logging
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.AddConfiguration(configuration.GetSection("Logging"));
            });

            // Add Kafka producer
            services.AddSingleton<IProducer<string, string>>(provider =>
            {
                var config = new ProducerConfig
                {
                    BootstrapServers = _bootstrapServers,
                    EnableIdempotence = true,
                    Acks = Acks.All,
                    MaxInFlight = 1
                };
                return new ProducerBuilder<string, string>(config).Build();
            });

            // Add time coordination service
            services.AddSingleton<ITimeCoordinationService, TimeCoordinationService>();

            // Add controllers for API endpoints
            services.AddControllers();
        }

        private static async Task<UniverseState?> InitializeUniverseState(ILogger logger)
        {
            logger.LogInformation("Loading system data from {Path}", _systemDataPath);
            
            try
            {
                var universeState = new UniverseState();
                string jsonData = await File.ReadAllTextAsync(_systemDataPath);
                var systemData = JsonSerializer.Deserialize<SystemData>(jsonData, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (systemData != null)
                {
                    universeState.InitializeFromSystemData(systemData);
                    logger.LogInformation("Loaded system: {SystemName} with {NodeCount} nodes", 
                        systemData.SystemName, systemData.Nodes.Count);
                    return universeState;
                }
                else
                {
                    logger.LogError("Failed to parse system data");
                    return null;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading system data");
                return null;
            }
        }

        private static Task<ShipFactory?> InitializeShipFactory(ILogger logger)
        {
            try
            {
                var shipFactory = new ShipFactory(_shipTypesPath);
                logger.LogInformation("Ship factory initialized");
                return Task.FromResult<ShipFactory?>(shipFactory);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initializing ship factory - continuing without ships");
                return Task.FromResult<ShipFactory?>(null);
            }
        }

        private static async Task RunSimulationLoop(
            UniverseSimulator simulator, 
            IProducer<string, string> producer,
            ITimeCoordinationService timeCoordinationService,
            UniverseState universeState,
            ILogger logger,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting simulation loop synchronized with time coordination");
            
            try
            {
                int tickCount = 0;
                while (!cancellationToken.IsCancellationRequested)
                {
                    var currentTick = timeCoordinationService.CurrentTick;
                    
                    // Update universe state based on current simulation time
                    simulator.Update(TimeSpan.FromMilliseconds(_updateIntervalMs));
                    
                    // Publish position updates for all objects using new grid coordinate format
                    foreach (var asset in universeState.Assets)
                    {
                        var positionUpdate = new
                        {
                            id = asset.Id,
                            name = asset.Name,
                            type = asset.Type,
                            timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                            simulationTick = currentTick.TickNumber,
                            simulationTime = currentTick.SimulationTime,
                            
                            // NEW: Grid coordinates (primary format)
                            gridPosition = asset.GridPosition != null ? new { x = asset.GridPosition.X, y = asset.GridPosition.Y } : null,
                            gridVelocity = asset.GridVelocity != null ? new { x = asset.GridVelocity.X, y = asset.GridVelocity.Y } : null,
                            
                            // Legacy coordinates for backwards compatibility
                            position = new { x = asset.Position.X, y = asset.Position.Y },
                            velocity = new { x = asset.Velocity.X, y = asset.Velocity.Y },
                            
                            // Enhanced ship information for ships
                            shipInfo = asset.Type == "Ship" && asset is Ship ship ? new
                            {
                                shipType = ship.Type.ToString(),
                                fuel = (int)ship.CurrentFuel,
                                maxFuel = (int)ship.MaxFuel,
                                movementMode = ship.AutoPilot ? "Autopilot" : "Manual",
                                destination = ship.TargetGridPosition != null && !ship.TargetGridPosition.IsEmpty() ? new { x = ship.TargetGridPosition.X, y = ship.TargetGridPosition.Y } : null,
                                owner = ship.OwnerName,
                                faction = ship.OwnerFaction,
                                status = ship.Status.ToString(),
                                fuelEfficiency = GetFuelEfficiencyCategory(ship.Type)
                            } : null
                        };
                        
                        var message = JsonSerializer.Serialize(positionUpdate);
                        
                        // Only print updates for ships and planets to reduce console spam
                        if (asset.Type == "Ship" || asset.Type == "Planet")
                        {
                            logger.LogDebug("Publishing grid coordinate position update for {AssetName} ({AssetType}) at tick {TickNumber}", 
                                asset.Name, asset.Type, currentTick.TickNumber);
                        }
                        
                                                    var headers = new Headers();
                            headers.Add("MessageType", System.Text.Encoding.UTF8.GetBytes("PositionUpdateMessage"));
                            headers.Add("GridCoordinateVersion", System.Text.Encoding.UTF8.GetBytes("2.0"));
                            
                            await producer.ProduceAsync(
                            _topicPositionUpdates, 
                            new Message<string, string> { 
                                Key = asset.Id, 
                                Value = message,
                                Headers = headers
                            });
                    }
                    
                    // Every 10 ticks, print fuel consumption report for ships
                    if (++tickCount % 10 == 0)
                    {
                        PrintFuelReport(universeState, logger);
                    }
                    
                    // Synchronize with time coordination interval
                    await Task.Delay(_updateIntervalMs, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                logger.LogInformation("Simulation loop cancelled");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in simulation loop");
                throw;
            }
        }

        private static void AddExampleShips(UniverseState universeState, ShipFactory shipFactory)
        {
            if (shipFactory == null)
                return;

            try
            {
                // Add some example ships around different planets
                var shipTypes = new[] { "freighter", "courier", "interceptor", "explorer" };
                var factions = new[] { "Duren Authority", "Verae Shipyards", "Keltren Dynamics", "Independent" };
                var owners = new[] { "Captain Reynolds", "Commander Shepard", "Admiral Thrawn", "Trader Joe" };
                
                var random = new Random(42);
                
                // Find planets to position ships near
                var planets = universeState.Assets.FindAll(a => a.Type == "Planet");
                if (planets.Count == 0)
                {
                    Console.WriteLine("No planets found to position ships near");
                    return;
                }
                
                // Create 5 ships
                for (int i = 0; i < 5; i++)
                {
                    var planet = planets[random.Next(planets.Count)];
                    var shipType = shipTypes[random.Next(shipTypes.Length)];
                    var faction = factions[random.Next(factions.Length)];
                    var owner = owners[random.Next(owners.Length)];
                    
                    // Position ship near planet (convert to grid coordinates)
                    float angle = (float)(random.NextDouble() * Math.PI * 2);
                    int distance = 2 + random.Next(4); // 2-5 units from planet
                    int x = (int)(planet.Position.X + Math.Cos(angle) * distance);
                    int y = (int)(planet.Position.Y + Math.Sin(angle) * distance);
                    
                    var position = new GridCoordinate(x, y);
                    
                    try
                    {
                        var ship = shipFactory.CreateShip(shipType, owner, faction, position);
                        
                        // Give the ship a small initial velocity (grid-based)
                        int vx = random.Next(3) - 1; // -1, 0, or 1
                        int vy = random.Next(3) - 1; // -1, 0, or 1
                        ship.GridVelocity = new GridVelocity(vx, vy);
                        
                        universeState.AddShip(ship);
                        Console.WriteLine($"Added {ship.ShipTypeName} '{ship.Name}' owned by {ship.Owner} " +
                                        $"(faction: {ship.Faction}) near {planet.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error creating {shipType} ship: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding example ships: {ex.Message}");
            }
        }
        
        private static void SetupShipAutopilotDemo(UniverseState universeState)
        {
            try
            {
                if (universeState.Ships.Count < 4)
                {
                    Console.WriteLine("Not enough ships for autopilot demo");
                    return;
                }
                
                // Find a couple of planets for destinations
                var planets = universeState.Assets.FindAll(a => a.Type == "Planet");
                if (planets.Count < 2)
                {
                    Console.WriteLine("Not enough planets for autopilot demo");
                    return;
                }
                
                // Set up a ship to travel to a planet using standard autopilot
                var ship1 = universeState.Ships[0];
                var destination1 = planets[0].Position;
                
                Console.WriteLine($"Setting up standard autopilot demo: {ship1.Name} traveling to {planets[0].Name}");
                ship1.SetDestination(new GridCoordinate((int)destination1.X, (int)destination1.Y));
                
                // Set up another ship to travel to the same planet using fuel economy mode
                var ship2 = universeState.Ships[1];
                
                Console.WriteLine($"Setting up fuel economy demo: {ship2.Name} traveling to {planets[0].Name} (fuel economy mode)");
                ship2.SetDestination(new GridCoordinate((int)destination1.X, (int)destination1.Y));
                
                // Calculate and display estimated fuel usage and journey time
                var gridDestination = new GridCoordinate((int)destination1.X, (int)destination1.Y);
                int standardFuelEstimate = ship1.EstimateFuelRequired(gridDestination);
                int economyFuelEstimate = ship2.EstimateFuelRequired(gridDestination);
                int standardTimeEstimate = ship1.EstimateJourneyTime(gridDestination);
                int economyTimeEstimate = ship2.EstimateJourneyTime(gridDestination);
                
                Console.WriteLine($"Journey estimates to {planets[0].Name}:");
                Console.WriteLine($"  Standard mode: {standardFuelEstimate:F1} fuel units, {standardTimeEstimate:F1} time units");
                Console.WriteLine($"  Economy mode:  {economyFuelEstimate:F1} fuel units, {economyTimeEstimate:F1} time units");
                Console.WriteLine($"  Savings:       {(standardFuelEstimate - economyFuelEstimate):F1} fuel units ({(standardFuelEstimate - economyFuelEstimate) / standardFuelEstimate * 100:F1}%)");
                Console.WriteLine($"  Time penalty:  {(economyTimeEstimate - standardTimeEstimate):F1} time units ({(economyTimeEstimate - standardTimeEstimate) / standardTimeEstimate * 100:F1}%)");
                
                // Set up a ship to demonstrate exploration
                if (universeState.Ships.Count >= 3)
                {
                    var ship3 = universeState.Ships[2];
                    
                    // Find another planet as the destination
                    var destinationPlanet = planets.Count > 2 ? planets[2] : planets[0];
                    
                    Console.WriteLine($"Setting up exploration demo: {ship3.Name} traveling to {destinationPlanet.Name}");
                    
                    // Set direct course to destination
                    var destinationGridPos = new GridCoordinate((int)destinationPlanet.Position.X, (int)destinationPlanet.Position.Y);
                    ship3.SetDestination(destinationGridPos);
                }
                
                // Set up a ship to demonstrate spiral approach
                if (universeState.Ships.Count >= 4)
                {
                    var ship4 = universeState.Ships[3];
                    
                    // Find a planet to orbit
                    var orbitPlanet = planets[planets.Count > 3 ? 3 : 0];
                    
                    Console.WriteLine($"Setting up spiral orbit insertion demo: {ship4.Name} entering orbit around {orbitPlanet.Name}");
                    
                    // Position slightly offset from the planet (grid-based)
                    var orbitPosition = new GridCoordinate((int)orbitPlanet.Position.X + 3, (int)orbitPlanet.Position.Y);
                    
                    // Set initial velocity for orbit (grid-based)
                    ship4.GridVelocity = new GridVelocity(0, 1); // Simple orbital velocity
                    
                    // Set the ship to use fuel economy mode for the orbital insertion
                    ship4.SetDestination(orbitPosition);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting up autopilot demo: {ex.Message}");
            }
        }
        
        private static string GetFuelEfficiencyCategory(ShipType shipType)
        {
            return shipType switch
            {
                ShipType.Fighter or ShipType.Interceptor => "Light",
                ShipType.Freighter or ShipType.Miner or ShipType.Gunship 
                    or ShipType.Explorer or ShipType.Transport => "Medium",
                ShipType.Hauler => "Heavy",
                ShipType.Heavy or ShipType.Destroyer => "Very Heavy",
                _ => "Medium"
            };
        }

        private static void PrintFuelReport(UniverseState universeState, ILogger logger)
        {
            var ships = universeState.Assets.FindAll(a => a.Type == "Ship");
            if (ships.Count > 0)
            {
                logger.LogInformation("=== Fuel Report ===");
                foreach (var ship in ships)
                {
                    if (ship is Ship shipObj)
                    {
                        logger.LogInformation("{ShipName}: {FuelLevel}/{MaxFuel} fuel, efficiency: {Efficiency}%", 
                            shipObj.Name, shipObj.FuelLevel, shipObj.MaxFuel, 
                            (shipObj.FuelEfficiency * 100).ToString("F1"));
                    }
                }
            }
        }
    }
}
