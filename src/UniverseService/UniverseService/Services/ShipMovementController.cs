using System;
using System.Numerics;
using UniverseService.Models;
using Microsoft.Extensions.Logging;

namespace UniverseService.Services
{
    /// <summary>
    /// Controls ship movement in the simplified grid-based system
    /// </summary>
    public class ShipMovementController
    {
        private readonly ILogger<ShipMovementController> _logger;
        
        public ShipMovementController(ILogger<ShipMovementController> logger)
        {
            _logger = logger;
        }
        
        /// <summary>
        /// Process movement for all ships in a single turn tick
        /// </summary>
        public void ProcessTurnMovement(IEnumerable<Ship> ships)
        {
            foreach (var ship in ships)
            {
                ProcessShipMovement(ship);
            }
        }
        
        /// <summary>
        /// Process movement for a single ship during a turn tick
        /// </summary>
        public void ProcessShipMovement(Ship ship)
        {
            try
            {
                // Handle autopilot if enabled
                if (ship.AutoPilot)
                {
                    HandleAutopilotMovement(ship);
                }
                
                // Update ship position based on current velocity
                ship.UpdatePosition();
                
                // Log movement if ship moved
                if (!ship.GridVelocity.IsZero)
                {
                    _logger.LogDebug("Ship {ShipName} moved to ({X}, {Y}) with velocity ({VX}, {VY})", 
                        ship.Name, ship.GridPosition.X, ship.GridPosition.Y, 
                        ship.GridVelocity.X, ship.GridVelocity.Y);
                }
                
                // Check for out of fuel condition
                CheckFuelStatus(ship);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing movement for ship {ShipName}", ship.Name);
            }
        }
        
        /// <summary>
        /// Handle autopilot movement decisions
        /// </summary>
        private void HandleAutopilotMovement(Ship ship)
        {
            var targetPosition = ship.TargetGridPosition;
            var currentPosition = ship.GridPosition;
            var currentVelocity = ship.GridVelocity;
            
            // Calculate vector to target
            int deltaX = targetPosition.X - currentPosition.X;
            int deltaY = targetPosition.Y - currentPosition.Y;
            
            // If we're at the target, stop
            if (deltaX == 0 && deltaY == 0)
            {
                ship.CancelAutopilot();
                return;
            }
            
            // Determine optimal thrust based on current situation
            var thrustCommand = CalculateOptimalThrust(ship, deltaX, deltaY, currentVelocity);
            
            // Apply thrust if we have fuel
            if (thrustCommand.HasValue)
            {
                bool success = ship.ApplyThrust(thrustCommand.Value.X, thrustCommand.Value.Y);
                
                if (!success)
                {
                    _logger.LogWarning("Ship {ShipName} failed to apply thrust - insufficient fuel", ship.Name);
                    ship.Status = ShipStatus.OutOfFuel;
                }
                else
                {
                    _logger.LogDebug("Ship {ShipName} applied autopilot thrust ({TX}, {TY})", 
                        ship.Name, thrustCommand.Value.X, thrustCommand.Value.Y);
                }
            }
        }
        
        /// <summary>
        /// Calculate optimal thrust command for autopilot
        /// </summary>
        private (int X, int Y)? CalculateOptimalThrust(Ship ship, int deltaX, int deltaY, GridVelocity currentVelocity)
        {
            // Use movement plan if available
            if (ship.CurrentMovementPlan != null)
            {
                return CalculatePlannedThrust(ship, deltaX, deltaY, currentVelocity);
            }
            
            // Fallback to simple direct approach
            return CalculateDirectThrust(ship, deltaX, deltaY, currentVelocity);
        }
        
        /// <summary>
        /// Calculate thrust based on movement plan
        /// </summary>
        private (int X, int Y)? CalculatePlannedThrust(Ship ship, int deltaX, int deltaY, GridVelocity currentVelocity)
        {
            int distance = Math.Abs(deltaX) + Math.Abs(deltaY);
            
            // For short distances, use direct approach
            if (distance <= 3)
            {
                return CalculateDirectThrust(ship, deltaX, deltaY, currentVelocity);
            }
            
            // For medium distances, build momentum then coast
            if (distance <= 10)
            {
                return CalculateMomentumThrust(ship, deltaX, deltaY, currentVelocity, distance);
            }
            
            // For long distances, use full momentum strategy
            return CalculateLongDistanceThrust(ship, deltaX, deltaY, currentVelocity, distance);
        }
        
