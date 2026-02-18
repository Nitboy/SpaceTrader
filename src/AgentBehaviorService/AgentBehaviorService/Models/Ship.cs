using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SpaceTrader.Common;

namespace AgentBehaviorService.Models
{
    public class Ship
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("agent_id")]
        public string AgentId { get; set; }

        [JsonProperty("position")]
        public Vector2D Position { get; set; }
        
        [JsonProperty("gridPosition")]
        public GridCoordinate GridPosition { get; set; }

        [JsonProperty("velocity")]
        public Vector2D Velocity { get; set; }

        [JsonProperty("rotation")]
        public float Rotation { get; set; } // In radians

        [JsonProperty("ship_type")]
        public string ShipType { get; set; }
        
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("max_speed")]
        public float MaxSpeed { get; set; }

        [JsonProperty("acceleration")]
        public float Acceleration { get; set; }

        [JsonProperty("fuel")]
        public float Fuel { get; set; }
        
        [JsonProperty("currentFuel")]
        public float CurrentFuel { get; set; }

        [JsonProperty("max_fuel")]
        public float MaxFuel { get; set; }

        [JsonProperty("cargo_capacity")]
        public float CargoCapacity { get; set; }

        [JsonProperty("current_cargo")]
        public float CurrentCargo { get; set; }

        [JsonProperty("status")]
        public ShipStatus Status { get; set; }

        [JsonProperty("destination_id")]
        public string DestinationId { get; set; }

        [JsonProperty("image_key")]
        public string ImageKey { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        // Additional behavior-related properties
        [JsonProperty("health")]
        public float Health { get; set; }

        [JsonProperty("max_health")]
        public float MaxHealth { get; set; }

        [JsonProperty("shield")]
        public float Shield { get; set; }

        [JsonProperty("max_shield")]
        public float MaxShield { get; set; }

        [JsonProperty("attack_power")]
        public float AttackPower { get; set; }

        [JsonProperty("defense_power")]
        public float DefensePower { get; set; }

        [JsonProperty("mining_power")]
        public float MiningPower { get; set; }

        [JsonProperty("scanning_range")]
        public float ScanningRange { get; set; }

        [JsonProperty("cargo")]
        public ShipCargo Cargo { get; set; }

        [JsonProperty("last_docked_at")]
        public string LastDockedAt { get; set; }

        [JsonProperty("target_ship_id")]
        public string TargetShipId { get; set; }

        [JsonProperty("cooldown_remaining")]
        public int CooldownRemaining { get; set; }

        public Ship()
        {
            Id = Guid.NewGuid().ToString();
            Position = new Vector2D();
            GridPosition = new GridCoordinate();
            Velocity = new Vector2D();
            Status = ShipStatus.Idle;
            Cargo = new ShipCargo();
            Health = 100;
            Shield = 0;
            CooldownRemaining = 0;
            ShipType = string.Empty;
            Type = string.Empty;
            Name = string.Empty;
            AgentId = string.Empty;
            DestinationId = string.Empty;
            ImageKey = string.Empty;
            Description = string.Empty;
            LastDockedAt = string.Empty;
            TargetShipId = string.Empty;
            CurrentFuel = Fuel;
        }

        public void UpdatePosition(float deltaTime)
        {
            if (Status == ShipStatus.Moving || Status == ShipStatus.Accelerating || Status == ShipStatus.Decelerating)
            {
                Position.X += Velocity.X * deltaTime;
                Position.Y += Velocity.Y * deltaTime;

                // Consume fuel based on velocity
                float speed = Velocity.Length();
                Fuel -= speed * 0.1f * deltaTime;
                
                if (Fuel <= 0)
                {
                    Fuel = 0;
                    Status = ShipStatus.OutOfFuel;
                    Velocity = new Vector2D(0, 0);
                }
            }

            // Reduce cooldown if any
            if (CooldownRemaining > 0)
            {
                CooldownRemaining = Math.Max(0, CooldownRemaining - 1);
            }
        }

        public void MoveTowards(Vector2D target, float deltaTime)
        {
            float dx = target.X - Position.X;
            float dy = target.Y - Position.Y;
            float distanceToTarget = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distanceToTarget < 0.5f)
            {
                // Arrived at destination
                Velocity = new Vector2D(0, 0);
                Status = ShipStatus.Idle;
                return;
            }

            // Calculate direction
            Vector2D direction = new Vector2D(dx / distanceToTarget, dy / distanceToTarget);
            
            // Calculate desired velocity
            float targetSpeed = Math.Min(MaxSpeed, distanceToTarget);
            Vector2D targetVelocity = new Vector2D(
                direction.X * targetSpeed,
                direction.Y * targetSpeed
            );

            // Accelerate towards target velocity
            Velocity.X += (targetVelocity.X - Velocity.X) * Acceleration * deltaTime;
            Velocity.Y += (targetVelocity.Y - Velocity.Y) * Acceleration * deltaTime;

            // Update rotation to face movement direction
            if (Velocity.Length() > 0.1f)
            {
                Rotation = (float)Math.Atan2(Velocity.Y, Velocity.X);
            }

            // Update status
            float currentSpeed = Velocity.Length();
            if (currentSpeed < 0.1f)
                Status = ShipStatus.Idle;
            else if (currentSpeed < MaxSpeed * 0.5f && distanceToTarget > 5.0f)
                Status = ShipStatus.Accelerating;
            else if (distanceToTarget < 10.0f)
                Status = ShipStatus.Decelerating;
            else
                Status = ShipStatus.Moving;
        }

        public void Refuel(float amount)
        {
            Fuel = Math.Min(MaxFuel, Fuel + amount);
        }

        public bool AddCargo(string resourceType, float amount)
        {
            if (CurrentCargo + amount <= CargoCapacity)
            {
                Cargo.AddResource(resourceType, amount);
                CurrentCargo += amount;
                return true;
            }
            return false;
        }

        public float RemoveCargo(string resourceType, float amount)
        {
            float removedAmount = Cargo.RemoveResource(resourceType, amount);
            CurrentCargo -= removedAmount;
            return removedAmount;
        }

        public void TakeDamage(float damageAmount)
        {
            // Apply damage to shields first
            if (Shield > 0)
            {
                if (Shield >= damageAmount)
                {
                    Shield -= damageAmount;
                    damageAmount = 0;
                }
                else
                {
                    damageAmount -= Shield;
                    Shield = 0;
                }
            }

            // Apply remaining damage to hull
            if (damageAmount > 0)
            {
                Health -= damageAmount;
                if (Health <= 0)
                {
                    Health = 0;
                    Status = ShipStatus.Disabled;
                }
            }
        }

        public void RepairDamage(float repairAmount)
        {
            Health = Math.Min(MaxHealth, Health + repairAmount);
        }

        public void RechargeShield(float rechargeAmount)
        {
            Shield = Math.Min(MaxShield, Shield + rechargeAmount);
        }

        public void SetCooldown(int ticks)
        {
            CooldownRemaining = ticks;
        }

        public bool IsOnCooldown()
        {
            return CooldownRemaining > 0;
        }

        public float CalculateDistanceTo(Vector2D otherPosition)
        {
            float dx = otherPosition.X - Position.X;
            float dy = otherPosition.Y - Position.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public bool CanAttack()
        {
            return AttackPower > 0 && !IsOnCooldown() && Status != ShipStatus.Disabled && Status != ShipStatus.OutOfFuel;
        }

        public bool CanMine()
        {
            return MiningPower > 0 && !IsOnCooldown() && Status != ShipStatus.Disabled && Status != ShipStatus.OutOfFuel;
        }

        public bool HasSpaceForCargo(float amount)
        {
            return CurrentCargo + amount <= CargoCapacity;
        }

        /// <summary>
        /// Set the destination for this ship
        /// </summary>
        public void SetDestination(string destinationId)
        {
            DestinationId = destinationId;
        }

        public static Ship CreateFromShipType(string shipType, string name, string agentId, float x, float y)
        {
            var ship = new Ship
            {
                Name = name,
                AgentId = agentId,
                ShipType = shipType,
                Position = new Vector2D(x, y),
                Velocity = new Vector2D(),
                Rotation = 0,
                Status = ShipStatus.Idle,
                Description = $"{shipType} ship owned by agent {agentId}"
            };

            // Set ship properties based on type
            switch (shipType.ToLower())
            {
                case "hauler":
                    ship.MaxSpeed = 2.0f;
                    ship.Acceleration = 0.5f;
                    ship.MaxFuel = 1000;
                    ship.Fuel = ship.MaxFuel;
                    ship.CargoCapacity = 100;
                    ship.MaxHealth = 150;
                    ship.Health = ship.MaxHealth;
                    ship.MaxShield = 50;
                    ship.Shield = ship.MaxShield;
                    ship.AttackPower = 5;
                    ship.DefensePower = 10;
                    ship.MiningPower = 2;
                    ship.ScanningRange = 100;
                    ship.ImageKey = "hauler";
                    break;

                case "interceptor":
                    ship.MaxSpeed = 5.0f;
                    ship.Acceleration = 1.5f;
                    ship.MaxFuel = 500;
                    ship.Fuel = ship.MaxFuel;
                    ship.CargoCapacity = 20;
                    ship.MaxHealth = 100;
                    ship.Health = ship.MaxHealth;
                    ship.MaxShield = 100;
                    ship.Shield = ship.MaxShield;
                    ship.AttackPower = 25;
                    ship.DefensePower = 15;
                    ship.MiningPower = 0;
                    ship.ScanningRange = 150;
                    ship.ImageKey = "interceptor";
                    break;

                case "explorer":
                    ship.MaxSpeed = 3.0f;
                    ship.Acceleration = 1.0f;
                    ship.MaxFuel = 1500;
                    ship.Fuel = ship.MaxFuel;
                    ship.CargoCapacity = 50;
                    ship.MaxHealth = 120;
                    ship.Health = ship.MaxHealth;
                    ship.MaxShield = 80;
                    ship.Shield = ship.MaxShield;
                    ship.AttackPower = 10;
                    ship.DefensePower = 10;
                    ship.MiningPower = 5;
                    ship.ScanningRange = 300;
                    ship.ImageKey = "explorer";
                    break;

                case "mining":
                    ship.MaxSpeed = 1.5f;
                    ship.Acceleration = 0.3f;
                    ship.MaxFuel = 800;
                    ship.Fuel = ship.MaxFuel;
                    ship.CargoCapacity = 150;
                    ship.MaxHealth = 180;
                    ship.Health = ship.MaxHealth;
                    ship.MaxShield = 40;
                    ship.Shield = ship.MaxShield;
                    ship.AttackPower = 5;
                    ship.DefensePower = 5;
                    ship.MiningPower = 25;
                    ship.ScanningRange = 80;
                    ship.ImageKey = "miner";
                    break;

                default:
                    ship.MaxSpeed = 2.5f;
                    ship.Acceleration = 0.8f;
                    ship.MaxFuel = 750;
                    ship.Fuel = ship.MaxFuel;
                    ship.CargoCapacity = 40;
                    ship.MaxHealth = 120;
                    ship.Health = ship.MaxHealth;
                    ship.MaxShield = 60;
                    ship.Shield = ship.MaxShield;
                    ship.AttackPower = 10;
                    ship.DefensePower = 10;
                    ship.MiningPower = 5;
                    ship.ScanningRange = 120;
                    ship.ImageKey = "default_ship";
                    break;
            }

            return ship;
        }
    }

    public class ShipCargo
    {
        [JsonProperty("resources")]
        public Dictionary<string, float> Resources { get; set; } = new Dictionary<string, float>();

        public void AddResource(string resourceType, float amount)
        {
            if (!Resources.ContainsKey(resourceType))
            {
                Resources[resourceType] = 0;
            }
            Resources[resourceType] += amount;
        }

        public float RemoveResource(string resourceType, float amount)
        {
            if (!Resources.ContainsKey(resourceType) || Resources[resourceType] <= 0)
                return 0;

            float availableAmount = Resources[resourceType];
            float amountToRemove = Math.Min(availableAmount, amount);
            
            Resources[resourceType] -= amountToRemove;
            
            // Clean up if resource is now zero
            if (Resources[resourceType] <= 0)
            {
                Resources.Remove(resourceType);
            }
            
            return amountToRemove;
        }

        public float GetTotalAmount()
        {
            float total = 0;
            foreach (var resource in Resources.Values)
            {
                total += resource;
            }
            return total;
        }

        public float GetResourceAmount(string resourceType)
        {
            return Resources.ContainsKey(resourceType) ? Resources[resourceType] : 0;
        }
    }

    public enum ShipStatus
    {
        Idle,
        Moving,
        Accelerating,
        Decelerating,
        Docked,
        Mining,
        Trading,
        Attacking,
        Defending,
        OutOfFuel,
        Disabled
    }

    public class Vector2D
    {
        [JsonProperty("x")]
        public float X { get; set; }

        [JsonProperty("y")]
        public float Y { get; set; }

        public Vector2D()
        {
            X = 0;
            Y = 0;
        }

        public Vector2D(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float Length()
        {
            return (float)Math.Sqrt(X * X + Y * Y);
        }

        public Vector2D Normalize()
        {
            float length = Length();
            if (length > 0)
            {
                return new Vector2D(X / length, Y / length);
            }
            return new Vector2D(0, 0);
        }

        public override string ToString()
        {
            return $"({X:F2}, {Y:F2})";
        }
    }
} 