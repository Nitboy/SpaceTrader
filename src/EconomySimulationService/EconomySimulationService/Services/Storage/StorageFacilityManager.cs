using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EconomySimulationService.Models.Storage;
using Microsoft.Extensions.Logging;

namespace EconomySimulationService.Services.Storage
{
    public class StorageFacilityManager
    {
        private readonly ILogger<StorageFacilityManager> _logger;
        private readonly Dictionary<string, StorageFacility> _facilities = new Dictionary<string, StorageFacility>();
        private readonly StorageMarketSimulator _marketSimulator;

        public StorageFacilityManager(ILogger<StorageFacilityManager> logger, StorageMarketSimulator marketSimulator)
        {
            _logger = logger;
            _marketSimulator = marketSimulator;
        }

        public async Task InitializeAsync(string configPath)
        {
            try
            {
                // Load storage facility configurations
                var facilities = await LoadFacilityConfigurationsAsync(configPath);
                
                foreach (var facility in facilities)
                {
                    _facilities.Add(facility.Id, facility);
                    _logger.LogInformation($"Initialized storage facility: {facility.Name} with {facility.TotalCapacity} capacity");
                }

                _logger.LogInformation($"Successfully initialized {_facilities.Count} storage facilities");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize storage facilities");
                throw;
            }
        }

        private Task<List<StorageFacility>> LoadFacilityConfigurationsAsync(string configPath)
        {
            // TODO: Implement loading from configuration file
            // This is a placeholder that creates demo facilities
            
            var demoFacilities = new List<StorageFacility>
            {
                CreateStationThetaFacility(),
                CreateVaraeCentralDepot(),
                CreateOrbitalRelayStorage(),
                CreateDeepBeltCache()
            };

            return Task.FromResult(demoFacilities);
        }

        private StorageFacility CreateStationThetaFacility()
        {
            var facility = new StorageFacility
            {
                Id = "station_theta_warehouse",
                Name = "Station Theta Warehousing Complex",
                Location = "Station Theta",
                OwningEntity = "Traders Guild",
                SecurityLevel = "Premium",
                TotalCapacity = 45000,
                AvailableCapacity = 45000
            };

            // Add rate types
            facility.RatesByType.Add("Premium", new StorageRate 
            { 
                SpaceType = "Premium", 
                BaseRate = 15.0m,
                MaterialSurcharges = new Dictionary<string, decimal>
                {
                    { "Platinum", 8.0m },
                    { "Gold", 7.0m },
                    { "Antimatter", 15.0m }
                },
                VolumeDiscounts = new List<VolumeDiscount>
                {
                    new VolumeDiscount { MinimumUnits = 5000, DiscountPercentage = 0.10m },
                    new VolumeDiscount { MinimumUnits = 10000, DiscountPercentage = 0.15m },
                    new VolumeDiscount { MinimumUnits = 20000, DiscountPercentage = 0.20m }
                },
                DurationDiscounts = new List<DurationDiscount>
                {
                    new DurationDiscount { MinimumDays = 30, DiscountPercentage = 0.05m },
                    new DurationDiscount { MinimumDays = 90, DiscountPercentage = 0.10m },
                    new DurationDiscount { MinimumDays = 180, DiscountPercentage = 0.15m }
                }
            });

            facility.RatesByType.Add("Standard", new StorageRate 
            { 
                SpaceType = "Standard", 
                BaseRate = 8.0m,
                MaterialSurcharges = new Dictionary<string, decimal>
                {
                    { "Platinum", 5.0m },
                    { "Gold", 4.0m },
                    { "Antimatter", 10.0m }
                },
                VolumeDiscounts = new List<VolumeDiscount>
                {
                    new VolumeDiscount { MinimumUnits = 5000, DiscountPercentage = 0.08m },
                    new VolumeDiscount { MinimumUnits = 10000, DiscountPercentage = 0.12m },
                    new VolumeDiscount { MinimumUnits = 20000, DiscountPercentage = 0.18m }
                },
                DurationDiscounts = new List<DurationDiscount>
                {
                    new DurationDiscount { MinimumDays = 30, DiscountPercentage = 0.05m },
                    new DurationDiscount { MinimumDays = 90, DiscountPercentage = 0.08m },
                    new DurationDiscount { MinimumDays = 180, DiscountPercentage = 0.12m }
                }
            });

            facility.RatesByType.Add("Bulk", new StorageRate 
            { 
                SpaceType = "Bulk", 
                BaseRate = 4.0m,
                VolumeDiscounts = new List<VolumeDiscount>
                {
                    new VolumeDiscount { MinimumUnits = 10000, DiscountPercentage = 0.05m },
                    new VolumeDiscount { MinimumUnits = 20000, DiscountPercentage = 0.10m },
                    new VolumeDiscount { MinimumUnits = 30000, DiscountPercentage = 0.15m }
                },
                DurationDiscounts = new List<DurationDiscount>
                {
                    new DurationDiscount { MinimumDays = 30, DiscountPercentage = 0.03m },
                    new DurationDiscount { MinimumDays = 90, DiscountPercentage = 0.07m },
                    new DurationDiscount { MinimumDays = 180, DiscountPercentage = 0.10m }
                }
            });

            // Add features
            facility.Features.Add(new StorageFeature 
            { 
                Name = "SecurityEnhancement",
                Description = "Armed guards and advanced security for high-value items",
                AdditionalCostPerUnit = 10.0m,
                IsBasicService = false
            });

            facility.Features.Add(new StorageFeature 
            { 
                Name = "ClimatizedStorage",
                Description = "Temperature and humidity controlled storage",
                AdditionalCostPerUnit = 5.0m,
                IsBasicService = false
            });

            facility.Features.Add(new StorageFeature 
            { 
                Name = "AutomatedRetrieval",
                Description = "Automated sorting and retrieval system",
                AdditionalCostPerUnit = 3.0m,
                IsBasicService = false
            });

            facility.Features.Add(new StorageFeature 
            { 
                Name = "BasicInsurance",
                Description = "Basic coverage for stored goods",
                AdditionalCostPerUnit = 0.0m,
                IsBasicService = true
            });

            return facility;
        }

