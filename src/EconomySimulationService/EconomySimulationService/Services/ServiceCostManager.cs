using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Configuration;
using EconomySimulationService.Configuration.Models;
using EconomySimulationService.Models;

namespace EconomySimulationService.Services
{
    /// <summary>
    /// Manages the calculation of service costs throughout the economy, including hauling, refining, processing, and storage.
    /// </summary>
    public class ServiceCostManager
    {
        private readonly ILogger<ServiceCostManager> _logger;
        private readonly ConfigurationLoader _configLoader;
        
        // Configuration data
        private Dictionary<string, HaulingRateInfo> _haulingRates = [];
        private Dictionary<string, decimal> _securityMultipliers = [];
        private Dictionary<string, decimal> _haulingFactionModifiers = [];
        private List<BulkDiscount> _haulingBulkDiscounts = [];
        
        private Dictionary<string, RefiningRateInfo> _refiningRates = [];
        private Dictionary<string, EfficiencyInfo> _efficiencyMultipliers = [];
        private Dictionary<string, decimal> _techLevelDiscounts = [];
        private Dictionary<string, FactionSpecialization> _factionSpecializations = [];
        
        private Dictionary<string, ProcessingRateInfo> _processingRates = [];
        private Dictionary<string, ComplexityInfo> _complexityMultipliers = [];
        private Dictionary<string, SpecializationInfo> _specializationDiscounts = [];
        private List<BulkOrderDiscount> _processingBulkDiscounts = [];
        
        private Dictionary<string, StorageRateInfo> _storageRates = [];
        private Dictionary<string, SecurityLevelInfo> _securityLevelMultipliers = [];
        private Dictionary<string, LocationInfo> _locationModifiers = [];
        private List<DurationDiscount> _durationDiscounts = [];
        private Dictionary<string, GuildBenefit> _guildMembershipBenefits = [];
        
        private Dictionary<string, FacilityDefinition> _facilities = [];

        public ServiceCostManager(ILogger<ServiceCostManager> logger, ConfigurationLoader configLoader)
        {
            _logger = logger;
            _configLoader = configLoader;
        }
        
        /// <summary>
        /// Initializes the service by loading all configuration
        /// </summary>
        public async Task InitializeAsync()
        {
            await LoadHaulingConfigAsync();
            await LoadRefiningConfigAsync();
            await LoadProcessingConfigAsync();
            await LoadStorageConfigAsync();
            await LoadFacilitiesConfigAsync();
            
            _logger.LogInformation("ServiceCostManager initialized successfully");
        }

        private async Task LoadHaulingConfigAsync()
        {
            try
            {
                var config = await _configLoader.LoadConfigurationAsync<HaulingRateConfig>("hauling-rates.json");
                _haulingRates = config.HaulingRates;
                _securityMultipliers = config.SecurityMultipliers;
                _haulingFactionModifiers = config.FactionModifiers;
                _haulingBulkDiscounts = config.BulkDiscounts;
                
                _logger.LogInformation("Loaded hauling configuration successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load hauling configuration");
                throw;
            }
        }
        
        private async Task LoadRefiningConfigAsync()
        {
            try
            {
                var config = await _configLoader.LoadConfigurationAsync<RefiningRateConfig>("refining-rates.json");
                _refiningRates = config.RefiningRates;
                _efficiencyMultipliers = config.EfficiencyMultipliers;
                _techLevelDiscounts = config.TechLevelDiscounts;
                _factionSpecializations = config.FactionSpecializations;
                
                _logger.LogInformation("Loaded refining configuration successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load refining configuration");
                throw;
            }
        }
        
        private async Task LoadProcessingConfigAsync()
        {
            try
            {
                var config = await _configLoader.LoadConfigurationAsync<ProcessingRateConfig>("processing-rates.json");
                _processingRates = config.ProcessingRates;
                _complexityMultipliers = config.ComplexityMultipliers;
                _specializationDiscounts = config.SpecializationDiscounts;
                _processingBulkDiscounts = config.BulkOrderDiscounts;
                
                _logger.LogInformation("Loaded processing configuration successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load processing configuration");
                throw;
            }
        }
        
