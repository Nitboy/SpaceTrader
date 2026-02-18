using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Models.Convoy;

namespace EconomySimulationService.Services.Convoy
{
    public class ConvoyManager
    {
        private readonly ILogger<ConvoyManager> _logger;
        private readonly List<ConvoySchedule> _convoySchedules = new List<ConvoySchedule>();
        
        // Configuration constants
        private const int CONVOY_INTERVAL_DAYS = 30; // Monthly convoys
        private const int CONVOY_STAY_DAYS = 5; // 5 days in system
        private const int FUTURE_SCHEDULES = 6; // Schedule 6 months ahead
        
        public ConvoyManager(ILogger<ConvoyManager> logger)
        {
            _logger = logger;
        }
        
        public Task InitializeAsync()
        {
            try
            {
                // Initialize convoy schedules
                GenerateConvoySchedules();
                
                _logger.LogInformation($"Initialized convoy system with {_convoySchedules.Count} future convoys scheduled");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize convoy system");
                throw;
            }
        }
        
        private void GenerateConvoySchedules()
        {
            _convoySchedules.Clear();
            
            // Start from the first of next month
            DateTime now = DateTime.Now;
            DateTime firstConvoyDate = new DateTime(now.Year, now.Month, 1).AddMonths(1);
            
            // Generate future schedules
            for (int i = 0; i < FUTURE_SCHEDULES; i++)
            {
                DateTime arrivalDate = firstConvoyDate.AddDays(CONVOY_INTERVAL_DAYS * i);
                DateTime departureDate = arrivalDate.AddDays(CONVOY_STAY_DAYS);
                
                var convoy = new ConvoySchedule
                {
                    Id = $"convoy_{arrivalDate:yyyyMMdd}",
                    ArrivalDate = arrivalDate,
                    DepartureDate = departureDate,
                    Status = ConvoyStatus.Scheduled,
                    DockingLocations = GetDefaultDockingLocations(),
                    Ships = GenerateConvoyShips(arrivalDate),
                    PurchaseQuotas = GeneratePurchaseQuotas(),
                    ImportedGoods = GenerateImportedGoods()
                };
                
                _convoySchedules.Add(convoy);
                _logger.LogInformation($"Scheduled convoy {convoy.Id} to arrive on {arrivalDate:yyyy-MM-dd}");
            }
        }
        
        private List<string> GetDefaultDockingLocations()
        {
            return new List<string>
            {
                "Station Theta",
                "Varae Orbital Exchange",
                "Deep Belt Transfer Station"
            };
        }
        
        private List<ConvoyShip> GenerateConvoyShips(DateTime arrivalDate)
        {
            // Generate a different fleet configuration each month
            int month = arrivalDate.Month;
            int seed = arrivalDate.Year * 100 + month;
            Random random = new Random(seed);
            
            int largeFreighters = 2 + random.Next(2); // 2-3 large freighters
            int mediumFreighters = 2 + random.Next(3); // 2-4 medium freighters
            int escorts = 1 + random.Next(2); // 1-2 escort ships
            
            var ships = new List<ConvoyShip>();
            
            // Add the flagship
            ships.Add(new ConvoyShip
            {
                Id = $"ICF_Flagship_{seed}",
                Name = $"Imperial Commerce {GetRandomShipName(random)}",
                Type = "Flagship",
                CargoCapacity = 15000,
                AvailableCapacity = 15000,
                AssignedDockingLocation = "Station Theta",
                PurchasedResources = new Dictionary<string, int>()
            });
            
            // Add large freighters
            for (int i = 0; i < largeFreighters; i++)
            {
                ships.Add(new ConvoyShip
                {
                    Id = $"ICF_Large_{seed}_{i}",
                    Name = $"Bulk Hauler {GetRandomShipName(random)}",
                    Type = "Large Freighter",
                    CargoCapacity = 10000,
                    AvailableCapacity = 10000,
                    AssignedDockingLocation = i % 2 == 0 ? "Station Theta" : "Deep Belt Transfer Station",
                    PurchasedResources = new Dictionary<string, int>()
                });
            }
            
            // Add medium freighters
            for (int i = 0; i < mediumFreighters; i++)
            {
                ships.Add(new ConvoyShip
                {
                    Id = $"ICF_Medium_{seed}_{i}",
                    Name = $"Transport {GetRandomShipName(random)}",
                    Type = "Medium Freighter",
                    CargoCapacity = 5000,
                    AvailableCapacity = 5000,
                    AssignedDockingLocation = i % 3 == 0 ? "Station Theta" : (i % 3 == 1 ? "Varae Orbital Exchange" : "Deep Belt Transfer Station"),
                    PurchasedResources = new Dictionary<string, int>()
                });
            }
            
            // Add escorts (no cargo capacity)
            for (int i = 0; i < escorts; i++)
            {
                ships.Add(new ConvoyShip
                {
                    Id = $"ICF_Escort_{seed}_{i}",
                    Name = $"Guardian {GetRandomShipName(random)}",
                    Type = "Military Escort",
                    CargoCapacity = 0,
                    AvailableCapacity = 0,
                    AssignedDockingLocation = "Station Theta",
                    PurchasedResources = new Dictionary<string, int>()
                });
            }
            
            return ships;
        }
        
