using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using DataGeneratorService.Models;
using DataGeneratorService.Services;

namespace DataGeneratorService.Tests.Scenario.GameplayScenarios
{
    /// <summary>
    /// Scenario tests simulating real gameplay sequences with grid-based movement
    /// </summary>
    [Trait("Category", "Scenario")]
    public class GridMovementScenarioTests
    {
        private readonly ITestOutputHelper _output;

        public GridMovementScenarioTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public Task Scenario_TraderJourneyFromDurenToOrbus_CompletesSuccessfully()
        {
            // Arrange - Create small test universe
            var universe = CreateDurenSystemMini();
            var traderShip = universe.Ships.First(s => s.Name.Contains("Trader"));
            var orbus = universe.CelestialBodies.First(b => b.Name == "Orbus");
            
            _output.WriteLine($"Starting scenario: Trader at {traderShip.GridPosition}, target Orbus at ({(int)orbus.Position.X}, {(int)orbus.Position.Y})");
            _output.WriteLine($"Initial fuel: {traderShip.Fuel}/{traderShip.MaxFuel}");

            // Act - Simulate journey
            var targetGrid = new GridCoordinate((int)orbus.Position.X, (int)orbus.Position.Y);
            int tickCount = 0;
            const int maxTicks = 50; // Safety limit

            while (!HasReachedDestination(traderShip, targetGrid) && tickCount < maxTicks && traderShip.Status != ShipStatus.OutOfFuel)
            {
                tickCount++;
                
                // Ship AI decides movement
                traderShip.MoveTowards(targetGrid);
                traderShip.UpdatePosition();
                
                _output.WriteLine($"Tick {tickCount}: Position {traderShip.GridPosition}, Velocity {traderShip.GridVelocity}, Fuel {traderShip.Fuel}, Status {traderShip.Status}");
                
                // Simulate universe tick
                universe.UpdatePositions(1.0f);
            }

            // Assert - Journey completed successfully
            Assert.True(tickCount < maxTicks, $"Journey took too long ({tickCount} ticks)");
            Assert.NotEqual(ShipStatus.OutOfFuel, traderShip.Status);
            Assert.True(HasReachedDestination(traderShip, targetGrid), "Ship should reach destination");
            
            _output.WriteLine($"Journey completed in {tickCount} ticks");
            _output.WriteLine($"Final position: {traderShip.GridPosition}");
            _output.WriteLine($"Remaining fuel: {traderShip.Fuel}/{traderShip.MaxFuel}");
            
            return Task.CompletedTask;
        }

        [Fact]
        public Task Scenario_MinerExploresDurensBelt_FindsAsteroidField()
        {
            // Arrange - Create universe with belt
            var universe = CreateDurenSystemMini();
            var minerShip = universe.Ships.First(s => s.Name.Contains("Miner"));
            
            // Add asteroid in Duren's Belt (distance 35-45 from center)
            var asteroid = new CelestialBody("Rich Asteroid", "Asteroid", 35, 0, "Valuable mining target");
            universe.AddCelestialBody(asteroid);
            
            _output.WriteLine($"Miner ship starting exploration from {minerShip.GridPosition}");
            _output.WriteLine($"Target asteroid at ({asteroid.Position.X}, {asteroid.Position.Y})");

            // Act - Simulate exploration journey
            var beltTarget = new GridCoordinate((int)asteroid.Position.X, (int)asteroid.Position.Y);
            int tickCount = 0;
            int fuelConsumed = 0;
            const int maxTicks = 100;

            while (!HasReachedDestination(minerShip, beltTarget) && tickCount < maxTicks && minerShip.Status != ShipStatus.OutOfFuel)
            {
                tickCount++;
                var previousFuel = minerShip.Fuel;
                
                minerShip.MoveTowards(beltTarget);
                minerShip.UpdatePosition();
                
                fuelConsumed += (int)(previousFuel - minerShip.Fuel);
                
                if (tickCount % 10 == 0)
                {
                    _output.WriteLine($"Tick {tickCount}: Position {minerShip.GridPosition}, Distance to target: {CalculateGridDistance(minerShip.GridPosition, beltTarget)}, Fuel: {minerShip.Fuel}");
                }
            }

            // Assert - Successful belt exploration
            Assert.True(HasReachedDestination(minerShip, beltTarget), "Miner should reach asteroid field");
            Assert.NotEqual(ShipStatus.OutOfFuel, minerShip.Status);
            Assert.True(fuelConsumed > 0, "Should have consumed fuel during journey");
            
            // Verify we're in Duren's Belt region (distance 35-45 from center)
            int distanceFromCenter = CalculateGridDistance(minerShip.GridPosition, new GridCoordinate(0, 0));
            Assert.InRange(distanceFromCenter, 30, 50); // Allow some tolerance
            
            _output.WriteLine($"Exploration completed in {tickCount} ticks, fuel consumed: {fuelConsumed}");
            
            return Task.CompletedTask;
        }