        private async Task LoadStorageConfigAsync()
        {
            try
            {
                var config = await _configLoader.LoadConfigurationAsync<StorageRateConfig>("storage-rates.json");
                _storageRates = config.StorageRates;
                _securityLevelMultipliers = config.SecurityLevelMultipliers;
                _locationModifiers = config.LocationModifiers;
                _durationDiscounts = config.DurationDiscounts;
                _guildMembershipBenefits = config.GuildMembershipBenefits;
                
                _logger.LogInformation("Loaded storage configuration successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load storage configuration");
                throw;
            }
        }
        
        private async Task LoadFacilitiesConfigAsync()
        {
            try
            {
                var config = await _configLoader.LoadConfigurationAsync<FacilityConfig>("facilities.json");
                _facilities = config.Facilities;
                
                _logger.LogInformation("Loaded facilities configuration successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load facilities configuration");
                throw;
            }
        }

        /// <summary>
        /// Calculates the cost to haul resources between two locations.
        /// </summary>
        /// <param name="originId">The origin location ID</param>
        /// <param name="destinationId">The destination location ID</param>
        /// <param name="resourceId">The resource being hauled</param>
        /// <param name="quantity">The quantity of resource</param>
        /// <param name="serviceLevel">The service level (Standard, Express, Bulk, Secure)</param>
        /// <param name="factionId">Optional faction ID for potential discounts</param>
        /// <returns>The total hauling cost in credits</returns>
        public decimal CalculateHaulingCost(
            string originId, 
            string destinationId, 
            string resourceId, 
            int quantity, 
            string serviceLevel, 
            string? factionId = null)
        {
            if (!_haulingRates.TryGetValue(serviceLevel, out var rateInfo))
            {
                throw new ArgumentException($"Unknown service level: {serviceLevel}");
            }

            // Get the route information (this would typically come from a route service)
            var distance = CalculateDistance(originId, destinationId);
            var securityLevel = GetRouteSecurityLevel(originId, destinationId);
            
            if (!_securityMultipliers.TryGetValue(securityLevel, out var securityMultiplier))
            {
                _logger.LogWarning($"Unknown security level: {securityLevel}, using default multiplier of 1.0");
                securityMultiplier = 1.0m;
            }
            
            // Calculate volume multiplier based on resource type and quantity
            var resource = GetResourceInfo(resourceId);
            var volumeMultiplier = 1 + (quantity / 100.0m * rateInfo.VolumeMultiplier);
            
            // Calculate base cost
            var baseCost = rateInfo.BaseRate * distance * volumeMultiplier * securityMultiplier;
            
            // Apply faction discount/premium if applicable
            if (factionId != null && _haulingFactionModifiers.TryGetValue(factionId, out var factionModifier))
            {
                baseCost *= (1 + factionModifier);
            }
            
            // Apply bulk discounts
            var bulkDiscount = CalculateBulkHaulingDiscount(quantity);
            
            return Math.Round(baseCost * (1 - bulkDiscount), 2);
        }