        private string GetRandomShipName(Random random)
        {
            // Lists of prefixes and names
            string[] prefixes = { "Nova", "Stellar", "Cosmic", "Imperial", "Royal", "Golden", "Silver" };
            string[] names = { "Venture", "Pioneer", "Pathfinder", "Voyager", "Explorer", "Trader", "Merchant", "Fortune" };
            
            return $"{prefixes[random.Next(prefixes.Length)]} {names[random.Next(names.Length)]}";
        }
        
        private List<ResourceQuota> GeneratePurchaseQuotas()
        {
            // Generate default quotas for common resources
            return new List<ResourceQuota>
            {
                new ResourceQuota
                {
                    ResourceId = "Iron",
                    TargetAmount = 20000,
                    BasePrice = 80.0m, // 20% below standard market price
                    MinimumPrice = 70.0m,
                    MaximumPrice = 90.0m,
                    CurrentPurchased = 0
                },
                new ResourceQuota
                {
                    ResourceId = "Copper",
                    TargetAmount = 15000,
                    BasePrice = 120.0m,
                    MinimumPrice = 100.0m,
                    MaximumPrice = 140.0m,
                    CurrentPurchased = 0
                },
                new ResourceQuota
                {
                    ResourceId = "Titanium",
                    TargetAmount = 10000,
                    BasePrice = 200.0m,
                    MinimumPrice = 180.0m,
                    MaximumPrice = 220.0m,
                    CurrentPurchased = 0
                },
                new ResourceQuota
                {
                    ResourceId = "Platinum",
                    TargetAmount = 5000,
                    BasePrice = 450.0m,
                    MinimumPrice = 420.0m,
                    MaximumPrice = 480.0m,
                    CurrentPurchased = 0
                },
                new ResourceQuota
                {
                    ResourceId = "Gold",
                    TargetAmount = 3000,
                    BasePrice = 550.0m,
                    MinimumPrice = 520.0m,
                    MaximumPrice = 580.0m,
                    CurrentPurchased = 0
                }
            };
        }
        
        private List<ImportedGood> GenerateImportedGoods()
        {
            // Generate default imported goods
            return new List<ImportedGood>
            {
                new ImportedGood
                {
                    GoodId = "AdvancedElectronics",
                    AvailableAmount = 5000,
                    BasePrice = 800.0m,
                    SoldAmount = 0
                },
                new ImportedGood
                {
                    GoodId = "MedicalSupplies",
                    AvailableAmount = 3000,
                    BasePrice = 650.0m,
                    SoldAmount = 0
                },
                new ImportedGood
                {
                    GoodId = "LuxuryGoods",
                    AvailableAmount = 2000,
                    BasePrice = 1200.0m,
                    SoldAmount = 0
                },
                new ImportedGood
                {
                    GoodId = "ShipComponents",
                    AvailableAmount = 1500,
                    BasePrice = 950.0m,
                    SoldAmount = 0
                },
                new ImportedGood
                {
                    GoodId = "ConstructionMaterials",
                    AvailableAmount = 8000,
                    BasePrice = 450.0m,
                    SoldAmount = 0
                }
            };
        }
        
