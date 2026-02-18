using Microsoft.Extensions.Logging;
using Moq;
using VisualizerService.Models;
using VisualizerService.Services;
using Xunit;

namespace VisualizerService.Tests.Unit.Services
{
    [Trait("Category", "Unit")]
    public class DurenSystemDataServiceTests
    {
        private readonly Mock<ILogger<DurenSystemDataService>> _mockLogger;
        private readonly DurenSystemDataService _service;

        public DurenSystemDataServiceTests()
        {
            _mockLogger = new Mock<ILogger<DurenSystemDataService>>();
            _service = new DurenSystemDataService(_mockLogger.Object);
        }

        [Fact]
        public void Constructor_Should_Initialize_With_Duren_Star()
        {
            // Act
            var state = _service.GetCurrentState();

            // Assert
            Assert.Single(state.StaticAssets);
            var durenStar = state.StaticAssets.First();
            Assert.Equal("duren-star", durenStar.Id);
            Assert.Equal("Duren", durenStar.Name);
            Assert.Equal("Star", durenStar.Type);
            Assert.Equal(new GridPosition(0, 0), durenStar.Position);
        }

        [Fact]
        public void AddOrUpdateShip_Should_Add_New_Ship()
        {
            // Arrange
            var ship = new Ship(
                Id: "test-ship",
                Name: "Test Ship",
                ShipType: "Hauler",
                Position: new GridPosition(10, 10),
                Velocity: new Velocity { X = 1, Y = 0 }
            );

            // Act
            _service.AddOrUpdateShip(ship);

            // Assert
            var retrievedShip = _service.GetShip("test-ship");
            Assert.NotNull(retrievedShip);
            Assert.Equal(ship.Id, retrievedShip.Id);
            Assert.Equal(ship.Name, retrievedShip.Name);
        }

        [Fact]
        public void AddOrUpdateShip_Should_Update_Existing_Ship()
        {
            // Arrange
            var originalShip = new Ship(
                Id: "test-ship",
                Name: "Original Ship",
                ShipType: "Hauler",
                Position: new GridPosition(5, 5),
                Velocity: new Velocity { X = 0, Y = 0 }
            );

            var updatedShip = originalShip with { Name = "Updated Ship" };

            // Act
            _service.AddOrUpdateShip(originalShip);
            _service.AddOrUpdateShip(updatedShip);

            // Assert
            var retrievedShip = _service.GetShip("test-ship");
            Assert.NotNull(retrievedShip);
            Assert.Equal("Updated Ship", retrievedShip.Name);
        }

        [Fact]
        public void UpdateShipPosition_Should_Update_Existing_Ship_Position()
        {
            // Arrange
            var ship = new Ship(
                Id: "test-ship",
                Name: "Test Ship",
                ShipType: "Hauler",
                Position: new GridPosition(0, 0),
                Velocity: new Velocity { X = 0, Y = 0 }
            );
            _service.AddOrUpdateShip(ship);

            var newPosition = new GridPosition(15, 20);
            var newVelocity = new Velocity { X = 2, Y = 1 };

            // Act
            _service.UpdateShipPosition("test-ship", newPosition, newVelocity);

            // Assert
            var updatedShip = _service.GetShip("test-ship");
            Assert.NotNull(updatedShip);
            Assert.Equal(newPosition, updatedShip.Position);
            Assert.Equal(newVelocity.X, updatedShip.Velocity.X);
            Assert.Equal(newVelocity.Y, updatedShip.Velocity.Y);
        }

        [Fact]
        public void UpdateShipPosition_Should_Not_Update_Unknown_Ship()
        {
            // Arrange
            var newPosition = new GridPosition(10, 10);

            // Act & Assert (should not throw)
            _service.UpdateShipPosition("unknown-ship", newPosition);
        }

        [Fact]
        public void AddStaticAsset_Should_Add_Asset()
        {
            // Arrange
            var asset = new DurenSystemAsset(
                Id: "test-planet",
                Name: "Test Planet",
                Type: "Planet",
                Position: new GridPosition(50, 50),
                ImagePath: "/images/planet.png"
            );

            // Act
            _service.AddStaticAsset(asset);

            // Assert
            var retrievedAsset = _service.GetAsset("test-planet");
            Assert.NotNull(retrievedAsset);
            Assert.Equal(asset.Id, retrievedAsset.Id);
            Assert.Equal(asset.Name, retrievedAsset.Name);
        }

