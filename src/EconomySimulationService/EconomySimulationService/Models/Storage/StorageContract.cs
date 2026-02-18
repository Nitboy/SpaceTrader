using System;
using System.Collections.Generic;
using System.Linq;

namespace EconomySimulationService.Models.Storage
{
    public class StorageContract
    {
        public required string Id { get; set; }
        public required string FacilityId { get; set; }
        public required string ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public required string SpaceType { get; set; }
        public int UnitsReserved { get; set; }
        public Dictionary<string, int> StoredItems { get; set; } = new Dictionary<string, int>();
        public List<string> PurchasedFeatures { get; set; } = new List<string>();
        public decimal DailyRate { get; set; }
        public decimal TotalCost { get; set; }
        public bool AutoRenew { get; set; }

        public decimal CalculateDailyFee(StorageFacility facility)
        {
            decimal baseFee = 0;
            
            // Calculate base storage fees for each resource type
            foreach (var item in StoredItems)
            {
                string resourceType = item.Key;
                int amount = item.Value;
                
                baseFee += facility.CalculateStorageCost(resourceType, SpaceType, amount);
            }

            // Add feature costs
            decimal featureCost = 0;
            int totalStoredItems = StoredItems.Values.Sum();
            
            foreach (string featureName in PurchasedFeatures)
            {
                var feature = facility.Features.FirstOrDefault(f => f.Name == featureName);
                if (feature != null && !feature.IsBasicService)
                {
                    featureCost += feature.AdditionalCostPerUnit * totalStoredItems;
                }
            }

            // Apply duration discounts if applicable
            int contractDuration = (int)(EndDate - StartDate).TotalDays;
            decimal durationDiscount = 0;
            
            if (facility.RatesByType.TryGetValue(SpaceType, out var rate) && 
                rate.DurationDiscounts != null && 
                rate.DurationDiscounts.Count > 0)
            {
                var applicableDiscount = rate.DurationDiscounts
                    .Where(d => d.MinimumDays <= contractDuration)
                    .OrderByDescending(d => d.MinimumDays)
                    .FirstOrDefault();

                if (applicableDiscount != null)
                {
                    durationDiscount = (baseFee + featureCost) * applicableDiscount.DiscountPercentage;
                }
            }

            return baseFee + featureCost - durationDiscount;
        }

        public void UpdateTotalCost(StorageFacility facility)
        {
            DailyRate = CalculateDailyFee(facility);
            int durationDays = (int)(EndDate - StartDate).TotalDays;
            TotalCost = DailyRate * durationDays;
        }

        public bool CanAddItems(string resourceType, int amount, StorageFacility facility)
        {
            // Check if adding these items would exceed the contract's reserved capacity
            int currentTotal = StoredItems.Values.Sum();
            if (currentTotal + amount > UnitsReserved)
            {
                return false;
            }

            // Check if the facility itself has capacity
            return facility.CanStoreResource(resourceType, amount);
        }

        public bool AddItems(string resourceType, int amount, StorageFacility facility)
        {
            if (!CanAddItems(resourceType, amount, facility))
            {
                return false;
            }

            // Add to the contract's stored items
            if (StoredItems.ContainsKey(resourceType))
            {
                StoredItems[resourceType] += amount;
            }
            else
            {
                StoredItems[resourceType] = amount;
            }

            // Add to the facility's inventory
            facility.StoreResource(resourceType, amount);

            // Update the daily rate and total cost
            UpdateTotalCost(facility);

            return true;
        }

        public bool RemoveItems(string resourceType, int amount, StorageFacility facility)
        {
            if (!StoredItems.ContainsKey(resourceType) || StoredItems[resourceType] < amount)
            {
                return false;
            }

            // Remove from the contract's stored items
            StoredItems[resourceType] -= amount;
            if (StoredItems[resourceType] == 0)
            {
                StoredItems.Remove(resourceType);
            }

            // Remove from the facility's inventory
            facility.RemoveResource(resourceType, amount);

            // Update the daily rate and total cost
            UpdateTotalCost(facility);

            return true;
        }

        public bool RenewContract(int additionalDays)
        {
            if (DateTime.Now > EndDate && !AutoRenew)
            {
                return false; // Contract has expired and auto-renew is not enabled
            }

            EndDate = EndDate.AddDays(additionalDays);
            return true;
        }
    }
} 