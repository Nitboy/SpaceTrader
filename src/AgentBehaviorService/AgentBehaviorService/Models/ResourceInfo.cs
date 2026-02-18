using System;
using System.Collections.Generic;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Information about a resource in the market
    /// </summary>
    public class ResourceInfo
    {
        /// <summary>
        /// The unique identifier for this resource
        /// </summary>
        public string Id { get; set; } = string.Empty;
        
        /// <summary>
        /// The name of the resource
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// The current market price
        /// </summary>
        public decimal CurrentMarketPrice { get; set; }
        
        /// <summary>
        /// The average price over the last 30 days
        /// </summary>
        public decimal AveragePrice { get; set; }
        
        /// <summary>
        /// The highest price recorded in the last 30 days
        /// </summary>
        public decimal HighPrice { get; set; }
        
        /// <summary>
        /// The lowest price recorded in the last 30 days
        /// </summary>
        public decimal LowPrice { get; set; }
        
        /// <summary>
        /// The current supply level (0.0 to 1.0, where 1.0 is abundant)
        /// </summary>
        public double SupplyLevel { get; set; }
        
        /// <summary>
        /// The current demand level (0.0 to 1.0, where 1.0 is high demand)
        /// </summary>
        public double DemandLevel { get; set; }
        
        /// <summary>
        /// The price volatility (standard deviation of price changes)
        /// </summary>
        public decimal Volatility { get; set; }
        
        /// <summary>
        /// The resource category (e.g., "Metal", "Organic", "Technology")
        /// </summary>
        public string Category { get; set; } = string.Empty;
        
        /// <summary>
        /// The storage requirements for this resource
        /// </summary>
        public string StorageType { get; set; } = "Standard";
        
        /// <summary>
        /// Whether this resource is perishable
        /// </summary>
        public bool IsPerishable { get; set; }
        
        /// <summary>
        /// The shelf life in days (if perishable)
        /// </summary>
        public int ShelfLifeDays { get; set; }
        
        /// <summary>
        /// Historical price data
        /// </summary>
        public List<PriceDataPoint> PriceHistory { get; set; } = new();
        
        /// <summary>
        /// Predicted future price trend (multiplier, e.g., 1.2 = 20% increase expected)
        /// </summary>
        public decimal PriceTrend { get; set; } = 1.0m; // 1.0 = stable, >1.0 = rising, <1.0 = falling
        
        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
    
    /// <summary>
    /// A point-in-time price data entry
    /// </summary>
    public class PriceDataPoint
    {
        /// <summary>
        /// The timestamp of this price point
        /// </summary>
        public DateTime Timestamp { get; set; }
        
        /// <summary>
        /// The price at this time
        /// </summary>
        public decimal Price { get; set; }
        
        /// <summary>
        /// The trading volume at this time
        /// </summary>
        public int Volume { get; set; }
    }
} 