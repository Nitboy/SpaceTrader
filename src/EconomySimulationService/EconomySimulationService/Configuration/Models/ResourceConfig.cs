using System.Collections.Generic;

namespace SpaceTrader.Economy.Configuration.Models
{
    public class ResourceConfig
    {
        public Dictionary<string, ResourceDefinition> Resources { get; set; } = [];
        public List<ResourceCategory> Categories { get; set; } = [];
    }

    public class ResourceDefinition
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Category { get; set; }
        public required string Description { get; set; }
        public decimal BasePrice { get; set; }
        public decimal BaseVolume { get; set; }
        public decimal BaseMass { get; set; }
        public List<string> PrimarySources { get; set; } = [];
        public List<string> ProcessingLocations { get; set; } = [];
        public bool IsHazardous { get; set; }
        public bool RequiresClimateControl { get; set; }
        public bool IsRegulated { get; set; }
        public required string Rarity { get; set; }
        public decimal PriceVolatility { get; set; }
        public List<string> UsedInProcesses { get; set; } = [];
        public required string TierLevel { get; set; }
        public Dictionary<string, decimal> FactionPriceModifiers { get; set; } = [];
    }

    public class ResourceCategory
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal StorageFactor { get; set; }
        public bool HasSpecialHandling { get; set; }
        public required string DefaultTierLevel { get; set; }
    }
} 