using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.IO;
using System.Text.Json;
using UniverseService.Models;
using UniverseService.Services;
using Xunit;
using Xunit.Abstractions;

namespace UniverseService.Tests
{
    [Trait("Category", "Integration")]
    public class SimulationTests
    {
        private readonly ITestOutputHelper _output;
        
        public SimulationTests(ITestOutputHelper output)
        {
            _output = output;
        }
        
        [Fact]
        public void CompleteSystemSimulation_RunsForMultipleTicks()
        {
            // Arrange
            var universeState = CreateTestSystem();
            SetupShipMovements(universeState);
            
            var logger = new Microsoft.Extensions.Logging.Abstractions.NullLogger<ShipMovementController>();
            var simulator = new UniverseSimulator(universeState, logger);
            var simulationData = new List<SimulationSnapshot>();
            
            _output.WriteLine("Starting complete system simulation...");
            _output.WriteLine($"Initial system: {universeState.Assets.Count} assets, {universeState.Ships.Count} ships");
            
            // Act - Run simulation for 500 ticks
            for (int i = 0; i < 500; i++)
            {
                // Update universe
                simulator.Update(TimeSpan.FromSeconds(1));
                
                // Take snapshots every 50 ticks
                if (i % 50 == 0)
                {
                    simulationData.Add(CreateSnapshot(universeState, i));
                    OutputSystemState(universeState, i);
                }
                
                // Handle special events at certain ticks
                HandleSpecialEvents(universeState, i);
            }
            
            // Output final results
            OutputFinalStatistics(universeState, simulationData);
            
            // Assert
            Assert.True(simulationData.Count > 0, "Simulation should generate snapshot data");
            Assert.True(universeState.Ships.All(s => s.CurrentFuel >= 0), "No ship should have negative fuel");
            
            _output.WriteLine("Simulation completed successfully");
        }
        
        private UniverseState CreateTestSystem()
        {
            var universeState = new UniverseState();
            
            // Add a star at the center
            var star = new Asset
            {
                Id = "star1",
                Name = "Test Star",
                Type = "Star",
                Position = Vector2.Zero,
                Velocity = Vector2.Zero,
                Mass = 50000.0f,
                Description = "Central star of the test system"
            };
            universeState.Assets.Add(star);
            
            // Add planets
            AddPlanet(universeState, "planet1", "Test Planet Alpha", 30, 0, 1000);
            AddPlanet(universeState, "planet2", "Test Planet Beta", -25, 35, 800);
            AddPlanet(universeState, "planet3", "Test Planet Gamma", 45, -20, 1200);
            
            // Add a space station
            var station = new Asset
            {
                Id = "station1",
                Name = "Test Station",
                Type = "Space Station",
                Position = new Vector2(15, 15),
                Velocity = Vector2.Zero,
                Mass = 500.0f,
                Description = "Test space station"
            };
            universeState.Assets.Add(station);
            
            // Add some asteroids
            for (int i = 0; i < 10; i++)
            {
                var asteroid = new Asset
                {
                    Id = $"asteroid{i + 1}",
                    Name = $"Asteroid {i + 1}",
                    Type = "Asteroid",
                    Position = new Vector2(
                        (float)(60 + 20 * Math.Sin(i * Math.PI / 5)),
                        (float)(20 * Math.Cos(i * Math.PI / 5))
                    ),
                    Velocity = Vector2.Zero,
                    Mass = 10.0f,
                    Description = $"Test asteroid {i + 1}"
                };
                universeState.Assets.Add(asteroid);
            }
            
            _output.WriteLine($"Created test system with {universeState.Assets.Count} celestial bodies");
            return universeState;
        }
        
        private void AddPlanet(UniverseState universeState, string id, string name, float x, float y, float mass)
        {
            var planet = new Asset
            {
                Id = id,
                Name = name,
                Type = "Planet",
                Position = new Vector2(x, y),
                Velocity = Vector2.Zero,
                Mass = mass,
                Description = $"Test planet {name}"
            };
            universeState.Assets.Add(planet);
        }
        
