using System.Collections.Generic;

namespace EconomySimulationService.Configuration.Models
{
    public class FacilityConfig
    {
        public Dictionary<string, FacilityDefinition> Facilities { get; set; } = [];
    }

    public class FacilityDefinition
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public int TechLevel { get; set; }
        public required string LocationId { get; set; }
        public List<string> Features { get; set; } = [];
        public List<string> SupportedProcessCategories { get; set; } = [];
        public List<string> Specializations { get; set; } = [];
        public int ProcessingCapacity { get; set; }
        public decimal ByproductRecoveryRate { get; set; }
        public required string Description { get; set; }
        public required string SecurityLevel { get; set; }
        public required string LocationType { get; set; }
    }
} 