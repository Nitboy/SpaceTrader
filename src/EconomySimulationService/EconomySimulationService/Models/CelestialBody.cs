using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class CelestialBody
    {
        [JsonProperty("id")]
        public required string Id { get; set; }

        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("type")]
        public required string Type { get; set; }

        [JsonProperty("position")]
        public required Vector2D Position { get; set; }

        [JsonProperty("resources")]
        public Dictionary<string, float> Resources { get; set; } = new Dictionary<string, float>();

        [JsonProperty("faction")]
        public required string Faction { get; set; }

        [JsonProperty("population")]
        public int Population { get; set; }

        [JsonProperty("description")]
        public required string Description { get; set; }

        [JsonProperty("is_station")]
        public bool IsStation { get; set; }

        [JsonProperty("parent_body_id")]
        public required string ParentBodyId { get; set; }

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; }
    }
} 