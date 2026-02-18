using System;
using System.Collections.Generic;
using System.Linq;

namespace EconomySimulationService.Models.Storage
{
    public class StorageFacility
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Location { get; set; }
        public required string OwningEntity { get; set; }
        public required string SecurityLevel { get; set; }
        public int TotalCapacity { get; set; }
        public int AvailableCapacity { get; set; }
        public Dictionary<string, StorageRate> RatesByType { get; set; } = new Dictionary<string, StorageRate>();
        public List<StorageFeature> Features { get; set; } = new List<StorageFeature>();
        public Dictionary<string, int> CurrentInventory { get; set; } = new Dictionary<string, int>();

        public int CalculateAvailableCapacity()
        {
            int usedCapacity = CurrentInventory.Values.Sum();
            return TotalCapacity - usedCapacity;
        }

        public decimal CalculateStorageCost(string resourceType, string spaceType, int amount)
        {
            if (!RatesByType.TryGetValue(spaceType, out var rate))
            {
                throw new ArgumentException($"Space type {spaceType} not available at this facility");
            }

            decimal baseStorageCost = rate.BaseRate * amount;
            
            // Apply material surcharge if applicable
            if (rate.MaterialSurcharges != null && 
                rate.MaterialSurcharges.TryGetValue(resourceType, out var surcharge))
            {
                baseStorageCost += surcharge * amount;
            }

            // Apply volume discounts if applicable
            if (rate.VolumeDiscounts != null)
            {
                var applicableDiscount = rate.VolumeDiscounts
                    .Where(d => d.MinimumUnits <= amount)
                    .OrderByDescending(d => d.MinimumUnits)
                    .FirstOrDefault();

                if (applicableDiscount != null)
                {
                    baseStorageCost *= (1 - applicableDiscount.DiscountPercentage);
                }
            }

            return baseStorageCost;
        }

        public bool CanStoreResource(string resourceType, int amount)
        {
            return CalculateAvailableCapacity() >= amount;
        }

        public bool StoreResource(string resourceType, int amount)
        {
            if (!CanStoreResource(resourceType, amount))
            {
                return false;
            }

            if (CurrentInventory.ContainsKey(resourceType))
            {
                CurrentInventory[resourceType] += amount;
            }
            else
            {
                CurrentInventory[resourceType] = amount;
            }

            AvailableCapacity = CalculateAvailableCapacity();
            return true;
        }

        public bool RemoveResource(string resourceType, int amount)
        {
            if (!CurrentInventory.ContainsKey(resourceType) || CurrentInventory[resourceType] < amount)
            {
                return false;
            }

            CurrentInventory[resourceType] -= amount;
            
            if (CurrentInventory[resourceType] == 0)
            {
                CurrentInventory.Remove(resourceType);
            }

            AvailableCapacity = CalculateAvailableCapacity();
            return true;
        }
    }

    public class StorageRate
    {
        public required string SpaceType { get; set; } // Premium, Standard, Bulk
        public decimal BaseRate { get; set; } // Per unit per day
        public Dictionary<string, decimal> MaterialSurcharges { get; set; } = new Dictionary<string, decimal>();
        public List<VolumeDiscount> VolumeDiscounts { get; set; } = new List<VolumeDiscount>();
        public List<DurationDiscount> DurationDiscounts { get; set; } = new List<DurationDiscount>();
    }

    public class VolumeDiscount
    {
        public int MinimumUnits { get; set; }
        public decimal DiscountPercentage { get; set; }
    }

    public class DurationDiscount
    {
        public int MinimumDays { get; set; }
        public decimal DiscountPercentage { get; set; }
    }

    public class StorageFeature
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal AdditionalCostPerUnit { get; set; }
        public bool IsBasicService { get; set; }
    }
} 