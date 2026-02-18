using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EconomySimulationService.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EconomySimulationService.Services
{
    public class EconomySimulationService : BackgroundService
    {
        private readonly ILogger<EconomySimulationService> _logger;
        private readonly KafkaConsumerService _kafkaConsumer;
        private readonly KafkaProducerService _kafkaProducer;
        private readonly ResourceManager _resourceManager;
        private readonly MarketManager _marketManager;

        private readonly FuelSystem _fuelSystem;
        private readonly Random _random = new Random();
        private readonly TimeSpan _simulationInterval = TimeSpan.FromSeconds(1);
        private long _tickCount = 0;

        public EconomySimulationService(
            ILogger<EconomySimulationService> logger,
            KafkaConsumerService kafkaConsumer,
            KafkaProducerService kafkaProducer,
            ResourceManager resourceManager,
            MarketManager marketManager,
            FuelSystem fuelSystem)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _kafkaConsumer = kafkaConsumer ?? throw new ArgumentNullException(nameof(kafkaConsumer));
            _kafkaProducer = kafkaProducer ?? throw new ArgumentNullException(nameof(kafkaProducer));
            _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
            _marketManager = marketManager ?? throw new ArgumentNullException(nameof(marketManager));
            _fuelSystem = fuelSystem ?? throw new ArgumentNullException(nameof(fuelSystem));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Economy Simulation Service starting...");

            try
            {
                await _kafkaConsumer.StartAsync(stoppingToken);
                
                // Initialize the economy
                await InitializeEconomyAsync();

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await SimulateEconomyTickAsync();
                        _tickCount++;
                        
                        await Task.Delay(_simulationInterval, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error during economy simulation tick");
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in Economy Simulation Service");
                throw;
            }
            finally
            {
                await _kafkaConsumer.StopAsync(stoppingToken);
                _logger.LogInformation("Economy Simulation Service stopped");
            }
        }

        private Task InitializeEconomyAsync()
        {
            _logger.LogInformation("Initializing economy simulation...");

            // Initialize resources
            InitializeResources();
            
            // Initialize markets
            InitializeMarkets();
            
            // Initialize fuel system
            InitializeFuelSystem();
            
            _logger.LogInformation("Economy initialization complete");
            return Task.CompletedTask;
        }

        private void InitializeResources()
        {
            _logger.LogInformation("Initializing resources...");
            
            // Basic resources
            _resourceManager.AddResource(new Resource
            {
                Id = "water",
                Name = "Water",
                BasePrice = 25,
                PriceVolatility = 0.1f,
                UnitMass = 1.0f,
                UnitVolume = 1.0f,
                Category = ResourceCategory.RawMaterial,
                Description = "Essential for life support and various industrial processes."
            });
            
            _resourceManager.AddResource(new Resource
            {
                Id = "food",
                Name = "Food",
                BasePrice = 30,
                PriceVolatility = 0.15f,
                UnitMass = 0.8f,
                UnitVolume = 0.8f,
                Category = ResourceCategory.Consumer,
                Description = "Nutritional sustenance for crew and colonists."
            });
            
            _resourceManager.AddResource(new Resource
            {
                Id = "minerals",
                Name = "Minerals",
                BasePrice = 40,
                PriceVolatility = 0.2f,
                UnitMass = 2.0f,
                UnitVolume = 1.0f,
                Category = ResourceCategory.RawMaterial,
                Description = "Raw mineral resources used in manufacturing."
            });
            
            _resourceManager.AddResource(new Resource
            {
                Id = "metals",
                Name = "Metals",
                BasePrice = 60,
                PriceVolatility = 0.25f,
                UnitMass = 3.0f,
                UnitVolume = 1.0f,
                Category = ResourceCategory.ProcessedMaterial,
                Description = "Processed metals used in construction and manufacturing."
            });
            
            // Fuel resources
            _resourceManager.AddResource(new Resource
            {
                Id = "fuel",
                Name = "Standard Fuel",
                BasePrice = 35,
                PriceVolatility = 0.3f,
                UnitMass = 0.7f,
                UnitVolume = 1.0f,
                IsFuel = true,
                Category = ResourceCategory.Fuel,
                Description = "Standard spacecraft propellant."
            });
            
            _resourceManager.AddResource(new Resource
            {
                Id = "premium_fuel",
                Name = "Premium Fuel",
                BasePrice = 55,
                PriceVolatility = 0.25f,
                UnitMass = 0.6f,
                UnitVolume = 1.0f,
                IsFuel = true,
                Category = ResourceCategory.Fuel,
                Description = "High-grade spacecraft propellant with better efficiency."
            });
            
            // Luxury goods
            _resourceManager.AddResource(new Resource
            {
                Id = "luxury_goods",
                Name = "Luxury Goods",
                BasePrice = 100,
                PriceVolatility = 0.4f,
                UnitMass = 0.5f,
                UnitVolume = 0.5f,
                Category = ResourceCategory.Luxury,
                Description = "High-value luxury items for wealthy consumers."
            });
            
            // Advanced resources
            _resourceManager.AddResource(new Resource
            {
                Id = "technology",
                Name = "Technology Components",
                BasePrice = 150,
                PriceVolatility = 0.35f,
                UnitMass = 0.3f,
                UnitVolume = 0.3f,
                Category = ResourceCategory.AdvancedMaterial,
                Description = "Advanced technological components for high-tech manufacturing."
            });
            
            _resourceManager.AddResource(new Resource
            {
                Id = "medical_supplies",
                Name = "Medical Supplies",
                BasePrice = 80,
                PriceVolatility = 0.2f,
                UnitMass = 0.4f,
                UnitVolume = 0.4f,
                Category = ResourceCategory.Medical,
                Description = "Essential medical supplies and pharmaceuticals."
            });
        }

        private void InitializeMarkets()
        {
            _logger.LogInformation("Initializing markets...");
            
            // Sample markets based on celestial bodies from the Duren system
            var durenPrime = new Market
            {
                Id = "market_duren_prime",
                CelestialBodyId = "duren_prime",
                Name = "Duren Prime Market",
                MarketType = MarketType.General,
                Size = MarketSize.Large,
                Specialization = "General Trade",
                ControllingFaction = "duren_federation",
                TaxRate = 0.05f
            };
            
            var durenStation = new Market
            {
                Id = "market_duren_station",
                CelestialBodyId = "duren_station_alpha",
                Name = "Duren Station Alpha Market",
                MarketType = MarketType.HighTech,
                Size = MarketSize.Medium,
                Specialization = "High Technology",
                ControllingFaction = "duren_federation",
                TaxRate = 0.07f
            };
            
            var minervaColony = new Market
            {
                Id = "market_minerva",
                CelestialBodyId = "minerva",
                Name = "Minerva Colony Market",
                MarketType = MarketType.Mining,
                Size = MarketSize.Medium,
                Specialization = "Mining Operations",
                ControllingFaction = "miners_guild",
                TaxRate = 0.04f
            };
            
            var athenaStation = new Market
            {
                Id = "market_athena",
                CelestialBodyId = "athena_station",
                Name = "Athena Research Station Market",
                MarketType = MarketType.HighTech,
                Size = MarketSize.Small,
                Specialization = "Research & Development",
                ControllingFaction = "research_collective",
                TaxRate = 0.03f
            };
            
            // Add resources to markets
            InitializeMarketResources(durenPrime);
            InitializeMarketResources(durenStation);
            InitializeMarketResources(minervaColony);
            InitializeMarketResources(athenaStation);
            
            // Add markets to manager
            _marketManager.AddMarket(durenPrime);
            _marketManager.AddMarket(durenStation);
            _marketManager.AddMarket(minervaColony);
            _marketManager.AddMarket(athenaStation);
        }

        private void InitializeMarketResources(Market market)
        {
            var resources = _resourceManager.GetAllResources();
            
            foreach (var resource in resources)
            {
                float supply = 100 + _random.Next(0, 200);
                float demand = 50 + _random.Next(0, 150);
                float baseProduction = 0;
                float baseConsumption = 0;
                
                // Adjust based on market type
                switch (market.MarketType)
                {
                    case MarketType.Industrial:
                        if (resource.Category == ResourceCategory.RawMaterial)
                        {
                            demand *= 2.0f;
                            baseConsumption = 10;
                        }
                        else if (resource.Category == ResourceCategory.ProcessedMaterial)
                        {
                            supply *= 2.0f;
                            baseProduction = 15;
                        }
                        break;
                        
                    case MarketType.Agricultural:
                        if (resource.Id == "food" || resource.Id == "water")
                        {
                            supply *= 3.0f;
                            baseProduction = 20;
                        }
                        break;
                        
                    case MarketType.Mining:
                        if (resource.Id == "minerals" || resource.Id == "metals")
                        {
                            supply *= 3.0f;
                            baseProduction = 25;
                        }
                        break;
                        
                    case MarketType.HighTech:
                        if (resource.Category == ResourceCategory.AdvancedMaterial || 
                            resource.Id == "technology")
                        {
                            supply *= 2.0f;
                            baseProduction = 10;
                        }
                        break;
                }
                
                // Adjust fuel based on whether this is a major station
                if (resource.IsFuel && market.Size == MarketSize.Large)
                {
                    supply *= 2.0f;
                    baseProduction = 15;
                }
                
                // Create market resource
                var marketResource = new MarketResource
                {
                    ResourceId = resource.Id,
                    BasePrice = resource.BasePrice,
                    Supply = supply,
                    Demand = demand,
                    ProductionRate = baseProduction,
                    ConsumptionRate = baseConsumption,
                    MinPrice = (int)(resource.BasePrice * 0.5f),
                    MaxPrice = (int)(resource.BasePrice * 2.5f),
                    Volatility = resource.PriceVolatility
                };
                
                // Calculate initial price multiplier
                marketResource.PriceMultiplier = marketResource.CalculatePriceMultiplier();
                
                // Add to market
                market.AvailableResources[resource.Id] = marketResource;
            }
        }



        private void InitializeFuelSystem()
        {
            _logger.LogInformation("Initializing fuel system...");
            
            // Add fuel resources to the system
            _fuelSystem.FuelResourceIds.Add("fuel");
            _fuelSystem.FuelResourceIds.Add("premium_fuel");
            
            // Set base properties
            _fuelSystem.BaseFuelPrice = 35;
            _fuelSystem.PriceVolatility = 0.15f;
            _fuelSystem.GlobalReserve = 10000; // Initial global reserve
            
            // Add production facilities at major stations
            var durenStation = _marketManager.GetMarket("market_duren_station");
            if (durenStation != null)
            {
                _fuelSystem.AddProductionFacility(durenStation.Id, 500, 1.0f);
            }
            
            var minervaColony = _marketManager.GetMarket("market_minerva");
            if (minervaColony != null)
            {
                _fuelSystem.AddProductionFacility(minervaColony.Id, 250, 0.8f);
            }
            
            // Set ship consumption rates
            _fuelSystem.SetShipConsumptionRate("hauler", 2.0f);
            _fuelSystem.SetShipConsumptionRate("interceptor", 1.5f);
            _fuelSystem.SetShipConsumptionRate("explorer", 1.0f);
            _fuelSystem.SetShipConsumptionRate("mining", 3.0f);
            
            // Set initial consumption based on a simulated fleet
            _fuelSystem.TotalConsumption = 100; // Initial consumption rate
        }

        private async Task SimulateEconomyTickAsync()
        {
            float deltaTime = (float)_simulationInterval.TotalSeconds;
            
            // Update market supply and demand
            UpdateMarkets(deltaTime);
            
            // Update fuel system
            UpdateFuelSystem(deltaTime);
            
            // Simulate market events
            SimulateMarketEvents();
            
            // Publish updates to Kafka
            await PublishUpdatesAsync();
        }

        private void UpdateMarkets(float deltaTime)
        {
            var markets = _marketManager.GetAllMarkets();
            
            foreach (var market in markets)
            {
                foreach (var resource in market.AvailableResources.Values)
                {
                    // Apply production
                    if (resource.ProductionRate > 0)
                    {
                        float produced = resource.ProductionRate * deltaTime;
                        resource.Supply += produced;
                    }
                    
                    // Apply consumption
                    if (resource.ConsumptionRate > 0)
                    {
                        float consumed = Math.Min(resource.Supply, resource.ConsumptionRate * deltaTime);
                        resource.Supply -= consumed;
                    }
                    
                    // Simulate natural fluctuation in demand
                    float demandChange = (float)(_random.NextDouble() * 2 - 1) * resource.Volatility * deltaTime * 10;
                    resource.Demand = Math.Max(0, resource.Demand + demandChange);
                    
                    // Update price multiplier
                    resource.PriceMultiplier = resource.CalculatePriceMultiplier();
                }
                
                market.LastUpdated = DateTime.UtcNow;
            }
        }



        private void UpdateFuelSystem(float deltaTime)
        {
            _fuelSystem.Update(deltaTime);
            
            // Update fuel prices in markets
            var markets = _marketManager.GetAllMarkets();
            
            foreach (var market in markets)
            {
                // Find nearest production facility
                float minDistance = float.MaxValue;
                
                foreach (var facility in _fuelSystem.ProductionFacilities.Values)
                {
                    var facilityMarket = _marketManager.GetMarket(facility.MarketId);
                    if (facilityMarket != null)
                    {
                        // In a real system, this would use celestial body positions
                        // Here we use a placeholder distance calculation
                        float distance = market.Id == facilityMarket.Id ? 0 : 100 + _random.Next(50, 500);
                        minDistance = Math.Min(minDistance, distance);
                    }
                }
                
                // Update fuel resources in this market
                foreach (var fuelId in _fuelSystem.FuelResourceIds)
                {
                    if (market.AvailableResources.TryGetValue(fuelId, out var fuelResource))
                    {
                        int localPrice = _fuelSystem.CalculateLocalFuelPrice(market.Id, minDistance);
                        fuelResource.BasePrice = localPrice;
                        
                        // Update multiplier
                        fuelResource.PriceMultiplier = fuelResource.CalculatePriceMultiplier();
                    }
                }
            }
        }

        private void SimulateMarketEvents()
        {
            // Only simulate events occasionally
            if (_random.NextDouble() > 0.05) // 5% chance per tick
                return;
                
            var markets = _marketManager.GetAllMarkets();
            var market = markets[_random.Next(markets.Count)];
            
            // Choose an event type
            double eventRoll = _random.NextDouble();
            
            if (eventRoll < 0.4) // 40% chance of supply shock
            {
                // Supply shock - affects a random resource
                var resources = new List<string>(market.AvailableResources.Keys);
                string resourceId = resources[_random.Next(resources.Count)];
                
                if (market.AvailableResources.TryGetValue(resourceId, out var resource))
                {
                    float changePercent = (float)(_random.NextDouble() * 0.5 - 0.3); // -30% to +20%
                    float change = resource.Supply * changePercent;
                    
                    market.UpdateSupply(resourceId, change);
                    
                    _logger.LogInformation(
                        $"Market event: Supply shock at {market.Name}. {resourceId} supply changed by {change:F1} units ({changePercent:P0})");
                }
            }
            else if (eventRoll < 0.8) // 40% chance of demand shock
            {
                // Demand shock - affects a random resource
                var resources = new List<string>(market.AvailableResources.Keys);
                string resourceId = resources[_random.Next(resources.Count)];
                
                if (market.AvailableResources.TryGetValue(resourceId, out var resource))
                {
                    float changePercent = (float)(_random.NextDouble() * 0.6 - 0.2); // -20% to +40%
                    float change = resource.Demand * changePercent;
                    
                    market.UpdateDemand(resourceId, change);
                    
                    _logger.LogInformation(
                        $"Market event: Demand shock at {market.Name}. {resourceId} demand changed by {change:F1} units ({changePercent:P0})");
                }
            }
            else // 20% chance of tax change
            {
                // Tax policy change
                float oldTax = market.TaxRate;
                float taxChange = (float)(_random.NextDouble() * 0.04 - 0.02); // -2% to +2%
                market.TaxRate = Math.Clamp(market.TaxRate + taxChange, 0.01f, 0.20f);
                
                _logger.LogInformation(
                    $"Market event: Tax policy change at {market.Name}. Tax rate changed from {oldTax:P1} to {market.TaxRate:P1}");
            }
        }

        private async Task PublishUpdatesAsync()
        {
            // Publish market updates
            var markets = _marketManager.GetAllMarkets();
            foreach (var market in markets)
            {
                await _kafkaProducer.PublishMarketUpdateAsync(market);
            }
            
            // Publish fuel system update
            await _kafkaProducer.PublishFuelSystemUpdateAsync(_fuelSystem);
        }
    }
} 