using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Represents the current state of the universe for use in agent decision making.
    /// </summary>
    public class UniverseState
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("tick")]
        public long Tick { get; set; }

        [JsonProperty("celestial_bodies")]
        public Dictionary<string, CelestialBody> CelestialBodies { get; set; }

        [JsonProperty("ships")]
        public Dictionary<string, Ship> Ships { get; set; }

        [JsonProperty("agents")]
        public Dictionary<string, Agent> Agents { get; set; }

        [JsonProperty("simulation_speed")]
        public float SimulationSpeed { get; set; }

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; }

        public UniverseState()
        {
            Id = Guid.NewGuid().ToString();
            CelestialBodies = new Dictionary<string, CelestialBody>();
            Ships = new Dictionary<string, Ship>();
            Agents = new Dictionary<string, Agent>();
            LastUpdated = DateTime.UtcNow;
        }

        /// <summary>
        /// Get all celestial bodies of a specific type
        /// </summary>
        public IEnumerable<CelestialBody> GetCelestialBodiesByType(string type)
        {
            return CelestialBodies.Values
                .Where(body => body.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Get a celestial body by its ID
        /// </summary>
        public CelestialBody? GetCelestialBodyById(string id)
        {
            return CelestialBodies.TryGetValue(id, out var body) ? body : null;
        }

        /// <summary>
        /// Get a ship by its ID
        /// </summary>
        public Ship? GetShipById(string id)
        {
            return Ships.TryGetValue(id, out var ship) ? ship : null;
        }

        /// <summary>
        /// Get an agent by its ID
        /// </summary>
        public Agent? GetAgentById(string id)
        {
            return Agents.TryGetValue(id, out var agent) ? agent : null;
        }

        /// <summary>
        /// Get all ships owned by a specific agent
        /// </summary>
        public IEnumerable<Ship> GetShipsByAgentId(string agentId)
        {
            return Ships.Values
                .Where(ship => ship.AgentId == agentId);
        }

        /// <summary>
        /// Find the nearest celestial body of a specific type to a position
        /// </summary>
        public CelestialBody? FindNearestCelestialBody(Vector2D position, string? type = null)
        {
            var bodies = type == null
                ? CelestialBodies.Values
                : GetCelestialBodiesByType(type);

            return bodies
                .OrderBy(body => CalculateDistanceSquared(position, body.Position))
                .FirstOrDefault();
        }

        /// <summary>
        /// Find the nearest ship to a position, optionally filtering by agent ID
        /// </summary>
        public Ship? FindNearestShip(Vector2D position, string? agentId = null)
        {
            var ships = agentId == null
                ? Ships.Values
                : GetShipsByAgentId(agentId);

            return ships
                .OrderBy(ship => CalculateDistanceSquared(position, ship.Position))
                .FirstOrDefault();
        }

        /// <summary>
        /// Find all celestial bodies within a certain range of a position
        /// </summary>
        public IEnumerable<CelestialBody> FindCelestialBodiesInRange(Vector2D position, float range, string? type = null)
        {
            var rangeSquared = range * range;
            var bodies = type == null
                ? CelestialBodies.Values
                : GetCelestialBodiesByType(type);

            return bodies
                .Where(body => CalculateDistanceSquared(position, body.Position) <= rangeSquared);
        }

        /// <summary>
        /// Find all ships within a certain range of a position
        /// </summary>
        public IEnumerable<Ship> FindShipsInRange(Vector2D position, float range, string? excludeAgentId = null)
        {
            var rangeSquared = range * range;
            var ships = Ships.Values;

            return ships
                .Where(ship => ship.AgentId != excludeAgentId && 
                               CalculateDistanceSquared(position, ship.Position) <= rangeSquared);
        }

        /// <summary>
        /// Check if a resource type is available at any celestial body
        /// </summary>
        public bool IsResourceAvailable(string resourceType)
        {
            return CelestialBodies.Values
                .Any(body => body.HasResource(resourceType));
        }

        /// <summary>
        /// Find all celestial bodies that have a specific resource
        /// </summary>
        public IEnumerable<CelestialBody> FindBodiesWithResource(string resourceType)
        {
            return CelestialBodies.Values
                .Where(body => body.HasResource(resourceType));
        }

        /// <summary>
        /// Find the best market to sell a resource based on price
        /// </summary>
        public CelestialBody? FindBestMarketToSell(string resourceType)
        {
            return CelestialBodies.Values
                .Where(body => body.MarketPrices.ContainsKey(resourceType))
                .OrderByDescending(body => body.MarketPrices[resourceType])
                .FirstOrDefault();
        }

        /// <summary>
        /// Find the best market to buy a resource based on price
        /// </summary>
        public CelestialBody? FindBestMarketToBuy(string resourceType)
        {
            return CelestialBodies.Values
                .Where(body => body.MarketPrices.ContainsKey(resourceType))
                .OrderBy(body => body.MarketPrices[resourceType])
                .FirstOrDefault();
        }

        /// <summary>
        /// Calculate the squared distance between two positions (faster than calculating actual distance)
        /// </summary>
        private float CalculateDistanceSquared(Vector2D a, Vector2D b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            return dx * dx + dy * dy;
        }
    }
} 