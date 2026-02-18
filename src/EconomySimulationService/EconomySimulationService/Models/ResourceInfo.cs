using System;
using System.Collections.Generic;

namespace EconomySimulationService.Models
{
    /// <summary>
    /// Represents information about a resource in the system
    /// </summary>
    public class ResourceInfo
    {
        /// <summary>
        /// Unique identifier for the resource
        /// </summary>
        public required string Id { get; set; }
        
        /// <summary>
        /// Display name for the resource
        /// </summary>
        public required string Name { get; set; }
        
        /// <summary>
        /// Description of the resource
        /// </summary>
        public required string Description { get; set; }
        
        /// <summary>
        /// The resource category
        /// </summary>
        public required string Category { get; set; }
        
        /// <summary>
        /// The base value of the resource
        /// </summary>
        public decimal BaseValue { get; set; }
        
        /// <summary>
        /// The total production of the resource across the system
        /// </summary>
        public int TotalSystemProduction { get; set; }
        
        /// <summary>
        /// The main producer locations for this resource
        /// </summary>
        public List<string> MainProducers { get; set; } = [];
        
        /// <summary>
        /// The processing tier of this resource (0 = raw, 1 = processed, 2 = refined, 3 = manufactured)
        /// </summary>
        public int ProcessingTier { get; set; }
        
        /// <summary>
        /// The volume per unit of the resource
        /// </summary>
        public decimal VolumePerUnit { get; set; }
        
        /// <summary>
        /// The mass per unit of the resource
        /// </summary>
        public decimal MassPerUnit { get; set; }
        
        /// <summary>
        /// The danger level of the resource (0-5, 0 = safe, 5 = extremely dangerous)
        /// </summary>
        public int DangerLevel { get; set; }
        
        /// <summary>
        /// The resources required to produce this resource
        /// </summary>
        public Dictionary<string, int> RequiredResources { get; set; } = [];
        
        /// <summary>
        /// Current market availability in the system
        /// </summary>
        public int CurrentAvailability { get; set; }
        
        /// <summary>
        /// Current market price in the system
        /// </summary>
        public decimal CurrentMarketPrice { get; set; }
        
        /// <summary>
        /// The price trend over the last cycle (1.0 = stable, >1.0 = increasing, <1.0 = decreasing)
        /// </summary>
        public decimal PriceTrend { get; set; }
        
        /// <summary>
        /// The volume of the resource (same as VolumePerUnit for compatibility)
        /// </summary>
        public decimal Volume => VolumePerUnit;
        
        /// <summary>
        /// Whether the resource is hazardous (based on danger level)
        /// </summary>
        public bool IsHazardous => DangerLevel > 2;
        
        /// <summary>
        /// Whether the resource requires climate control (based on category and danger level)
        /// </summary>
        public bool RequiresClimateControl => Category == "Biologicals" || DangerLevel > 3;
    }
} 