        public DateTime GetNextConvoyArrival(string? location = null)
        {
            // Get the next scheduled convoy that will dock at the specified location
            var nextConvoy = _convoySchedules
                .Where(c => DateTime.Now < c.ArrivalDate && 
                           (string.IsNullOrEmpty(location) || c.DockingLocations.Contains(location)))
                .OrderBy(c => c.ArrivalDate)
                .FirstOrDefault();
                
            return nextConvoy?.ArrivalDate ?? DateTime.MinValue;
        }
        
        public ConvoySchedule? GetCurrentConvoy()
        {
            // Get the convoy currently in the system
            var now = DateTime.Now;
            return _convoySchedules.FirstOrDefault(c => c.ArrivalDate <= now && now <= c.DepartureDate);
        }
        
        public ConvoySchedule? GetConvoyById(string convoyId)
        {
            return _convoySchedules.FirstOrDefault(c => c.Id == convoyId);
        }
        
        public List<ConvoySchedule> GetUpcomingConvoys(int count = 3)
        {
            // Get the next few scheduled convoys
            return _convoySchedules
                .Where(c => c.ArrivalDate > DateTime.Now)
                .OrderBy(c => c.ArrivalDate)
                .Take(count)
                .ToList();
        }
        
        public List<ConvoySchedule> GetAllConvoys()
        {
            return _convoySchedules.ToList();
        }
        
        public void UpdateConvoyStatus()
        {
            var now = DateTime.Now;
            
            foreach (var convoy in _convoySchedules)
            {
                convoy.Status = convoy.CalculateCurrentStatus(now);
            }
            
            _logger.LogDebug($"Updated status for {_convoySchedules.Count} convoys");
        }
        
        public void SimulateConvoyActivities()
        {
            // Simulate activities for the current convoy
            var currentConvoy = GetCurrentConvoy();
            if (currentConvoy != null)
            {
                // For now, just log that we're simulating convoy activities
                _logger.LogInformation($"Simulating activities for convoy {currentConvoy.Id}");
                
                // Here we would update the convoy's state, such as purchasing resources based on quota progress,
                // adjusting prices, handling import good sales, etc.
                
                // This would be expanded in the full implementation
            }
        }
        
        public void GenerateForwardContracts()
        {
            // In a real implementation, this would generate forward contracts for resources
            // For now, we'll just log that the method was called
            _logger.LogInformation("Generating forward contracts for upcoming convoy purchases");
        }
        
        public void ProcessConvoyArrival(string convoyId)
        {
            var convoy = GetConvoyById(convoyId);
            if (convoy == null)
            {
                _logger.LogWarning($"Cannot process arrival: convoy {convoyId} not found");
                return;
            }
            
            _logger.LogInformation($"Processing arrival of convoy {convoyId}");
            convoy.Status = ConvoyStatus.InSystem;
            
            // Additional arrival processing would happen here
            // - Create economic events
            // - Notify market of imported goods availability
            // - Update prices based on convoy presence
        }
        
        public void ProcessConvoyDeparture(string convoyId)
        {
            var convoy = GetConvoyById(convoyId);
            if (convoy == null)
            {
                _logger.LogWarning($"Cannot process departure: convoy {convoyId} not found");
                return;
            }
            
            _logger.LogInformation($"Processing departure of convoy {convoyId}");
            convoy.Status = ConvoyStatus.Departing;
            
            // Additional departure processing would happen here
            // - Create economic events
            // - Apply economic reset effects
            // - Update market prices
            
            // Schedule next convoy if we don't have enough in the future
            if (_convoySchedules.Count(c => c.ArrivalDate > DateTime.Now) < 3)
            {
                GenerateConvoySchedules();
            }
        }
    }
} 