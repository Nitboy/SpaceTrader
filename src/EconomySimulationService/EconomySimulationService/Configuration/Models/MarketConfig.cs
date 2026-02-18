using System.Collections.Generic;

namespace SpaceTrader.Economy.Configuration.Models
{
    public class MarketConfig
    {
        public Dictionary<string, MarketLocation> Markets { get; set; } = [];
        public List<EconomicSite> EconomicSites { get; set; } = [];
    }

    public class MarketLocation
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string ParentCelestialBody { get; set; }
        public required string MarketType { get; set; }
        public required string SecurityLevel { get; set; }
        public required string ControllingFaction { get; set; }
        public List<string> PresentFactions { get; set; } = [];
        public Dictionary<string, decimal> ResourcePriceModifiers { get; set; } = [];
        public List<string> ConnectedMarkets { get; set; } = [];
        public List<string> EconomicSites { get; set; } = [];
        public decimal TradeVolume { get; set; }
        public decimal TaxRate { get; set; }
        public bool HasStorageFacilities { get; set; }
        public bool IsDockingPoint { get; set; }
        public bool IsConvoyStop { get; set; }
    }

    public class EconomicSite
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string Type { get; set; }
        public required string ParentMarket { get; set; }
        public required string ControllingEntity { get; set; }
        public int EconomicValue { get; set; }
        public List<string> ProducedResources { get; set; } = [];
        public List<string> ConsumedResources { get; set; } = [];
        public int ProductionCapacity { get; set; }
        public decimal ResourceQualityModifier { get; set; }
        public decimal ProductionEfficiency { get; set; }
        public Dictionary<string, decimal> ResourcePriceModifiers { get; set; } = [];
    }
} 