        private void SetupShipMovements(UniverseState universeState)
        {
            // Create ships with different movement patterns
            var ship1 = CreateTestShip("Standard Ship", new Vector2(-10, -10));
            var ship2 = CreateTestShip("Grid Ship", new Vector2(10, -10));
            var ship3 = CreateTestShip("Patrol Ship", new Vector2(-10, 10));
            var ship4 = CreateTestShip("Mining Ship", new Vector2(10, 10));
            
            universeState.AddShip(ship1);
            universeState.AddShip(ship2);
            universeState.AddShip(ship3);
            universeState.AddShip(ship4);
            
            // Set initial destinations using simple grid-based movement
            // Ship 1 - Travel to station
            var station = universeState.Assets.Find(a => a.Type == "Space Station");
            ship1.SetDestination(station.Position);
            
            // Ship 2 - Travel to station using grid coordinates
            ship2.SetDestination(new GridCoordinate((int)station.Position.X, (int)station.Position.Y));
            
            // Ship 3 - Will patrol between planets
            var planet1 = universeState.Assets.Find(a => a.Id == "planet1");
            ship3.SetDestination(planet1.Position + new Vector2(5, 0)); // Slightly offset
            
            // Ship 4 - Will mine in asteroid belt
            var asteroid = universeState.Assets.Find(a => a.Type == "Asteroid");
            ship4.SetDestination(asteroid.Position);
            
            _output.WriteLine($"Added {universeState.Ships.Count} ships with different movement patterns");
        }
        
        private SimulationSnapshot CreateSnapshot(UniverseState universeState, int tick)
        {
            var snapshot = new SimulationSnapshot
            {
                Tick = tick,
                ShipStates = new List<ShipState>(),
                CelestialBodyPositions = new Dictionary<string, Vector2>()
            };
            
            // Capture ship states
            foreach (var ship in universeState.Ships)
            {
                snapshot.ShipStates.Add(new ShipState
                {
                    Id = ship.Id,
                    Name = ship.Name,
                    Position = ship.Position,
                    Velocity = ship.Velocity,
                    Speed = ship.Velocity.Length(),
                    Fuel = ship.CurrentFuel,
                    FuelPercentage = ship.CurrentFuel / ship.Stats.FuelCapacity * 100
                });
            }
            
            // Capture positions of major celestial bodies
            foreach (var asset in universeState.Assets.Where(a => a.Type == "Star" || a.Type == "Planet" || a.Type == "Space Station"))
            {
                snapshot.CelestialBodyPositions[asset.Id] = asset.Position;
            }
            
            return snapshot;
        }
        
        private void OutputSystemState(UniverseState universeState, int tick)
        {
            _output.WriteLine($"\n=== System State at Tick {tick} ===");
            
            // Output ship information
            _output.WriteLine("\nShips:");
            foreach (var ship in universeState.Ships)
            {
                _output.WriteLine($"  {ship.Name}:");
                _output.WriteLine($"    Position: ({ship.Position.X:F1}, {ship.Position.Y:F1})");
                _output.WriteLine($"    Velocity: ({ship.Velocity.X:F2}, {ship.Velocity.Y:F2}) - Speed: {ship.Velocity.Length():F2}");
                _output.WriteLine($"    Fuel: {ship.CurrentFuel:F1}/{ship.Stats.FuelCapacity} ({ship.CurrentFuel / ship.Stats.FuelCapacity * 100:F1}%)");
                
                if (ship.TargetPosition != Vector2.Zero)
                {
                    float distanceToTarget = Vector2.Distance(ship.Position, ship.TargetPosition);
                    _output.WriteLine($"    Target: ({ship.TargetPosition.X:F1}, {ship.TargetPosition.Y:F1}) - Distance: {distanceToTarget:F1}");
                }
            }
            
            // Output positions of major celestial bodies
            _output.WriteLine("\nMajor Celestial Bodies:");
            foreach (var asset in universeState.Assets.Where(a => a.Type == "Star" || a.Type == "Planet" || a.Type == "Space Station"))
            {
                _output.WriteLine($"  {asset.Name}: ({asset.Position.X:F1}, {asset.Position.Y:F1})");
            }
            
            _output.WriteLine("===============================\n");
        }
        
