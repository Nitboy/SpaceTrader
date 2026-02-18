using System;
using System.Collections.Generic;

namespace EconomySimulationService.Models
{
    /// <summary>
    /// Represents information about a resource need in the system
    /// </summary>
    public class NeedInfo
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
        /// The importance factor of this need (0.0-1.0)
        /// Higher values indicate more essential resources
        /// </summary>
        public decimal ImportanceFactor { get; set; }
        
        /// <summary>
        /// The total consumption of this resource across the system
        /// </summary>
        public int TotalSystemConsumption { get; set; }
        
        /// <summary>
        /// The locations that consume this resource
        /// </summary>
        public Dictionary<string, int> ConsumptionByLocation { get; set; } = [];
        
        /// <summary>
        /// The current satisfaction level of this need (0.0-1.0)
        /// </summary>
        public decimal CurrentSatisfactionLevel { get; set; }
        
        /// <summary>
        /// The price consumers are willing to pay for this resource
        /// </summary>
        public decimal WillingToPay { get; set; }
        
        /// <summary>
        /// The resources that can substitute for this need, with efficacy factor (0.0-1.0)
        /// </summary>
        public Dictionary<string, decimal> PossibleSubstitutes { get; set; } = [];
        
        /// <summary>
        /// Indicates whether this need is seasonal/cyclical
        /// </summary>
        public bool IsSeasonal { get; set; }
        
        /// <summary>
        /// The current demand in the system
        /// </summary>
        public int CurrentDemand { get; set; }
        
        /// <summary>
        /// The projected demand for the next cycle
        /// </summary>
        public int ProjectedDemand { get; set; }
        
        /// <summary>
        /// The current deficit of this resource in the system
        /// </summary>
        public int CurrentDeficit { get; set; }
    }
} 