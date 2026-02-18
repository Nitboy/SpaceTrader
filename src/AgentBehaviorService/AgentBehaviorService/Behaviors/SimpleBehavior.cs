using Microsoft.Extensions.Logging;
using AgentBehaviorService.Models;

namespace AgentBehaviorService.Behaviors;

/// <summary>
/// Simple behavior implementation that provides stub functionality for basic compilation
/// </summary>
public class SimpleBehavior : IBehavior
{
    private readonly ILogger<SimpleBehavior> _logger;

    public string BehaviorType => "simple";

    public SimpleBehavior(ILogger<SimpleBehavior> logger)
    {
        _logger = logger;
    }

    public void InitializeAgent(Agent agent)
    {
        agent.CurrentGoal = "Simple agent behavior";
        agent.SetTask(AgentTask.Idle);
    }

    public bool ShouldMakeNewDecision(Agent agent, UniverseState state)
    {
        return agent.ShouldMakeNewDecision();
    }

    public Task<DecisionResult> MakeDecisionAsync(Agent agent, UniverseState state)
    {
        _logger.LogInformation($"Simple agent {agent.Name} making decision");
        
        // Simple decision: just be idle
        agent.SetTask(AgentTask.Idle);
        agent.SetDecisionCooldown(10);
        
        return Task.FromResult(DecisionResult.Idle($"Agent {agent.Name} remains idle"));
    }

    public Task<bool> UpdateAgentStateAsync(Agent agent, UniverseState state)
    {
        // Simple stub - just check if decision cooldown expired
        return Task.FromResult(agent.ShouldMakeNewDecision());
    }
} 