        [Fact]
        public Task Scenario_FighterInterceptsMission_UsesEfficientMovement()
        {
            // Arrange - Fighter intercept scenario
            var universe = CreateDurenSystemMini();
            var fighter = universe.Ships.First(s => s.Name.Contains("Fighter"));
            
            // Set up intercept mission - target moving ship
            var targetShip = new Ship("Enemy Trader", "enemy", "freighter", 20, 15);
            targetShip.ApplyThrust(-1, 0); // Moving west
            universe.AddShip(targetShip);
            
            _output.WriteLine($"Fighter intercept mission: Fighter at {fighter.GridPosition}, Target at {targetShip.GridPosition}");
            _output.WriteLine($"Target velocity: {targetShip.GridVelocity}");

            // Act - Simulate intercept
            int tickCount = 0;
            const int maxTicks = 30;
            bool intercepted = false;

            while (tickCount < maxTicks && !intercepted && fighter.Status != ShipStatus.OutOfFuel)
            {
                tickCount++;
                
                // Calculate intercept course (simple prediction)
                var targetNextPos = new GridCoordinate(
                    targetShip.GridPosition.X + targetShip.GridVelocity.X,
                    targetShip.GridPosition.Y + targetShip.GridVelocity.Y
                );
                
                // Fighter moves toward predicted position
                fighter.MoveTowards(targetNextPos);
                fighter.UpdatePosition();
                
                // Target continues moving
                targetShip.UpdatePosition();
                
                // Check for intercept (within 1 grid unit)
                int distance = CalculateGridDistance(fighter.GridPosition, targetShip.GridPosition);
                if (distance <= 1)
                {
                    intercepted = true;
                    _output.WriteLine($"Intercept successful at tick {tickCount}!");
                }
                
                _output.WriteLine($"Tick {tickCount}: Fighter {fighter.GridPosition}, Target {targetShip.GridPosition}, Distance {distance}");
            }

            // Assert - Successful intercept
            Assert.True(intercepted, "Fighter should intercept target");
            Assert.True(tickCount < maxTicks, "Intercept should be efficient");
            Assert.NotEqual(ShipStatus.OutOfFuel, fighter.Status);
            
            _output.WriteLine($"Intercept completed in {tickCount} ticks");
            
            return Task.CompletedTask;
        }

        [Fact]
        public Task Scenario_HeavyShipFuelManagement_PlansMomentumEfficiently()
        {
            // Arrange - Heavy ship with expensive fuel costs
            var heavyShip = new Ship("Heavy Freighter", "trader", "heavy", 0, 0);
            var universe = new Universe("Test", "Test");
            universe.AddShip(heavyShip);
            
            // Long distance target requiring fuel planning
            var distantTarget = new GridCoordinate(25, 20);
            int initialFuel = (int)heavyShip.Fuel;
            
            _output.WriteLine($"Heavy ship fuel management test");
            _output.WriteLine($"Start: {heavyShip.GridPosition}, Target: {distantTarget}");
            _output.WriteLine($"Initial fuel: {initialFuel}, Ship type fuel costs: Single={heavyShip.GetFuelCost(false)}, Dual={heavyShip.GetFuelCost(true)}");

            // Act - Long journey with fuel management
            int tickCount = 0;
            const int maxTicks = 100;

            while (!HasReachedDestination(heavyShip, distantTarget) && tickCount < maxTicks && heavyShip.Status != ShipStatus.OutOfFuel)
            {
                tickCount++;
                heavyShip.MoveTowards(distantTarget);
                heavyShip.UpdatePosition();
                
                if (tickCount % 5 == 0)
                {
                    _output.WriteLine($"Tick {tickCount}: {heavyShip.GridPosition}, Velocity: {heavyShip.GridVelocity}, Fuel: {heavyShip.Fuel}, Distance: {CalculateGridDistance(heavyShip.GridPosition, distantTarget)}");
                }
            }

            // Assert - Fuel-efficient journey
            int fuelUsed = initialFuel - (int)heavyShip.Fuel;
            Assert.True(HasReachedDestination(heavyShip, distantTarget), "Should reach destination despite fuel costs");
            Assert.NotEqual(ShipStatus.OutOfFuel, heavyShip.Status);
            Assert.True(fuelUsed > 50, "Should have used significant fuel for long journey");
            
            _output.WriteLine($"Journey completed in {tickCount} ticks, fuel used: {fuelUsed}/{initialFuel}");
            
            return Task.CompletedTask;
        }

        private Universe CreateDurenSystemMini()
        {
            var universe = new Universe("Duren System Mini", "Small test universe");
            
            // Core system objects at canonical positions
            universe.AddCelestialBody(new CelestialBody("Duren", "Star", 0, 0, "Central star"));
            universe.AddCelestialBody(new CelestialBody("Orbus", "Planet", 15, 8, "Mining world"));
            universe.AddCelestialBody(new CelestialBody("Varae", "Planet", 5, -30, "Agricultural world"));
            universe.AddCelestialBody(new CelestialBody("Station Theta", "Space Station", 12, 12, "Trading hub"));
            
            // Test ships of different types
            universe.AddShip(new Ship("Test Trader", "player", "freighter", 2, 2));
            universe.AddShip(new Ship("Test Miner", "player", "miner", 0, 0));
            universe.AddShip(new Ship("Test Fighter", "security", "fighter", -5, 3));
            
            return universe;
        }

        private bool HasReachedDestination(Ship ship, GridCoordinate target)
        {
            return CalculateGridDistance(ship.GridPosition, target) <= 1;
        }

        private int CalculateGridDistance(GridCoordinate pos1, GridCoordinate pos2)
        {
            return Math.Abs(pos1.X - pos2.X) + Math.Abs(pos1.Y - pos2.Y);
        }
    }
} 