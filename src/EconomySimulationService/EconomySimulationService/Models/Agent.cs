using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class Agent
    {
        [JsonProperty("id")]
        public required string Id { get; set; }

        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("faction")]
        public required string Faction { get; set; }

        [JsonProperty("behavior_type")]
        public required string BehaviorType { get; set; }

        [JsonProperty("credits")]
        public int Credits { get; set; }

        [JsonProperty("owned_ships")]
        public List<string> OwnedShipIds { get; set; } = new List<string>();

        [JsonProperty("home_celestial_body_id")]
        public required string HomeCelestialBodyId { get; set; }

        [JsonProperty("current_task")]
        public required AgentTask CurrentTask { get; set; }

        [JsonProperty("status")]
        public required AgentStatus Status { get; set; }

        [JsonProperty("reputation")]
        public Dictionary<string, int> Reputation { get; set; } = new Dictionary<string, int>();

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; }
    }
} 