        private void HandleSpecialEvents(UniverseState universeState, int tick)
        {
            // At tick 150, change patrol ship's destination to another planet
            if (tick == 150)
            {
                var patrolShip = universeState.Ships.Find(s => s.Name == "Patrol Ship");
                var planet2 = universeState.Assets.Find(a => a.Id == "planet2");
                
                if (patrolShip != null && planet2 != null)
                {
                    patrolShip.SetDestination(planet2.Position + new Vector2(5, 0));
                    _output.WriteLine($"Tick {tick}: Redirecting Patrol Ship to {planet2.Name}");
                }
            }
            
            // At tick 300, change mining ship's destination to another asteroid
            if (tick == 300)
            {
                var miningShip = universeState.Ships.Find(s => s.Name == "Mining Ship");
                var asteroids = universeState.Assets.Where(a => a.Type == "Asteroid").ToList();
                
                if (miningShip != null && asteroids.Count > 5)
                {
                    var newTarget = asteroids[5]; // Pick a different asteroid
                    miningShip.SetDestination(newTarget.Position);
                    _output.WriteLine($"Tick {tick}: Redirecting Mining Ship to {newTarget.Name}");
                }
            }
        }
        
        private void OutputFinalStatistics(UniverseState universeState, List<SimulationSnapshot> simulationData)
        {
            _output.WriteLine("\n=== Final Simulation Statistics ===");
            
            // Calculate fuel consumption for each ship
            _output.WriteLine("\nFuel Consumption:");
            foreach (var ship in universeState.Ships)
            {
                float fuelUsed = ship.Stats.FuelCapacity - ship.CurrentFuel;
                float fuelPercentUsed = fuelUsed / ship.Stats.FuelCapacity * 100;
                
                _output.WriteLine($"  {ship.Name}:");
                _output.WriteLine($"    Used {fuelUsed:F1} units ({fuelPercentUsed:F1}% of capacity)");
                _output.WriteLine($"    Remaining: {ship.CurrentFuel:F1} units");
            }
            
            _output.WriteLine("\n=================================");
        }
        
        private Ship CreateTestShip(string name, Vector2 position)
        {
            return new Ship
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                Type = ShipType.Freighter,
                Position = position,
                Velocity = Vector2.Zero,
                Mass = 100.0f,
                ShipTypeId = "test_ship",
                OwnerName = "Test Owner",
                OwnerFaction = "Test Faction",
                Stats = new ShipStats
                {
                    Hull = 500,
                    Shields = 300,
                    CargoCapacity = 200,
                    FuelCapacity = 1000,
                    MaxSpeed = 100,
                    Acceleration = 50,
                    Maneuverability = 70,
                    FuelEfficiency = 80
                },
                CurrentFuel = 1000,
                CurrentHull = 500,
                CurrentShields = 300,
                RotationAngle = 0
            };
        }
        
        private class SimulationSnapshot
        {
            public required int Tick { get; set; }
            public required List<ShipState> ShipStates { get; set; }
            public required Dictionary<string, Vector2> CelestialBodyPositions { get; set; }
        }
        
        private class ShipState
        {
            public required string Id { get; set; }
            public required string Name { get; set; }
            public Vector2 Position { get; set; }
            public Vector2 Velocity { get; set; }
            public float Speed { get; set; }
            public float Fuel { get; set; }
            public float FuelPercentage { get; set; }
        }
    }
    
    public static class Vector2Extensions
    {
        public static Vector2 Normalized(this Vector2 vector)
        {
            return Vector2.Normalize(vector);
        }
    }
} 