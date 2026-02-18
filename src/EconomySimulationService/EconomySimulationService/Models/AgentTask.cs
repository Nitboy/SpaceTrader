using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class AgentTask
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public required string Type { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("target_id")]
        public required string TargetId { get; set; }

        [JsonProperty("target_type")]
        public required string TargetType { get; set; }

        [JsonProperty("resource_id")]
        public required string ResourceId { get; set; }

        [JsonProperty("quantity")]
        public float Quantity { get; set; }

        [JsonProperty("max_price")]
        public float MaxPrice { get; set; }

        [JsonProperty("min_price")]
        public float MinPrice { get; set; }

        [JsonProperty("start_time")]
        public DateTime StartTime { get; set; }

        [JsonProperty("estimated_completion_time")]
        public DateTime EstimatedCompletionTime { get; set; }

        [JsonProperty("priority")]
        public int Priority { get; set; }

        [JsonProperty("ship_id")]
        public required string ShipId { get; set; }

        [JsonProperty("data")]
        public required Dictionary<string, object> Data { get; set; }

        public AgentTask()
        {
            Id = Guid.NewGuid().ToString();
            StartTime = DateTime.UtcNow;
            Status = "Pending";
        }
    }
} 