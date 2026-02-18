using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AgentBehaviorService.Behaviors;
using AgentBehaviorService.Kafka;
using AgentBehaviorService.Models;
using Microsoft.Extensions.Logging;

namespace AgentBehaviorService.Services
{
    public class AgentBehaviorOrchestrator
    {
        private readonly KafkaConsumer _kafkaConsumer;
        private readonly KafkaProducer _kafkaProducer;
        private readonly Dictionary<string, IBehavior> _behaviorStrategies;
        private readonly ILogger<AgentBehaviorOrchestrator> _logger;
        private Timer? _decisionTimer;
        private readonly TimeSpan _decisionInterval;
        private readonly object _lockObject = new object();
        private bool _isRunning;
        
        private readonly Dictionary<string, DateTime> _lastDecisionTime = new Dictionary<string, DateTime>();
        private readonly TimeSpan _minDecisionInterval = TimeSpan.FromSeconds(1);

        public AgentBehaviorOrchestrator(
            KafkaConsumer kafkaConsumer,
            KafkaProducer kafkaProducer,
            IEnumerable<IBehavior> behaviorStrategies,
            TimeSpan decisionInterval,
            ILogger<AgentBehaviorOrchestrator> logger)
        {
            _kafkaConsumer = kafkaConsumer ?? throw new ArgumentNullException(nameof(kafkaConsumer));
            _kafkaProducer = kafkaProducer ?? throw new ArgumentNullException(nameof(kafkaProducer));
            _behaviorStrategies = behaviorStrategies?.ToDictionary(b => b.BehaviorType, b => b) 
                               ?? throw new ArgumentNullException(nameof(behaviorStrategies));
            _decisionInterval = decisionInterval;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Start()
        {
            if (_isRunning)
            {
                _logger.LogWarning("Orchestrator is already running.");
                return;
            }

            _logger.LogInformation("Starting Agent Behavior Orchestrator...");
            
            // Start Kafka consumer
            _kafkaConsumer.Start();
            
            // Start the decision timer
            _decisionTimer = new Timer(
                async _ => await MakeDecisionsAsync(),
                null,
                TimeSpan.Zero,
                _decisionInterval);
                
            _isRunning = true;
            _logger.LogInformation("Agent Behavior Orchestrator started.");
        }

        public void Stop()
        {
            if (!_isRunning)
            {
                _logger.LogWarning("Orchestrator is not running.");
                return;
            }

            _logger.LogInformation("Stopping Agent Behavior Orchestrator...");
            
            // Stop the decision timer
            _decisionTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            _decisionTimer?.Dispose();
            _decisionTimer = null;
            
            // Stop Kafka consumer
            _kafkaConsumer.Stop();
            
            _isRunning = false;
            _logger.LogInformation("Agent Behavior Orchestrator stopped.");
        }

        private async Task MakeDecisionsAsync()
        {
            try
            {
                var state = _kafkaConsumer.GetCurrentState();
                if (state == null || !state.Agents.Any())
                {
                    _logger.LogDebug("No agents in current state, skipping decision cycle.");
                    return;
                }
                
                _logger.LogDebug($"Making decisions for {state.Agents.Count} agents at tick {state.Tick}");
                
                // Process each agent
                foreach (var agent in state.Agents.Values)
                {
                    await ProcessAgentAsync(agent, state);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error making decisions");
            }
        }

        private async Task ProcessAgentAsync(Agent agent, UniverseState state)
        {
            // Skip inactive agents
            if (agent.Status == AgentStatus.Inactive || agent.Status == AgentStatus.Bankrupt)
            {
                return;
            }
            
            // Check if we have a behavior strategy for this agent
            if (string.IsNullOrEmpty(agent.BehaviorType) || !_behaviorStrategies.TryGetValue(agent.BehaviorType, out var behavior))
            {
                _logger.LogWarning($"No behavior strategy found for agent {agent.Id} with behavior type '{agent.BehaviorType}'");
                return;
            }
            
            try
            {
                // Check if we should update the agent's state without making a new decision
                bool stateUpdated = await behavior.UpdateAgentStateAsync(agent, state);
                
                // Determine if we should make a new decision
                bool shouldMakeDecision = stateUpdated || behavior.ShouldMakeNewDecision(agent, state);
                
                // Check if we've made a decision recently
                if (_lastDecisionTime.TryGetValue(agent.Id, out var lastTime) && 
                    DateTime.UtcNow - lastTime < _minDecisionInterval)
                {
                    // If we've made a decision very recently, skip this agent
                    shouldMakeDecision = false;
                }
                
                if (shouldMakeDecision)
                {
                    // Make a new decision
                    _logger.LogDebug($"Making new decision for agent {agent.Id} ({agent.Name}) with behavior {agent.BehaviorType}");
                    var decision = await behavior.MakeDecisionAsync(agent, state);
                    
                    if (decision != null)
                    {
                        // Publish the decision
                        await _kafkaProducer.PublishDecisionAsync(agent.Id, decision);
                        
                        // If the decision includes a ship command, publish that too
                        if (!string.IsNullOrEmpty(decision.ShipId))
                        {
                            await PublishShipCommandFromDecision(agent.Id, decision);
                        }
                        
                        // Update last decision time
                        _lastDecisionTime[agent.Id] = DateTime.UtcNow;
                        
                        _logger.LogInformation($"Agent {agent.Id} ({agent.Name}) decided to {decision.Decision}: {decision.Description}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing agent {agent.Id}");
            }
        }

        private async Task PublishShipCommandFromDecision(string agentId, DecisionResult decision)
        {
            var command = new ShipCommand
            {
                AgentId = agentId,
                ShipId = decision.ShipId
            };
            
            switch (decision.Decision)
            {
                case DecisionType.Travel:
                    command.CommandType = "MOVE_TO";
                    command.TargetId = decision.TargetCelestialBodyId;
                    break;
                    
                case DecisionType.Mine:
                    command.CommandType = "MINE";
                    command.TargetId = decision.TargetCelestialBodyId;
                    command.Parameters = new { resourceType = decision.ResourceType };
                    break;
                    
                case DecisionType.Buy:
                case DecisionType.Sell:
                    command.CommandType = decision.Decision == DecisionType.Buy ? "BUY" : "SELL";
                    command.TargetId = decision.TargetCelestialBodyId;
                    command.Parameters = new 
                    { 
                        resourceType = decision.ResourceType,
                        quantity = decision.Quantity 
                    };
                    break;
                    
                case DecisionType.Dock:
                    command.CommandType = "DOCK";
                    command.TargetId = decision.TargetCelestialBodyId;
                    break;
                    
                case DecisionType.Undock:
                    command.CommandType = "UNDOCK";
                    break;
                    
                case DecisionType.Refuel:
                    command.CommandType = "REFUEL";
                    command.TargetId = decision.TargetCelestialBodyId;
                    command.Parameters = new { amount = decision.Quantity };
                    break;
                    
                case DecisionType.Repair:
                    command.CommandType = "REPAIR";
                    command.TargetId = decision.TargetCelestialBodyId;
                    break;
                    
                case DecisionType.Attack:
                    command.CommandType = "ATTACK";
                    command.TargetId = decision.TargetShipId;
                    break;
                    
                case DecisionType.Flee:
                    command.CommandType = "FLEE";
                    command.TargetId = decision.TargetShipId;
                    break;
                    
                case DecisionType.Explore:
                    command.CommandType = "EXPLORE";
                    command.TargetId = decision.TargetCelestialBodyId;
                    break;
                    
                default:
                    return; // No command for other decision types
            }
            
            await _kafkaProducer.PublishCommandAsync(agentId, decision.ShipId, command);
        }
    }
} 