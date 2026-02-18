using System;
using System.Collections.Generic;
using SpaceTrader.Common;
using Newtonsoft.Json;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Represents an autonomous agent in the SpaceTrader simulation
    /// </summary>
    public class Agent
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("shipId")]
        public string ShipId { get; set; } = string.Empty;
        
        [JsonProperty("ownerId")]
        public string OwnerId { get; set; } = string.Empty;
        
        [JsonProperty("ownerName")]
        public string OwnerName { get; set; } = string.Empty;
        
        [JsonProperty("faction")]
        public string Faction { get; set; } = string.Empty;
        
        [JsonProperty("affiliation")]
        public string Affiliation { get; set; } = string.Empty;
        
        [JsonProperty("position")]
        public GridCoordinate Position { get; set; } = new GridCoordinate();
        
        [JsonProperty("gridPosition")]
        public GridCoordinate GridPosition { get; set; } = new GridCoordinate();
        
        [JsonProperty("currentLocationName")]
        public string CurrentLocationName { get; set; } = string.Empty;
        
        [JsonProperty("status")]
        public AgentStatus Status { get; set; } = AgentStatus.Active;
        
        [JsonProperty("behaviorType")]
        public string BehaviorType { get; set; } = string.Empty;
        
        [JsonProperty("currentMission")]
        public Mission? CurrentMission { get; set; }
        
        [JsonProperty("currentMissions")]
        public List<Mission> CurrentMissions { get; set; } = new List<Mission>();
        
        [JsonProperty("currentTask")]
        public AgentTask? CurrentTask { get; set; }
        
        [JsonProperty("currentGoal")]
        public string CurrentGoal { get; set; } = string.Empty;
        
        [JsonProperty("credits")]
        public decimal Credits { get; set; }
        
        [JsonProperty("reputation")]
        public int Reputation { get; set; }
        
        [JsonProperty("cargo")]
        public Cargo Cargo { get; set; } = new Cargo();
        
        [JsonProperty("maxCargo")]
        public int MaxCargo { get; set; } = 100;
        
        [JsonProperty("currentCargo")]
        public float CurrentCargo => Cargo.GetTotalAmount();
        
        [JsonProperty("lastUpdate")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
        
        [JsonProperty("homeStation")]
        public string HomeStation { get; set; } = string.Empty;
        
        [JsonProperty("experience")]
        public int Experience { get; set; }
        
        [JsonProperty("level")]
        public int Level { get; set; } = 1;
        
        [JsonProperty("skills")]
        public Dictionary<string, int> Skills { get; set; } = new Dictionary<string, int>();
        
        [JsonProperty("preferences")]
        public AgentPreferences Preferences { get; set; } = new AgentPreferences();
        
        [JsonProperty("assets")]
        public List<Asset> Assets { get; set; } = new List<Asset>();
        
        [JsonProperty("profitFocus")]
        public float ProfitFocus { get; set; } = 0.7f;
        
        [JsonProperty("riskTolerance")]
        public float RiskTolerance { get; set; } = 0.5f;
        
        [JsonProperty("taskProgress")]
        public float TaskProgress { get; set; } = 0.0f;
        
        [JsonProperty("decisionCooldown")]
        public DateTime DecisionCooldown { get; set; } = DateTime.MinValue;
        
        /// <summary>
        /// Set the current task for the agent using AgentTask enum
        /// </summary>
        public void SetTask(AgentTask task)
        {
            CurrentTask = task;
            CurrentGoal = task.ToString();
            TaskProgress = 0.0f;
        }
        
        /// <summary>
        /// Set the current task for the agent using AgentTask enum with initial progress
        /// </summary>
        public void SetTask(AgentTask task, float initialProgress)
        {
            CurrentTask = task;
            CurrentGoal = task.ToString();
            TaskProgress = initialProgress;
        }
        
        /// <summary>
        /// Set the decision cooldown for a specified number of seconds
        /// </summary>
        public void SetDecisionCooldown(int seconds)
        {
            DecisionCooldown = DateTime.UtcNow.AddSeconds(seconds);
        }
        
        /// <summary>
        /// Check if the decision cooldown has expired
        /// </summary>
        public bool IsDecisionCooldownExpired()
        {
            return DateTime.UtcNow >= DecisionCooldown;
        }
        
        /// <summary>
        /// Check if agent should make a new decision based on current state
        /// </summary>
        public bool ShouldMakeNewDecision()
        {
            // Make a new decision if the agent is idle or has completed a task
            if (CurrentTask == AgentTask.Idle || TaskProgress >= 100)
                return true;

            // Make a new decision if the cooldown has expired
            if (IsDecisionCooldownExpired())
                return true;

            // Otherwise, continue with the current task
            return false;
        }
        
        /// <summary>
        /// Set the current task for the agent using string (for backward compatibility)
        /// </summary>
        public void SetTask(string taskDescription)
        {
            CurrentGoal = taskDescription;
            TaskProgress = 0.0f;
        }
        
        /// <summary>
        /// Set the current task for the agent using string with initial progress (for backward compatibility)
        /// </summary>
        public void SetTask(string taskDescription, float initialProgress)
        {
            CurrentGoal = taskDescription;
            TaskProgress = initialProgress;
        }
        
        /// <summary>
        /// Update the progress of the current task
        /// </summary>
        public void UpdateTaskProgress(float progressIncrement)
        {
            TaskProgress = Math.Min(1.0f, TaskProgress + progressIncrement);
        }
        
        /// <summary>
        /// Check if agent has available cargo space
        /// </summary>
        public bool HasCargoSpace(float requiredSpace = 1)
        {
            return CurrentCargo + requiredSpace <= MaxCargo;
        }
        
        /// <summary>
        /// Add cargo to the agent's inventory
        /// </summary>
        public bool AddCargo(string resourceType, float quantity)
        {
            if (!HasCargoSpace(quantity))
                return false;
                
            return Cargo.AddResource(resourceType, quantity);
        }
        
        /// <summary>
        /// Remove cargo from the agent's inventory
        /// </summary>
        public bool RemoveCargo(string resourceType, float quantity)
        {
            return Cargo.RemoveResource(resourceType, quantity);
        }
        
        /// <summary>
        /// Get total quantity of a specific resource type
        /// </summary>
        public float GetCargoQuantity(string resourceType)
        {
            return Cargo.GetResourceAmount(resourceType);
        }
    }
    
    /// <summary>
    /// Base class for agent assets
    /// </summary>
    public abstract class Asset
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("value")]
        public decimal Value { get; set; }
        
        [JsonProperty("location")]
        public string Location { get; set; } = string.Empty;
        
        [JsonProperty("type")]
        public string Type { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// Vehicle asset for agents
    /// </summary>
    public class Vehicle : Asset
    {
        [JsonProperty("vehicleType")]
        public string VehicleType { get; set; } = string.Empty;
        
        [JsonProperty("capacity")]
        public int Capacity { get; set; }
        
        [JsonProperty("condition")]
        public float Condition { get; set; } = 1.0f;
        
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        
        [JsonProperty("category")]
        public string Category { get; set; } = string.Empty;
        
        [JsonProperty("shipTypeId")]
        public string ShipTypeId { get; set; } = string.Empty;
        
        [JsonProperty("customFeatures")]
        public List<string> CustomFeatures { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// Residence asset for agents
    /// </summary>
    public class Residence : Asset
    {
        [JsonProperty("residenceType")]
        public string ResidenceType { get; set; } = string.Empty;
        
        [JsonProperty("capacity")]
        public int Capacity { get; set; }
        
        [JsonProperty("amenities")]
        public List<string> Amenities { get; set; } = new List<string>();
        
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        
        [JsonProperty("securityLevel")]
        public int SecurityLevel { get; set; } = 1;
    }
    
    /// <summary>
    /// Agent preferences for decision making
    /// </summary>
    public class AgentPreferences
    {
        [JsonProperty("riskTolerance")]
        public float RiskTolerance { get; set; } = 0.5f;
        
        [JsonProperty("profitMinimum")]
        public decimal ProfitMinimum { get; set; } = 100m;
        
        [JsonProperty("maxTravelDistance")]
        public int MaxTravelDistance { get; set; } = 50;
        
        [JsonProperty("preferredResources")]
        public List<string> PreferredResources { get; set; } = new List<string>();
        
        [JsonProperty("avoidedFactions")]
        public List<string> AvoidedFactions { get; set; } = new List<string>();
        
        [JsonProperty("tradingStrategy")]
        public string TradingStrategy { get; set; } = "balanced";
        
        [JsonProperty("miningStrategy")]
        public string MiningStrategy { get; set; } = "efficient";
    }
} 