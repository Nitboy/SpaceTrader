using System;
using System.Collections.Generic;
using System.IO;

using System.Text.Json;
using UniverseService.Models;

namespace UniverseService.Services
{
    public class ShipFactory
    {
        private readonly Dictionary<string, ShipTypeDefinition> _shipTypes = new Dictionary<string, ShipTypeDefinition>();
        private readonly Random _random = new Random();
        
        public ShipFactory(string shipTypesFilePath)
        {
            LoadShipTypes(shipTypesFilePath);
        }
        
        private void LoadShipTypes(string filePath)
        {
            try
            {
                string jsonData = File.ReadAllText(filePath);
                var shipTypeData = JsonSerializer.Deserialize<ShipTypeData>(jsonData);
                
                if (shipTypeData != null && shipTypeData.ShipTypes != null)
                {
                    foreach (var shipType in shipTypeData.ShipTypes)
                    {
                        _shipTypes[shipType.TypeId] = shipType;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ship types: {ex.Message}");
            }
        }
        
        public Ship CreateShip(string shipTypeId, string ownerName, string ownerFaction, GridCoordinate position)
        {
            if (!_shipTypes.TryGetValue(shipTypeId, out var shipType))
            {
                throw new ArgumentException($"Unknown ship type: {shipTypeId}");
            }
            
            // Parse the ship type string to enum
            if (!Enum.TryParse<ShipType>(shipTypeId, true, out var parsedShipType))
            {
                parsedShipType = ShipType.Freighter; // Default fallback
            }

            var ship = new Ship
            {
                Id = Guid.NewGuid().ToString(),
                Name = GenerateShipName(shipType.Name),
                Type = parsedShipType,
                ShipTypeId = shipTypeId,
                ShipTypeName = shipTypeId.ToLower(),
                OwnerName = ownerName,
                OwnerFaction = ownerFaction,
                GridPosition = position,
                GridVelocity = new GridVelocity(0, 0),
                Mass = CalculateShipMass(shipType),
                Description = $"{shipType.Name} owned by {ownerName}",
                Stats = new ShipStats
                {
                    Hull = shipType.BaseStats.Hull,
                    Shields = shipType.BaseStats.Shields,
                    CargoCapacity = shipType.BaseStats.CargoCapacity,
                    FuelCapacity = shipType.BaseStats.FuelCapacity,
                    CrewCapacity = shipType.BaseStats.CrewCapacity,
                    PassengerCapacity = shipType.BaseStats.PassengerCapacity,
                    MaxSpeed = shipType.BaseStats.MaxSpeed,
                    Acceleration = shipType.BaseStats.Acceleration,
                    Maneuverability = shipType.BaseStats.Maneuverability,
                    FuelEfficiency = shipType.BaseStats.FuelEfficiency,
                    SensorRange = shipType.BaseStats.SensorRange,
                    JumpRange = shipType.BaseStats.JumpRange,
                    WeaponHardpoints = shipType.BaseStats.WeaponHardpoints,
                    UtilitySlots = shipType.BaseStats.UtilitySlots,
                    MiningYield = shipType.BaseStats.MiningYield,
                    MaxVelocity = Math.Max(1, shipType.BaseStats.MaxSpeed / 10) // Convert to grid movement scale
                },
                Status = ShipStatus.Idle,
                CurrentFuel = shipType.BaseStats.FuelCapacity,
                CurrentHull = shipType.BaseStats.Hull,
                CurrentShields = shipType.BaseStats.Shields,
                CurrentCargo = 0,
                AutoPilot = false,
                RotationAngle = (float)(Math.PI * 2 * _random.NextDouble())
            };
            
            return ship;
        }
        
        private string GenerateShipName(string shipTypeName)
        {
            string[] prefixes = { "Star", "Void", "Nebula", "Cosmic", "Solar", "Astral", "Galactic", "Stellar" };
            string[] suffixes = { "Voyager", "Explorer", "Seeker", "Wanderer", "Trader", "Hunter", "Pathfinder", "Nomad" };
            
            string prefix = prefixes[_random.Next(prefixes.Length)];
            string suffix = suffixes[_random.Next(suffixes.Length)];
            int number = _random.Next(100, 1000);
            
            return $"{prefix} {suffix} {number}";
        }
        
        private float CalculateShipMass(ShipTypeDefinition shipType)
        {
            // Calculate mass based on hull and cargo capacity
            return shipType.BaseStats.Hull * 0.5f + shipType.BaseStats.CargoCapacity * 0.2f;
        }
        
        public IEnumerable<string> GetAvailableShipTypes()
        {
            return _shipTypes.Keys;
        }
    }
    
    public class ShipTypeData
    {
        public List<ShipTypeDefinition> ShipTypes { get; set; } = new List<ShipTypeDefinition>();
    }
    
    public class ShipTypeDefinition
    {
        public string TypeId { get; set; } = string.Empty;
        
        public string Name { get; set; } = string.Empty;
        
        public string Category { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public ShipBaseStats BaseStats { get; set; } = new ShipBaseStats();
        
        public Dictionary<string, int> UpgradePotential { get; set; } = new Dictionary<string, int>();
        
        public object TypicalCost { get; set; } = 0;
        
        public string Manufacturer { get; set; } = string.Empty;
    }
    
    public class ShipBaseStats
    {
        public int Hull { get; set; }
        
        public int Shields { get; set; }
        
        public int CargoCapacity { get; set; }
        
        public int FuelCapacity { get; set; }
        
        public int CrewCapacity { get; set; }
        
        public int PassengerCapacity { get; set; }
        
        public int MaxSpeed { get; set; }
        
        public int Acceleration { get; set; }
        
        public int Maneuverability { get; set; }
        
        public int SensorRange { get; set; }
        
        public int JumpRange { get; set; }
        
        public int WeaponHardpoints { get; set; }
        
        public int UtilitySlots { get; set; }
        
        public int MiningYield { get; set; }
        
        public int FuelEfficiency { get; set; }
    }
} 