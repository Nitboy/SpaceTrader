using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class Ship
    {
        [JsonProperty("id")]
        public required string Id { get; set; }

        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("owner_id")]
        public required string OwnerId { get; set; }

        [JsonProperty("type")]
        public required string Type { get; set; }

        [JsonProperty("position")]
        public required Vector2D Position { get; set; }

        [JsonProperty("velocity")]
        public required Vector2D Velocity { get; set; }

        [JsonProperty("cargo")]
        public Cargo Cargo { get; set; } = new Cargo();

        [JsonProperty("fuel_level")]
        public float FuelLevel { get; set; }

        [JsonProperty("max_fuel")]
        public float MaxFuel { get; set; }

        [JsonProperty("fuel_efficiency")]
        public float FuelEfficiency { get; set; }

        [JsonProperty("speed")]
        public float Speed { get; set; }

        [JsonProperty("max_speed")]
        public float MaxSpeed { get; set; }

        [JsonProperty("mass")]
        public float Mass { get; set; }

        [JsonProperty("destination")]
        public required Vector2D Destination { get; set; }

        [JsonProperty("destination_id")]
        public required string DestinationId { get; set; }

        [JsonProperty("status")]
        public required string Status { get; set; }

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; }
    }
} 