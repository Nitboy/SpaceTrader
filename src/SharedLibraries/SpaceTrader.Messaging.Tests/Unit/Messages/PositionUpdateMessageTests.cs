using System.Text.Json;
using FluentAssertions;
using SpaceTrader.Common;
using SpaceTrader.Messaging.Messages;
using Xunit;

namespace SpaceTrader.Messaging.Tests.Unit.Messages;

[Trait("Category", "Unit")]
public class PositionUpdateMessageTests
{
    private readonly JsonSerializerOptions _jsonOptions;

    public PositionUpdateMessageTests()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    [Fact]
    public void PositionUpdateMessage_WithGridCoordinates_SerializesCorrectly()
    {
        // Arrange
        var message = new PositionUpdateMessage
        {
            Id = "ship-001",
            Name = "Test Ship",
            Type = "Ship",
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            SimulationTick = 42,
            SimulationTime = DateTime.UtcNow,
            GridPosition = new GridCoordinate(10, 15),
            GridVelocity = new GridVelocity(2, -1),
            Position = new LegacyPosition { X = 10.5, Y = 15.2 },
            Velocity = new LegacyVelocity { X = 2.1, Y = -1.3 },
            ShipInfo = new ShipInfo
            {
                ShipType = ShipType.Fighter,
                Fuel = 45,
                MaxFuel = 50,
                MovementMode = "Autopilot",
                Destination = new GridCoordinate(20, 25),
                Owner = "Test Captain",
                Faction = "Test Faction",
                Status = "Active",
                FuelEfficiency = "Light"
            }
        };

        // Act
        var json = JsonSerializer.Serialize(message, _jsonOptions);
        var deserialized = JsonSerializer.Deserialize<PositionUpdateMessage>(json, _jsonOptions);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Id.Should().Be("ship-001");
        deserialized.Name.Should().Be("Test Ship");
        deserialized.Type.Should().Be("Ship");
        
        // Grid coordinates
        deserialized.GridPosition.Should().NotBeNull();
        deserialized.GridPosition!.X.Should().Be(10);
        deserialized.GridPosition.Y.Should().Be(15);
        
        deserialized.GridVelocity.Should().NotBeNull();
        deserialized.GridVelocity!.X.Should().Be(2);
        deserialized.GridVelocity.Y.Should().Be(-1);
        
        // Legacy coordinates
        deserialized.Position.Should().NotBeNull();
        deserialized.Position!.X.Should().Be(10.5);
        deserialized.Position.Y.Should().Be(15.2);
        
        // Ship info
        deserialized.ShipInfo.Should().NotBeNull();
        deserialized.ShipInfo!.ShipType.Should().Be(ShipType.Fighter);
        deserialized.ShipInfo.Fuel.Should().Be(45);
        deserialized.ShipInfo.Destination.Should().NotBeNull();
        deserialized.ShipInfo.Destination!.X.Should().Be(20);
        deserialized.ShipInfo.Destination.Y.Should().Be(25);
    }

    [Fact]
    public void PositionUpdateMessage_WithNullGridCoordinates_HandlesGracefully()
    {
        // Arrange
        var message = new PositionUpdateMessage
        {
            Id = "planet-001",
            Name = "Test Planet",
            Type = "Planet",
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            SimulationTick = 42,
            SimulationTime = DateTime.UtcNow,
            GridPosition = null,
            GridVelocity = null,
            Position = new LegacyPosition { X = 100.0, Y = 200.0 },
            Velocity = new LegacyVelocity { X = 0.0, Y = 0.0 }
        };

        // Act
        var json = JsonSerializer.Serialize(message, _jsonOptions);
        var deserialized = JsonSerializer.Deserialize<PositionUpdateMessage>(json, _jsonOptions);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.GridPosition.Should().BeNull();
        deserialized.GridVelocity.Should().BeNull();
        deserialized.Position.Should().NotBeNull();
        deserialized.Position!.X.Should().Be(100.0);
        deserialized.Position.Y.Should().Be(200.0);
    }

    [Fact]
    public void PositionUpdateMessage_JsonPropertyNames_AreCorrect()
    {
        // Arrange
        var message = new PositionUpdateMessage
        {
            Id = "test-001",
            GridPosition = new GridCoordinate(5, 10),
            GridVelocity = new GridVelocity(1, -1)
        };

        // Act
        var json = JsonSerializer.Serialize(message, _jsonOptions);

        // Assert
        json.Should().Contain("\"gridPosition\"");
        json.Should().Contain("\"gridVelocity\"");
        json.Should().Contain("\"x\": 5");
        json.Should().Contain("\"y\": 10");
    }

