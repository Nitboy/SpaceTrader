using System;
using System.Numerics;
using System.Text.Json.Serialization;
using UniverseService.Services;

namespace UniverseService.Models
{
    /// <summary>
    /// Represents a ship in the simplified grid-based movement system
    /// </summary>
    public class Ship : Asset
    {
        public string ShipTypeId { get; set; } = string.Empty;
        
        public string OwnerId { get; set; } = string.Empty;
        
        public string OwnerName { get; set; } = string.Empty;
        
        public string OwnerFaction { get; set; } = string.Empty;
        
        public ShipStats Stats { get; set; } = new ShipStats();
        
        public ShipStatus Status { get; set; } = ShipStatus.Idle;
        
        public string CurrentDestination { get; set; } = string.Empty;
        
        // Grid-based movement properties (override base class)
        public new GridCoordinate GridPosition { get; set; } = new GridCoordinate();
        
        public new GridVelocity GridVelocity { get; set; } = new GridVelocity();
        
        public GridCoordinate TargetGridPosition { get; set; } = new GridCoordinate();
        
        // Fuel management
        public float CurrentFuel { get; set; }
        
        public float MaxFuel { get; set; }
        
        public new ShipType Type { get; set; } = ShipType.Freighter;
        
        // Legacy property for compatibility with existing code
        public string ShipTypeName { get; set; } = "freighter";
        
        // Missing property for rotation angle
        public float RotationAngle { get; set; }
        
        // Fuel economy mode for efficient travel (kept for compatibility)
        public bool FuelEconomyMode { get; set; } = false;
        
        // Target position for Vector2-based movement (for legacy compatibility)
        public Vector2 TargetPosition { get; set; } = Vector2.Zero;
        
        // Properties expected by Program.cs
        public string Owner => OwnerName; 
        public string Faction => OwnerFaction;
        public float FuelLevel => CurrentFuel;

        public float FuelEfficiency => Stats.MaxVelocity > 0 ? 1.0f / 2.0f : 1.0f; // Simplified to avoid circular dependency
        
        // Ship condition
        public float CurrentHull { get; set; }
        
        public float CurrentShields { get; set; }
        
        public int CurrentCargo { get; set; }
        
        // Movement planning
        public bool AutoPilot { get; set; }
        
        public MovementPlan? CurrentMovementPlan { get; set; }
        
        public int TurnsToDestination { get; set; }
        
        /// <summary>
        /// Calculate fuel cost for a movement maneuver based on ship type using configuration
        /// </summary>
        public int GetFuelCost(bool dualAxis)
        {
            var fuelCost = FuelConfigurationService.Instance.GetFuelCost(Type);
            return dualAxis ? fuelCost.DualAxis : fuelCost.SingleAxis;
        }
        
        /// <summary>
        /// Check if ship has enough fuel for a maneuver
        /// </summary>
        public bool HasFuelForManeuver(bool dualAxis)
        {
            return CurrentFuel >= GetFuelCost(dualAxis);
        }
        
        /// <summary>
        /// Consume fuel for a movement maneuver
        /// </summary>
        public bool ConsumeFuel(bool dualAxis)
        {
            int cost = GetFuelCost(dualAxis);
            if (CurrentFuel >= cost)
            {
                CurrentFuel -= cost;
                return true;
            }
            return false;
        }
        
        /// <summary>
        /// Set a grid destination and enable autopilot
        /// </summary>
        public void SetDestination(GridCoordinate destination)
        {
            TargetGridPosition = destination;
            AutoPilot = true;
            Status = ShipStatus.Traveling;
            CurrentMovementPlan = MovementPlan.CreateOptimalPlan(GridPosition, destination, Type);
            TurnsToDestination = CurrentMovementPlan.EstimatedTurns;
        }

        /// <summary>
        /// Set a Vector2 destination (for compatibility with legacy tests)
        /// </summary>
        public void SetDestination(System.Numerics.Vector2 destination)
        {
            var gridDestination = new GridCoordinate((int)destination.X, (int)destination.Y);
            SetDestination(gridDestination);
        }
        
        /// <summary>
        /// Cancel current autopilot and movement plan
        /// </summary>
        public void CancelAutopilot()
        {
            AutoPilot = false;
            Status = ShipStatus.Idle;
            CurrentMovementPlan = null;
            TurnsToDestination = 0;
        }
        
