using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Represents a ship's cargo hold with resources.
    /// </summary>
    public class Cargo
    {
        /// <summary>
        /// Dictionary of resources stored in the cargo hold (resource type -> amount)
        /// </summary>
        [JsonProperty("resources")]
        public Dictionary<string, float> Resources { get; set; }

        /// <summary>
        /// Creates a new empty cargo hold
        /// </summary>
        public Cargo()
        {
            Resources = new Dictionary<string, float>();
        }

        /// <summary>
        /// Add a resource to the cargo hold
        /// </summary>
        /// <param name="resourceType">Type of resource to add</param>
        /// <param name="amount">Amount to add</param>
        /// <returns>True if the resource was added successfully</returns>
        public bool AddResource(string resourceType, float amount)
        {
            if (amount <= 0)
                return false;

            if (Resources.ContainsKey(resourceType))
            {
                Resources[resourceType] += amount;
            }
            else
            {
                Resources[resourceType] = amount;
            }

            return true;
        }

        /// <summary>
        /// Remove a resource from the cargo hold
        /// </summary>
        /// <param name="resourceType">Type of resource to remove</param>
        /// <param name="amount">Amount to remove</param>
        /// <returns>True if the resource was removed successfully</returns>
        public bool RemoveResource(string resourceType, float amount)
        {
            if (amount <= 0 || !Resources.ContainsKey(resourceType) || Resources[resourceType] < amount)
                return false;

            Resources[resourceType] -= amount;

            // Remove the entry if the amount is zero
            if (Resources[resourceType] <= 0)
            {
                Resources.Remove(resourceType);
            }

            return true;
        }

        /// <summary>
        /// Get the amount of a specific resource in the cargo hold
        /// </summary>
        /// <param name="resourceType">Type of resource to check</param>
        /// <returns>Amount of the resource, or 0 if not present</returns>
        public float GetResourceAmount(string resourceType)
        {
            return Resources.TryGetValue(resourceType, out float amount) ? amount : 0;
        }

        /// <summary>
        /// Check if the cargo hold has a specific resource
        /// </summary>
        /// <param name="resourceType">Type of resource to check</param>
        /// <returns>True if the resource is present in any amount</returns>
        public bool HasResource(string resourceType)
        {
            return Resources.ContainsKey(resourceType) && Resources[resourceType] > 0;
        }

        /// <summary>
        /// Get the total amount of all resources in the cargo hold
        /// </summary>
        /// <returns>Total amount of all resources</returns>
        public float GetTotalAmount()
        {
            return Resources.Values.Sum();
        }

        /// <summary>
        /// Calculate the value of the cargo based on a price dictionary
        /// </summary>
        /// <param name="prices">Dictionary of resource prices</param>
        /// <returns>Total value of the cargo</returns>
        public float CalculateValue(Dictionary<string, int> prices)
        {
            float totalValue = 0;

            foreach (var resource in Resources)
            {
                if (prices.TryGetValue(resource.Key, out int price))
                {
                    totalValue += resource.Value * price;
                }
            }

            return totalValue;
        }

        /// <summary>
        /// Check if the cargo hold is empty
        /// </summary>
        /// <returns>True if no resources are present</returns>
        public bool IsEmpty()
        {
            return !Resources.Any() || Resources.Values.All(v => v <= 0);
        }

        /// <summary>
        /// Clear all resources from the cargo hold
        /// </summary>
        public void Clear()
        {
            Resources.Clear();
        }

        /// <summary>
        /// Get a string representation of the cargo contents
        /// </summary>
        public override string ToString()
        {
            if (IsEmpty())
                return "Empty cargo";

            return string.Join(", ", Resources.Select(r => $"{r.Key}: {r.Value}"));
        }
    }
} 