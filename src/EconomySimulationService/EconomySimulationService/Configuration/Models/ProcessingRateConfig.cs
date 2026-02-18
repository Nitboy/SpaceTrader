using System.Collections.Generic;

namespace EconomySimulationService.Configuration.Models
{
    public class ProcessingRateConfig
    {
        public required Dictionary<string, ProcessingRateInfo> ProcessingRates { get; set; } = [];
        public required Dictionary<string, ComplexityInfo> ComplexityMultipliers { get; set; } = [];
        public required Dictionary<string, SpecializationInfo> SpecializationDiscounts { get; set; } = [];
        public required List<BulkOrderDiscount> BulkOrderDiscounts { get; set; } = [];
    }

    public class ProcessingRateInfo
    {
        public decimal BaseRate { get; set; }
        public required string Description { get; set; }
    }

    public class ComplexityInfo
    {
        public decimal Multiplier { get; set; }
        public required string Description { get; set; }
    }

    public class SpecializationInfo
    {
        public decimal Discount { get; set; }
        public required string Description { get; set; }
    }

    public class BulkOrderDiscount
    {
        public int MinQuantity { get; set; }
        public decimal Discount { get; set; }
    }
} 