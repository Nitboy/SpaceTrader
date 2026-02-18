using System;
using System.Threading.Tasks;
using AgentBehaviorService.Models;
using Microsoft.Extensions.Logging;

namespace AgentBehaviorService.Behaviors
{
    /// <summary>
    /// Simple trader behavior that makes agents idle
    /// Following YAGNI principles - complexity removed until actually needed
    /// </summary>
    public class TraderBehavior : IBehavior
    {
        private readonly ILogger<TraderBehavior> _logger;

        public string BehaviorType => "trader";

        public TraderBehavior(ILogger<TraderBehavior> logger)
        {
            _logger = logger;
        }

        public void InitializeAgent(Agent agent)
        {
            _logger.LogInformation($"Initializing trader agent {agent.Name}");
            agent.SetTask(AgentTask.Idle);
            agent.CurrentGoal = "Idle trader agent";
        }

        public bool ShouldMakeNewDecision(Agent agent, UniverseState state)
        {
            // Simple cooldown check using proper DateTime methods
            return agent.IsDecisionCooldownExpired();
        }

        public Task<DecisionResult> MakeDecisionAsync(Agent agent, UniverseState state)
        {
            _logger.LogInformation($"Trader {agent.Name} making decision - staying idle");
            
            // Simple behavior: just stay idle
            agent.SetTask(AgentTask.Idle);
            agent.CurrentGoal = "Idle trading agent";
            agent.SetDecisionCooldown(10); // 10 tick cooldown
            
            return Task.FromResult(DecisionResult.Idle("Simple trader agent staying idle"));
        }

        public Task<bool> UpdateAgentStateAsync(Agent agent, UniverseState state)
        {
            // Simple state update
            _logger.LogDebug($"Updating trader agent {agent.Name} state");
            return Task.FromResult(false); // No state changes
        }
    }
} 