using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SpaceTrader.Economy.Configuration.Models;
using System.Text.Json.Serialization;

namespace EconomySimulationService.Configuration
{
    /// <summary>
    /// Handles loading of JSON configuration files for the economy system
    /// </summary>
    public class ConfigurationLoader
    {
        private readonly ILogger<ConfigurationLoader> _logger;
        private readonly string _configPath;
        private readonly JsonSerializerOptions _jsonOptions;
        private const string ResourcesFileName = "resources.json";
        private const string MarketLocationsFileName = "market-locations.json";

        private const string ProductionChainsFileName = "production-chains.json";
        private const string SystemDefinitionFileName = "system-definition.json";

        public ConfigurationLoader(ILogger<ConfigurationLoader> logger, string? configPath = null)
        {
            _logger = logger;
            _configPath = configPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuration", "Data");
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        /// <summary>
        /// Loads a JSON configuration file and deserializes it to the specified type
        /// </summary>
        /// <typeparam name="T">The type to deserialize the JSON to</typeparam>
        /// <param name="fileName">The name of the JSON file (without path)</param>
        /// <returns>The deserialized configuration object</returns>
        public async Task<T> LoadConfigurationAsync<T>(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_configPath, fileName);
                
                if (!File.Exists(filePath))
                {
                    _logger.LogError($"Configuration file not found: {filePath}");
                    throw new FileNotFoundException($"Configuration file not found: {filePath}");
                }

                var jsonString = await File.ReadAllTextAsync(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var config = JsonSerializer.Deserialize<T>(jsonString, options);
                _logger.LogInformation($"Successfully loaded configuration from {fileName}");
                return config ?? throw new InvalidOperationException($"Failed to deserialize configuration from {fileName}");
            }
            catch (Exception ex) when (ex is not FileNotFoundException)
            {
                _logger.LogError(ex, $"Error loading configuration from {fileName}");
                throw;
            }
        }

        /// <summary>
        /// Loads a JSON configuration file synchronously and deserializes it to the specified type
        /// </summary>
        /// <typeparam name="T">The type to deserialize the JSON to</typeparam>
        /// <param name="fileName">The name of the JSON file (without path)</param>
        /// <returns>The deserialized configuration object</returns>
        public T LoadConfiguration<T>(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_configPath, fileName);
                
                if (!File.Exists(filePath))
                {
                    _logger.LogError($"Configuration file not found: {filePath}");
                    throw new FileNotFoundException($"Configuration file not found: {filePath}");
                }

                var jsonString = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var config = JsonSerializer.Deserialize<T>(jsonString, options);
                _logger.LogInformation($"Successfully loaded configuration from {fileName}");
                return config ?? throw new InvalidOperationException($"Failed to deserialize configuration from {fileName}");
            }
            catch (Exception ex) when (ex is not FileNotFoundException)
            {
                _logger.LogError(ex, $"Error loading configuration from {fileName}");
                throw;
            }
        }

        public List<ResourceConfig> LoadResources()
        {
            var path = Path.Combine(_configPath, ResourcesFileName);
            
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Resource configuration file not found at {path}");
            }

            var json = File.ReadAllText(path);
            var resourcesRoot = JsonSerializer.Deserialize<ResourcesRoot>(json);
            
            return resourcesRoot?.Resources ?? new List<ResourceConfig>();
        }

        public List<MarketConfig> LoadMarketLocations()
        {
            var path = Path.Combine(_configPath, MarketLocationsFileName);
            
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Market locations configuration file not found at {path}");
            }

            var json = File.ReadAllText(path);
            var marketsRoot = JsonSerializer.Deserialize<MarketsRoot>(json);
            
            return marketsRoot?.Markets ?? new List<MarketConfig>();
        }



        public List<ProcessConfig> LoadProductionChains()
        {
            var path = Path.Combine(_configPath, ProductionChainsFileName);
            
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Production chains configuration file not found at {path}");
            }

            var json = File.ReadAllText(path);
            var chainsRoot = JsonSerializer.Deserialize<ProductionChainsRoot>(json);
            
            return chainsRoot?.ProductionChains ?? new List<ProcessConfig>();
        }

        public SystemDefinitionConfig LoadSystemDefinition()
        {
            var path = Path.Combine(_configPath, SystemDefinitionFileName);
            
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"System definition configuration file not found at {path}");
            }

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<SystemDefinitionConfig>(json) ?? throw new InvalidOperationException($"Failed to deserialize system definition from {path}");
        }


    }

    // Root classes for JSON deserialization
    public class ResourcesRoot
    {
        [JsonPropertyName("resources")]
        public List<ResourceConfig> Resources { get; set; } = [];
    }

    public class MarketsRoot
    {
        [JsonPropertyName("markets")]
        public List<MarketConfig> Markets { get; set; } = [];
    }



    public class ProductionChainsRoot
    {
        [JsonPropertyName("productionChains")]
        public List<ProcessConfig> ProductionChains { get; set; } = [];
    }
} 