        /// <summary>
        /// Simple direct thrust toward target
        /// </summary>
        private (int X, int Y)? CalculateDirectThrust(Ship ship, int deltaX, int deltaY, GridVelocity currentVelocity)
        {
            int thrustX = 0;
            int thrustY = 0;
            
            // Direct thrust toward target, limited to ±1
            if (deltaX > 0) thrustX = 1;
            else if (deltaX < 0) thrustX = -1;
            
            if (deltaY > 0) thrustY = 1;
            else if (deltaY < 0) thrustY = -1;
            
            // Check if we can afford this thrust
            bool dualAxis = thrustX != 0 && thrustY != 0;
            if (!ship.HasFuelForManeuver(dualAxis))
            {
                // Try single axis if dual axis is too expensive
                if (dualAxis)
                {
                    if (Math.Abs(deltaX) > Math.Abs(deltaY))
                        return (thrustX, 0);
                    else
                        return (0, thrustY);
                }
                return null; // No fuel for any maneuver
            }
            
            return (thrustX, thrustY);
        }
        
        /// <summary>
        /// Thrust calculation for medium distances with momentum building
        /// </summary>
        private (int X, int Y)? CalculateMomentumThrust(Ship ship, int deltaX, int deltaY, GridVelocity currentVelocity, int distance)
        {
            // Build velocity if we're not at target velocity yet
            int targetVelX = Math.Sign(deltaX) * Math.Min(Math.Abs(deltaX), 2);
            int targetVelY = Math.Sign(deltaY) * Math.Min(Math.Abs(deltaY), 2);
            
            int thrustX = 0;
            int thrustY = 0;
            
            // Adjust velocity toward target velocity
            if (currentVelocity.X < targetVelX) thrustX = 1;
            else if (currentVelocity.X > targetVelX) thrustX = -1;
            
            if (currentVelocity.Y < targetVelY) thrustY = 1;
            else if (currentVelocity.Y > targetVelY) thrustY = -1;
            
            // If we're close to target, start decelerating
            if (distance <= 3)
            {
                if (Math.Sign(currentVelocity.X) == Math.Sign(deltaX) && Math.Abs(currentVelocity.X) > 1)
                    thrustX = -Math.Sign(currentVelocity.X);
                if (Math.Sign(currentVelocity.Y) == Math.Sign(deltaY) && Math.Abs(currentVelocity.Y) > 1)
                    thrustY = -Math.Sign(currentVelocity.Y);
            }
            
            if (thrustX == 0 && thrustY == 0)
                return null; // No thrust needed
                
            // Check fuel
            bool dualAxis = thrustX != 0 && thrustY != 0;
            if (!ship.HasFuelForManeuver(dualAxis))
            {
                if (dualAxis)
                {
                    if (Math.Abs(deltaX) > Math.Abs(deltaY))
                        return (thrustX, 0);
                    else
                        return (0, thrustY);
                }
                return null;
            }
            
            return (thrustX, thrustY);
        }
        
        /// <summary>
        /// Thrust calculation for long distances with full momentum strategy
        /// </summary>
        private (int X, int Y)? CalculateLongDistanceThrust(Ship ship, int deltaX, int deltaY, GridVelocity currentVelocity, int distance)
        {
            // Calculate stopping distance for current velocity
            int stoppingDistanceX = Math.Abs(currentVelocity.X) * (Math.Abs(currentVelocity.X) + 1) / 2;
            int stoppingDistanceY = Math.Abs(currentVelocity.Y) * (Math.Abs(currentVelocity.Y) + 1) / 2;
            
            int thrustX = 0;
            int thrustY = 0;
            
            // If we need to start decelerating
            if (Math.Abs(deltaX) <= stoppingDistanceX + 1)
            {
                if (Math.Sign(currentVelocity.X) == Math.Sign(deltaX))
                    thrustX = -Math.Sign(currentVelocity.X);
            }
            else if (Math.Abs(currentVelocity.X) < 3) // Build velocity
            {
                thrustX = Math.Sign(deltaX);
            }
            
            if (Math.Abs(deltaY) <= stoppingDistanceY + 1)
            {
                if (Math.Sign(currentVelocity.Y) == Math.Sign(deltaY))
                    thrustY = -Math.Sign(currentVelocity.Y);
            }
            else if (Math.Abs(currentVelocity.Y) < 3) // Build velocity
            {
                thrustY = Math.Sign(deltaY);
            }
            
            if (thrustX == 0 && thrustY == 0)
                return null; // Coast phase
                
            // Check fuel
            bool dualAxis = thrustX != 0 && thrustY != 0;
            if (!ship.HasFuelForManeuver(dualAxis))
            {
                if (dualAxis)
                {
                    // Prioritize the axis with larger distance
                    if (Math.Abs(deltaX) > Math.Abs(deltaY))
                        return (thrustX, 0);
                    else
                        return (0, thrustY);
                }
                return null;
            }
            
            return (thrustX, thrustY);
        }
        
