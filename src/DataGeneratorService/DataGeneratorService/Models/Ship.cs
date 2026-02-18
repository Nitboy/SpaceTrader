using System;
using Newtonsoft.Json;

namespace DataGeneratorService.Models
{
    /// <summary>
    /// Ship model for the simplified grid-based movement system
    /// </summary>
    public class Ship
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("agent_id")]
        public string AgentId { get; set; }

        [JsonProperty("grid_position")]
        public GridCoordinate GridPosition { get; set; }

        [JsonProperty("grid_velocity")]
        public GridVelocity GridVelocity { get; set; } = new GridVelocity();

        [JsonProperty("ship_type")]
        public string ShipType { get; set; }

        [JsonProperty("ship_type_enum")]
        public ShipTypeEnum Type { get; set; }

        [JsonProperty("fuel")]
        public float Fuel { get; set; }

        [JsonProperty("max_fuel")]
        public float MaxFuel { get; set; }

        [JsonProperty("cargo_capacity")]
        public float CargoCapacity { get; set; }

        [JsonProperty("current_cargo")]
        public float CurrentCargo { get; set; }

        [JsonProperty("status")]
        public ShipStatus Status { get; set; }

        [JsonProperty("destination")]
        public string DestinationId { get; set; }

        [JsonProperty("image_key")]
        public string ImageKey { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        public Ship()
        {
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            AgentId = string.Empty;
            ShipType = string.Empty;
            DestinationId = string.Empty;
            ImageKey = string.Empty;
            Description = string.Empty;
            GridPosition = new GridCoordinate();
            GridVelocity = new GridVelocity();
            Status = ShipStatus.Idle;
        }

        public Ship(string name, string agentId, string shipType, int x, int y)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            AgentId = agentId;
            ShipType = shipType;
            GridPosition = new GridCoordinate(x, y);
            GridVelocity = new GridVelocity();
            Status = ShipStatus.Idle;
            Description = $"{shipType} ship owned by agent {agentId}";
            DestinationId = string.Empty;
            ImageKey = string.Empty;

            SetShipCharacteristics();
        }

        private void SetShipCharacteristics()
        {
            // Set ship properties based on type
            switch (ShipType.ToLower())
            {
                case "hauler":
                    Type = ShipTypeEnum.Hauler;
                    MaxFuel = 800;
                    CargoCapacity = 50;
                    ImageKey = "hauler";
                    break;
                case "interceptor":
                case "fighter":
                    Type = ShipTypeEnum.Fighter;
                    MaxFuel = 400;
                    CargoCapacity = 5;
                    ImageKey = "interceptor";
                    break;
                case "explorer":
                    Type = ShipTypeEnum.Explorer;
                    MaxFuel = 700;
                    CargoCapacity = 10;
                    ImageKey = "explorer";
                    break;
                case "miner":
                case "excavator":
                case "prospector":
                    Type = ShipTypeEnum.Miner;
                    MaxFuel = 500;
                    CargoCapacity = 20;
                    ImageKey = "miner";
                    break;
                case "freighter":
                case "courier":
                    Type = ShipTypeEnum.Freighter;
                    MaxFuel = 600;
                    CargoCapacity = 25;
                    ImageKey = "freighter";
                    break;
                case "gunship":
                case "destroyer":
                    Type = ShipTypeEnum.Heavy;
                    MaxFuel = 1000;
                    CargoCapacity = 15;
                    ImageKey = "heavy";
                    break;
                default:
                    Type = ShipTypeEnum.Freighter;
                    MaxFuel = 600;
                    CargoCapacity = 25;
                    ImageKey = "default_ship";
                    break;
            }
            
            Fuel = MaxFuel;
            CurrentCargo = 0;
        }

        /// <summary>
        /// Calculate fuel cost for a movement maneuver based on ship type
        /// </summary>
        public int GetFuelCost(bool dualAxis)
        {
            return Type switch
            {
                ShipTypeEnum.Fighter => dualAxis ? 2 : 1,
                ShipTypeEnum.Freighter => dualAxis ? 3 : 2,
                ShipTypeEnum.Hauler => dualAxis ? 4 : 3,
                ShipTypeEnum.Miner => dualAxis ? 3 : 2,
                ShipTypeEnum.Heavy => dualAxis ? 6 : 4,
                ShipTypeEnum.Explorer => dualAxis ? 3 : 2,
                _ => dualAxis ? 3 : 2
            };
        }

        /// <summary>
        /// Check if ship has enough fuel for a maneuver
        /// </summary>
        public bool HasFuelForManeuver(bool dualAxis)
        {
            return Fuel >= GetFuelCost(dualAxis);
        }

        /// <summary>
        /// Consume fuel for a movement maneuver
        /// </summary>
        public bool ConsumeFuel(bool dualAxis)
        {
            int cost = GetFuelCost(dualAxis);
            if (Fuel >= cost)
            {
                Fuel -= cost;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Apply thrust in grid-based system
        /// </summary>
        public bool ApplyThrust(int deltaX, int deltaY)
        {
            bool dualAxis = deltaX != 0 && deltaY != 0;
            
            if (!HasFuelForManeuver(dualAxis))
                return false;
                
            if (!ConsumeFuel(dualAxis))
                return false;
                
            GridVelocity = new GridVelocity(
                GridVelocity.X + deltaX,
                GridVelocity.Y + deltaY
            );
            
            return true;
        }

        /// <summary>
        /// Update ship position based on current velocity (called each turn tick)
        /// </summary>
        public void UpdatePosition()
        {
            GridPosition = new GridCoordinate(
                GridPosition.X + GridVelocity.X,
                GridPosition.Y + GridVelocity.Y
            );
            
            // Check fuel status
            if (Fuel <= 0)
            {
                Status = ShipStatus.OutOfFuel;
                GridVelocity = new GridVelocity(); // Stop
            }
        }

        /// <summary>
        /// Simple AI movement towards a target position using grid coordinates
        /// </summary>
        public void MoveTowards(GridCoordinate target)
        {
            int deltaX = target.X - GridPosition.X;
            int deltaY = target.Y - GridPosition.Y;
            
            // If at destination, stop
            if (deltaX == 0 && deltaY == 0)
            {
                GridVelocity = new GridVelocity();
                Status = ShipStatus.Idle;
                return;
            }
            
            // Calculate distance to target
            int distance = Math.Abs(deltaX) + Math.Abs(deltaY);
            
            // Determine if we need to brake (velocity would overshoot target)
            bool needsBrakingX = false;
            bool needsBrakingY = false;
            
            if (GridVelocity.X != 0)
            {
                int futurePosX = GridPosition.X + GridVelocity.X;
                int futureDeltaX = target.X - futurePosX;
                needsBrakingX = (Math.Sign(deltaX) != Math.Sign(futureDeltaX)) && (futurePosX != target.X);
            }
            
            if (GridVelocity.Y != 0)
            {
                int futurePosY = GridPosition.Y + GridVelocity.Y;
                int futureDeltaY = target.Y - futurePosY;
                needsBrakingY = (Math.Sign(deltaY) != Math.Sign(futureDeltaY)) && (futurePosY != target.Y);
            }
            
            // Calculate desired thrust
            int desiredThrustX = 0;
            int desiredThrustY = 0;
            
            if (needsBrakingX)
            {
                desiredThrustX = -Math.Sign(GridVelocity.X);
            }
            else if (deltaX != 0)
            {
                desiredThrustX = Math.Sign(deltaX);
            }
            
            if (needsBrakingY)
            {
                desiredThrustY = -Math.Sign(GridVelocity.Y);
            }
            else if (deltaY != 0)
            {
                desiredThrustY = Math.Sign(deltaY);
            }
            
            // Determine if dual axis movement is needed
            bool dualAxis = desiredThrustX != 0 && desiredThrustY != 0;
            
            // Conservative fuel management - single axis when close or low fuel
            if (distance <= 3 || Fuel < GetFuelCost(true) * 5)
            {
                if (dualAxis)
                {
                    // Prioritize the axis with larger distance
                    if (Math.Abs(deltaX) >= Math.Abs(deltaY))
                        desiredThrustY = 0;
                    else
                        desiredThrustX = 0;
                    dualAxis = false;
                }
            }
            
            // Check if we can afford the movement
            if (!HasFuelForManeuver(dualAxis))
            {
                // If we can't afford dual axis, try single axis
                if (dualAxis)
                {
                    if (Math.Abs(deltaX) >= Math.Abs(deltaY) && HasFuelForManeuver(false))
                        ApplyThrust(desiredThrustX, 0);
                    else if (HasFuelForManeuver(false))
                        ApplyThrust(0, desiredThrustY);
                }
                return;
            }
            
            // Apply the calculated thrust
            if (desiredThrustX != 0 || desiredThrustY != 0)
            {
                ApplyThrust(desiredThrustX, desiredThrustY);
                Status = ShipStatus.Moving;
            }
        }

        /// <summary>
        /// Convert grid coordinate to Vector2D for backwards compatibility
        /// </summary>
        public Vector2D GetPositionVector2D()
        {
            return new Vector2D(GridPosition.X, GridPosition.Y);
        }

        /// <summary>
        /// Refuel the ship
        /// </summary>
        public void Refuel(float amount)
        {
            Fuel = Math.Min(MaxFuel, Fuel + amount);
            if (Status == ShipStatus.OutOfFuel && Fuel > 0)
            {
                Status = ShipStatus.Idle;
            }
        }

        /// <summary>
        /// Load cargo onto the ship
        /// </summary>
        public bool LoadCargo(float amount)
        {
            if (CurrentCargo + amount <= CargoCapacity)
            {
                CurrentCargo += amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Unload cargo from the ship
        /// </summary>
        public float UnloadCargo(float amount)
        {
            float unloadAmount = Math.Min(amount, CurrentCargo);
            CurrentCargo -= unloadAmount;
            return unloadAmount;
        }
    }

    /// <summary>
    /// Grid coordinate for simplified movement system
    /// </summary>
    public class GridCoordinate
    {
        [JsonProperty("x")]
        public int X { get; set; }
        
        [JsonProperty("y")]
        public int Y { get; set; }

        public GridCoordinate()
        {
            X = 0;
            Y = 0;
        }

        public GridCoordinate(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool IsEmpty() => X == 0 && Y == 0;
        
        public int DistanceTo(GridCoordinate other)
        {
            return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        }

        public override bool Equals(object? obj)
        {
            if (obj is GridCoordinate other)
            {
                return X == other.X && Y == other.Y;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    /// <summary>
    /// Grid velocity for vector rally movement
    /// </summary>
    public class GridVelocity
    {
        [JsonProperty("x")]
        public int X { get; set; }
        
        [JsonProperty("y")]
        public int Y { get; set; }

        public GridVelocity()
        {
            X = 0;
            Y = 0;
        }

        public GridVelocity(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int Magnitude => Math.Abs(X) + Math.Abs(Y);
        
        public bool IsZero => X == 0 && Y == 0;

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    /// <summary>
    /// Ship types for fuel cost calculation
    /// </summary>
    public enum ShipTypeEnum
    {
        Fighter,
        Freighter,
        Hauler,
        Miner,
        Heavy,
        Explorer
    }

    public enum ShipStatus
    {
        Idle,
        Moving,
        Docked,
        Mining,
        Trading,
        OutOfFuel,
        Disabled
    }
} 