        /// <summary>
        /// Calculates the cost to refine a resource.
        /// </summary>
        /// <param name="resourceId">The resource being refined</param>
        /// <param name="quantity">The quantity of resource</param>
        /// <param name="facilityId">The refining facility ID</param>
        /// <param name="efficiencyLevel">The desired efficiency level (Basic, Standard, Premium, Ultra)</param>
        /// <param name="factionId">Optional faction ID for potential discounts</param>
        /// <returns>The total refining cost in credits</returns>
        public decimal CalculateRefiningCost(
            string resourceId, 
            int quantity, 
            string facilityId, 
            string efficiencyLevel, 
            string? factionId = null)
        {
            var resource = GetResourceInfo(resourceId);
            var resourceCategory = resource.Category;
            
            if (!_refiningRates.TryGetValue(resourceCategory, out var rateInfo))
            {
                throw new ArgumentException($"Unknown resource category: {resourceCategory}");
            }
            
            // Get facility information
            var facility = GetFacilityInfo(facilityId);
            
            // Get efficiency multiplier
            if (!_efficiencyMultipliers.TryGetValue(efficiencyLevel, out var efficiencyInfo))
            {
                throw new ArgumentException($"Unknown efficiency level: {efficiencyLevel}");
            }
            
            // Get technology level discount
            if (!_techLevelDiscounts.TryGetValue(facility.TechLevel.ToString(), out var techLevelDiscount))
            {
                _logger.LogWarning($"Unknown tech level: {facility.TechLevel}, using default discount of 0");
                techLevelDiscount = 0;
            }
            
            // Calculate base cost
            var baseCost = rateInfo.BaseRate * quantity * efficiencyInfo.Multiplier * (1 - techLevelDiscount);
            
            // Apply faction specialization discount if applicable
            if (factionId != null && IsFactionSpecializedInResource(factionId, resourceId))
            {
                var specializationDiscount = GetFactionSpecializationDiscount(factionId, resourceCategory);
                baseCost *= (1 - specializationDiscount);
            }
            
            return Math.Round(baseCost, 2);
        }

        /// <summary>
        /// Calculates the cost to process resources into components.
        /// </summary>
        /// <param name="componentId">The component being produced</param>
        /// <param name="quantity">The quantity of components</param>
        /// <param name="facilityId">The processing facility ID</param>
        /// <param name="factionId">Optional faction ID for potential discounts</param>
        /// <returns>The total processing cost in credits</returns>
        public decimal CalculateProcessingCost(
            string componentId, 
            int quantity, 
            string facilityId, 
            string? factionId = null)
        {
            var component = GetComponentInfo(componentId);
            
            if (!_processingRates.TryGetValue(component.Type, out var rateInfo))
            {
                throw new ArgumentException($"Unknown component type: {component.Type}");
            }
            
            // Get facility information
            var facility = GetFacilityInfo(facilityId);
            
            // Get complexity multiplier
            if (!_complexityMultipliers.TryGetValue(component.ComplexityLevel, out var complexityInfo))
            {
                throw new ArgumentException($"Unknown complexity level: {component.ComplexityLevel}");
            }
            
            // Get specialization discount
            var specializationDiscount = CalculateSpecializationDiscount(facility, componentId);
            
            // Calculate base cost
            var baseCost = rateInfo.BaseRate * quantity * complexityInfo.Multiplier * (1 - specializationDiscount);
            
            // Apply faction discount if applicable - Not currently implemented in JSON
            
            // Apply bulk order discount
            var bulkDiscount = CalculateBulkProcessingDiscount(quantity);
            
            return Math.Round(baseCost * (1 - bulkDiscount), 2);
        }

        /// <summary>
        /// Calculates the cost to store resources.
        /// </summary>
        /// <param name="resourceId">The resource being stored</param>
        /// <param name="quantity">The quantity of resource</param>
        /// <param name="durationDays">The storage duration in days</param>
        /// <param name="facilityId">The storage facility ID</param>
        /// <param name="storageType">The storage type (Standard, Secure, Climate-Controlled, etc.)</param>
        /// <param name="factionId">Optional faction ID for potential discounts</param>
        /// <returns>The total storage cost in credits</returns>
        public decimal CalculateStorageCost(
            string resourceId, 
            int quantity, 
            int durationDays, 
            string facilityId, 
            string storageType, 
            string? factionId = null)
        {
            if (!_storageRates.TryGetValue(storageType, out var rateInfo))
            {
                throw new ArgumentException($"Unknown storage type: {storageType}");
            }
            
            // Get facility information
            var facility = GetFacilityInfo(facilityId);
            
            // Get security multiplier
            if (!_securityLevelMultipliers.TryGetValue(facility.SecurityLevel, out var securityInfo))
            {
                _logger.LogWarning($"Unknown security level: {facility.SecurityLevel}, using default multiplier of 1.0");
                securityInfo = new SecurityLevelInfo { Multiplier = 1.0m, Description = "Default security level" };
            }
            
            // Get special handling multiplier based on resource
            var resource = GetResourceInfo(resourceId);
            var specialHandlingMultiplier = CalculateSpecialHandlingMultiplier(resource);
            
            // Calculate base cost
            var baseCost = rateInfo.BaseRate * quantity * durationDays * securityInfo.Multiplier * specialHandlingMultiplier;
            
            // Apply location-based modifier
            if (_locationModifiers.TryGetValue(facility.LocationType, out var locationInfo))
            {
                baseCost *= (1 + locationInfo.Modifier);
            }
            
            // Apply duration discount
            var durationDiscount = CalculateDurationDiscount(durationDays);
            
            // Apply guild membership discount if applicable
            if (factionId != null)
            {
                var guildDiscount = CalculateGuildStorageDiscount(factionId, resourceId);
                baseCost *= (1 - guildDiscount);
            }
            
            return Math.Round(baseCost * (1 - durationDiscount), 2);
        }

