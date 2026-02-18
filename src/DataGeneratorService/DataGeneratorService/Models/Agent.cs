using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace DataGeneratorService.Models
{
    public class Agent
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("faction")]
        public string Faction { get; set; }

        [JsonProperty("credits")]
        public int Credits { get; set; }

        [JsonProperty("reputation")]
        public Dictionary<string, int> Reputation { get; set; }

        [JsonProperty("headquarters")]
        public string HeadquartersId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("behavior_type")]
        public string BehaviorType { get; set; }

        [JsonProperty("ship_ids")]
        public List<string> ShipIds { get; set; }

        [JsonProperty("status")]
        public AgentStatus Status { get; set; }

        [JsonProperty("current_goal")]
        public string CurrentGoal { get; set; }

        [JsonProperty("image_key")]
        public string ImageKey { get; set; }

        public Agent()
        {
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            Faction = string.Empty;
            HeadquartersId = string.Empty;
            Description = string.Empty;
            BehaviorType = string.Empty;
            CurrentGoal = string.Empty;
            ImageKey = string.Empty;
            Reputation = new Dictionary<string, int>();
            ShipIds = new List<string>();
            Status = AgentStatus.Active;
        }

        public Agent(string name, string faction, string behaviorType, string headquartersId, int startingCredits = 10000)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Faction = faction;
            BehaviorType = behaviorType;
            HeadquartersId = headquartersId;
            Credits = startingCredits;
            Reputation = new Dictionary<string, int>
            {
                { faction, 100 } // Start with high reputation in own faction
            };
            ShipIds = new List<string>();
            Status = AgentStatus.Active;
            Description = $"{name} is a {behaviorType} agent from the {faction} faction";
            CurrentGoal = "Initializing";

            // Set image key based on faction or behavior type
            switch (faction.ToLower())
            {
                case "miners guild":
                    ImageKey = "miner_agent";
                    break;
                case "merchants alliance":
                    ImageKey = "merchant_agent";
                    break;
                case "explorers society":
                    ImageKey = "explorer_agent";
                    break;
                case "security force":
                    ImageKey = "security_agent";
                    break;
                default:
                    // Fallback to behavior type
                    switch (behaviorType.ToLower())
                    {
                        case "trader":
                            ImageKey = "trader_agent";
                            break;
                        case "miner":
                            ImageKey = "miner_agent";
                            break;
                        case "explorer":
                            ImageKey = "explorer_agent";
                            break;
                        case "patrol":
                            ImageKey = "patrol_agent";
                            break;
                        default:
                            ImageKey = "default_agent";
                            break;
                    }
                    break;
            }
        }

        public void AddCredits(int amount)
        {
            Credits += amount;
        }

        public bool RemoveCredits(int amount)
        {
            if (Credits >= amount)
            {
                Credits -= amount;
                return true;
            }
            return false;
        }

        public void AddShip(string shipId)
        {
            if (!ShipIds.Contains(shipId))
            {
                ShipIds.Add(shipId);
            }
        }

        public void RemoveShip(string shipId)
        {
            ShipIds.Remove(shipId);
        }

        public void UpdateReputation(string faction, int delta)
        {
            if (!Reputation.ContainsKey(faction))
            {
                Reputation[faction] = 0;
            }
            
            Reputation[faction] += delta;
            
            // Cap reputation between -100 and 100
            if (Reputation[faction] > 100)
                Reputation[faction] = 100;
            else if (Reputation[faction] < -100)
                Reputation[faction] = -100;
        }

        public void SetGoal(string goal)
        {
            CurrentGoal = goal;
        }

        public void SetStatus(AgentStatus newStatus)
        {
            Status = newStatus;
        }
    }

    public enum AgentStatus
    {
        Active,
        Inactive,
        Bankrupt,
        Trading,
        Mining,
        Exploring,
        Patrolling
    }
} 