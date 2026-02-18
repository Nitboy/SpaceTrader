using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    /// <summary>
    /// Represents the fuel production and consumption system across the universe.
    /// </summary>
    public class FuelSystem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("fuel_resources")]
        public List<string> FuelResourceIds { get; set; } = new List<string>();

        [JsonProperty("production_facilities")]
        public Dictionary<string, FuelProductionFacility> ProductionFacilities { get; set; } = new Dictionary<string, FuelProductionFacility>();

        [JsonProperty("consumption_rates")]
        public Dictionary<string, float> ShipTypeConsumptionRates { get; set; } = new Dictionary<string, float>();

        [JsonProperty("base_fuel_price")]
        public int BaseFuelPrice { get; set; } = 30;

        [JsonProperty("price_volatility")]
        public float PriceVolatility { get; set; } = 0.15f;

        [JsonProperty("total_production")]
        public float TotalProduction { get; set; }

        [JsonProperty("total_consumption")]
        public float TotalConsumption { get; set; }

        [JsonProperty("global_reserve")]
        public float GlobalReserve { get; set; }

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; }

        public FuelSystem()
        {
            Id = Guid.NewGuid().ToString();
            LastUpdated = DateTime.UtcNow;
        }

        /// <summary>
        /// Update the fuel production and consumption across the universe.
        /// </summary>
        /// <param name="deltaTime">Time elapsed since last update</param>
        public void Update(float deltaTime)
        {
            float newProduction = 0;
            float newConsumption = 0;
            
            // Update production facilities
            foreach (var facility in ProductionFacilities.Values)
            {
                facility.Update(deltaTime);
                newProduction += facility.CurrentOutput;
            }
            
            // Apply production to global reserve
            GlobalReserve += newProduction * deltaTime;
            
            // Apply consumption from global reserve
            float consumptionThisTick = TotalConsumption * deltaTime;
            
            if (GlobalReserve >= consumptionThisTick)
            {
                GlobalReserve -= consumptionThisTick;
                newConsumption = consumptionThisTick;
            }
            else
            {
                // Not enough fuel available
                newConsumption = GlobalReserve;
                GlobalReserve = 0;
                // TODO: Trigger fuel shortage event
            }
            
            // Update totals
            TotalProduction = newProduction;
            TotalConsumption = newConsumption;
            
            LastUpdated = DateTime.UtcNow;
        }

        /// <summary>
        /// Calculate the current global fuel price based on supply and demand.
        /// </summary>
        /// <returns>Current fuel price</returns>
        public int CalculateGlobalFuelPrice()
        {
            if (TotalProduction <= 0)
                return BaseFuelPrice * 3; // Extreme shortage
                
            float supplyDemandRatio = TotalConsumption / TotalProduction;
            
            // Calculate price multiplier
            float multiplier = 1.0f;
            
            if (supplyDemandRatio > 0.9f)
            {
                // High demand relative to production
                multiplier = 1.0f + (supplyDemandRatio - 0.9f) * 10.0f * (1.0f + PriceVolatility);
            }
            else if (supplyDemandRatio < 0.7f)
            {
                // Low demand relative to production
                multiplier = 1.0f - (0.7f - supplyDemandRatio) * 1.0f;
            }
            
            // Apply reserve factor
            float reserveRatio = GlobalReserve / (TotalProduction * 24.0f); // Reserve relative to a day's production
            
            if (reserveRatio < 1.0f)
            {
                // Low reserves
                multiplier *= (2.0f - reserveRatio);
            }
            else if (reserveRatio > 3.0f)
            {
                // High reserves
                multiplier *= (1.0f - (reserveRatio - 3.0f) * 0.1f);
            }
            
            // Clamp multiplier to reasonable range
            multiplier = Math.Clamp(multiplier, 0.5f, 5.0f);
            
            return (int)Math.Round(BaseFuelPrice * multiplier);
        }

        /// <summary>
        /// Calculate local fuel price at a specific market.
        /// </summary>
        /// <param name="marketId">Market ID</param>
        /// <param name="distance">Distance from nearest production facility</param>
        /// <returns>Local fuel price</returns>
        public int CalculateLocalFuelPrice(string marketId, float distance)
        {
            int globalPrice = CalculateGlobalFuelPrice();
            
            // Calculate transportation cost based on distance
            float transportCost = Math.Clamp(distance * 0.01f, 0, 1.0f);
            
            // Apply local modifiers
            float localMultiplier = 1.0f + transportCost;
            
            // Check if this market has a production facility
            if (ProductionFacilities.ContainsKey(marketId))
            {
                // Discount for local production
                localMultiplier *= 0.8f;
            }
            
            return (int)Math.Round(globalPrice * localMultiplier);
        }

        /// <summary>
        /// Add a new fuel production facility.
        /// </summary>
        /// <param name="marketId">Market ID where the facility is located</param>
        /// <param name="capacity">Production capacity</param>
        /// <param name="efficiency">Production efficiency</param>
        /// <returns>The created facility</returns>
        public FuelProductionFacility AddProductionFacility(string marketId, float capacity, float efficiency)
        {
            var facility = new FuelProductionFacility
            {
                MarketId = marketId,
                MaxCapacity = capacity,
                Efficiency = efficiency,
                CurrentOutput = capacity * efficiency
            };
            
            ProductionFacilities[marketId] = facility;
            
            // Update total production
            TotalProduction += facility.CurrentOutput;
            
            return facility;
        }

        /// <summary>
        /// Set the consumption rate for a ship type.
        /// </summary>
        /// <param name="shipType">Type of ship</param>
        /// <param name="rate">Consumption rate per tick</param>
        public void SetShipConsumptionRate(string shipType, float rate)
        {
            ShipTypeConsumptionRates[shipType] = rate;
        }

        /// <summary>
        /// Calculate fuel consumption for a specific ship.
        /// </summary>
        /// <param name="shipType">Type of ship</param>
        /// <param name="speed">Current speed</param>
        /// <param name="mass">Ship mass</param>
        /// <returns>Fuel consumption rate</returns>
        public float CalculateShipConsumption(string shipType, float speed, float mass)
        {
            if (!ShipTypeConsumptionRates.TryGetValue(shipType, out float baseRate))
            {
                baseRate = 1.0f; // Default consumption rate
            }
            
            // Adjust for speed (consumption grows with square of speed)
            float speedFactor = (speed * speed) / 100.0f;
            
            // Adjust for mass
            float massFactor = mass / 1000.0f;
            
            return baseRate * (1.0f + speedFactor) * (1.0f + massFactor);
        }
    }

    public class FuelProductionFacility
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("market_id")]
        public required string MarketId { get; set; }

        [JsonProperty("max_capacity")]
        public float MaxCapacity { get; set; }

        [JsonProperty("current_capacity")]
        public float CurrentCapacity { get; set; }

        [JsonProperty("efficiency")]
        public float Efficiency { get; set; } = 1.0f;

        [JsonProperty("current_output")]
        public float CurrentOutput { get; set; }

        [JsonProperty("operating_cost")]
        public float OperatingCost { get; set; }

        [JsonProperty("maintenance_level")]
        public float MaintenanceLevel { get; set; } = 1.0f;

        [JsonProperty("is_operational")]
        public bool IsOperational { get; set; } = true;

        [JsonProperty("raw_material_requirements")]
        public Dictionary<string, float> RawMaterialRequirements { get; set; } = new Dictionary<string, float>();

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public FuelProductionFacility()
        {
            Id = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Update the facility's production.
        /// </summary>
        /// <param name="deltaTime">Time elapsed since last update</param>
        public void Update(float deltaTime)
        {
            if (!IsOperational)
            {
                CurrentOutput = 0;
                return;
            }
            
            // Adjust capacity based on maintenance
            CurrentCapacity = MaxCapacity * MaintenanceLevel;
            
            // Calculate current output
            CurrentOutput = CurrentCapacity * Efficiency;
            
            LastUpdated = DateTime.UtcNow;
        }

        /// <summary>
        /// Calculate the operating cost of the facility.
        /// </summary>
        /// <returns>Operating cost per hour</returns>
        public float CalculateOperatingCost()
        {
            // Base cost scales with capacity
            float baseCost = MaxCapacity * 10.0f;
            
            // Add maintenance cost
            float maintenanceCost = baseCost * (MaintenanceLevel * 0.5f + 0.5f);
            
            // Efficiency improvements increase cost
            float efficiencyCost = baseCost * Math.Max(0, Efficiency - 1.0f) * 2.0f;
            
            return baseCost + maintenanceCost + efficiencyCost;
        }
    }
} 