        /// <summary>
        /// Gets available service providers for a specific service type in a location.
        /// </summary>
        /// <param name="serviceType">The service type (hauling, refining, processing, storage)</param>
        /// <param name="locationId">The location ID</param>
        /// <returns>A list of service providers</returns>
        public List<ServiceProvider> GetServiceProviders(string serviceType, string locationId)
        {
            // This would typically query a database or service registry
            // For now, we'll return a placeholder
            return new List<ServiceProvider>();
        }

        /// <summary>
        /// Gets current rate modifiers for a service type in a location.
        /// </summary>
        /// <param name="serviceType">The service type (hauling, refining, processing, storage)</param>
        /// <param name="locationId">The location ID</param>
        /// <returns>A dictionary of modifier names and values</returns>
        public Dictionary<string, decimal> GetRateModifiers(string serviceType, string locationId)
        {
            // This would typically check current market conditions, events, etc.
            // For now, we'll return a placeholder
            return new Dictionary<string, decimal>();
        }

        #region Private Helper Methods

        private decimal CalculateDistance(string originId, string destinationId)
        {
            // This would typically use a route service or distance calculator
            // For now, we'll return a placeholder value
            return 10.0m;
        }

        private string GetRouteSecurityLevel(string originId, string destinationId)
        {
            // This would typically use a security service or map data
            // For now, we'll return a placeholder value
            return "Medium";
        }

        private ResourceInfo GetResourceInfo(string resourceId)
        {
            // This would typically query a resource database or service
            // For now, we'll return a placeholder
            return new ResourceInfo
            {
                Id = resourceId,
                Name = "Sample Resource",
                Description = "Sample resource for testing",
                Category = "CommonMinerals",
                VolumePerUnit = 1.0m,
                DangerLevel = 1 // Low danger level
            };
        }

        private decimal CalculateBulkHaulingDiscount(int quantity)
        {
            if (_haulingBulkDiscounts == null || _haulingBulkDiscounts.Count == 0)
                return 0;
                
            // Find the highest applicable discount
            var applicableDiscounts = _haulingBulkDiscounts
                .Where(d => quantity >= d.MinQuantity)
                .OrderByDescending(d => d.Discount);
                
            return applicableDiscounts.Any() ? applicableDiscounts.First().Discount : 0;
        }

        private FacilityDefinition GetFacilityInfo(string facilityId)
        {
            // This would typically query a facility database or service
            // For now, we'll check our loaded facilities
            if (_facilities != null && _facilities.TryGetValue(facilityId, out var facility))
            {
                return facility;
            }

            // Return a default facility if not found
            _logger.LogWarning($"Facility not found: {facilityId}, using default values");
            return new FacilityDefinition
            {
                Id = facilityId,
                Name = "Unknown Facility",
                TechLevel = 2,
                LocationId = "unknown",
                Description = "Default facility",
                SecurityLevel = "Medium",
                LocationType = "Industrial",
                Specializations = new List<string> { "CommonMinerals", "BasicComponents" }
            };
        }

        private bool IsFactionSpecializedInResource(string factionId, string resourceId)
        {
            if (!_factionSpecializations.TryGetValue(factionId, out var specialization))
                return false;
                
            var resource = GetResourceInfo(resourceId);
            
            // Check if the faction specializes in this resource or has a wildcard
            return specialization.Resources.Contains(resource.Category) || 
                   specialization.Resources.Contains("*");
        }

