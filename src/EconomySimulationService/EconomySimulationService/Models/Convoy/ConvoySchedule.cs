using System;
using System.Collections.Generic;
using System.Linq;

namespace EconomySimulationService.Models.Convoy
{
    public class ConvoySchedule
    {
        public required string Id { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime DepartureDate { get; set; }
        public List<ConvoyShip> Ships { get; set; } = [];
        public List<string> DockingLocations { get; set; } = [];
        public List<ResourceQuota> PurchaseQuotas { get; set; } = [];
        public List<ImportedGood> ImportedGoods { get; set; } = [];
        public ConvoyStatus Status { get; set; }

        public ConvoyStatus CalculateCurrentStatus(DateTime currentDate)
        {
            if (currentDate < ArrivalDate.AddDays(-3))
            {
                return ConvoyStatus.Scheduled;
            }
            else if (currentDate < ArrivalDate)
            {
                return ConvoyStatus.Approaching;
            }
            else if (currentDate <= DepartureDate)
            {
                return ConvoyStatus.InSystem;
            }
            else if (currentDate <= DepartureDate.AddDays(1))
            {
                return ConvoyStatus.Departing;
            }
            else
            {
                return ConvoyStatus.Completed;
            }
        }

        public int CalculateRemainingCapacity()
        {
            int totalCapacity = Ships.Sum(s => s.CargoCapacity);
            int usedCapacity = Ships.Sum(s => s.PurchasedResources?.Values.Sum() ?? 0);
            return totalCapacity - usedCapacity;
        }

        public decimal CalculateQuotaCompletion(string resourceId)
        {
            var quota = PurchaseQuotas.FirstOrDefault(q => q.ResourceId == resourceId);
            if (quota == null || quota.TargetAmount == 0)
            {
                return 0m;
            }

            return (decimal)quota.CurrentPurchased / quota.TargetAmount;
        }

        public bool CanPurchaseResource(string resourceId, int amount)
        {
            // Check if we have quota for this resource
            var quota = PurchaseQuotas.FirstOrDefault(q => q.ResourceId == resourceId);
            if (quota == null)
            {
                return false;
            }

            // Check if we've already reached the quota
            if (quota.CurrentPurchased >= quota.TargetAmount)
            {
                return false;
            }

            // Check if we have sufficient remaining capacity
            if (CalculateRemainingCapacity() < amount)
            {
                return false;
            }

            // Check if the amount doesn't exceed the remaining quota
            int remainingQuota = quota.TargetAmount - quota.CurrentPurchased;
            return amount <= remainingQuota;
        }

        public void PurchaseResource(string resourceId, int amount, string? shipId = null)
        {
            if (!CanPurchaseResource(resourceId, amount))
            {
                throw new InvalidOperationException($"Cannot purchase {amount} units of {resourceId}");
            }

            // Update the quota
            var quota = PurchaseQuotas.First(q => q.ResourceId == resourceId);
            quota.CurrentPurchased += amount;

            // Assign to a specific ship or the first one with available capacity
            ConvoyShip? ship;
            if (string.IsNullOrEmpty(shipId))
            {
                ship = Ships.FirstOrDefault(s => (s.AvailableCapacity ?? 0) >= amount);
                if (ship == null)
                {
                    throw new InvalidOperationException("No ship with sufficient capacity found");
                }
            }
            else
            {
                ship = Ships.FirstOrDefault(s => s.Id == shipId);
                if (ship == null)
                {
                    throw new InvalidOperationException($"Ship with ID {shipId} not found");
                }
                if ((ship.AvailableCapacity ?? 0) < amount)
                {
                    throw new InvalidOperationException($"Ship {shipId} does not have sufficient capacity");
                }
            }

            // Add to the ship's cargo
            if (ship.PurchasedResources == null)
            {
                ship.PurchasedResources = [];
            }

            if (ship.PurchasedResources.ContainsKey(resourceId))
            {
                ship.PurchasedResources[resourceId] += amount;
            }
            else
            {
                ship.PurchasedResources.Add(resourceId, amount);
            }

            // Update available capacity
            ship.AvailableCapacity = ship.CargoCapacity - ship.PurchasedResources.Values.Sum();
        }

        public decimal SellImportedGood(string goodId, int amount)
        {
            var good = ImportedGoods.FirstOrDefault(g => g.GoodId == goodId);
            if (good == null)
            {
                throw new InvalidOperationException($"Imported good {goodId} not found");
            }

            if (good.AvailableAmount < amount)
            {
                throw new InvalidOperationException($"Only {good.AvailableAmount} units of {goodId} available");
            }

            good.AvailableAmount -= amount;
            good.SoldAmount += amount;

            return amount * good.BasePrice;
        }

        public int GetTotalDockingCapacity()
        {
            // This would typically calculate the docking capacity based on the docking locations
            // For now, return a placeholder value
            return DockingLocations.Count * 2; // Assume each location can handle 2 ships simultaneously
        }

        public int GetDaysInSystem()
        {
            return (int)(DepartureDate - ArrivalDate).TotalDays;
        }
    }

    public enum ConvoyStatus
    {
        Scheduled,
        Approaching,
        InSystem,
        Departing,
        Completed
    }

    public class ConvoyShip
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; }
        public int CargoCapacity { get; set; }
        public int? AvailableCapacity { get; set; }
        public required string AssignedDockingLocation { get; set; }
        public Dictionary<string, int> PurchasedResources { get; set; } = [];
    }

    public class ResourceQuota
    {
        public required string ResourceId { get; set; }
        public int TargetAmount { get; set; }
        public decimal BasePrice { get; set; }
        public decimal MinimumPrice { get; set; }
        public decimal MaximumPrice { get; set; }
        public int CurrentPurchased { get; set; }
    }

    public class ImportedGood
    {
        public required string GoodId { get; set; }
        public int AvailableAmount { get; set; }
        public decimal BasePrice { get; set; }
        public int SoldAmount { get; set; }
    }
} 