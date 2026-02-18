using System;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class AgentStatus
    {
        [JsonProperty("current_state")]
        public string CurrentState { get; set; } = "Idle";

        [JsonProperty("current_celestial_body_id")]
        public required string CurrentCelestialBodyId { get; set; }

        [JsonProperty("current_market_id")]
        public required string CurrentMarketId { get; set; }

        [JsonProperty("last_trade_time")]
        public DateTime? LastTradeTime { get; set; }

        [JsonProperty("last_movement_time")]
        public DateTime? LastMovementTime { get; set; }

        [JsonProperty("cooldown_until")]
        public DateTime? CooldownUntil { get; set; }

        [JsonProperty("is_busy")]
        public bool IsBusy { get; set; }

        [JsonProperty("task_queue_count")]
        public int TaskQueueCount { get; set; }

        [JsonProperty("resource_needs")]
        public string[] ResourceNeeds { get; set; } = Array.Empty<string>();

        [JsonProperty("last_profit")]
        public int LastProfit { get; set; }

        [JsonProperty("last_trading_resource")]
        public required string LastTradingResource { get; set; }
    }
} 