    [Fact]
    public void ShipInfo_WithAllProperties_SerializesCorrectly()
    {
        // Arrange
        var shipInfo = new ShipInfo
        {
            ShipType = ShipType.Hauler,
            Fuel = 120,
            MaxFuel = 150,
            MovementMode = "Manual",
            Destination = new GridCoordinate(50, 75),
            Owner = "Captain Smith",
            Faction = "Trade Guild",
            Status = "Traveling",
            FuelEfficiency = "Heavy",
            Cargo = new List<CargoItem>
            {
                new() { Type = "Water", Quantity = 100, Source = "Orbus", Destination = "Varae" },
                new() { Type = "Metals", Quantity = 50, Source = "Belt", Destination = "Orbus" }
            }
        };

        // Act
        var json = JsonSerializer.Serialize(shipInfo, _jsonOptions);
        var deserialized = JsonSerializer.Deserialize<ShipInfo>(json, _jsonOptions);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.ShipType.Should().Be(ShipType.Hauler);
        deserialized.Fuel.Should().Be(120);
        deserialized.MaxFuel.Should().Be(150);
        deserialized.Cargo.Should().HaveCount(2);
        deserialized.Cargo![0].Type.Should().Be("Water");
        deserialized.Cargo[0].Quantity.Should().Be(100);
    }

    [Theory]
    [InlineData(ShipType.Fighter, "Light")]
    [InlineData(ShipType.Freighter, "Medium")]
    [InlineData(ShipType.Hauler, "Heavy")]
    [InlineData(ShipType.Heavy, "Very Heavy")]
    public void ShipType_FuelEfficiencyCategories_AreCorrect(ShipType shipType, string expectedCategory)
    {
        // Act
        var category = shipType.GetFuelEfficiencyCategory();

        // Assert
        category.Should().Be(expectedCategory);
    }

    [Theory]
    [InlineData(ShipType.Fighter, 0, 0, 0)]
    [InlineData(ShipType.Fighter, 1, 0, 1)]
    [InlineData(ShipType.Fighter, 1, 1, 2)]
    [InlineData(ShipType.Freighter, 0, 0, 0)]
    [InlineData(ShipType.Freighter, 1, 0, 2)]
    [InlineData(ShipType.Freighter, 1, 1, 3)]
    [InlineData(ShipType.Hauler, 1, 0, 3)]
    [InlineData(ShipType.Hauler, 1, 1, 4)]
    [InlineData(ShipType.Heavy, 1, 0, 4)]
    [InlineData(ShipType.Heavy, 1, 1, 6)]
    public void ShipType_FuelCosts_AreCorrect(ShipType shipType, int thrustX, int thrustY, int expectedCost)
    {
        // Act
        var cost = shipType.GetFuelCost(thrustX, thrustY);

        // Assert
        cost.Should().Be(expectedCost);
    }

    [Fact]
    public void GridCoordinate_DistanceCalculation_IsCorrect()
    {
        // Arrange
        var coord1 = new GridCoordinate(0, 0);
        var coord2 = new GridCoordinate(3, 4);

        // Act
        var distance = coord1.DistanceTo(coord2);

        // Assert
        distance.Should().Be(7); // Manhattan distance: |3-0| + |4-0| = 7
    }

    [Fact]
    public void GridVelocity_Magnitude_IsCorrect()
    {
        // Arrange
        var velocity = new GridVelocity(3, -4);

        // Act
        var magnitude = velocity.Magnitude;

        // Assert
        magnitude.Should().Be(7); // |3| + |-4| = 7
    }

    [Fact]
    public void GridCoordinate_Add_WorksCorrectly()
    {
        // Arrange
        var position = new GridCoordinate(10, 20);
        var velocity = new GridVelocity(2, -3);

        // Act
        var newPosition = position.Add(velocity);

        // Assert
        newPosition.X.Should().Be(12);
        newPosition.Y.Should().Be(17);
    }

    [Fact]
    public void GridVelocity_ApplyThrust_WorksCorrectly()
    {
        // Arrange
        var velocity = new GridVelocity(2, 1);

        // Act
        var newVelocity = velocity.ApplyThrust(-1, 1);

        // Assert
        newVelocity.X.Should().Be(1);
        newVelocity.Y.Should().Be(2);
    }
} 