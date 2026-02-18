using System.Collections.Generic;

namespace EconomySimulationService.Configuration.Models
{
    public class HaulingRateConfig
    {
        public Dictionary<string, HaulingRateInfo> HaulingRates { get; set; } = [];
        public Dictionary<string, decimal> SecurityMultipliers { get; set; } = [];
        public Dictionary<string, decimal> FactionModifiers { get; set; } = [];
        public List<BulkDiscount> BulkDiscounts { get; set; } = [];
    }

    public class HaulingRateInfo
    {
        public decimal BaseRate { get; set; }
        public decimal VolumeMultiplier { get; set; }
        public required string Description { get; set; }
    }

    public class BulkDiscount
    {
        public int MinQuantity { get; set; }
        public decimal Discount { get; set; }
    }
} 