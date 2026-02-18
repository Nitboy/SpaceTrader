using System;
using System.Collections.Generic;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Storage optimization priorities
    /// </summary>
    public enum StorageOptimizationPriority
    {
        Cost,
        Speed,
        Security,
        Capacity,
        Balanced
    }
    
    /// <summary>
    /// Convoy status enumeration
    /// </summary>
    public enum ConvoyStatus
    {
        EnRoute,
        InSystem,
        Departed
    }

    /// <summary>
    /// Manages storage facilities and operations
    /// </summary>
    public class StorageFacilityManager
    {
        /// <summary>
        /// Storage optimization priority setting
        /// </summary>
        public StorageOptimizationPriority StorageOptimizationPriority { get; set; } = StorageOptimizationPriority.Balanced;
        
        /// <summary>
        /// Find the optimal storage facility for a resource
        /// </summary>
        public StorageFacility? FindOptimalStorageFacility(string resourceId, int amount, StorageOptimizationPriority priority)
        {
            // Stub implementation - returns a default facility
            return new StorageFacility
            {
                Id = "default-facility",
                Name = "Central Storage",
                RatesByType = new Dictionary<string, StorageRate>
                {
                    ["Standard"] = new StorageRate { BaseRate = 0.1m }
                }
            };
        }
    }
    
    /// <summary>
    /// Manages convoy operations and schedules
    /// </summary>
    public class ConvoyManager
    {
        /// <summary>
        /// The next scheduled convoy
        /// </summary>
        public Convoy? NextConvoy { get; set; }
        
        /// <summary>
        /// The current convoy in the system
        /// </summary>
        public Convoy? CurrentConvoy { get; set; }
        
        public ConvoyManager()
        {
            // Initialize with a sample convoy
            NextConvoy = new Convoy
            {
                Id = "convoy-001",
                ArrivalDate = DateTime.UtcNow.AddDays(15),
                Status = ConvoyStatus.EnRoute,
                PurchaseQuotas = new List<ResourceQuota>
                {
                    new ResourceQuota { ResourceId = "water", TargetAmount = 1000, MaximumPrice = 5.0m },
                    new ResourceQuota { ResourceId = "food", TargetAmount = 500, MaximumPrice = 8.0m }
                }
            };
        }
    }
    
    /// <summary>
    /// Represents a storage facility
    /// </summary>
    public class StorageFacility
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Dictionary<string, StorageRate> RatesByType { get; set; } = new();
    }
    
    /// <summary>
    /// Storage rate information
    /// </summary>
    public class StorageRate
    {
        public decimal BaseRate { get; set; }
    }
    
    /// <summary>
    /// Represents a convoy
    /// </summary>
    public class Convoy
    {
        public string Id { get; set; } = string.Empty;
        public DateTime ArrivalDate { get; set; }
        public DateTime DepartureDate { get; set; }
        public ConvoyStatus Status { get; set; }
        public List<ResourceQuota> PurchaseQuotas { get; set; } = new();
        public List<ImportedGood> ImportedGoods { get; set; } = new();
        
        /// <summary>
        /// Get the price of an imported good
        /// </summary>
        public decimal GetImportedGoodPrice(string goodId)
        {
            var good = ImportedGoods.FirstOrDefault(g => g.GoodId == goodId);
            return good?.Price ?? 0m;
        }
        
        /// <summary>
        /// Get the availability of an imported good
        /// </summary>
        public int GetImportedGoodAvailability(string goodId)
        {
            var good = ImportedGoods.FirstOrDefault(g => g.GoodId == goodId);
            return good?.AvailableQuantity ?? 0;
        }
    }
    
    /// <summary>
    /// Represents an imported good from a convoy
    /// </summary>
    public class ImportedGood
    {
        public string GoodId { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        
        /// <summary>
        /// Get the availability percentage (0.0 to 1.0)
        /// </summary>
        public double GetAvailabilityPercentage()
        {
            if (TotalQuantity == 0) return 0.0;
            return (double)AvailableQuantity / TotalQuantity;
        }
    }
    
    /// <summary>
    /// Resource purchase quota for a convoy
    /// </summary>
    public class ResourceQuota
    {
        public string ResourceId { get; set; } = string.Empty;
        public int TargetAmount { get; set; }
        public decimal MaximumPrice { get; set; }
    }
    
    /// <summary>
    /// Represents a universe state (stub)
    /// </summary>
    public class Universe
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CurrentTime { get; set; } = DateTime.UtcNow;
        public long Tick { get; set; } = 0;
        public float SimulationSpeed { get; set; } = 1.0f;
    }
} 