        /// <summary>
        /// Apply a manual thrust command
        /// </summary>
        public bool ApplyThrust(int deltaX, int deltaY)
        {
            bool dualAxis = deltaX != 0 && deltaY != 0;
            
            if (!HasFuelForManeuver(dualAxis))
                return false;
                
            if (!ConsumeFuel(dualAxis))
                return false;
                
            GridVelocity = new GridVelocity(GridVelocity.X + deltaX, GridVelocity.Y + deltaY);
            
            AutoPilot = false;
            return true;
        }
        
        /// <summary>
        /// Update ship position based on current velocity (turn tick)
        /// </summary>
        public void UpdatePosition()
        {
            GridPosition = new GridCoordinate(GridPosition.X + GridVelocity.X, GridPosition.Y + GridVelocity.Y);
            
            // Check if we've reached our destination
            if (AutoPilot && GridPosition.Equals(TargetGridPosition))
            {
                GridVelocity = new GridVelocity(); // Stop
                Status = ShipStatus.Idle;
                AutoPilot = false;
                CurrentMovementPlan = null;
                TurnsToDestination = 0;
            }
            else if (TurnsToDestination > 0)
            {
                TurnsToDestination--;
            }
        }
        
        /// <summary>
        /// Get current distance to target
        /// </summary>
        public int GetDistanceToTarget()
        {
            if (TargetGridPosition.IsEmpty())
                return 0;
                
            return GridPosition.DistanceTo(TargetGridPosition);
        }
        
        /// <summary>
        /// Estimate fuel required for journey to destination
        /// </summary>
        public int EstimateFuelRequired(GridCoordinate destination)
        {
            var plan = MovementPlan.CreateOptimalPlan(GridPosition, destination, Type);
            return plan.EstimatedFuelCost;
        }
        
        /// <summary>
        /// Estimate fuel required for journey between two coordinates
        /// </summary>
        public int EstimateFuelRequired(GridCoordinate from, GridCoordinate to)
        {
            var plan = MovementPlan.CreateOptimalPlan(from, to, Type);
            return plan.EstimatedFuelCost;
        }
        
        /// <summary>
        /// Estimate journey time to destination
        /// </summary>
        public int EstimateJourneyTime(GridCoordinate destination)
        {
            var plan = MovementPlan.CreateOptimalPlan(GridPosition, destination, Type);
            return plan.EstimatedTurns;
        }
        
        /// <summary>
        /// Estimate journey time between two coordinates
        /// </summary>
        public int EstimateJourneyTime(GridCoordinate from, GridCoordinate to)
        {
            var plan = MovementPlan.CreateOptimalPlan(from, to, Type);
            return plan.EstimatedTurns;
        }
        

        
        /// <summary>
        /// Toggle fuel economy mode for the ship
        /// </summary>
        public void ToggleFuelEconomyMode()
        {
            FuelEconomyMode = !FuelEconomyMode;
        }
    }

    /// <summary>
    /// Grid coordinate for simplified movement system
    /// </summary>
    public record GridCoordinate(int X = 0, int Y = 0)
    {
        public bool IsEmpty() => X == 0 && Y == 0;
        
        public int DistanceTo(GridCoordinate other)
        {
            return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        }
        
        public GridCoordinate Add(GridVelocity velocity)
        {
            return new GridCoordinate(X + velocity.X, Y + velocity.Y);
        }
    }

    /// <summary>
    /// Grid velocity for vector rally movement
    /// </summary>
    public record GridVelocity(int X = 0, int Y = 0)
    {
        public int Magnitude => Math.Abs(X) + Math.Abs(Y);
        
        public bool IsZero => X == 0 && Y == 0;
    }

    /// <summary>
    /// Movement plan for fuel-efficient travel
    /// </summary>
    public class MovementPlan
    {
        public GridCoordinate StartPosition { get; set; } = new();
        public GridCoordinate EndPosition { get; set; } = new();
        public List<MovementStep> Steps { get; set; } = new();
        public int EstimatedTurns { get; set; }
        public int EstimatedFuelCost { get; set; }
        public ShipType ShipType { get; set; }
        
