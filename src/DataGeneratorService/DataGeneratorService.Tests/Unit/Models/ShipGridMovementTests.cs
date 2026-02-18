using System;
using Xunit;
using DataGeneratorService.Models;

namespace DataGeneratorService.Tests.Unit.Models
{
    [Trait("Category", "Unit")]
    public class ShipGridMovementTests
    {
        [Fact]
        public void Ship_Constructor_SetsGridCoordinates()
        {
            // Arrange & Act
            var ship = new Ship("Test Ship", "agent1", "fighter", 10, 20);

            // Assert
            Assert.Equal(10, ship.GridPosition.X);
            Assert.Equal(20, ship.GridPosition.Y);
            Assert.Equal(0, ship.GridVelocity.X);
            Assert.Equal(0, ship.GridVelocity.Y);
        }

        [Theory]
        [InlineData("fighter", ShipTypeEnum.Fighter, 400)]
        [InlineData("freighter", ShipTypeEnum.Freighter, 600)]
        [InlineData("hauler", ShipTypeEnum.Hauler, 800)]
        [InlineData("miner", ShipTypeEnum.Miner, 500)]
        [InlineData("gunship", ShipTypeEnum.Heavy, 1000)]
        [InlineData("explorer", ShipTypeEnum.Explorer, 700)]
        public void Ship_Constructor_SetsCorrectTypeAndFuel(string shipType, ShipTypeEnum expectedType, int expectedMaxFuel)
        {
            // Arrange & Act
            var ship = new Ship("Test Ship", "agent1", shipType, 0, 0);

            // Assert
            Assert.Equal(expectedType, ship.Type);
            Assert.Equal(expectedMaxFuel, ship.MaxFuel);
            Assert.Equal(expectedMaxFuel, ship.Fuel); // Starts full
        }

        [Theory]
        [InlineData(ShipTypeEnum.Fighter, false, 1)]
        [InlineData(ShipTypeEnum.Fighter, true, 2)]
        [InlineData(ShipTypeEnum.Freighter, false, 2)]
        [InlineData(ShipTypeEnum.Freighter, true, 3)]
        [InlineData(ShipTypeEnum.Hauler, false, 3)]
        [InlineData(ShipTypeEnum.Hauler, true, 4)]
        [InlineData(ShipTypeEnum.Heavy, false, 4)]
        [InlineData(ShipTypeEnum.Heavy, true, 6)]
        public void GetFuelCost_ReturnsCorrectCostByShipType(ShipTypeEnum shipType, bool dualAxis, int expectedCost)
        {
            // Arrange
            var ship = new Ship { Type = shipType };

            // Act
            int actualCost = ship.GetFuelCost(dualAxis);

            // Assert
            Assert.Equal(expectedCost, actualCost);
        }

        [Fact]
        public void ApplyThrust_SingleAxis_UpdatesVelocityAndConsumesFuel()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            int initialFuel = (int)ship.Fuel;

            // Act
            bool result = ship.ApplyThrust(1, 0);

            // Assert
            Assert.True(result);
            Assert.Equal(1, ship.GridVelocity.X);
            Assert.Equal(0, ship.GridVelocity.Y);
            Assert.Equal(initialFuel - 1, ship.Fuel); // Fighter costs 1 fuel for single axis
        }

        [Fact]
        public void ApplyThrust_DualAxis_UpdatesVelocityAndConsumesFuel()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            int initialFuel = (int)ship.Fuel;

            // Act
            bool result = ship.ApplyThrust(1, 1);