        private StorageFacility CreateVaraeCentralDepot()
        {
            var facility = new StorageFacility
            {
                Id = "varae_central_depot",
                Name = "Varae Central Depot",
                Location = "Varae",
                OwningEntity = "Voxacore Systems",
                SecurityLevel = "High",
                TotalCapacity = 30000,
                AvailableCapacity = 30000
            };

            // Add rate types (simplified for brevity)
            facility.RatesByType.Add("Premium", new StorageRate { SpaceType = "Premium", BaseRate = 10.0m });
            facility.RatesByType.Add("Standard", new StorageRate { SpaceType = "Standard", BaseRate = 6.0m });
            facility.RatesByType.Add("Bulk", new StorageRate { SpaceType = "Bulk", BaseRate = 3.0m });

            // Add features
            facility.Features.Add(new StorageFeature 
            { 
                Name = "AgriculturalPreservation",
                Description = "Specialized storage for agricultural products",
                AdditionalCostPerUnit = 4.0m,
                IsBasicService = false
            });

            return facility;
        }

        private StorageFacility CreateOrbitalRelayStorage()
        {
            var facility = new StorageFacility
            {
                Id = "orbital_relay_3_storage",
                Name = "Orbital Relay-3 Storage Array",
                Location = "Orbital Relay-3",
                OwningEntity = "Guild Coalition",
                SecurityLevel = "Medium",
                TotalCapacity = 15000,
                AvailableCapacity = 15000
            };

            // Add rate types (simplified for brevity)
            facility.RatesByType.Add("Premium", new StorageRate { SpaceType = "Premium", BaseRate = 8.0m });
            facility.RatesByType.Add("Standard", new StorageRate { SpaceType = "Standard", BaseRate = 5.0m });
            facility.RatesByType.Add("Bulk", new StorageRate { SpaceType = "Bulk", BaseRate = 2.0m });

            return facility;
        }

