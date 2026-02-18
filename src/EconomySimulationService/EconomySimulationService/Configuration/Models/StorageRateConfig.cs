using System.Collections.Generic;

namespace EconomySimulationService.Configuration.Models
{
    public class StorageRateConfig
    {
        public Dictionary<string, StorageRateInfo> StorageRates { get; set; } = [];
        public Dictionary<string, SecurityLevelInfo> SecurityLevelMultipliers { get; set; } = [];
        public Dictionary<string, LocationInfo> LocationModifiers { get; set; } = [];
        public List<DurationDiscount> DurationDiscounts { get; set; } = [];
        public Dictionary<string, GuildBenefit> GuildMembershipBenefits { get; set; } = [];
    }

    public class StorageRateInfo
    {
        public decimal BaseRate { get; set; }
        public required string Description { get; set; }
    }

    public class SecurityLevelInfo
    {
        public decimal Multiplier { get; set; }
        public required string Description { get; set; }
    }

    public class LocationInfo
    {
        public decimal Modifier { get; set; }
        public required string Description { get; set; }
    }

    public class DurationDiscount
    {
        public int MinDays { get; set; }
        public decimal Discount { get; set; }
    }

    public class GuildBenefit
    {
        public decimal Discount { get; set; }
        public List<string> ApplicableResources { get; set; } = [];
    }
} 