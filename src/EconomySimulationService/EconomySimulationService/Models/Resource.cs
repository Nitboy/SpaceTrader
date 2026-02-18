using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    /// <summary>
    /// Represents a resource in the economy simulation.
    /// </summary>
    public class Resource
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("base_price")]
        public int BasePrice { get; set; }

        [JsonProperty("price_volatility")]
        public float PriceVolatility { get; set; }

        [JsonProperty("unit_mass")]
        public float UnitMass { get; set; }

        [JsonProperty("unit_volume")]
        public float UnitVolume { get; set; }

        [JsonProperty("is_fuel")]
        public bool IsFuel { get; set; }

        [JsonProperty("category")]
        public ResourceCategory Category { get; set; }

        [JsonProperty("description")]
        public required string Description { get; set; }

        [JsonProperty("production_difficulty")]
        public float ProductionDifficulty { get; set; }

        [JsonProperty("primary_producers")]
        public List<string> PrimaryProducers { get; set; } = [];

        [JsonProperty("primary_consumers")]
        public List<string> PrimaryConsumers { get; set; } = [];

        [JsonProperty("processing_requirements")]
        public Dictionary<string, float> ProcessingRequirements { get; set; } = [];

        public Resource()
        {
            Id = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Calculate a price adjustment based on supply and demand.
        /// </summary>
        /// <param name="supply">Available supply of the resource</param>
        /// <param name="demand">Current demand for the resource</param>
        /// <returns>Price multiplier based on supply/demand balance</returns>
        public float CalculatePriceMultiplier(float supply, float demand)
        {
            if (supply <= 0)
                return 2.0f + PriceVolatility; // Extreme scarcity

            float supplyDemandRatio = demand / supply;
            
            // Base adjustment centered around 1.0
            float adjustment = supplyDemandRatio;
            
            // Apply volatility to make some resources more sensitive to market changes
            adjustment = 1.0f + ((adjustment - 1.0f) * (1.0f + PriceVolatility));
            
            // Clamp the result to a reasonable range
            return Math.Clamp(adjustment, 0.5f, 3.0f);
        }
    }

    public enum ResourceCategory
    {
        RawMaterial,
        ProcessedMaterial,
        AdvancedMaterial,
        Consumer,
        Industrial,
        Luxury,
        Military,
        Fuel,
        Food,
        Medical
    }
} 