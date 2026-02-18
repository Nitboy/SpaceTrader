using VisualizerService.Models;
using Xunit;

namespace VisualizerService.Tests.Unit.Models
{
    [Trait("Category", "Unit")]
    public class DurenSystemModelsTests
    {
        [Fact]
        public void GridPosition_Should_Create_With_Coordinates()
        {
            // Arrange & Act
            var position = new GridPosition(10, 20);

            // Assert
            Assert.Equal(10, position.X);
            Assert.Equal(20, position.Y);
        }

        [Fact]
        public void DurenSystemAsset_Should_Create_With_Required_Properties()
        {
            // Arrange
            var position = new GridPosition(5, 10);

            // Act
            var asset = new DurenSystemAsset(
                Id: "test-planet",
                Name: "Test Planet",
                Type: "Planet",
                Position: position,
                ImagePath: "/images/planet.png"
            );

            // Assert
            Assert.Equal("test-planet", asset.Id);
            Assert.Equal("Test Planet", asset.Name);
            Assert.Equal("Planet", asset.Type);
            Assert.Equal(position, asset.Position);
            Assert.Equal("/images/planet.png", asset.ImagePath);
        }

        [Fact]
        public void Ship_Should_Create_With_Required_Properties()
        {
            // Arrange
            var position = new GridPosition(15, 25);
            var velocity = new Velocity { X = 1.5f, Y = 2.0f };

            // Act
            var ship = new Ship(
                Id: "test-ship",
                Name: "Test Ship",
                ShipType: "Hauler",
                Position: position,
                Velocity: velocity,
                OwnerId: "player-1"
            );

            // Assert
            Assert.Equal("test-ship", ship.Id);
            Assert.Equal("Test Ship", ship.Name);
            Assert.Equal("Hauler", ship.ShipType);
            Assert.Equal(position, ship.Position);
            Assert.Equal(velocity, ship.Velocity);
            Assert.Equal("player-1", ship.OwnerId);
        }

        [Fact]
        public void Ship_Should_Allow_Null_OwnerId()
        {
            // Arrange
            var position = new GridPosition(0, 0);
            var velocity = new Velocity { X = 0, Y = 0 };

            // Act
            var ship = new Ship(
                Id: "npc-ship",
                Name: "NPC Ship",
                ShipType: "Fighter",
                Position: position,
                Velocity: velocity
            );

            // Assert
            Assert.Null(ship.OwnerId);
        }

        [Fact]
        public void DurenSystemState_Should_Calculate_TotalAssets_Correctly()
        {
            // Arrange
            var state = new DurenSystemState();
            var asset1 = new DurenSystemAsset("asset1", "Asset 1", "Planet", new GridPosition(0, 0));
            var asset2 = new DurenSystemAsset("asset2", "Asset 2", "Station", new GridPosition(1, 1));
            var ship1 = new Ship("ship1", "Ship 1", "Hauler", new GridPosition(2, 2), new Velocity { X = 0, Y = 0 });

            // Act
            state.StaticAssets.Add(asset1);
            state.StaticAssets.Add(asset2);
            state.Ships.Add(ship1);

            // Assert
            Assert.Equal(3, state.TotalAssets);
            Assert.Equal(1, state.ShipCount);
            Assert.Equal(1, state.CelestialBodies); // Only Planet counts as celestial body
        }

        [Fact]
        public void DurenSystemState_Should_Count_CelestialBodies_Correctly()
        {
            // Arrange
            var state = new DurenSystemState();
            var planet = new DurenSystemAsset("planet1", "Planet 1", "Planet", new GridPosition(0, 0));
            var star = new DurenSystemAsset("star1", "Star 1", "Star", new GridPosition(1, 1));
            var station = new DurenSystemAsset("station1", "Station 1", "Station", new GridPosition(2, 2));

            // Act
            state.StaticAssets.Add(planet);
            state.StaticAssets.Add(star);
            state.StaticAssets.Add(station);

            // Assert
            Assert.Equal(2, state.CelestialBodies); // Planet and Star count
        }

        [Fact]
        public void Ship_Records_Should_Support_With_Expressions()
        {
            // Arrange
            var originalShip = new Ship(
                Id: "ship1",
                Name: "Original Ship",
                ShipType: "Hauler",
                Position: new GridPosition(0, 0),
                Velocity: new Velocity { X = 0, Y = 0 }
            );

            // Act
            var updatedShip = originalShip with { Position = new GridPosition(10, 10) };

            // Assert
            Assert.Equal("ship1", updatedShip.Id);
            Assert.Equal("Original Ship", updatedShip.Name);
            Assert.Equal(new GridPosition(10, 10), updatedShip.Position);
            Assert.Equal(new GridPosition(0, 0), originalShip.Position); // Original unchanged
        }

        [Fact]
        public void DurenSystemAsset_Records_Should_Support_With_Expressions()
        {
            // Arrange
            var originalAsset = new DurenSystemAsset(
                Id: "asset1",
                Name: "Original Asset",
                Type: "Planet",
                Position: new GridPosition(0, 0)
            );

            // Act
            var updatedAsset = originalAsset with { Name = "Updated Asset" };

            // Assert
            Assert.Equal("asset1", updatedAsset.Id);
            Assert.Equal("Updated Asset", updatedAsset.Name);
            Assert.Equal("Original Asset", originalAsset.Name); // Original unchanged
        }
    }
} 