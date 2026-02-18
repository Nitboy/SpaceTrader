using AgentBehaviorService.Models;
using Microsoft.Extensions.Logging;
using DataGeneratorService.Models;

namespace AgentBehaviorService.Services;

/// <summary>
/// Manager for automatically assigning ships to routes based on economic opportunities
/// </summary>
public class RouteAssignmentManager
{
    private readonly ILogger<RouteAssignmentManager> _logger;
    private readonly ShipRouteAssignmentService _assignmentService;
    private readonly Random _random = new();

    // Route templates loaded from configuration
    private readonly List<RouteTemplate> _availableRoutes = new();

    public RouteAssignmentManager(
        ILogger<RouteAssignmentManager> logger,
        ShipRouteAssignmentService assignmentService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _assignmentService = assignmentService ?? throw new ArgumentNullException(nameof(assignmentService));
        
        InitializeRouteTemplates();
    }

    /// <summary>
    /// Assign ships to routes for an agent using ship IDs and a ship lookup function
    /// </summary>
    /// <param name="agent">The agent</param>
    /// <param name="getShipFunc">Function to get ship by ID</param>
    /// <returns>Number of ships assigned</returns>
    public int AssignAgentShips(DataGeneratorService.Models.Agent agent, Func<string, DataGeneratorService.Models.Ship?> getShipFunc)
    {
        if (agent?.ShipIds == null || agent.ShipIds.Count == 0)
        {
            _logger.LogInformation($"Agent {agent?.Name} has no ships to assign");
            return 0;
        }

        int assignedCount = 0;

        foreach (var shipId in agent.ShipIds)
        {
            // Skip if ship is already assigned
            if (_assignmentService.IsShipAssigned(shipId))
            {
                _logger.LogDebug($"Ship {shipId} is already assigned");
                continue;
            }

            // Get the ship
            var ship = getShipFunc(shipId);
            if (ship == null)
            {
                _logger.LogWarning($"Ship {shipId} not found");
                continue;
            }

            // Find best route for this ship type
            var bestRoute = FindBestRouteForShip(ship, agent);
            if (bestRoute != null)
            {
                var assignment = new ShipRouteAssignment
                {
                    AgentId = agent.Id,
                    ShipId = ship.Id,
                    Route = new ShipRoute
                    {
                        Origin = bestRoute.Origin,
                        Destination = bestRoute.Destination,
                        RouteType = bestRoute.RouteType,
                        EstimatedTravelTime = bestRoute.EstimatedTravelTime,
                        FuelCost = bestRoute.FuelCost,
                        Priority = bestRoute.Priority
                    },
                    CargoType = bestRoute.CargoType
                };

                if (_assignmentService.AssignShipToRoute(assignment))
                {
                    assignedCount++;
                    _logger.LogInformation($"Assigned {ship.Name} ({ship.ShipType}) to route {bestRoute.Origin} -> {bestRoute.Destination} carrying {bestRoute.CargoType}");
                }
            }
            else
            {
                _logger.LogWarning($"No suitable route found for ship {ship.Name} ({ship.ShipType})");
            }
        }

        _logger.LogInformation($"Assigned {assignedCount} ships for agent {agent.Name}");
        return assignedCount;
    }

    /// <summary>
    /// Reassign all ships for an agent (clears existing assignments first)
    /// </summary>
    /// <param name="agent">The agent</param>
    /// <param name="getShipFunc">Function to get ship by ID</param>
    /// <returns>Number of ships assigned</returns>
    public int ReassignAgentShips(DataGeneratorService.Models.Agent agent, Func<string, DataGeneratorService.Models.Ship?> getShipFunc)
    {
        _assignmentService.ClearAgentAssignments(agent.Id);
        return AssignAgentShips(agent, getShipFunc);
    }

    /// <summary>
    /// Find the best route for a specific ship
    /// </summary>
    /// <param name="ship">The ship</param>
    /// <param name="agent">The agent owning the ship</param>
    /// <returns>Best route template or null</returns>
    private RouteTemplate? FindBestRouteForShip(DataGeneratorService.Models.Ship ship, DataGeneratorService.Models.Agent agent)
    {
        // Filter routes based on ship type
        var suitableRoutes = _availableRoutes
            .Where(route => IsShipSuitableForRoute(ship, route))
            .ToList();

        if (suitableRoutes.Count == 0)
            return null;

        // For now, use simple selection based on ship type preferences
        var bestRoute = ship.ShipType.ToLowerInvariant() switch
        {
            "hauler" => suitableRoutes.Where(r => r.RouteType == RouteType.Hauling).FirstOrDefault(),
            "miner" or "mining" or "excavator" or "prospector" => suitableRoutes.Where(r => r.RouteType == RouteType.Mining).FirstOrDefault(),
            "interceptor" or "fighter" => suitableRoutes.Where(r => r.Priority == RoutePriority.High).FirstOrDefault(),
            _ => suitableRoutes.FirstOrDefault()
        };

        // If no specialized route found, pick any suitable route
        return bestRoute ?? suitableRoutes[_random.Next(suitableRoutes.Count)];
    }

