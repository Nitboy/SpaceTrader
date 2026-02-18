using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Services.Convoy;

namespace EconomySimulationService.Services.Storage
{
    public class StorageMarketSimulator
    {
        private readonly ILogger<StorageMarketSimulator> _logger;
        private readonly Dictionary<string, decimal> _baseRates = new Dictionary<string, decimal>();
        private readonly ConvoyManager? _convoyManager;
        
        // Constants for market adjustments
        private const decimal PRE_CONVOY_MAX_SURGE_PERCENTAGE = 0.4m; // 40% maximum surge
        private const int PRE_CONVOY_SURGE_DAYS = 7; // Start surging prices 7 days before convoy
        private const decimal EMERGENCY_SURGE_MULTIPLIER = 3.0m; // 300% during emergencies
        private const decimal HIGH_UTILIZATION_THRESHOLD = 0.8m; // 80% facility utilization triggers price increase
        private const decimal HIGH_UTILIZATION_MULTIPLIER = 1.2m; // 20% increase for high utilization

        public DateTime ConvoyArrivalDate { get; set; } // For testing purposes

        public StorageMarketSimulator(ILogger<StorageMarketSimulator> logger, ConvoyManager? convoyManager = null)
        {
            _logger = logger;
            _convoyManager = convoyManager;
        }

        public void InitializeBaseRates(Dictionary<string, decimal> rates)
        {
            _baseRates.Clear();
            foreach (var rate in rates)
            {
                _baseRates.Add(rate.Key, rate.Value);
            }
            _logger.LogInformation($"Initialized {_baseRates.Count} base storage rates");
        }

        public decimal GetBaseRate(string facilityId, string spaceType)
        {
            string key = $"{facilityId}_{spaceType}";
            if (_baseRates.TryGetValue(key, out var rate))
            {
                return rate;
            }
            
            _logger.LogWarning($"Base rate not found for {key}, returning default value");
            return 0m;
        }

        public decimal GetCurrentRate(string facilityId, string spaceType, DateTime date)
        {
            decimal baseRate = GetBaseRate(facilityId, spaceType);
            return AdjustStorageCost(baseRate, facilityId, string.Empty, spaceType, date);
        }

        public decimal AdjustStorageCost(decimal baseCost, string facilityId, string location, string spaceType, DateTime date)
        {
            decimal adjustedCost = baseCost;
            
            // Apply pre-convoy surge pricing if applicable
            adjustedCost = ApplyConvoySurgePricing(adjustedCost, date, location);
            
            // Apply facility utilization pricing
            adjustedCost = ApplyUtilizationPricing(adjustedCost, facilityId);
            
            // Apply emergency pricing if applicable
            adjustedCost = ApplyEmergencyPricing(adjustedCost, location, date);
            
            // Apply seasonal adjustments
            adjustedCost = ApplySeasonalAdjustments(adjustedCost, date);
            
            _logger.LogDebug($"Adjusted storage cost for {facilityId}/{spaceType}: {baseCost} -> {adjustedCost}");
            return adjustedCost;
        }

        private decimal ApplyConvoySurgePricing(decimal cost, DateTime date, string location)
        {
            // Get next convoy arrival date - either from ConvoyManager or use the property for testing
            DateTime nextConvoyDate = _convoyManager != null 
                ? _convoyManager.GetNextConvoyArrival(location)
                : ConvoyArrivalDate;
            
            if (nextConvoyDate == DateTime.MinValue)
            {
                // No convoy scheduled
                return cost;
            }

            // Calculate days until convoy arrival
            int daysUntilConvoy = (int)(nextConvoyDate - date).TotalDays;
            
            // Apply surge pricing based on proximity to convoy arrival
            if (daysUntilConvoy >= 0 && daysUntilConvoy <= PRE_CONVOY_SURGE_DAYS)
            {
                // Surge increases as we get closer to convoy arrival
                decimal surgeFactor = 1.0m + (PRE_CONVOY_MAX_SURGE_PERCENTAGE * (1.0m - (decimal)daysUntilConvoy / PRE_CONVOY_SURGE_DAYS));
                return cost * surgeFactor;
            }
            
            return cost;
        }

