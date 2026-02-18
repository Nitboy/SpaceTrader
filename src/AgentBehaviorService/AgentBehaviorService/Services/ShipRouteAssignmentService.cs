using AgentBehaviorService.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace AgentBehaviorService.Services;

/// <summary>
/// Service for managing ship route assignments
/// </summary>
public class ShipRouteAssignmentService
{
    private readonly ILogger<ShipRouteAssignmentService> _logger;
    private readonly ConcurrentDictionary<string, ShipRouteAssignment> _shipAssignments = new();
    private readonly ConcurrentDictionary<string, List<string>> _agentShipMap = new();

    public ShipRouteAssignmentService(ILogger<ShipRouteAssignmentService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Assign a ship to a route
    /// </summary>
    /// <param name="assignment">The ship route assignment</param>
    /// <returns>True if assignment was successful</returns>
    public bool AssignShipToRoute(ShipRouteAssignment assignment)
    {
        if (assignment == null)
            throw new ArgumentNullException(nameof(assignment));

        // Check if ship is already assigned
        if (IsShipAssigned(assignment.ShipId))
        {
            _logger.LogWarning($"Ship {assignment.ShipId} is already assigned to a route");
            return false;
        }

        // Add assignment
        _shipAssignments[assignment.ShipId] = assignment;

        // Update agent ship mapping
        if (!_agentShipMap.ContainsKey(assignment.AgentId))
        {
            _agentShipMap[assignment.AgentId] = new List<string>();
        }
        _agentShipMap[assignment.AgentId].Add(assignment.ShipId);

        _logger.LogInformation($"Assigned ship {assignment.ShipId} to route {assignment.Route.Origin} -> {assignment.Route.Destination} for agent {assignment.AgentId}");
        return true;
    }

    /// <summary>
    /// Remove a ship assignment
    /// </summary>
    /// <param name="shipId">Ship ID to unassign</param>
    /// <returns>True if ship was unassigned</returns>
    public bool UnassignShip(string shipId)
    {
        if (string.IsNullOrEmpty(shipId))
            return false;

        if (_shipAssignments.TryRemove(shipId, out var assignment))
        {
            // Update agent ship mapping
            if (_agentShipMap.TryGetValue(assignment.AgentId, out var shipList))
            {
                shipList.Remove(shipId);
                if (shipList.Count == 0)
                {
                    _agentShipMap.TryRemove(assignment.AgentId, out _);
                }
            }

            _logger.LogInformation($"Unassigned ship {shipId} from route");
            return true;
        }

        return false;
    }

    /// <summary>
    /// Get ship assignment by ship ID
    /// </summary>
    /// <param name="shipId">Ship ID</param>
    /// <returns>Ship assignment or null if not found</returns>
    public ShipRouteAssignment? GetShipAssignment(string shipId)
    {
        return _shipAssignments.TryGetValue(shipId, out var assignment) ? assignment : null;
    }

    /// <summary>
    /// Get all ship assignments for an agent
    /// </summary>
    /// <param name="agentId">Agent ID</param>
    /// <returns>List of ship assignments</returns>
    public List<ShipRouteAssignment> GetAgentShipAssignments(string agentId)
    {
        if (!_agentShipMap.TryGetValue(agentId, out var shipIds))
            return new List<ShipRouteAssignment>();

        return shipIds
            .Select(shipId => _shipAssignments.TryGetValue(shipId, out var assignment) ? assignment : null)
            .Where(assignment => assignment != null)
            .Cast<ShipRouteAssignment>()
            .ToList();
    }

    /// <summary>
    /// Get all active ship assignments
    /// </summary>
    /// <returns>List of all active assignments</returns>
    public List<ShipRouteAssignment> GetAllActiveAssignments()
    {
        return _shipAssignments.Values
            .Where(assignment => assignment.Status == ShipAssignmentStatus.Active)
            .ToList();
    }

    /// <summary>
    /// Check if a ship is already assigned
    /// </summary>
    /// <param name="shipId">Ship ID</param>
    /// <returns>True if ship is assigned</returns>
    public bool IsShipAssigned(string shipId)
    {
        return _shipAssignments.ContainsKey(shipId);
    }

    /// <summary>
    /// Update ship assignment status
    /// </summary>
    /// <param name="shipId">Ship ID</param>
    /// <param name="status">New status</param>
    /// <returns>True if status was updated</returns>
    public bool UpdateShipAssignmentStatus(string shipId, ShipAssignmentStatus status)
    {
        if (_shipAssignments.TryGetValue(shipId, out var assignment))
        {
            assignment.Status = status;
            assignment.LastUpdated = DateTime.UtcNow;
            _logger.LogInformation($"Updated ship {shipId} assignment status to {status}");
            return true;
        }

        return false;
    }

    /// <summary>
    /// Get assignments by route type
    /// </summary>
    /// <param name="routeType">Route type to filter by</param>
    /// <returns>List of assignments matching the route type</returns>
    public List<ShipRouteAssignment> GetAssignmentsByRouteType(RouteType routeType)
    {
        return _shipAssignments.Values
            .Where(assignment => assignment.Route.RouteType == routeType && assignment.Status == ShipAssignmentStatus.Active)
            .ToList();
    }

    /// <summary>
    /// Get assignments by cargo type
    /// </summary>
    /// <param name="cargoType">Cargo type to filter by</param>
    /// <returns>List of assignments matching the cargo type</returns>
    public List<ShipRouteAssignment> GetAssignmentsByCargoType(string cargoType)
    {
        return _shipAssignments.Values
            .Where(assignment => assignment.CargoType.Equals(cargoType, StringComparison.OrdinalIgnoreCase) 
                              && assignment.Status == ShipAssignmentStatus.Active)
            .ToList();
    }

    /// <summary>
    /// Clear all assignments for an agent
    /// </summary>
    /// <param name="agentId">Agent ID</param>
    /// <returns>Number of assignments cleared</returns>
    public int ClearAgentAssignments(string agentId)
    {
        var assignments = GetAgentShipAssignments(agentId);
        int cleared = 0;

        foreach (var assignment in assignments)
        {
            if (UnassignShip(assignment.ShipId))
            {
                cleared++;
            }
        }

        _logger.LogInformation($"Cleared {cleared} ship assignments for agent {agentId}");
        return cleared;
    }
} 