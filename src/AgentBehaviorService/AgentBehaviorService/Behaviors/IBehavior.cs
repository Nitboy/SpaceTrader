using AgentBehaviorService.Models;
using System.Threading.Tasks;

namespace AgentBehaviorService.Behaviors
{
    /// <summary>
    /// Interface for all agent behavior strategies.
    /// Each behavior type will implement this interface with its own decision-making logic.
    /// </summary>
    public interface IBehavior
    {
        /// <summary>
        /// Get the type of this behavior.
        /// </summary>
        string BehaviorType { get; }

        /// <summary>
        /// Make a decision for the agent based on the current state of the universe.
        /// </summary>
        /// <param name="agent">The agent making the decision</param>
        /// <param name="state">The current universe state</param>
        /// <returns>A task that resolves when the decision has been made</returns>
        Task<DecisionResult> MakeDecisionAsync(Agent agent, UniverseState state);

        /// <summary>
        /// Update agent behavior state based on tick without making a new decision.
        /// This is for continuing in-progress actions.
        /// </summary>
        /// <param name="agent">The agent to update</param>
        /// <param name="state">The current universe state</param>
        /// <returns>True if the agent's state was updated, false otherwise</returns>
        Task<bool> UpdateAgentStateAsync(Agent agent, UniverseState state);

        /// <summary>
        /// Evaluate if a new decision is needed.
        /// </summary>
        /// <param name="agent">The agent to evaluate</param>
        /// <param name="state">The current universe state</param>
        /// <returns>True if a new decision is needed, false otherwise</returns>
        bool ShouldMakeNewDecision(Agent agent, UniverseState state);

        /// <summary>
        /// Initialize any behavior-specific state for a new agent.
        /// </summary>
        /// <param name="agent">The agent to initialize</param>
        void InitializeAgent(Agent agent);
    }

    /// <summary>
    /// Result of a behavior decision, containing the action to take and related data.
    /// </summary>
    public class DecisionResult
    {
        /// <summary>
        /// The action type decided upon
        /// </summary>
        public DecisionType Decision { get; set; }

        /// <summary>
        /// The target celestial body for the action, if applicable
        /// </summary>
        public string TargetCelestialBodyId { get; set; }

        /// <summary>
        /// The target ship for the action, if applicable
        /// </summary>
        public string TargetShipId { get; set; }

        /// <summary>
        /// The resource type for the action, if applicable
        /// </summary>
        public string ResourceType { get; set; }

        /// <summary>
        /// The quantity for the action, if applicable
        /// </summary>
        public float Quantity { get; set; }

        /// <summary>
        /// The ship ID to use for the action, if applicable
        /// </summary>
        public string ShipId { get; set; }

        /// <summary>
        /// Additional data for the decision, if needed
        /// </summary>
        public string AdditionalData { get; set; }

        /// <summary>
        /// Description of the decision for logging and visualization
        /// </summary>
        public string Description { get; set; }

        public DecisionResult()
        {
            TargetCelestialBodyId = string.Empty;
            TargetShipId = string.Empty;
            ResourceType = string.Empty;
            ShipId = string.Empty;
            AdditionalData = string.Empty;
            Description = string.Empty;
        }

        /// <summary>
        /// Create a result for a travel decision
        /// </summary>
        public static DecisionResult Travel(string shipId, string destinationId, string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Travel,
                ShipId = shipId,
                TargetCelestialBodyId = destinationId,
                Description = description ?? $"Travel to {destinationId}"
            };
        }

        /// <summary>
        /// Create a result for a mining decision
        /// </summary>
        public static DecisionResult Mine(string shipId, string asteroidId, string resourceType, string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Mine,
                ShipId = shipId,
                TargetCelestialBodyId = asteroidId,
                ResourceType = resourceType,
                Description = description ?? $"Mine {resourceType} at {asteroidId}"
            };
        }

        /// <summary>
        /// Create a result for a trading decision
        /// </summary>
        public static DecisionResult Trade(string shipId, string stationId, string resourceType, float quantity, bool isBuy, string? description = null)
        {
            return new DecisionResult
            {
                Decision = isBuy ? DecisionType.Buy : DecisionType.Sell,
                ShipId = shipId,
                TargetCelestialBodyId = stationId,
                ResourceType = resourceType,
                Quantity = quantity,
                Description = description ?? $"{(isBuy ? "Buy" : "Sell")} {quantity} of {resourceType} at {stationId}"
            };
        }

        /// <summary>
        /// Create a result for an attack decision
        /// </summary>
        public static DecisionResult Attack(string shipId, string targetShipId, string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Attack,
                ShipId = shipId,
                TargetShipId = targetShipId,
                Description = description ?? $"Attack ship {targetShipId}"
            };
        }

        /// <summary>
        /// Create a result for a dock decision
        /// </summary>
        public static DecisionResult Dock(string shipId, string stationId, string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Dock,
                ShipId = shipId,
                TargetCelestialBodyId = stationId,
                Description = description ?? $"Dock at {stationId}"
            };
        }

        /// <summary>
        /// Create a result for a refuel decision
        /// </summary>
        public static DecisionResult Refuel(string shipId, string stationId, float amount, string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Refuel,
                ShipId = shipId,
                TargetCelestialBodyId = stationId,
                Quantity = amount,
                Description = description ?? $"Refuel {amount} units at {stationId}"
            };
        }

        /// <summary>
        /// Create a result for an idle decision
        /// </summary>
        public static DecisionResult Idle(string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Idle,
                Description = description ?? "No action needed"
            };
        }

        /// <summary>
        /// Create a result for an explore decision
        /// </summary>
        public static DecisionResult Explore(string shipId, string targetRegionId, string? description = null)
        {
            return new DecisionResult
            {
                Decision = DecisionType.Explore,
                ShipId = shipId,
                TargetCelestialBodyId = targetRegionId,
                Description = description ?? $"Explore region {targetRegionId}"
            };
        }
    }

    /// <summary>
    /// Types of decisions an agent can make
    /// </summary>
    public enum DecisionType
    {
        Idle,
        Travel,
        Mine,
        Buy,
        Sell,
        Dock,
        Undock,
        Refuel,
        Repair,
        Attack,
        Defend,
        Flee,
        Explore,
        Scan,
        LoadCargo,
        UnloadCargo
    }
} 