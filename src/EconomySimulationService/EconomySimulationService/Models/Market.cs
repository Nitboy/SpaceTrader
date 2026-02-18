using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    /// <summary>
    /// Represents a market at a celestial body where resources are bought and sold.
    /// </summary>
    public class Market
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("celestial_body_id")]
        public required string CelestialBodyId { get; set; }

        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("market_type")]
        public MarketType MarketType { get; set; }

        [JsonProperty("size")]
        public MarketSize Size { get; set; }

        [JsonProperty("specialization")]
        public required string Specialization { get; set; }

        [JsonProperty("controlling_faction")]
        public required string ControllingFaction { get; set; }

        [JsonProperty("tax_rate")]
        public float TaxRate { get; set; }

        [JsonProperty("price_modifiers")]
        public Dictionary<string, float> PriceModifiers { get; set; } = [];

        [JsonProperty("available_resources")]
        public Dictionary<string, MarketResource> AvailableResources { get; set; } = [];

        [JsonProperty("trade_volume")]
        public Dictionary<string, TradeVolumeData> TradeVolume { get; set; } = [];

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; }

        public Market()
        {
            Id = Guid.NewGuid().ToString();
            LastUpdated = DateTime.UtcNow;
        }

        /// <summary>
        /// Get the current price of a resource at this market.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <param name="isBuying">True if agent is buying from market, false if selling to market</param>
        /// <returns>Current price or -1 if not available</returns>
        public int GetResourcePrice(string resourceId, bool isBuying)
        {
            if (!AvailableResources.TryGetValue(resourceId, out var marketResource))
                return -1;

            var basePrice = marketResource.BasePrice;
            var priceMultiplier = marketResource.PriceMultiplier;
            
            // Apply market-specific modifier
            if (PriceModifiers.TryGetValue(resourceId, out var modifier))
                priceMultiplier *= modifier;
                
            // Add spread for buy/sell difference
            float spread = 0.05f; // 5% spread between buy and sell
            
            if (isBuying)
                priceMultiplier *= (1 + spread);
            else
                priceMultiplier *= (1 - spread);
                
            // Apply tax
            if (isBuying)
                priceMultiplier *= (1 + TaxRate);
                
            return (int)Math.Round(basePrice * priceMultiplier);
        }

        /// <summary>
        /// Update the supply of a resource at this market.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <param name="quantity">Change in quantity (positive for increase, negative for decrease)</param>
        /// <returns>True if update was successful</returns>
        public bool UpdateSupply(string resourceId, float quantity)
        {
            if (!AvailableResources.TryGetValue(resourceId, out var resource))
                return false;

            resource.Supply += quantity;
            
            // Ensure supply doesn't go below zero
            if (resource.Supply < 0)
                resource.Supply = 0;
                
            // Update price multiplier based on supply and demand
            resource.PriceMultiplier = resource.CalculatePriceMultiplier();
            
            // Update trade volume
            if (!TradeVolume.TryGetValue(resourceId, out var volumeData))
            {
                volumeData = new TradeVolumeData();
                TradeVolume[resourceId] = volumeData;
            }
            
            if (quantity > 0)
                volumeData.IncomingVolume += quantity;
            else
                volumeData.OutgoingVolume += Math.Abs(quantity);
                
            LastUpdated = DateTime.UtcNow;
            
            return true;
        }

        /// <summary>
        /// Update the demand of a resource at this market.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <param name="quantity">Change in quantity (positive for increase, negative for decrease)</param>
        /// <returns>True if update was successful</returns>
        public bool UpdateDemand(string resourceId, float quantity)
        {
            if (!AvailableResources.TryGetValue(resourceId, out var resource))
                return false;

            resource.Demand += quantity;
            
            // Ensure demand doesn't go below zero
            if (resource.Demand < 0)
                resource.Demand = 0;
                
            // Update price multiplier based on supply and demand
            resource.PriceMultiplier = resource.CalculatePriceMultiplier();
            
            LastUpdated = DateTime.UtcNow;
            
            return true;
        }

        /// <summary>
        /// Get the total value of all resources at this market.
        /// </summary>
        /// <returns>Total market value</returns>
        public long GetTotalMarketValue()
        {
            long totalValue = 0;
            
            foreach (var resource in AvailableResources.Values)
            {
                totalValue += (long)(resource.Supply * resource.BasePrice * resource.PriceMultiplier);
            }
            
            return totalValue;
        }

        /// <summary>
        /// Get the most profitable resources to buy at this market.
        /// </summary>
        /// <param name="count">Number of resources to return</param>
        /// <returns>List of resource IDs ordered by profitability</returns>
        public List<string> GetMostProfitableToBuy(int count)
        {
            return AvailableResources
                .Where(r => r.Value.Supply > 0)
                .OrderBy(r => r.Value.BasePrice * r.Value.PriceMultiplier)
                .Take(count)
                .Select(r => r.Key)
                .ToList();
        }

        /// <summary>
        /// Get the most profitable resources to sell at this market.
        /// </summary>
        /// <param name="count">Number of resources to return</param>
        /// <returns>List of resource IDs ordered by profitability</returns>
        public List<string> GetMostProfitableToSell(int count)
        {
            return AvailableResources
                .Where(r => r.Value.Demand > 0)
                .OrderByDescending(r => r.Value.BasePrice * r.Value.PriceMultiplier)
                .Take(count)
                .Select(r => r.Key)
                .ToList();
        }
    }

    public class MarketResource
    {
        [JsonProperty("resource_id")]
        public required string ResourceId { get; set; }

        [JsonProperty("base_price")]
        public int BasePrice { get; set; }

        [JsonProperty("price_multiplier")]
        public float PriceMultiplier { get; set; } = 1.0f;

        [JsonProperty("supply")]
        public float Supply { get; set; }

        [JsonProperty("demand")]
        public float Demand { get; set; }

        [JsonProperty("production_rate")]
        public float ProductionRate { get; set; }

        [JsonProperty("consumption_rate")]
        public float ConsumptionRate { get; set; }

        [JsonProperty("min_price")]
        public int MinPrice { get; set; }

        [JsonProperty("max_price")]
        public int MaxPrice { get; set; }

        [JsonProperty("volatility")]
        public float Volatility { get; set; } = 0.1f;

        [JsonProperty("last_price_update")]
        public DateTime LastPriceUpdate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Calculate the price multiplier based on supply and demand.
        /// </summary>
        /// <returns>The calculated price multiplier</returns>
        public float CalculatePriceMultiplier()
        {
            if (Supply <= 0)
                return 2.0f + Volatility; // Extreme scarcity

            float supplyDemandRatio = Demand / Supply;
            
            // Base adjustment centered around 1.0
            float adjustment = supplyDemandRatio;
            
            // Apply volatility
            adjustment = 1.0f + ((adjustment - 1.0f) * (1.0f + Volatility));
            
            // Clamp the result to a reasonable range
            return Math.Clamp(adjustment, 0.5f, 3.0f);
        }
    }

    public class TradeVolumeData
    {
        [JsonProperty("incoming_volume")]
        public float IncomingVolume { get; set; }

        [JsonProperty("outgoing_volume")]
        public float OutgoingVolume { get; set; }

        [JsonProperty("total_transactions")]
        public int TotalTransactions { get; set; }

        [JsonProperty("last_transaction_time")]
        public DateTime LastTransactionTime { get; set; } = DateTime.UtcNow;
    }

    public enum MarketType
    {
        General,
        Industrial,
        Agricultural,
        Mining,
        HighTech,
        Military,
        Black
    }

    public enum MarketSize
    {
        Small,
        Medium,
        Large,
        Huge
    }
} 