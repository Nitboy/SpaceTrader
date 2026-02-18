using AgentBehaviorService.Models;
using AgentBehaviorService.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AgentBehaviorService.Tests.Unit.Services;

public class ShipRouteAssignmentServiceTests
{
    private readonly Mock<ILogger<ShipRouteAssignmentService>> _mockLogger;
    private readonly ShipRouteAssignmentService _service;

    public ShipRouteAssignmentServiceTests()
    {
        _mockLogger = new Mock<ILogger<ShipRouteAssignmentService>>();
        _service = new ShipRouteAssignmentService(_mockLogger.Object);
    }

    [Fact]
    public void AssignShipToRoute_WithValidAssignment_ReturnsTrue()
    {
        // Arrange
        var assignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        // Act
        var result = _service.AssignShipToRoute(assignment);

        // Assert
        Assert.True(result);
        Assert.True(_service.IsShipAssigned("ship-1"));
    }

    [Fact]
    public void AssignShipToRoute_WithAlreadyAssignedShip_ReturnsFalse()
    {
        // Arrange
        var firstAssignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        var secondAssignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1", // Same ship
            Route = new ShipRoute
            {
                Origin = "station-c",
                Destination = "station-d",
                RouteType = RouteType.Supply,
                EstimatedTravelTime = 45.0f,
                FuelCost = 20.0f
            },
            CargoType = "food"
        };

        // Act
        var firstResult = _service.AssignShipToRoute(firstAssignment);
        var secondResult = _service.AssignShipToRoute(secondAssignment);

        // Assert
        Assert.True(firstResult);
        Assert.False(secondResult);
    }

    [Fact]
    public void GetShipAssignment_WithExistingShip_ReturnsAssignment()
    {
        // Arrange
        var assignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        _service.AssignShipToRoute(assignment);

        // Act
        var result = _service.GetShipAssignment("ship-1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ship-1", result.ShipId);
        Assert.Equal("agent-1", result.AgentId);
        Assert.Equal("station-a", result.Route.Origin);
        Assert.Equal("station-b", result.Route.Destination);
    }

    [Fact]
    public void GetShipAssignment_WithNonExistentShip_ReturnsNull()
    {
        // Act
        var result = _service.GetShipAssignment("nonexistent-ship");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UnassignShip_WithExistingShip_ReturnsTrue()
    {
        // Arrange
        var assignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        _service.AssignShipToRoute(assignment);

        // Act
        var result = _service.UnassignShip("ship-1");

        // Assert
        Assert.True(result);
        Assert.False(_service.IsShipAssigned("ship-1"));
    }

    [Fact]
    public void GetAgentShipAssignments_WithMultipleShips_ReturnsAllAssignments()
    {
        // Arrange
        var assignment1 = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        var assignment2 = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-2",
            Route = new ShipRoute
            {
                Origin = "station-c",
                Destination = "station-d",
                RouteType = RouteType.Supply,
                EstimatedTravelTime = 45.0f,
                FuelCost = 20.0f
            },
            CargoType = "food"
        };

        _service.AssignShipToRoute(assignment1);
        _service.AssignShipToRoute(assignment2);

        // Act
        var result = _service.GetAgentShipAssignments("agent-1");

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, a => a.ShipId == "ship-1");
        Assert.Contains(result, a => a.ShipId == "ship-2");
    }

    [Fact]
    public void UpdateShipAssignmentStatus_WithExistingShip_ReturnsTrue()
    {
        // Arrange
        var assignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        _service.AssignShipToRoute(assignment);

        // Act
        var result = _service.UpdateShipAssignmentStatus("ship-1", ShipAssignmentStatus.Paused);

        // Assert
        Assert.True(result);
        var updatedAssignment = _service.GetShipAssignment("ship-1");
        Assert.Equal(ShipAssignmentStatus.Paused, updatedAssignment!.Status);
    }

    [Fact]
    public void GetAssignmentsByRouteType_FiltersCorrectly()
    {
        // Arrange
        var miningAssignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        var supplyAssignment = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-2",
            Route = new ShipRoute
            {
                Origin = "station-c",
                Destination = "station-d",
                RouteType = RouteType.Supply,
                EstimatedTravelTime = 45.0f,
                FuelCost = 20.0f
            },
            CargoType = "food"
        };

        _service.AssignShipToRoute(miningAssignment);
        _service.AssignShipToRoute(supplyAssignment);

        // Act
        var miningAssignments = _service.GetAssignmentsByRouteType(RouteType.Mining);

        // Assert
        Assert.Single(miningAssignments);
        Assert.Equal("ship-1", miningAssignments[0].ShipId);
    }

    [Fact]
    public void ClearAgentAssignments_RemovesAllAgentAssignments()
    {
        // Arrange
        var assignment1 = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-1",
            Route = new ShipRoute
            {
                Origin = "station-a",
                Destination = "station-b",
                RouteType = RouteType.Mining,
                EstimatedTravelTime = 30.0f,
                FuelCost = 15.0f
            },
            CargoType = "minerals"
        };

        var assignment2 = new ShipRouteAssignment
        {
            AgentId = "agent-1",
            ShipId = "ship-2",
            Route = new ShipRoute
            {
                Origin = "station-c",
                Destination = "station-d",
                RouteType = RouteType.Supply,
                EstimatedTravelTime = 45.0f,
                FuelCost = 20.0f
            },
            CargoType = "food"
        };

        _service.AssignShipToRoute(assignment1);
        _service.AssignShipToRoute(assignment2);

        // Act
        var clearedCount = _service.ClearAgentAssignments("agent-1");

        // Assert
        Assert.Equal(2, clearedCount);
        Assert.Empty(_service.GetAgentShipAssignments("agent-1"));
        Assert.False(_service.IsShipAssigned("ship-1"));
        Assert.False(_service.IsShipAssigned("ship-2"));
    }
} 