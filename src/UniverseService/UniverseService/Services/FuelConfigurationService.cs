using System.Text.Json;
using UniverseService.Configuration;

namespace UniverseService.Services
{
    /// <summary>
    /// Service for managing fuel cost configuration
    /// </summary>
    public class FuelConfigurationService
    {
        private readonly FuelCostConfig _fuelConfig;
        private static FuelConfigurationService? _instance;
        private static readonly object _lock = new object();

        private FuelConfigurationService(FuelCostConfig config)
        {
            _fuelConfig = config;
        }

        /// <summary>
        /// Get the singleton instance of the fuel configuration service
        /// </summary>
        public static FuelConfigurationService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = LoadFromFile();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Load fuel configuration from JSON file
        /// </summary>
        private static FuelConfigurationService LoadFromFile()
        {
            try
            {
                var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuration", "fuel-costs.json");
                
                if (!File.Exists(configPath))
                {
                    // Fallback to default configuration if file doesn't exist
                    return new FuelConfigurationService(CreateDefaultConfig());
                }

                var jsonString = File.ReadAllText(configPath);
                var config = JsonSerializer.Deserialize<FuelCostConfig>(jsonString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new FuelConfigurationService(config ?? CreateDefaultConfig());
            }
            catch (Exception)
            {
                // If anything goes wrong, use default configuration
                return new FuelConfigurationService(CreateDefaultConfig());
            }
        }

        /// <summary>
        /// Create default fuel configuration as fallback
        /// </summary>
        private static FuelCostConfig CreateDefaultConfig()
        {
            return new FuelCostConfig
            {
                ShipTypes = new Dictionary<string, ShipTypeFuelCost>
                {
                    { "Fighter", new ShipTypeFuelCost { SingleAxis = 1, DualAxis = 2 } },
                    { "Freighter", new ShipTypeFuelCost { SingleAxis = 2, DualAxis = 3 } },
                    { "Hauler", new ShipTypeFuelCost { SingleAxis = 3, DualAxis = 4 } },
                    { "Miner", new ShipTypeFuelCost { SingleAxis = 2, DualAxis = 3 } },
                    { "Heavy", new ShipTypeFuelCost { SingleAxis = 4, DualAxis = 6 } },
                    { "Interceptor", new ShipTypeFuelCost { SingleAxis = 1, DualAxis = 2 } },
                    { "Gunship", new ShipTypeFuelCost { SingleAxis = 2, DualAxis = 3 } },
                    { "Destroyer", new ShipTypeFuelCost { SingleAxis = 4, DualAxis = 6 } },
                    { "Explorer", new ShipTypeFuelCost { SingleAxis = 2, DualAxis = 3 } },
                    { "Transport", new ShipTypeFuelCost { SingleAxis = 2, DualAxis = 3 } },
                    { "Default", new ShipTypeFuelCost { SingleAxis = 2, DualAxis = 3 } }
                }
            };
        }

        /// <summary>
        /// Get fuel cost for a ship type
        /// </summary>
        public ShipTypeFuelCost GetFuelCost(string shipType)
        {
            return _fuelConfig.GetFuelCost(shipType);
        }

        /// <summary>
        /// Get fuel cost for a ship type enum
        /// </summary>
        public ShipTypeFuelCost GetFuelCost(Models.ShipType shipType)
        {
            return GetFuelCost(shipType.ToString());
        }

        /// <summary>
        /// Reload configuration from file (for runtime updates)
        /// </summary>
        public static void ReloadConfiguration()
        {
            lock (_lock)
            {
                _instance = LoadFromFile();
            }
        }
    }
} 