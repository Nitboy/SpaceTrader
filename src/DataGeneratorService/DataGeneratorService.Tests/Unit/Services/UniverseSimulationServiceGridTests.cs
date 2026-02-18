using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using DataGeneratorService.Models;

namespace DataGeneratorService.Tests.Unit.Services
{
    [Trait("Category", "Unit")]
    public class UniverseSimulationServiceGridTests
    {
        [Fact]
        public void Universe_CreateTestUniverse_ShouldCreateWithCelestialBodies()
        {
            // Arrange & Act
            var universe = CreateTestUniverse();

            // Assert
            Assert.NotNull(universe);
            Assert.Equal("Test Universe", universe.Name);
            Assert.Equal(3, universe.CelestialBodies.Count);
            Assert.Equal(2, universe.Ships.Count);
        }

        [Fact]
        public void Universe_AddCelestialBody_ShouldIncrementCount()
        {
            // Arrange
            var universe = new Universe("Test", "Test");
            var planet = new CelestialBody("Test Planet", "Planet", 10, 10, "Test planet");

            // Act
            universe.AddCelestialBody(planet);

            // Assert
            Assert.Single(universe.CelestialBodies);
            Assert.Contains(planet, universe.CelestialBodies);
        }

        [Fact]
        public void Universe_AddShip_ShouldIncrementCount()
        {
            // Arrange
            var universe = new Universe("Test", "Test");
            var ship = new Ship("Test Ship", "agent1", "fighter", 5, 5);

            // Act
            universe.AddShip(ship);

            // Assert
            Assert.Single(universe.Ships);
            Assert.Contains(ship, universe.Ships);
        }

        private Universe CreateTestUniverse()
        {
            var universe = new Universe("Test Universe", "Test description");
            
            // Add celestial bodies at fixed grid positions
            var duren = new CelestialBody("Duren", "Star", 0, 0, "Central star");
            var orbus = new CelestialBody("Orbus", "Planet", 15, 8, "Mining planet");
            var varae = new CelestialBody("Varae", "Planet", 5, -30, "Agricultural planet");
            
            universe.AddCelestialBody(duren);
            universe.AddCelestialBody(orbus);
            universe.AddCelestialBody(varae);
            
            // Add test ships with grid coordinates
            var ship1 = new Ship("Test Fighter", "agent1", "fighter", 0, 0);
            var ship2 = new Ship("Test Freighter", "agent1", "freighter", 10, 5);
            
            universe.AddShip(ship1);
            universe.AddShip(ship2);
            
            return universe;
        }
    }

    [Trait("Category", "Integration")]
    public class UniverseSimulationServiceGridIntegrationTests
    {
        [Fact]
        public void UpdateShipBehaviors_MovesShipsTowardsDestinations()
        {
            // Arrange
            var universe = new Universe("Test", "Test");
            
            // Add a destination
            var destination = new CelestialBody("Target", "Planet", 10, 10, "Target planet");
            universe.AddCelestialBody(destination);
            
            // Add ship at origin
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.DestinationId = destination.Id;
            ship.Status = ShipStatus.Moving;
            universe.AddShip(ship);
            
            int initialFuel = (int)ship.Fuel;
            
            // Act - Simulate ship movement
            ship.MoveTowards(new GridCoordinate(10, 10));
            ship.UpdatePosition();
            
            // Assert
            Assert.Equal(1, ship.GridPosition.X); // Moved towards target
            Assert.Equal(1, ship.GridPosition.Y); // Moved towards target
            Assert.True(ship.Fuel < initialFuel); // Consumed fuel
            Assert.Equal(ShipStatus.Moving, ship.Status);
        }

        [Fact]
        public void UpdateShipBehaviors_OutOfFuelShip_StopsMoving()
        {
            // Arrange
            var universe = new Universe("Test", "Test");
            var destination = new CelestialBody("Target", "Planet", 10, 10, "Target planet");
            universe.AddCelestialBody(destination);
            
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.DestinationId = destination.Id;
            ship.Status = ShipStatus.Moving;
            ship.Fuel = 0; // No fuel
            universe.AddShip(ship);
            
            // Act
            ship.UpdatePosition(); // This should set OutOfFuel status
            
            // Assert
            Assert.Equal(ShipStatus.OutOfFuel, ship.Status);
            Assert.Equal(0, ship.GridVelocity.X);
            Assert.Equal(0, ship.GridVelocity.Y);
        }

        [Fact]
        public void Universe_UpdatePositions_ProcessesShipsWithGridMovement()
        {
            // Arrange
            var universe = new Universe("Test", "Test");
            var ship = new Ship("Test Ship", "agent1", "fighter", 5, 5);
            ship.ApplyThrust(1, -1); // Set velocity
            universe.AddShip(ship);
            
            // Act
            universe.UpdatePositions(0.1f); // deltaTime ignored for ships in grid system
            
            // Assert
            Assert.Equal(6, ship.GridPosition.X); // 5 + 1
            Assert.Equal(4, ship.GridPosition.Y); // 5 + (-1)
            Assert.Equal(1, universe.Tick); // Tick incremented
        }

        [Fact]
        public void Universe_StaticCelestialBodies_DoNotMove()
        {
            // Arrange
            var universe = new Universe("Test", "Test");
            var planet = new CelestialBody("Test Planet", "Planet", 15, 8, "Test planet");
            var initialX = planet.Position.X;
            var initialY = planet.Position.Y;
            universe.AddCelestialBody(planet);
            
            // Act
            universe.UpdatePositions(1.0f); // Large deltaTime
            
            // Assert - Celestial bodies should remain static in grid system
            Assert.Equal(initialX, planet.Position.X);
            Assert.Equal(initialY, planet.Position.Y);
        }
    }
} 