    /// <summary>
    /// Check if a ship is suitable for a route
    /// </summary>
    /// <param name="ship">The ship</param>
    /// <param name="route">The route template</param>
    /// <returns>True if ship is suitable</returns>
    private static bool IsShipSuitableForRoute(DataGeneratorService.Models.Ship ship, RouteTemplate route)
    {
        // Basic fuel check - ship should be able to complete the route
        if (ship.MaxFuel < route.FuelCost * 1.2f) // 20% safety margin
            return false;

        // Type-specific checks
        return route.RouteType switch
        {
            RouteType.Mining => ship.ShipType.ToLowerInvariant().Contains("mining") || 
                               ship.ShipType.ToLowerInvariant().Contains("hauler") ||
                               ship.ShipType.ToLowerInvariant().Contains("miner") ||
                               ship.ShipType.ToLowerInvariant().Contains("excavator") ||
                               ship.ShipType.ToLowerInvariant().Contains("prospector"),
            RouteType.Supply => ship.CargoCapacity > 50, // Minimum cargo for supply runs
            RouteType.Hauling => ship.CargoCapacity > 0,
            RouteType.Fuel => ship.ShipType.ToLowerInvariant().Contains("hauler") || 
                             ship.ShipType.ToLowerInvariant().Contains("freighter") || 
                             ship.CargoCapacity > 30,
            _ => true
        };
    }

    /// <summary>
    /// Initialize available route templates
    /// </summary>
    private void InitializeRouteTemplates()
    {
        // Mining routes - from mining sites to markets
        _availableRoutes.AddRange(new[]
        {
            new RouteTemplate
            {
                Origin = "asteroid-mining-alpha",
                Destination = "theta-manufacturing-hub",
                RouteType = RouteType.Mining,
                CargoType = "minerals",
                EstimatedTravelTime = 45.0f,
                FuelCost = 25.0f,
                Priority = RoutePriority.High
            },
            new RouteTemplate
            {
                Origin = "asteroid-mining-beta",
                Destination = "orbus-landing-fields",
                RouteType = RouteType.Mining,
                CargoType = "minerals",
                EstimatedTravelTime = 60.0f,
                FuelCost = 35.0f,
                Priority = RoutePriority.Normal
            },
            new RouteTemplate
            {
                Origin = "ice-harvesting-delta",
                Destination = "varae-central-market",
                RouteType = RouteType.Mining,
                CargoType = "water",
                EstimatedTravelTime = 30.0f,
                FuelCost = 20.0f,
                Priority = RoutePriority.High
            }
        });

        // Supply routes - from production to consumption
        _availableRoutes.AddRange(new[]
        {
            new RouteTemplate
            {
                Origin = "theta-manufacturing-hub",
                Destination = "minerva-colonial-outpost",
                RouteType = RouteType.Supply,
                CargoType = "manufactured_goods",
                EstimatedTravelTime = 90.0f,
                FuelCost = 45.0f,
                Priority = RoutePriority.Normal
            },
            new RouteTemplate
            {
                Origin = "varae-central-market",
                Destination = "asteroid-mining-alpha",
                RouteType = RouteType.Supply,
                CargoType = "food",
                EstimatedTravelTime = 50.0f,
                FuelCost = 30.0f,
                Priority = RoutePriority.Normal
            },
            new RouteTemplate
            {
                Origin = "orbus-landing-fields",
                Destination = "theta-manufacturing-hub",
                RouteType = RouteType.Supply,
                CargoType = "food",
                EstimatedTravelTime = 40.0f,
                FuelCost = 25.0f,
                Priority = RoutePriority.Normal
            }
        });

        // Fuel delivery routes
        _availableRoutes.AddRange(new[]
        {
            new RouteTemplate
            {
                Origin = "duren-station",
                Destination = "asteroid-mining-alpha",
                RouteType = RouteType.Fuel,
                CargoType = "fuel",
                EstimatedTravelTime = 35.0f,
                FuelCost = 20.0f,
                Priority = RoutePriority.High
            },
            new RouteTemplate
            {
                Origin = "duren-station",
                Destination = "minerva-colonial-outpost",
                RouteType = RouteType.Fuel,
                CargoType = "fuel",
                EstimatedTravelTime = 75.0f,
                FuelCost = 40.0f,
                Priority = RoutePriority.Normal
            }
        });

        _logger.LogInformation($"Initialized {_availableRoutes.Count} route templates");
    }

    /// <summary>
    /// Get all available route templates
    /// </summary>
    /// <returns>List of route templates</returns>
    public List<RouteTemplate> GetAvailableRoutes()
    {
        return _availableRoutes.ToList();
    }
}

/// <summary>
/// Template for creating ship routes
/// </summary>
public class RouteTemplate
{
    public required string Origin { get; set; }
    public required string Destination { get; set; }
    public RouteType RouteType { get; set; }
    public required string CargoType { get; set; }
    public float EstimatedTravelTime { get; set; }
    public float FuelCost { get; set; }
    public RoutePriority Priority { get; set; } = RoutePriority.Normal;
} 