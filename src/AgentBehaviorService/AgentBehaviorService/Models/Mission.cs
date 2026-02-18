using System;
using System.Collections.Generic;
using System.Linq;
using SpaceTrader.Common;
using Newtonsoft.Json;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Represents a mission that an agent can undertake
    /// </summary>
    public class Mission
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        
        [JsonProperty("type")]
        public MissionType Type { get; set; } = MissionType.Trade;
        
        [JsonProperty("status")]
        public MissionStatus Status { get; set; } = MissionStatus.Available;
        
        [JsonProperty("agentId")]
        public string AgentId { get; set; } = string.Empty;
        
        [JsonProperty("sourceLocation")]
        public GridCoordinate SourceLocation { get; set; } = new GridCoordinate();
        
        [JsonProperty("targetLocation")]
        public GridCoordinate TargetLocation { get; set; } = new GridCoordinate();
        
        [JsonProperty("reward")]
        public decimal Reward { get; set; }
        
        [JsonProperty("deadline")]
        public DateTime? Deadline { get; set; }
        
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [JsonProperty("startedAt")]
        public DateTime? StartedAt { get; set; }
        
        [JsonProperty("startTime")]
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        
        [JsonProperty("endTime")]
        public DateTime? EndTime { get; set; }
        
        [JsonProperty("completedAt")]
        public DateTime? CompletedAt { get; set; }
        
        [JsonProperty("objectives")]
        public List<string> Objectives { get; set; } = new List<string>();
        
        [JsonProperty("relatedAgentIds")]
        public List<string> RelatedAgentIds { get; set; } = new List<string>();
        
        [JsonProperty("requirements")]
        public MissionRequirements Requirements { get; set; } = new MissionRequirements();
        
        [JsonProperty("progress")]
        public MissionProgress Progress { get; set; } = new MissionProgress();
        
        [JsonProperty("priority")]
        public int Priority { get; set; } = 1;
        
        [JsonProperty("faction")]
        public string Faction { get; set; } = string.Empty;
        
        [JsonProperty("riskLevel")]
        public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;
        
        /// <summary>
        /// Check if the mission is expired
        /// </summary>
        public bool IsExpired => Deadline.HasValue && DateTime.UtcNow > Deadline.Value;
        
        /// <summary>
        /// Get the time remaining until deadline
        /// </summary>
        public TimeSpan? TimeRemaining => Deadline.HasValue ? Deadline.Value - DateTime.UtcNow : null;
        
        /// <summary>
        /// Calculate mission completion percentage
        /// </summary>
        public float CompletionPercentage => Progress.CalculateCompletionPercentage(Requirements);
    }
    
    /// <summary>
    /// Types of missions available to agents
    /// </summary>
    public enum MissionType
    {
        Trade,
        Mine,
        Transport,
        Explore,
        Combat,
        Escort,
        Reconnaissance,
        Research,
        Diplomacy,
        Emergency
    }
    
    /// <summary>
    /// Mission status indicators
    /// </summary>
    public enum MissionStatus
    {
        Available,
        Assigned,
        Active,
        InProgress,
        Completed,
        Failed,
        Cancelled,
        Expired
    }
    
    /// <summary>
    /// Risk levels for missions
    /// </summary>
    public enum RiskLevel
    {
        Low,
        Medium,
        High,
        Extreme
    }
    
    /// <summary>
    /// Mission requirements and constraints
    /// </summary>
    public class MissionRequirements
    {
        [JsonProperty("minCredits")]
        public decimal MinCredits { get; set; }
        
        [JsonProperty("minReputation")]
        public int MinReputation { get; set; }
        
        [JsonProperty("requiredSkills")]
        public Dictionary<string, int> RequiredSkills { get; set; } = new Dictionary<string, int>();
        
        [JsonProperty("requiredCargo")]
        public Dictionary<string, int> RequiredCargo { get; set; } = new Dictionary<string, int>();
        
        [JsonProperty("maxDistance")]
        public int MaxDistance { get; set; } = 100;
        
        [JsonProperty("allowedFactions")]
        public List<string> AllowedFactions { get; set; } = new List<string>();
        
        [JsonProperty("forbiddenFactions")]
        public List<string> ForbiddenFactions { get; set; } = new List<string>();
        
        [JsonProperty("shipTypeRestrictions")]
        public List<ShipType> ShipTypeRestrictions { get; set; } = new List<ShipType>();
    }
    
    /// <summary>
    /// Mission progress tracking
    /// </summary>
    public class MissionProgress
    {
        [JsonProperty("cargoDelivered")]
        public Dictionary<string, int> CargoDelivered { get; set; } = new Dictionary<string, int>();
        
        [JsonProperty("resourcesMined")]
        public Dictionary<string, int> ResourcesMined { get; set; } = new Dictionary<string, int>();
        
        [JsonProperty("locationsVisited")]
        public List<GridCoordinate> LocationsVisited { get; set; } = new List<GridCoordinate>();
        
        [JsonProperty("creditsEarned")]
        public decimal CreditsEarned { get; set; }
        
        [JsonProperty("experienceGained")]
        public int ExperienceGained { get; set; }
        
        [JsonProperty("checkpoints")]
        public List<string> Checkpoints { get; set; } = new List<string>();
        
        /// <summary>
        /// Calculate completion percentage based on requirements
        /// </summary>
        public float CalculateCompletionPercentage(MissionRequirements requirements)
        {
            // Simple percentage calculation based on cargo requirements
            if (requirements.RequiredCargo.Any())
            {
                float totalRequired = requirements.RequiredCargo.Values.Sum();
                float totalDelivered = CargoDelivered.Where(kv => requirements.RequiredCargo.ContainsKey(kv.Key))
                                                    .Sum(kv => Math.Min(kv.Value, requirements.RequiredCargo[kv.Key]));
                return totalRequired > 0 ? (totalDelivered / totalRequired) * 100f : 0f;
            }
            
            return 0f;
        }
    }
} 