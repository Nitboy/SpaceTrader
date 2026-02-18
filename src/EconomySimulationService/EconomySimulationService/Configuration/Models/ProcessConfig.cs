using System.Collections.Generic;

namespace SpaceTrader.Economy.Configuration.Models
{
    public class ProcessConfig
    {
        public Dictionary<string, ProcessDefinition> Processes { get; set; } = [];
    }

    public class ProcessDefinition
    {
        public required string Name { get; set; }
        public required string Category { get; set; }
        public int MinTechLevel { get; set; }
        public Dictionary<string, int> InputResources { get; set; } = [];
        public Dictionary<string, int> OutputResources { get; set; } = [];
        public Dictionary<string, decimal> PossibleByproducts { get; set; } = [];
        public int BaseProcessingTimeMinutes { get; set; }
        public decimal BaseEfficiency { get; set; }
        public List<string> RequiredFacilityFeatures { get; set; } = [];
    }
} 