            // Assert
            Assert.True(result);
            Assert.Equal(1, ship.GridVelocity.X);
            Assert.Equal(1, ship.GridVelocity.Y);
            Assert.Equal(initialFuel - 2, ship.Fuel); // Fighter costs 2 fuel for dual axis
        }

        [Fact]
        public void ApplyThrust_InsufficientFuel_ReturnsFalseAndNoChange()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.Fuel = 0; // No fuel

            // Act
            bool result = ship.ApplyThrust(1, 1);

            // Assert
            Assert.False(result);
            Assert.Equal(0, ship.GridVelocity.X);
            Assert.Equal(0, ship.GridVelocity.Y);
            Assert.Equal(0, ship.Fuel);
        }

        [Fact]
        public void UpdatePosition_MovesShipByVelocity()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 5, 10);
            ship.ApplyThrust(2, -1); // Set velocity to (2, -1)

            // Act
            ship.UpdatePosition();

            // Assert
            Assert.Equal(7, ship.GridPosition.X); // 5 + 2
            Assert.Equal(9, ship.GridPosition.Y); // 10 + (-1)
        }

        [Fact]
        public void UpdatePosition_OutOfFuel_StopsShip()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.Fuel = 0;
            ship.GridVelocity = new GridVelocity(1, 1); // Manual velocity

            // Act
            ship.UpdatePosition();

            // Assert
            Assert.Equal(ShipStatus.OutOfFuel, ship.Status);
            Assert.Equal(0, ship.GridVelocity.X);
            Assert.Equal(0, ship.GridVelocity.Y);
        }

        [Fact]
        public void MoveTowards_AtDestination_StopsShip()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 10, 10);
            var target = new GridCoordinate(10, 10); // Same position

            // Act
            ship.MoveTowards(target);

            // Assert
            Assert.Equal(ShipStatus.Idle, ship.Status);
            Assert.Equal(0, ship.GridVelocity.X);
            Assert.Equal(0, ship.GridVelocity.Y);
        }

        [Fact]
        public void MoveTowards_TargetNorthEast_AppliesCorrectThrust()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            var target = new GridCoordinate(5, 3);
            int initialFuel = (int)ship.Fuel;

            // Act
            ship.MoveTowards(target);

            // Assert
            Assert.Equal(ShipStatus.Moving, ship.Status);
            Assert.Equal(1, ship.GridVelocity.X); // Thrust towards X
            Assert.Equal(1, ship.GridVelocity.Y); // Thrust towards Y
            Assert.Equal(initialFuel - 2, ship.Fuel); // Dual axis cost
        }

        [Fact]
        public void MoveTowards_InsufficientFuelForDualAxis_UsesSingleAxis()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "gunship", 0, 0); // Heavy ship, expensive fuel
            ship.Fuel = 4; // Just enough for single axis (4), not dual axis (6)
            var target = new GridCoordinate(3, 5);

            // Act
            ship.MoveTowards(target);

            // Assert
            // Should prioritize Y axis since abs(5) > abs(3)
            Assert.Equal(0, ship.GridVelocity.X);
            Assert.Equal(1, ship.GridVelocity.Y);
            Assert.Equal(0, ship.Fuel); // Used 4 fuel for single axis
        }

        [Fact]
        public void HasFuelForManeuver_SufficientFuel_ReturnsTrue()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.Fuel = 10;

            // Act & Assert
            Assert.True(ship.HasFuelForManeuver(false)); // Single axis
            Assert.True(ship.HasFuelForManeuver(true));  // Dual axis
        }

        [Fact]
        public void HasFuelForManeuver_InsufficientFuel_ReturnsFalse()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.Fuel = 1;

            // Act & Assert
            Assert.True(ship.HasFuelForManeuver(false));  // Single axis (1 fuel)
            Assert.False(ship.HasFuelForManeuver(true));  // Dual axis (2 fuel)
        }

        [Fact]
        public void Refuel_RestoresFuelAndStatus()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 0, 0);
            ship.Fuel = 0;
            ship.Status = ShipStatus.OutOfFuel;

            // Act - Refuel with more than max capacity to test capping
            ship.Refuel(500); // More than the 400 max fuel

            // Assert
            Assert.Equal(ship.MaxFuel, ship.Fuel); // Capped at max
            Assert.Equal(ShipStatus.Idle, ship.Status); // Status restored
        }

        [Fact]
        public void GetPositionVector2D_ReturnsCorrectConversion()
        {
            // Arrange
            var ship = new Ship("Test Ship", "agent1", "fighter", 15, -8);

            // Act
            var vector = ship.GetPositionVector2D();

            // Assert
            Assert.Equal(15f, vector.X);
            Assert.Equal(-8f, vector.Y);
        }
    }
} 