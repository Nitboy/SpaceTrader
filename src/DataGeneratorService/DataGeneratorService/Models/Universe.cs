using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace DataGeneratorService.Models
{
    public class Universe
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("celestial_bodies")]
        public List<CelestialBody> CelestialBodies { get; set; }

        [JsonProperty("ships")]
        public List<Ship> Ships { get; set; }

        [JsonProperty("agents")]
        public List<Agent> Agents { get; set; }

        [JsonProperty("tick")]
        public long Tick { get; set; }

        [JsonProperty("simulation_speed")]
        public float SimulationSpeed { get; set; }

        [JsonProperty("bounds")]
        public UniverseBounds Bounds { get; set; }

        public Universe()
        {
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            Description = string.Empty;
            CelestialBodies = new List<CelestialBody>();
            Ships = new List<Ship>();
            Agents = new List<Agent>();
            Tick = 0;
            SimulationSpeed = 1.0f;
            Bounds = new UniverseBounds
            {
                MinX = -1000,
                MaxX = 1000,
                MinY = -1000,
                MaxY = 1000
            };
        }

        public Universe(string name, string description)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Description = description;
            CelestialBodies = new List<CelestialBody>();
            Ships = new List<Ship>();
            Agents = new List<Agent>();
            Tick = 0;
            SimulationSpeed = 1.0f;
            Bounds = new UniverseBounds
            {
                MinX = -1000,
                MaxX = 1000,
                MinY = -1000,
                MaxY = 1000
            };
        }

        public void AddCelestialBody(CelestialBody body)
        {
            CelestialBodies.Add(body);
        }

        public void AddShip(Ship ship)
        {
            Ships.Add(ship);
        }

        public void AddAgent(Agent agent)
        {
            Agents.Add(agent);
        }

        public CelestialBody? GetCelestialBodyById(string id)
        {
            return CelestialBodies.FirstOrDefault(b => b.Id == id);
        }

        public Ship? GetShipById(string id)
        {
            return Ships.FirstOrDefault(s => s.Id == id);
        }

        public Agent? GetAgentById(string id)
        {
            return Agents.FirstOrDefault(a => a.Id == id);
        }

        public List<Ship> GetShipsByAgentId(string agentId)
        {
            return Ships.Where(s => s.AgentId == agentId).ToList();
        }

        public void RemoveShip(string id)
        {
            var ship = GetShipById(id);
            if (ship != null)
            {
                Ships.Remove(ship);
            }
        }

        public void RemoveAgent(string id)
        {
            var agent = GetAgentById(id);
            if (agent != null)
            {
                // Remove all ships owned by this agent
                var agentShips = GetShipsByAgentId(id);
                foreach (var ship in agentShips)
                {
                    Ships.Remove(ship);
                }
                
                Agents.Remove(agent);
            }
        }

        public void UpdatePositions(float deltaTime)
        {
            // Celestial bodies are now static in the grid system - no movement needed
            // This aligns with the simplified grid-based movement where planets/stations have fixed coordinates
            
            // Ships use grid-based movement (no deltaTime parameter needed)
            foreach (var ship in Ships)
            {
                ship.UpdatePosition(); // Grid-based method without deltaTime
            }

            // Increment tick
            Tick++;
        }

        public List<CelestialBody> GetCelestialBodiesByType(string type)
        {
            return CelestialBodies.Where(b => b.Type.Equals(type, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Ship> GetShipsByType(string shipType)
        {
            return Ships.Where(s => s.ShipType.Equals(shipType, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Agent> GetAgentsByFaction(string faction)
        {
            return Agents.Where(a => a.Faction.Equals(faction, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Agent> GetAgentsByBehaviorType(string behaviorType)
        {
            return Agents.Where(a => a.BehaviorType.Equals(behaviorType, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public CelestialBody? FindNearestCelestialBody(Vector2D position, string? type = null)
        {
            var bodies = type == null ? CelestialBodies : GetCelestialBodiesByType(type);
            
            if (bodies.Count == 0)
                return null;
                
            return bodies.OrderBy(b => 
                Math.Pow(b.Position.X - position.X, 2) + 
                Math.Pow(b.Position.Y - position.Y, 2)
            ).First();
        }

        public Ship? FindNearestShip(Vector2D position, string? agentId = null)
        {
            var ships = agentId == null ? Ships : GetShipsByAgentId(agentId);
            
            if (ships.Count == 0)
                return null;
                
            return ships.OrderBy(s => 
                Math.Pow(s.GridPosition.X - position.X, 2) + 
                Math.Pow(s.GridPosition.Y - position.Y, 2)
            ).First();
        }

        /// <summary>
        /// Find nearest celestial body using grid coordinates
        /// </summary>
        public CelestialBody? FindNearestCelestialBodyGrid(GridCoordinate position, string? type = null)
        {
            var bodies = type == null ? CelestialBodies : GetCelestialBodiesByType(type);
            
            if (bodies.Count == 0)
                return null;
                
            return bodies.OrderBy(b => 
                Math.Abs((int)Math.Round(b.Position.X) - position.X) + 
                Math.Abs((int)Math.Round(b.Position.Y) - position.Y)
            ).First();
        }

        /// <summary>
        /// Find nearest ship using grid coordinates
        /// </summary>
        public Ship? FindNearestShipGrid(GridCoordinate position, string? agentId = null)
        {
            var ships = agentId == null ? Ships : GetShipsByAgentId(agentId);
            
            if (ships.Count == 0)
                return null;
                
            return ships.OrderBy(s => 
                Math.Abs(s.GridPosition.X - position.X) + 
                Math.Abs(s.GridPosition.Y - position.Y)
            ).First();
        }
    }

    public class UniverseBounds
    {
        [JsonProperty("min_x")]
        public float MinX { get; set; }

        [JsonProperty("max_x")]
        public float MaxX { get; set; }

        [JsonProperty("min_y")]
        public float MinY { get; set; }

        [JsonProperty("max_y")]
        public float MaxY { get; set; }

        public float Width => MaxX - MinX;
        public float Height => MaxY - MinY;
    }
} 