        private StorageFacility CreateDeepBeltCache()
        {
            var facility = new StorageFacility
            {
                Id = "deep_belt_cache",
                Name = "Deep Belt Caches",
                Location = "Duren's Belt",
                OwningEntity = "Mixed Ownership",
                SecurityLevel = "Low",
                TotalCapacity = 10000,
                AvailableCapacity = 10000
            };

            // Add rate types (simplified for brevity)
            facility.RatesByType.Add("Standard", new StorageRate { SpaceType = "Standard", BaseRate = 3.0m });
            facility.RatesByType.Add("Bulk", new StorageRate { SpaceType = "Bulk", BaseRate = 1.0m });

            return facility;
        }

        public StorageFacility? GetFacility(string facilityId)
        {
            if (_facilities.TryGetValue(facilityId, out var facility))
            {
                return facility;
            }

            _logger.LogWarning($"Requested facility '{facilityId}' not found");
            return null;
        }

        public List<StorageFacility> GetAllFacilities()
        {
            return _facilities.Values.ToList();
        }

        public List<StorageFacility> GetFacilitiesByLocation(string location)
        {
            return _facilities.Values.Where(f => f.Location == location).ToList();
        }

        public List<StorageFacility> GetFacilitiesByEntity(string entity)
        {
            return _facilities.Values.Where(f => f.OwningEntity == entity).ToList();
        }

        public decimal GetCurrentRate(string facilityId, string resourceType, string spaceType, int amount, DateTime date)
        {
            var facility = GetFacility(facilityId);
            if (facility == null)
            {
                throw new ArgumentException($"Facility with ID '{facilityId}' not found");
            }

            // Calculate the base cost from the facility's rate structure
            decimal baseCost = facility.CalculateStorageCost(resourceType, spaceType, amount);

            // Apply market simulator adjustments (e.g., pre-convoy surge pricing)
            decimal adjustedCost = _marketSimulator.AdjustStorageCost(
                baseCost, 
                facilityId, 
                facility.Location, 
                spaceType, 
                date);

            return adjustedCost;
        }

        public bool ReserveFacilityCapacity(string facilityId, int amount)
        {
            var facility = GetFacility(facilityId);
            if (facility == null)
            {
                _logger.LogWarning($"Cannot reserve capacity: Facility '{facilityId}' not found");
                return false;
            }

            if (facility.AvailableCapacity < amount)
            {
                _logger.LogWarning($"Cannot reserve {amount} units at '{facility.Name}': Only {facility.AvailableCapacity} available");
                return false;
            }

            facility.AvailableCapacity -= amount;
            _logger.LogInformation($"Reserved {amount} units at '{facility.Name}'. Remaining capacity: {facility.AvailableCapacity}");
            return true;
        }

        public bool ReleaseFacilityCapacity(string facilityId, int amount)
        {
            var facility = GetFacility(facilityId);
            if (facility == null)
            {
                _logger.LogWarning($"Cannot release capacity: Facility '{facilityId}' not found");
                return false;
            }

            facility.AvailableCapacity += amount;
            if (facility.AvailableCapacity > facility.TotalCapacity)
            {
                _logger.LogWarning($"Capacity adjustment for '{facility.Name}' resulted in available capacity ({facility.AvailableCapacity}) exceeding total capacity ({facility.TotalCapacity})");
                facility.AvailableCapacity = facility.TotalCapacity;
            }

            _logger.LogInformation($"Released {amount} units at '{facility.Name}'. New available capacity: {facility.AvailableCapacity}");
            return true;
        }

        public List<StorageFacility> GetFacilitiesWithAvailableCapacity(int minimumRequired)
        {
            return _facilities.Values.Where(f => f.AvailableCapacity >= minimumRequired).ToList();
        }

        public List<StorageFacility> GetFacilitiesWithFeature(string featureName)
        {
            return _facilities.Values.Where(f => f.Features.Any(feature => feature.Name == featureName)).ToList();
        }
    }
} 