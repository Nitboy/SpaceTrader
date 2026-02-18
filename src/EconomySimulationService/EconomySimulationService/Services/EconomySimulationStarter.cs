using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Services.Storage;
using EconomySimulationService.Services.Convoy;

namespace EconomySimulationService.Services
{
    public class EconomySimulationStarter
    {
        private readonly ILogger<EconomySimulationStarter> _logger;
        private readonly StorageFacilityManager _storageFacilityManager;
        private readonly StorageMarketSimulator _storageMarketSimulator;
        private readonly ConvoyManager _convoyManager;
        
        public EconomySimulationStarter(
            ILogger<EconomySimulationStarter> logger,
            StorageFacilityManager storageFacilityManager,
            StorageMarketSimulator storageMarketSimulator,
            ConvoyManager convoyManager)
        {
            _logger = logger;
            _storageFacilityManager = storageFacilityManager;
            _storageMarketSimulator = storageMarketSimulator;
            _convoyManager = convoyManager;
        }
        
        public async Task InitializeEconomyAsync()
        {
            try
            {
                _logger.LogInformation("Starting economy simulation system initialization");
                
                // Initialize storage facilities
                await _storageFacilityManager.InitializeAsync("config/storage_facilities.json");
                
                // Initialize convoy system
                await _convoyManager.InitializeAsync();
                
                // Initialize storage market simulator with base rates
                var baseRates = CreateInitialStorageRates();
                _storageMarketSimulator.InitializeBaseRates(baseRates);
                
                // Connect services
                WireUpServices();
                
                _logger.LogInformation("Economy simulation system initialization completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize economy simulation system");
                throw;
            }
        }
        
        private Dictionary<string, decimal> CreateInitialStorageRates()
        {
            var rates = new Dictionary<string, decimal>();
            
            // Add rates for all facilities
            foreach (var facility in _storageFacilityManager.GetAllFacilities())
            {
                foreach (var rateType in facility.RatesByType.Keys)
                {
                    string key = $"{facility.Id}_{rateType}";
                    decimal baseRate = facility.RatesByType[rateType].BaseRate;
                    rates.Add(key, baseRate);
                }
            }
            
            return rates;
        }
        
        private void WireUpServices()
        {
            // This would connect event handlers between services
            // For example, convoy arrival events would trigger storage market changes
            
            // This is a placeholder for the actual implementation
            _logger.LogInformation("Wiring up service communication");
            
            // Example of connecting services (would be implemented with real event handlers)
            // _convoyManager.OnConvoyArrival += _storageMarketSimulator.HandleConvoyArrival;
            // _convoyManager.OnConvoyDeparture += _storageMarketSimulator.HandleConvoyDeparture;
        }
        
        public void StartSimulation()
        {
            _logger.LogInformation("Starting economy simulation");
            
            // This would start the simulation loop, typically on a separate thread
            // For now, it's just a placeholder
            
            _logger.LogInformation("Economy simulation started");
        }
        
        public void StopSimulation()
        {
            _logger.LogInformation("Stopping economy simulation");
            
            // This would stop the simulation loop
            // For now, it's just a placeholder
            
            _logger.LogInformation("Economy simulation stopped");
        }
    }
} 