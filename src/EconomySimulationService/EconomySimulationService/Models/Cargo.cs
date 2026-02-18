using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class Cargo
    {
        [JsonProperty("capacity")]
        public float Capacity { get; set; }

        [JsonProperty("used_capacity")]
        public float UsedCapacity { get; set; }

        [JsonProperty("items")]
        public Dictionary<string, CargoItem> Items { get; set; } = new Dictionary<string, CargoItem>();

        /// <summary>
        /// Add an item to the cargo.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <param name="quantity">Quantity to add</param>
        /// <param name="unitMass">Mass per unit</param>
        /// <param name="unitVolume">Volume per unit</param>
        /// <param name="purchasePrice">Price paid per unit (for accounting)</param>
        /// <returns>True if successfully added</returns>
        public bool AddItem(string resourceId, float quantity, float unitMass, float unitVolume, int purchasePrice)
        {
            if (string.IsNullOrEmpty(resourceId) || quantity <= 0)
                return false;

            float totalVolume = quantity * unitVolume;
            if (UsedCapacity + totalVolume > Capacity)
                return false;

            if (Items.TryGetValue(resourceId, out var existingItem))
            {
                // Calculate new average purchase price
                float totalCost = existingItem.Quantity * existingItem.PurchasePrice + quantity * purchasePrice;
                float newQuantity = existingItem.Quantity + quantity;
                int newPurchasePrice = (int)(totalCost / newQuantity);

                existingItem.Quantity += quantity;
                existingItem.PurchasePrice = newPurchasePrice;
            }
            else
            {
                Items[resourceId] = new CargoItem
                {
                    ResourceId = resourceId,
                    Quantity = quantity,
                    UnitMass = unitMass,
                    UnitVolume = unitVolume,
                    PurchasePrice = purchasePrice
                };
            }

            UsedCapacity += totalVolume;
            return true;
        }

        /// <summary>
        /// Remove an item from the cargo.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <param name="quantity">Quantity to remove</param>
        /// <returns>True if successfully removed</returns>
        public bool RemoveItem(string resourceId, float quantity)
        {
            if (string.IsNullOrEmpty(resourceId) || quantity <= 0)
                return false;

            if (!Items.TryGetValue(resourceId, out var item) || item.Quantity < quantity)
                return false;

            float totalVolume = quantity * item.UnitVolume;
            item.Quantity -= quantity;
            UsedCapacity -= totalVolume;

            if (item.Quantity <= 0)
            {
                Items.Remove(resourceId);
            }

            return true;
        }

        /// <summary>
        /// Get total mass of the cargo.
        /// </summary>
        /// <returns>Total mass</returns>
        public float GetTotalMass()
        {
            float totalMass = 0;
            foreach (var item in Items.Values)
            {
                totalMass += item.Quantity * item.UnitMass;
            }
            return totalMass;
        }

        /// <summary>
        /// Get the quantity of a specific resource.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>Quantity of the resource</returns>
        public float GetQuantity(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId) || !Items.TryGetValue(resourceId, out var item))
                return 0;

            return item.Quantity;
        }
    }

    public class CargoItem
    {
        [JsonProperty("resource_id")]
        public required string ResourceId { get; set; }

        [JsonProperty("quantity")]
        public float Quantity { get; set; }

        [JsonProperty("unit_mass")]
        public float UnitMass { get; set; }

        [JsonProperty("unit_volume")]
        public float UnitVolume { get; set; }

        [JsonProperty("purchase_price")]
        public int PurchasePrice { get; set; }
    }
} 