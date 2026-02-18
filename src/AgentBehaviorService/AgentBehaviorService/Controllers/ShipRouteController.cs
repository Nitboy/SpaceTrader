using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AgentBehaviorService.Models;
using AgentBehaviorService.Services;

namespace AgentBehaviorService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipRouteController : ControllerBase
{
    private readonly ILogger<ShipRouteController> _logger;
    private readonly ShipRouteAssignmentService _assignmentService;
    private readonly RouteAssignmentManager _routeManager;

    public ShipRouteController(
        ILogger<ShipRouteController> logger,
        ShipRouteAssignmentService assignmentService,
        RouteAssignmentManager routeManager)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _assignmentService = assignmentService ?? throw new ArgumentNullException(nameof(assignmentService));
        _routeManager = routeManager ?? throw new ArgumentNullException(nameof(routeManager));
    }

    /// <summary>
    /// Get all active ship assignments
    /// </summary>
    [HttpGet("assignments")]
    public ActionResult<List<ShipRouteAssignment>> GetAllAssignments()
    {
        try
        {
            var assignments = _assignmentService.GetAllActiveAssignments();
            return Ok(assignments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving ship assignments");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get ship assignments for a specific agent
    /// </summary>
    [HttpGet("assignments/agent/{agentId}")]
    public ActionResult<List<ShipRouteAssignment>> GetAgentAssignments(string agentId)
    {
        try
        {
            var assignments = _assignmentService.GetAgentShipAssignments(agentId);
            return Ok(assignments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving agent assignments for {AgentId}", agentId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get assignment for a specific ship
    /// </summary>
    [HttpGet("assignments/ship/{shipId}")]
    public ActionResult<ShipRouteAssignment> GetShipAssignment(string shipId)
    {
        try
        {
            var assignment = _assignmentService.GetShipAssignment(shipId);
            if (assignment == null)
            {
                return NotFound($"No assignment found for ship {shipId}");
            }
            return Ok(assignment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving ship assignment for {ShipId}", shipId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Assign a ship to a route
    /// </summary>
    [HttpPost("assignments")]
    public ActionResult<ShipRouteAssignment> AssignShipToRoute([FromBody] ShipRouteAssignment assignment)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = _assignmentService.AssignShipToRoute(assignment);
            if (success)
            {
                _logger.LogInformation("Assigned ship {ShipId} to route {Origin} -> {Destination}", 
                    assignment.ShipId, assignment.Route.Origin, assignment.Route.Destination);
                return CreatedAtAction(nameof(GetShipAssignment), new { shipId = assignment.ShipId }, assignment);
            }
            else
            {
                return BadRequest("Failed to assign ship to route. Ship may already be assigned.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning ship {ShipId} to route", assignment?.ShipId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Unassign a ship from its current route
    /// </summary>
    [HttpDelete("assignments/ship/{shipId}")]
    public ActionResult UnassignShip(string shipId)
    {
        try
        {
            var success = _assignmentService.UnassignShip(shipId);
            if (success)
            {
                _logger.LogInformation("Unassigned ship {ShipId} from route", shipId);
                return NoContent();
            }
            else
            {
                return NotFound($"No assignment found for ship {shipId}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unassigning ship {ShipId}", shipId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update ship assignment status
    /// </summary>
    [HttpPatch("assignments/ship/{shipId}/status")]
    public ActionResult UpdateShipAssignmentStatus(string shipId, [FromBody] ShipAssignmentStatusUpdateRequest request)
    {
        try
        {
            var success = _assignmentService.UpdateShipAssignmentStatus(shipId, request.Status);
            if (success)
            {
                _logger.LogInformation("Updated ship {ShipId} assignment status to {Status}", shipId, request.Status);
                return NoContent();
            }
            else
            {
                return NotFound($"No assignment found for ship {shipId}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ship {ShipId} assignment status", shipId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Clear all assignments for an agent
    /// </summary>
    [HttpDelete("assignments/agent/{agentId}")]
    public ActionResult ClearAgentAssignments(string agentId)
    {
        try
        {
            var clearedCount = _assignmentService.ClearAgentAssignments(agentId);
            _logger.LogInformation("Cleared {Count} assignments for agent {AgentId}", clearedCount, agentId);
            return Ok(new { ClearedAssignments = clearedCount });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing assignments for agent {AgentId}", agentId);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get available route templates
    /// </summary>
    [HttpGet("routes/available")]
    public ActionResult<List<RouteTemplate>> GetAvailableRoutes()
    {
        try
        {
            var routes = _routeManager.GetAvailableRoutes();
            return Ok(routes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available routes");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get assignments by route type
    /// </summary>
    [HttpGet("assignments/type/{routeType}")]
    public ActionResult<List<ShipRouteAssignment>> GetAssignmentsByRouteType(RouteType routeType)
    {
        try
        {
            var assignments = _assignmentService.GetAssignmentsByRouteType(routeType);
            return Ok(assignments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving assignments by route type {RouteType}", routeType);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get assignments by cargo type
    /// </summary>
    [HttpGet("assignments/cargo/{cargoType}")]
    public ActionResult<List<ShipRouteAssignment>> GetAssignmentsByCargoType(string cargoType)
    {
        try
        {
            var assignments = _assignmentService.GetAssignmentsByCargoType(cargoType);
            return Ok(assignments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving assignments by cargo type {CargoType}", cargoType);
            return StatusCode(500, "Internal server error");
        }
    }
}

/// <summary>
/// Request model for updating ship assignment status
/// </summary>
public class ShipAssignmentStatusUpdateRequest
{
    public ShipAssignmentStatus Status { get; set; }
} 