        private decimal ApplyUtilizationPricing(decimal cost, string facilityId)
        {
            // This would typically retrieve the current utilization from a data store
            // For now, we'll use a placeholder method
            decimal utilizationRate = GetFacilityUtilization(facilityId);
            
            if (utilizationRate >= HIGH_UTILIZATION_THRESHOLD)
            {
                // Apply scaling multiplier based on how full the facility is
                decimal utilizationFactor = 1.0m + ((utilizationRate - HIGH_UTILIZATION_THRESHOLD) * HIGH_UTILIZATION_MULTIPLIER);
                return cost * utilizationFactor;
            }
            
            return cost;
        }

        private decimal GetFacilityUtilization(string facilityId)
        {
            // Placeholder - in a real implementation, this would query the current utilization
            // For now, return a random value between 0.5 and 0.95
            Random random = new Random(facilityId.GetHashCode());
            return 0.5m + (decimal)(random.NextDouble() * 0.45);
        }

        private decimal ApplyEmergencyPricing(decimal cost, string location, DateTime date)
        {
            // Check if there's an active emergency in this location
            if (IsEmergencyActive(location, date))
            {
                return cost * EMERGENCY_SURGE_MULTIPLIER;
            }
            
            return cost;
        }

        private bool IsEmergencyActive(string location, DateTime date)
        {
            // Placeholder - in a real implementation, this would query active events
            // For now, return false (no emergency)
            return false;
        }

        private decimal ApplySeasonalAdjustments(decimal cost, DateTime date)
        {
            // Apply minor seasonal adjustments based on time of year
            // This is a simplified version - in reality, this might be more complex
            
            // Small fluctuation based on month (±5%)
            int month = date.Month;
            decimal seasonalFactor = 1.0m + ((month % 6) - 2.5m) / 50m; // Range: 0.95 to 1.05
            
            return cost * seasonalFactor;
        }

        // Additional methods for market simulation
        
        public void SimulateMarketDay(DateTime date)
        {
            // Simulate daily market changes affecting storage rates
            foreach (var key in _baseRates.Keys.ToList())
            {
                // Apply small random fluctuations (±2%)
                Random random = new Random((key + date.ToString()).GetHashCode());
                decimal randomFactor = 0.98m + (decimal)(random.NextDouble() * 0.04);
                _baseRates[key] *= randomFactor;
                
                // Normalize rates to prevent extreme drift over time
                if (_baseRates[key] < 0.5m) _baseRates[key] = 0.5m;
                if (_baseRates[key] > 50.0m) _baseRates[key] = 50.0m;
            }
            
            _logger.LogDebug($"Simulated market changes for {date.ToShortDateString()}");
        }

        public void ApplyMarketEvent(string eventType, string[] affectedLocations, decimal impactFactor)
        {
            // Apply a significant market event affecting storage rates in specific locations
            foreach (var key in _baseRates.Keys.ToList())
            {
                string facility = key.Split('_')[0];
                
                // Check if this facility is in an affected location
                if (affectedLocations.Any(loc => facility.Contains(loc)))
                {
                    _baseRates[key] *= impactFactor;
                    _logger.LogInformation($"Applied market event '{eventType}' to {key}: multiplier {impactFactor}");
                }
            }
        }

        public Dictionary<string, decimal> GetStoragePriceForecast(string facilityId, string spaceType, int daysToForecast)
        {
            var forecast = new Dictionary<string, decimal>();
            DateTime today = DateTime.Now;
            
            for (int day = 0; day < daysToForecast; day++)
            {
                DateTime forecastDate = today.AddDays(day);
                decimal forecastedRate = GetCurrentRate(facilityId, spaceType, forecastDate);
                forecast.Add(forecastDate.ToShortDateString(), forecastedRate);
            }
            
            return forecast;
        }
    }
} 