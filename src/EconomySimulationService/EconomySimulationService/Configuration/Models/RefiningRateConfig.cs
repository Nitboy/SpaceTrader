using System.Collections.Generic;

namespace EconomySimulationService.Configuration.Models
{
    public class RefiningRateConfig
    {
        public Dictionary<string, RefiningRateInfo> RefiningRates { get; set; } = [];
        public Dictionary<string, EfficiencyInfo> EfficiencyMultipliers { get; set; } = [];
        public Dictionary<string, decimal> TechLevelDiscounts { get; set; } = [];
        public Dictionary<string, FactionSpecialization> FactionSpecializations { get; set; } = [];
    }

    public class RefiningRateInfo
    {
        public decimal BaseRate { get; set; }
        public required string Description { get; set; }
    }

    public class EfficiencyInfo
    {
        public decimal Multiplier { get; set; }
        public decimal Yield { get; set; }
        public required string Description { get; set; }
    }

    public class FactionSpecialization
    {
        public List<string> Resources { get; set; } = [];
        public decimal Discount { get; set; }
    }
} 