        /// <summary>
        /// Check ship fuel status and update accordingly
        /// </summary>
        private void CheckFuelStatus(Ship ship)
        {
            if (ship.CurrentFuel <= 0)
            {
                ship.CancelAutopilot(); // Cancel autopilot first
                ship.Status = ShipStatus.OutOfFuel; // Then set OutOfFuel status
                _logger.LogWarning("Ship {ShipName} is out of fuel at position ({X}, {Y})", 
                    ship.Name, ship.GridPosition.X, ship.GridPosition.Y);
            }
            else if (ship.CurrentFuel < ship.GetFuelCost(false)) // Can't even make single-axis move
            {
                _logger.LogWarning("Ship {ShipName} has critically low fuel: {Fuel}", 
                    ship.Name, ship.CurrentFuel);
            }
        }
        
        /// <summary>
        /// Apply manual thrust command to a ship
        /// </summary>
        public bool ApplyManualThrust(Ship ship, int deltaX, int deltaY)
        {
            // Validate thrust values
            if (Math.Abs(deltaX) > 1 || Math.Abs(deltaY) > 1)
            {
                _logger.LogWarning("Invalid thrust command for ship {ShipName}: ({DX}, {DY}). Max thrust is ±1", 
                    ship.Name, deltaX, deltaY);
                return false;
            }
            
            bool success = ship.ApplyThrust(deltaX, deltaY);
            
            if (success)
            {
                _logger.LogDebug("Applied manual thrust to ship {ShipName}: ({DX}, {DY})", 
                    ship.Name, deltaX, deltaY);
            }
            else
            {
                _logger.LogWarning("Failed to apply manual thrust to ship {ShipName}: insufficient fuel", 
                    ship.Name);
            }
            
            return success;
        }
        
        /// <summary>
        /// Get movement options for a ship at current fuel level
        /// </summary>
        public MovementOptions GetMovementOptions(Ship ship)
        {
            var options = new MovementOptions
            {
                CanMoveSingleAxis = ship.HasFuelForManeuver(false),
                CanMoveDualAxis = ship.HasFuelForManeuver(true),
                FuelForSingleAxis = ship.GetFuelCost(false),
                FuelForDualAxis = ship.GetFuelCost(true),
                CurrentFuel = ship.CurrentFuel,
                MaxVelocity = ship.Stats.MaxVelocity
            };
            
            return options;
        }
        
        /// <summary>
        /// Calculate intercept course for one ship to reach another
        /// </summary>
        public GridCoordinate CalculateInterceptCourse(Ship pursuer, Ship target)
        {
            // Predict where target will be based on current velocity
            var targetFuturePosition = new GridCoordinate(
                target.GridPosition.X + target.GridVelocity.X * 3, // 3 turns ahead
                target.GridPosition.Y + target.GridVelocity.Y * 3
            );
            
            return targetFuturePosition;
        }
    }
    
    /// <summary>
    /// Movement options available to a ship
    /// </summary>
    public class MovementOptions
    {
        public bool CanMoveSingleAxis { get; set; }
        public bool CanMoveDualAxis { get; set; }
        public int FuelForSingleAxis { get; set; }
        public int FuelForDualAxis { get; set; }
        public float CurrentFuel { get; set; }
        public int MaxVelocity { get; set; }
    }
} 