        public static MovementPlan CreateOptimalPlan(GridCoordinate start, GridCoordinate end, ShipType shipType)
        {
            var plan = new MovementPlan
            {
                StartPosition = start,
                EndPosition = end,
                ShipType = shipType
            };
            
            // Calculate optimal route using efficient movement strategy
            int deltaX = Math.Abs(end.X - start.X);
            int deltaY = Math.Abs(end.Y - start.Y);
            int distance = deltaX + deltaY;
            
            // Get fuel costs from configuration
            var fuelCost = FuelConfigurationService.Instance.GetFuelCost(shipType);
            int singleAxisCost = fuelCost.SingleAxis;
            int dualAxisCost = fuelCost.DualAxis;
            
            int estimatedFuelCost;
            int estimatedTurns;
            
            if (distance <= 2)
            {
                // Very short distance: Use most efficient direct movement
                if (deltaX > 0 && deltaY > 0)
                {
                    // Diagonal movement - use single dual-axis move if efficient
                    int dualAxisOption = dualAxisCost + (distance - Math.Min(deltaX, deltaY)) * singleAxisCost;
                    int singleAxisOption = distance * singleAxisCost;
                    
                    if (dualAxisOption <= singleAxisOption)
                    {
                        estimatedFuelCost = dualAxisOption;
                        estimatedTurns = Math.Max(deltaX, deltaY);
                    }
                    else
                    {
                        estimatedFuelCost = singleAxisOption;
                        estimatedTurns = distance;
                    }
                }
                else
                {
                    // Pure single-axis movement
                    estimatedFuelCost = distance * singleAxisCost;
                    estimatedTurns = distance;
                }
            }
            else if (distance <= 10)
            {
                // Medium distance: Mix of diagonal and single-axis with minimal momentum
                int diagonalMoves = Math.Min(deltaX, deltaY);
                int remainingMoves = Math.Max(deltaX, deltaY) - diagonalMoves;
                estimatedFuelCost = (diagonalMoves * dualAxisCost) + (remainingMoves * singleAxisCost);
                estimatedTurns = diagonalMoves + remainingMoves;
                
                // Slight efficiency gain for medium distances
                estimatedFuelCost = (int)(estimatedFuelCost * 0.8f);
            }
            else
            {
                // Long distance: Momentum-based strategy with coasting
                // Build momentum, coast, then decelerate
                int accelerationTurns = Math.Min(5, distance / 4);
                int coastingDistance = distance - (accelerationTurns * 2); // Accel + decel
                
                // Fuel for acceleration/deceleration phases
                int momentumFuel = accelerationTurns * dualAxisCost * 2; // Accel + decel
                
                // Fuel for coasting (much more efficient)
                int coastingFuel = (int)(coastingDistance * singleAxisCost * 0.3f); // 30% efficiency due to momentum
                
                estimatedFuelCost = momentumFuel + coastingFuel;
                estimatedTurns = distance - accelerationTurns; // Saved turns due to momentum
            }
            
            // Ensure minimum values
            estimatedFuelCost = Math.Max(1, estimatedFuelCost);
            estimatedTurns = Math.Max(1, estimatedTurns);
            
            plan.EstimatedTurns = estimatedTurns;
            plan.EstimatedFuelCost = estimatedFuelCost;
            
            return plan;
        }
    }

    /// <summary>
    /// Individual movement step in a plan
    /// </summary>
    public record MovementStep(int DeltaX, int DeltaY, int FuelCost, string Description);

    public class ShipStats
    {
        public int Hull { get; set; }
        public int Shields { get; set; }
        public int CargoCapacity { get; set; }
        public int FuelCapacity { get; set; }
        public int CrewCapacity { get; set; }
        public int PassengerCapacity { get; set; }
        public int SensorRange { get; set; }
        public int JumpRange { get; set; }
        public int WeaponHardpoints { get; set; }
        public int UtilitySlots { get; set; }
        public int MiningYield { get; set; }
        
        // Legacy properties for compatibility  
        public int MaxSpeed { get; set; }
        public int Acceleration { get; set; }
        public int Maneuverability { get; set; }
        public int FuelEfficiency { get; set; }
        
        // Grid movement specific stats
        public int MaxVelocity { get; set; } = 5; // Maximum velocity in grid units
        public int OptimalRange { get; set; } = 20; // Optimal operational range
    }

    public enum ShipType
    {
        Fighter,     // 1-2 fuel
        Freighter,   // 2-3 fuel  
        Hauler,      // 3-4 fuel
        Miner,       // 2-3 fuel
        Heavy,       // 4-6 fuel
        Interceptor, // 1-2 fuel
        Gunship,     // 2-3 fuel
        Destroyer,   // 4-6 fuel
        Explorer,    // 2-3 fuel
        Transport    // 2-3 fuel
    }

    public enum ShipStatus
    {
        Idle,
        Traveling,
        Mining,
        Trading,
        Docked,
        Combat,
        OutOfFuel,
        Disabled,
        Destroyed
    }


} 