        [Fact]
        public void RemoveShip_Should_Remove_Existing_Ship()
        {
            // Arrange
            var ship = new Ship(
                Id: "test-ship",
                Name: "Test Ship",
                ShipType: "Hauler",
                Position: new GridPosition(0, 0),
                Velocity: new Velocity { X = 0, Y = 0 }
            );
            _service.AddOrUpdateShip(ship);

            // Act
            _service.RemoveShip("test-ship");

            // Assert
            var retrievedShip = _service.GetShip("test-ship");
            Assert.Null(retrievedShip);
        }

        [Fact]
        public void GetTotalAssetCount_Should_Return_Correct_Count()
        {
            // Arrange
            var ship = new Ship("ship1", "Ship 1", "Hauler", new GridPosition(0, 0), new Velocity { X = 0, Y = 0 });
            var asset = new DurenSystemAsset("asset1", "Asset 1", "Planet", new GridPosition(1, 1));

            // Act
            _service.AddOrUpdateShip(ship);
            _service.AddStaticAsset(asset);

            // Assert
            Assert.Equal(3, _service.GetTotalAssetCount()); // 1 ship + 1 added asset + 1 default Duren star
        }

        [Fact]
        public void GetShipCount_Should_Return_Correct_Count()
        {
            // Arrange
            var ship1 = new Ship("ship1", "Ship 1", "Hauler", new GridPosition(0, 0), new Velocity { X = 0, Y = 0 });
            var ship2 = new Ship("ship2", "Ship 2", "Fighter", new GridPosition(1, 1), new Velocity { X = 0, Y = 0 });

            // Act
            _service.AddOrUpdateShip(ship1);
            _service.AddOrUpdateShip(ship2);

            // Assert
            Assert.Equal(2, _service.GetShipCount());
        }

        [Fact]
        public void GetCelestialBodyCount_Should_Return_Correct_Count()
        {
            // Arrange
            var planet = new DurenSystemAsset("planet1", "Planet 1", "Planet", new GridPosition(0, 0));
            var station = new DurenSystemAsset("station1", "Station 1", "Station", new GridPosition(1, 1));

            // Act
            _service.AddStaticAsset(planet);
            _service.AddStaticAsset(station);

            // Assert
            Assert.Equal(2, _service.GetCelestialBodyCount()); // 1 default Duren star + 1 added planet
        }

        [Fact]
        public void ShipMoved_Event_Should_Fire_When_Ship_Updated()
        {
            // Arrange
            Ship? movedShip = null;
            _service.ShipMoved += (sender, ship) => movedShip = ship;

            var ship = new Ship("test-ship", "Test Ship", "Hauler", new GridPosition(0, 0), new Velocity { X = 0, Y = 0 });

            // Act
            _service.AddOrUpdateShip(ship);

            // Assert
            Assert.NotNull(movedShip);
            Assert.Equal("test-ship", movedShip.Id);
        }

        [Fact]
        public void AssetAdded_Event_Should_Fire_When_Asset_Added()
        {
            // Arrange
            DurenSystemAsset? addedAsset = null;
            _service.AssetAdded += (sender, asset) => addedAsset = asset;

            var asset = new DurenSystemAsset("test-asset", "Test Asset", "Planet", new GridPosition(0, 0));

            // Act
            _service.AddStaticAsset(asset);

            // Assert
            Assert.NotNull(addedAsset);
            Assert.Equal("test-asset", addedAsset.Id);
        }

        [Fact]
        public void GetCurrentState_Should_Return_Updated_State()
        {
            // Arrange
            var ship = new Ship("ship1", "Ship 1", "Hauler", new GridPosition(0, 0), new Velocity { X = 0, Y = 0 });
            var asset = new DurenSystemAsset("asset1", "Asset 1", "Planet", new GridPosition(1, 1));

            // Act
            _service.AddOrUpdateShip(ship);
            _service.AddStaticAsset(asset);
            var state = _service.GetCurrentState();

            // Assert
            Assert.Single(state.Ships);
            Assert.Equal(2, state.StaticAssets.Count); // 1 default Duren star + 1 added asset
            Assert.True(state.LastUpdate <= DateTime.UtcNow);
        }
    }
} 