        private decimal GetFactionSpecializationDiscount(string factionId, string resourceCategory)
        {
            if (!_factionSpecializations.TryGetValue(factionId, out var specialization))
                return 0;
                
            // Check if the faction specializes in this resource category
            if (specialization.Resources.Contains(resourceCategory) || 
                specialization.Resources.Contains("*"))
            {
                return specialization.Discount;
            }
            
            return 0;
        }

        private ComponentInfo GetComponentInfo(string componentId)
        {
            // This would typically query a component database or service
            // For now, we'll return a placeholder
            return new ComponentInfo
            {
                Id = componentId,
                Name = "Sample Component",
                Type = "StandardComponents",
                ComplexityLevel = "Moderate"
            };
        }

        private decimal CalculateSpecializationDiscount(FacilityDefinition facility, string componentId)
        {
            var component = GetComponentInfo(componentId);
            
            // Check if facility is perfectly specialized for this component
            if (facility.Specializations.Contains(componentId))
                return _specializationDiscounts["PerfectMatch"].Discount;
            
            // Check if facility is specialized for this component type
            if (facility.Specializations.Contains(component.Type))
                return _specializationDiscounts["GoodMatch"].Discount;
            
            // Check if facility has some relevant specialization
            foreach (var specialization in facility.Specializations)
            {
                if (IsRelatedSpecialization(specialization, component.Type))
                    return _specializationDiscounts["AdequateMatch"].Discount;
            }
            
            return _specializationDiscounts["NoMatch"].Discount;
        }

        private bool IsRelatedSpecialization(string specialization, string componentType)
        {
            // This would contain logic to determine if specializations are related
            // For now, we'll use a simple check
            return specialization.Contains(componentType) || componentType.Contains(specialization);
        }

        private decimal CalculateBulkProcessingDiscount(int quantity)
        {
            if (_processingBulkDiscounts == null || _processingBulkDiscounts.Count == 0)
                return 0;
                
            // Find the highest applicable discount
            var applicableDiscounts = _processingBulkDiscounts
                .Where(d => quantity >= d.MinQuantity)
                .OrderByDescending(d => d.Discount);
                
            return applicableDiscounts.Any() ? applicableDiscounts.First().Discount : 0;
        }

        private decimal CalculateSpecialHandlingMultiplier(ResourceInfo resource)
        {
            decimal multiplier = 1.0m;
            
            if (resource.IsHazardous)
                multiplier *= 1.5m;
            
            if (resource.RequiresClimateControl)
                multiplier *= 1.2m;
            
            return multiplier;
        }

        private decimal CalculateDurationDiscount(int durationDays)
        {
            if (_durationDiscounts == null || _durationDiscounts.Count == 0)
                return 0;
                
            // Find the highest applicable discount
            var applicableDiscounts = _durationDiscounts
                .Where(d => durationDays >= d.MinDays)
                .OrderByDescending(d => d.Discount);
                
            return applicableDiscounts.Any() ? applicableDiscounts.First().Discount : 0;
        }

        private decimal CalculateGuildStorageDiscount(string factionId, string resourceId)
        {
            if (!_guildMembershipBenefits.TryGetValue(factionId, out var benefit))
                return 0;
                
            var resource = GetResourceInfo(resourceId);
            
            // Check if the benefit applies to this resource
            if (benefit.ApplicableResources.Contains(resource.Category) || 
                benefit.ApplicableResources.Contains("*"))
            {
                return benefit.Discount;
            }
            
            return 0;
        }

        #endregion
    }

    #region Support Classes

    public class ComponentInfo
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; }
        public required string ComplexityLevel { get; set; }
    }

    public class ServiceProvider
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string FactionId { get; set; }
        public List<string> ServiceTypes { get; set; } = [];
        public Dictionary<string, decimal> RateModifiers { get; set; } = [];
        public int ReputationRequirement { get; set; }
    }

    #endregion
} 