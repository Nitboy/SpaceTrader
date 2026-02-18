using System;
using System.Collections.Generic;
using DataGeneratorService.Models;
using SpaceTrader.WorldData.Configuration;
using SpaceTrader.WorldData.Models;

namespace DataGeneratorService.Services
{
    public class UniverseGeneratorService
    {
        private readonly Random _random;
        private CompleteDurenSystemData? _systemData;

        public UniverseGeneratorService(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public async Task<Universe> GenerateCanonicalDurenSystemAsync()
        {
            // Load JSON configuration data
            _systemData = await WorldDataLoader.LoadCompleteWorldDataAsync();
            
            var universe = new Universe(_systemData.System.SystemName, "The canonical Duren system from configuration data");

            // Create celestial bodies from JSON configuration
            foreach (var node in _systemData.System.Nodes)
            {
                var celestialBody = CreateCelestialBodyFromNode(node);
                universe.AddCelestialBody(celestialBody);
                
                // Handle special cases like asteroid belts
                if (node.Type.ToLower() == "asteroid belt")
                {
                    AddAsteroidFieldFromNode(universe, node);
                }
            }

            return universe;
        }

        private CelestialBody CreateCelestialBodyFromNode(SystemNode node)
        {
            float x = node.Coordinates.X;
            float y = node.Coordinates.Y;
            
            // For asteroid belts, use the center of the belt
            if (node.Coordinates.XMin.HasValue && node.Coordinates.XMax.HasValue)
            {
                x = (node.Coordinates.XMin.Value + node.Coordinates.XMax.Value) / 2;
                y = (node.Coordinates.YMin!.Value + node.Coordinates.YMax!.Value) / 2;
            }

            var celestialBody = new CelestialBody(node.Name, node.Type.ToLower(), x, y, node.Description);

            // Set properties based on type and tier
            switch (node.Type.ToLower())
            {
                case "star":
                    celestialBody.Mass = 10000.0f;
                    celestialBody.Radius = 15.0f;
                    celestialBody.ImageKey = "star";
                    break;
                    
                case "planet":
                    var distanceFromStar = ParseDistanceFromStar(node.DistanceFromStar);
                    celestialBody.Mass = 500.0f + (float)(_random.NextDouble() * 1000.0f);
                    celestialBody.Radius = 3.0f + (float)(_random.NextDouble() * 5.0f);
                    celestialBody.DistanceFromStar = distanceFromStar;
                    celestialBody.ImageKey = node.Name.ToLower().Replace(" ", "_");
                    
                    // Add orbital velocity based on distance from star
                    if (distanceFromStar > 0)
                    {
                        var orbitalSpeed = Math.Sqrt(10000.0f / distanceFromStar) * 0.1f; // Simplified orbital mechanics
                        var angle = (float)(_random.NextDouble() * 2 * Math.PI);
                        celestialBody.Velocity = new Vector2D(
                            (float)(orbitalSpeed * Math.Cos(angle + Math.PI / 2)),
                            (float)(orbitalSpeed * Math.Sin(angle + Math.PI / 2))
                        );
                    }
                    break;
                    
                case "space station":
                    celestialBody.Mass = 100.0f + (float)(_random.NextDouble() * 200.0f);
                    celestialBody.Radius = 1.5f + (float)(_random.NextDouble() * 2.0f);
                    celestialBody.ImageKey = "station";
                    break;
                    
                case "orbital facility":
                    celestialBody.Mass = 50.0f + (float)(_random.NextDouble() * 100.0f);
                    celestialBody.Radius = 1.0f + (float)(_random.NextDouble() * 1.5f);
                    celestialBody.ImageKey = "facility";
                    break;
            }

            return celestialBody;
        }

        private float ParseDistanceFromStar(object distanceFromStar)
        {
            if (distanceFromStar is string str)
            {
                if (str.Contains("-"))
                {
                    // Handle ranges like "35-45 (belt)"
                    var parts = str.Split('-');
                    if (float.TryParse(parts[0], out var min) && parts.Length > 1)
                    {
                        var maxPart = parts[1].Split(' ')[0]; // Remove any additional text
                        if (float.TryParse(maxPart, out var max))
                        {
                            return (min + max) / 2; // Return average
                        }
                    }
                }
                else if (float.TryParse(str, out var value))
                {
                    return value;
                }
                return 0f;
            }
            else if (distanceFromStar is float f)
            {
                return f;
            }
            else if (distanceFromStar is double d)
            {
                return (float)d;
            }
            return 0f;
        }

        private void AddAsteroidFieldFromNode(Universe universe, SystemNode node)
        {
            if (!node.Coordinates.XMin.HasValue || !node.Coordinates.XMax.HasValue ||
                !node.Coordinates.YMin.HasValue || !node.Coordinates.YMax.HasValue)
            {
                return;
            }

            var centerX = (node.Coordinates.XMin.Value + node.Coordinates.XMax.Value) / 2;
            var centerY = (node.Coordinates.YMin.Value + node.Coordinates.YMax.Value) / 2;
            var rangeX = (node.Coordinates.XMax.Value - node.Coordinates.XMin.Value) / 2;
            var rangeY = (node.Coordinates.YMax.Value - node.Coordinates.YMin.Value) / 2;

            // Generate asteroids based on sub-nodes
            var asteroidCount = node.SubNodes.Count * 5; // Base number of asteroids
            
            for (int i = 0; i < asteroidCount; i++)
            {
                float offsetX = (float)(_random.NextDouble() * rangeX * 2 - rangeX);
                float offsetY = (float)(_random.NextDouble() * rangeY * 2 - rangeY);
                
                var asteroid = new CelestialBody($"{node.Name} Asteroid {i+1}", "asteroid", centerX + offsetX, centerY + offsetY)
                {
                    Mass = 10.0f + (float)(_random.NextDouble() * 30),
                    Radius = 0.3f + (float)(_random.NextDouble() * 1.2f),
                    ImageKey = $"asteroid_{_random.Next(1, 4)}"
                };
                
                // Add some random velocity
                asteroid.Velocity = new Vector2D(
                    (float)(_random.NextDouble() * 0.2 - 0.1),
                    (float)(_random.NextDouble() * 0.2 - 0.1)
                );
                
                universe.AddCelestialBody(asteroid);
            }
        }

        public void AddAsteroidField(Universe universe, float centerX, float centerY, int count, string fieldName)
        {
            for (int i = 0; i < count; i++)
            {
                float offsetX = (float)(_random.NextDouble() * 100 - 50);
                float offsetY = (float)(_random.NextDouble() * 100 - 50);
                
                var asteroid = new CelestialBody($"{fieldName} Asteroid {i+1}", "asteroid", centerX + offsetX, centerY + offsetY)
                {
                    Mass = 20.0f + (float)(_random.NextDouble() * 40),
                    Radius = 0.5f + (float)(_random.NextDouble() * 1.5f),
                    ImageKey = $"roid{_random.Next(1, 4)}"
                };
                
                // Add some random velocity
                asteroid.Velocity = new Vector2D(
                    (float)(_random.NextDouble() * 0.4 - 0.2),
                    (float)(_random.NextDouble() * 0.4 - 0.2)
                );
                
                universe.AddCelestialBody(asteroid);
            }
        }

        public void PopulateWithAgents(Universe universe, int traderCount, int minerCount, int explorerCount, int securityCount)
        {
            if (_systemData == null)
            {
                throw new InvalidOperationException("System data not loaded. Call GenerateCanonicalDurenSystemAsync first.");
            }

            // Create agents based on JSON configuration
            CreateAgentsFromConfig(universe);
            
            // Add additional generic agents if requested
            GenerateGenericAgents(universe, traderCount, minerCount, explorerCount, securityCount);
        }

        private void CreateAgentsFromConfig(Universe universe)
        {
            if (_systemData?.AgentAssets?.Agents == null) return;

            foreach (var agentAsset in _systemData.AgentAssets.Agents)
            {
                var agent = new Agent(agentAsset.Id, agentAsset.Affiliation, DetermineAgentBehaviorType(agentAsset.Affiliation), 
                    FindHeadquartersLocation(agentAsset.Affiliation), DetermineStartingCredits(agentAsset.Affiliation));
                agent.Name = agentAsset.Name;
                universe.AddAgent(agent);

                // Create ships from agent assets
                foreach (var asset in agentAsset.Assets.Where(a => a.Category == "ship"))
                {
                    var shipStats = _systemData.ShipStats.ShipTypes.FirstOrDefault(s => s.TypeId == asset.ShipTypeId);
                    if (shipStats != null)
                    {
                        var location = DetermineShipLocation(asset.Location, universe);
                        var ship = new Ship(asset.Name, agent.Id, asset.ShipTypeId ?? "freighter", (int)location.X, (int)location.Y);
                        ship.Description = asset.Description;
                        universe.AddShip(ship);
                        agent.AddShip(ship.Id);
                    }
                }
            }
        }

        private void GenerateGenericAgents(Universe universe, int traderCount, int minerCount, int explorerCount, int securityCount)
        {
            // Find key locations
            var stationTheta = universe.CelestialBodies.Find(b => b.Name.Contains("Station Theta"));
            var orbusLocation = universe.CelestialBodies.Find(b => b.Name == "Orbus");
            var varaeLocation = universe.CelestialBodies.Find(b => b.Name == "Varae");
            var beltLocation = universe.CelestialBodies.Find(b => b.Name.Contains("Duren's Belt"));

            // Generate traders
            for (int i = 0; i < traderCount; i++)
            {
                var agent = new Agent($"Trader-{i+1:D3}", "Traders Guild", "trader", stationTheta?.Id ?? "Station Theta", 15000);
                universe.AddAgent(agent);
                CreateShipsForAgent(universe, agent, new[] { "freighter", "courier" }, stationTheta);
            }
            
            // Generate miners
            for (int i = 0; i < minerCount; i++)
            {
                var agent = new Agent($"Miner-{i+1:D3}", "Miners Guild", "miner", orbusLocation?.Id ?? "Orbus", 10000);
                universe.AddAgent(agent);
                CreateShipsForAgent(universe, agent, new[] { "excavator", "prospector", "hauler" }, orbusLocation);
            }
            
            // Generate explorers
            for (int i = 0; i < explorerCount; i++)
            {
                var agent = new Agent($"Explorer-{i+1:D3}", "Spacer Brotherhood", "explorer", beltLocation?.Id ?? "Duren's Belt", 12000);
                universe.AddAgent(agent);
                CreateShipsForAgent(universe, agent, new[] { "explorer", "prospector" }, beltLocation);
            }
            
            // Generate security
            for (int i = 0; i < securityCount; i++)
            {
                var agent = new Agent($"Security-{i+1:D3}", "The Duren Authority", "patrol", varaeLocation?.Id ?? "Varae", 20000);
                universe.AddAgent(agent);
                CreateShipsForAgent(universe, agent, new[] { "interceptor", "gunship" }, varaeLocation);
            }
        }

        private void CreateShipsForAgent(Universe universe, Agent agent, string[] preferredShipTypes, CelestialBody? baseLocation)
        {
            if (_systemData?.ShipStats?.ShipTypes == null) return;

            var shipCount = _random.Next(1, 3);
            for (int i = 0; i < shipCount; i++)
            {
                var shipType = preferredShipTypes[_random.Next(preferredShipTypes.Length)];
                var shipStats = _systemData.ShipStats.ShipTypes.FirstOrDefault(s => s.TypeId == shipType);
                
                if (shipStats != null)
                {
                    var position = GetNearbyPosition(baseLocation);
                    var ship = new Ship($"{agent.Name}-Ship-{i+1}", agent.Id, shipStats.TypeId ?? shipType, (int)position.X, (int)position.Y);
                    universe.AddShip(ship);
                    agent.AddShip(ship.Id);
                }
            }
        }

        private string DetermineAgentBehaviorType(string affiliation)
        {
            return affiliation.ToLower() switch
            {
                var a when a.Contains("stratiron") => "miner",
                var a when a.Contains("voxacore") => "trader",
                var a when a.Contains("helix") => "explorer",
                var a when a.Contains("redspire") => "security",
                var a when a.Contains("miners") => "miner",
                var a when a.Contains("traders") => "trader",
                var a when a.Contains("bounty") => "security",
                var a when a.Contains("spacer") => "explorer",
                _ => "trader"
            };
        }

        private string FindHeadquartersLocation(string affiliation)
        {
            if (_systemData?.FactionsAndGuilds == null) return "Station Theta";

            var faction = _systemData.FactionsAndGuilds.Factions.FirstOrDefault(f => f.Name.Equals(affiliation, StringComparison.OrdinalIgnoreCase));
            if (faction != null) return faction.Headquarters;

            var corporation = _systemData.FactionsAndGuilds.Corporations.FirstOrDefault(c => c.Name.Equals(affiliation, StringComparison.OrdinalIgnoreCase));
            if (corporation != null) return corporation.Headquarters;

            var guild = _systemData.FactionsAndGuilds.Guilds.FirstOrDefault(g => g.Name.Equals(affiliation, StringComparison.OrdinalIgnoreCase));
            if (guild != null) return guild.Headquarters;

            return "Station Theta";
        }

        private int DetermineStartingCredits(string affiliation)
        {
            return affiliation.ToLower() switch
            {
                var a when a.Contains("stratiron") || a.Contains("voxacore") || a.Contains("redspire") => 25000,
                var a when a.Contains("helix") => 20000,
                var a when a.Contains("duren authority") => 30000,
                var a when a.Contains("guild") => 15000,
                var a when a.Contains("independent") => 8000,
                _ => 12000
            };
        }

        private Vector2D DetermineShipLocation(string locationDescription, Universe universe)
        {
            // Try to find a celestial body that matches the location description
            foreach (var body in universe.CelestialBodies)
            {
                if (locationDescription.Contains(body.Name, StringComparison.OrdinalIgnoreCase))
                {
                    return GetNearbyPosition(body);
                }
            }

            // Default to Station Theta area
            var stationTheta = universe.CelestialBodies.FirstOrDefault(b => b.Name.Contains("Station Theta"));
            return GetNearbyPosition(stationTheta);
        }

        private Vector2D GetNearbyPosition(CelestialBody? baseLocation)
        {
            if (baseLocation == null)
            {
                return new Vector2D(0, 0);
            }

            var offsetX = (float)(_random.NextDouble() * 100 - 50);
            var offsetY = (float)(_random.NextDouble() * 100 - 50);
            
            return new Vector2D(baseLocation.Position.X + offsetX, baseLocation.Position.Y + offsetY);
        }
    }
} 