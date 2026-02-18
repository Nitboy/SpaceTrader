using System.Text.Json.Serialization;

namespace UniverseService.Configuration
{
    /// <summary>
    /// Configuration for ship fuel costs
    /// </summary>
    public class FuelCostConfig
    {
        public Dictionary<string, ShipTypeFuelCost> ShipTypes { get; set; } = new();
        
        /// <summary>
        /// Get fuel cost for a specific ship type
        /// </summary>
        public ShipTypeFuelCost GetFuelCost(string shipType)
        {
            return ShipTypes.TryGetValue(shipType, out var cost) ? cost : ShipTypes["Default"];
        }
    }

    /// <summary>
    /// Fuel cost configuration for a specific ship type
    /// </summary>
    public class ShipTypeFuelCost
    {
        [JsonPropertyName("singleAxis")]
        public int SingleAxis { get; set; }
        
        [JsonPropertyName("dualAxis")]
        public int DualAxis { get; set; }
        
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }
} 