using System.Text.Json;
using TestOrchestrator.Infrastructure;

namespace TestOrchestrator.Scenarios;

/// <summary>
/// Tests multi-agent competition scenario with all services under load
/// Validates: Concurrent agent operations, resource competition, economic dynamics, system performance
/// </summary>
public class MultiAgentCompetitionScenario : ITestScenario
{
    public string ScenarioId => "multi-agent-competition-001";
    public string Name => "Multi-Agent Resource Competition";
    public string Description => "Multiple agents compete for limited resources, testing system scalability and concurrent operations";
    
    public string[] RequiredServices => new string[]
    {
        "DataGeneratorService",
        "UniverseService", 
        "EconomySimulationService",
        "AgentBehaviorService"
    };
    
    public TimeSpan ExpectedDuration => TimeSpan.FromMinutes(8);
    
    private readonly List<string> _testAgentIds = new();
    private readonly List<string> _testShipIds = new();
    private readonly List<string> _logEntries = new();
    private const int AgentCount = 5;

    public async Task SetupAsync(IServiceOrchestrator orchestrator)
    {
        _logEntries.Add("Setting up Multi-Agent Competition Scenario");
        
        // 1. Generate competitive universe with limited resources
        var universeSetup = new
        {
            systems = new object[]
            {
                new
                {
                    name = "Contested System",
                    celestialBodies = new object[]
                    {
                        new { name = "Central Hub", type = "station", x = 0, y = 0 },
                        new { name = "Resource Node Alpha", type = "asteroid", x = 30, y = 20, 
                              resources = new string[] { "rare_metals" }, abundance = "limited" },
                        new { name = "Resource Node Beta", type = "asteroid", x = -25, y = 35,
                              resources = new string[] { "crystals" }, abundance = "limited" },
                        new { name = "Trade Hub Gamma", type = "station", x = 50, y = -30 }
                    }
                }
            }
        };
        
        await orchestrator.SendHttpRequestAsync("DataGeneratorService", "/api/universe/generate", 
            HttpMethod.Post, JsonSerializer.Serialize(universeSetup));
        
        // 2. Create multiple competing agents
        for (int i = 0; i < AgentCount; i++)
        {
            var agentSetup = new
            {
                name = $"Competitor_{i + 1}",
                faction = i % 2 == 0 ? "Red_Fleet" : "Blue_Fleet",
                credits = 8000,
                homeBase = "Central Hub",
                ships = new object[]
                {
                    new { type = "fighter", name = $"Ship_{i + 1}_A", location = "Central Hub" },
                    new { type = "freighter", name = $"Ship_{i + 1}_B", location = "Central Hub" }
                }
            };
            
            var agentResponse = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/agents", 
                HttpMethod.Post, JsonSerializer.Serialize(agentSetup));
            
            var agentData = JsonSerializer.Deserialize<JsonElement>(await agentResponse.Content.ReadAsStringAsync());
            var agentId = agentData.GetProperty("agentId").GetString() ?? string.Empty;
            _testAgentIds.Add(agentId);
            
            foreach (var ship in agentData.GetProperty("ships").EnumerateArray())
            {
                _testShipIds.Add(ship.GetProperty("shipId").GetString() ?? string.Empty);
            }
        }
        
        // 3. Set up competitive market conditions
        var marketSetup = new
        {
            markets = new object[]
            {
                new
                {
                    location = "Central Hub",
                    goods = new object[]
                    {
                        new { type = "rare_metals", demand = 1000, price = 200 },
                        new { type = "crystals", demand = 500, price = 400 }
                    }
                },
                new
                {
                    location = "Trade Hub Gamma",
                    goods = new object[]
                    {
                        new { type = "rare_metals", demand = 800, price = 250 },
                        new { type = "crystals", demand = 300, price = 500 }
                    }
                }
            }
        };
        
        await orchestrator.SendHttpRequestAsync("EconomySimulationService", "/api/markets/setup",
            HttpMethod.Post, JsonSerializer.Serialize(marketSetup));
        
        _logEntries.Add($"Setup complete - {AgentCount} agents created with {_testShipIds.Count} ships total");
    }

    public async Task<ScenarioResult> ExecuteAsync(IServiceOrchestrator orchestrator)
    {
        var startTime = DateTime.UtcNow;
        var metrics = new Dictionary<string, object>();
        
        try
        {
            _logEntries.Add("Starting multi-agent competition");
            
            // 1. Issue competing missions to all agents
            var missionTasks = new List<Task>();
            
            for (int i = 0; i < _testAgentIds.Count; i++)
            {
                var agentId = _testAgentIds[i];
                var targetResource = i % 2 == 0 ? "Resource Node Alpha" : "Resource Node Beta";
                var resourceType = i % 2 == 0 ? "rare_metals" : "crystals";
                
                var competitiveMission = new
                {
                    agentId = agentId,
                    missionType = "competitive_mining",
                    targetLocation = targetResource,
                    resourceType = resourceType,
                    quantity = 200,
                    priority = "high"
                };
                
                var missionTask = orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/missions",
                    HttpMethod.Post, JsonSerializer.Serialize(competitiveMission));
                missionTasks.Add(missionTask);
            }
            
            await Task.WhenAll(missionTasks);
            _logEntries.Add($"All {AgentCount} competitive missions issued");
            
            // 2. Monitor concurrent operations
            var allDecisionMessages = new List<string>();
            var conflictEvents = new List<string>();
            
            var monitoringTask = Task.Run(async () =>
            {
                for (int i = 0; i < 120; i++) // Monitor for 8 minutes
                {
                    var messages = await orchestrator.ConsumeMessagesAsync("agent-decisions", TimeSpan.FromSeconds(5));
                    allDecisionMessages.AddRange(messages);
                    
                    // Look for conflict events
                    var conflicts = messages.Where(m => m.Contains("conflict") || m.Contains("competition")).ToList();
                    conflictEvents.AddRange(conflicts);
                    
                    await Task.Delay(4000); // Check every 4 seconds
                }
            });
            
            // 3. Run competitive simulation
            var completedAgents = new HashSet<string>();
            
            for (int tick = 0; tick < 200; tick++)
            {
                await orchestrator.PublishMessageAsync("universe-tick", "system", $"{{\"tick\": {tick}}}");
                await Task.Delay(1500); // 1.5 seconds per tick for intensive operations
                
                // Check agent statuses
                foreach (var agentId in _testAgentIds)
                {
                    if (completedAgents.Contains(agentId)) continue;
                    
                    try
                    {
                        var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", 
                            $"/api/agents/{agentId}/status", HttpMethod.Get);
                        var statusData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
                        
                        if (statusData.TryGetProperty("currentMission", out var mission) && 
                            mission.GetProperty("status").GetString() == "completed")
                        {
                            completedAgents.Add(agentId);
                            _logEntries.Add($"Agent {agentId} completed mission at tick {tick}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logEntries.Add($"Error checking agent {agentId}: {ex.Message}");
                    }
                }
                
                // Stop if all agents completed or resources depleted
                if (completedAgents.Count >= AgentCount * 0.8) // 80% completion threshold
                {
                    _logEntries.Add($"Competition ended at tick {tick} - {completedAgents.Count} agents completed");
                    break;
                }
            }
            
            await monitoringTask;
            
            // 4. Collect comprehensive metrics
            metrics["totalAgents"] = AgentCount;
            metrics["completedAgents"] = completedAgents.Count;
            metrics["totalDecisions"] = allDecisionMessages.Count;
            metrics["conflictEvents"] = conflictEvents.Count;
            metrics["competitionDuration"] = DateTime.UtcNow - startTime;
            metrics["averageDecisionsPerAgent"] = allDecisionMessages.Count / (double)AgentCount;
            
            _logEntries.Add($"Competition complete - {completedAgents.Count}/{AgentCount} agents finished, {allDecisionMessages.Count} total decisions");
            
            return new ScenarioResult
            {
                ScenarioId = ScenarioId,
                StartTime = startTime,
                EndTime = DateTime.UtcNow,
                Success = completedAgents.Count > 0,
                Metrics = metrics,
                LogEntries = new List<string>(_logEntries)
            };
        }
        catch (Exception ex)
        {
            _logEntries.Add($"Competition failed: {ex.Message}");
            return new ScenarioResult
            {
                ScenarioId = ScenarioId,
                StartTime = startTime,
                EndTime = DateTime.UtcNow,
                Success = false,
                ErrorMessage = ex.Message,
                Metrics = metrics,
                LogEntries = new List<string>(_logEntries)
            };
        }
    }

    public async Task<ValidationResult> ValidateAsync(IServiceOrchestrator orchestrator, ScenarioResult result)
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        var validationMetrics = new Dictionary<string, object>();
        
        try
        {
            // 1. Validate agent performance distribution
            var agentPerformances = new Dictionary<string, int>();
            
            foreach (var agentId in _testAgentIds)
            {
                try
                {
                    var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService",
                        $"/api/agents/{agentId}/status", HttpMethod.Get);
                    var agentData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
                    
                    var credits = agentData.TryGetProperty("credits", out var creditsElement) ? creditsElement.GetInt32() : 0;
                    agentPerformances[agentId] = credits;
                }
                catch (Exception ex)
                {
                    warnings.Add($"Could not validate agent {agentId}: {ex.Message}");
                }
            }
            
            validationMetrics["agentPerformances"] = agentPerformances;
            validationMetrics["performanceSpread"] = agentPerformances.Values.Max() - agentPerformances.Values.Min();
            
            // 2. Validate resource depletion
            var universeState = await orchestrator.SendHttpRequestAsync("UniverseService",
                "/api/universe/state", HttpMethod.Get);
            var universeData = JsonSerializer.Deserialize<JsonElement>(await universeState.Content.ReadAsStringAsync());
            
            var resourceNodes = universeData.GetProperty("celestialBodies").EnumerateArray()
                .Where(cb => cb.GetProperty("name").GetString()?.Contains("Resource Node") == true)
                .ToList();
            
            var totalResourcesRemaining = 0;
            foreach (var node in resourceNodes)
            {
                if (node.TryGetProperty("resourcesRemaining", out var remaining))
                {
                    totalResourcesRemaining += remaining.GetInt32();
                }
            }
            
            validationMetrics["resourcesRemaining"] = totalResourcesRemaining;
            
            if (totalResourcesRemaining > 1500) // Expected significant depletion
            {
                warnings.Add("Resources were not significantly depleted during competition");
            }
            
            // 3. Validate economic activity
            var economicActivity = await orchestrator.SendHttpRequestAsync("EconomySimulationService",
                "/api/transactions/summary", HttpMethod.Get);
            var transactionData = JsonSerializer.Deserialize<JsonElement>(await economicActivity.Content.ReadAsStringAsync());
            
            var totalTransactions = transactionData.TryGetProperty("totalTransactions", out var txCount) ? txCount.GetInt32() : 0;
            validationMetrics["totalTransactions"] = totalTransactions;
            
            if (totalTransactions < AgentCount * 2)
            {
                errors.Add($"Insufficient economic activity: {totalTransactions} transactions for {AgentCount} agents");
            }
            
            // 4. Performance and scalability validation
            var completedAgents = result.Metrics.TryGetValue("completedAgents", out var completed) ? (int)completed : 0;
            
            if (completedAgents < AgentCount * 0.6) // At least 60% should complete
            {
                errors.Add($"Too few agents completed missions: {completedAgents}/{AgentCount}");
            }
            
            if (result.Duration > ExpectedDuration)
            {
                warnings.Add($"Competition took longer than expected: {result.Duration} > {ExpectedDuration}");
            }
            
            validationMetrics["completionRate"] = completedAgents / (double)AgentCount;
            validationMetrics["executionTime"] = result.Duration.TotalSeconds;
            validationMetrics["success"] = errors.Count == 0;
            
            return new ValidationResult
            {
                IsValid = errors.Count == 0,
                Errors = errors,
                Warnings = warnings,
                ValidationMetrics = validationMetrics
            };
        }
        catch (Exception ex)
        {
            errors.Add($"Validation failed: {ex.Message}");
            return new ValidationResult
            {
                IsValid = false,
                Errors = errors,
                Warnings = warnings,
                ValidationMetrics = validationMetrics
            };
        }
    }

    public async Task CleanupAsync(IServiceOrchestrator orchestrator)
    {
        try
        {
            // Clean up all test agents
            var cleanupTasks = _testAgentIds.Select(agentId => 
                orchestrator.SendHttpRequestAsync("AgentBehaviorService", $"/api/agents/{agentId}", HttpMethod.Delete)
            ).ToList();
            
            await Task.WhenAll(cleanupTasks);
            
            // Reset all services
            await orchestrator.ResetServiceStateAsync("UniverseService");
            await orchestrator.ResetServiceStateAsync("EconomySimulationService");
            await orchestrator.ResetServiceStateAsync("AgentBehaviorService");
            
            _logEntries.Add($"Cleanup completed - {_testAgentIds.Count} agents removed");
        }
        catch (Exception ex)
        {
            _logEntries.Add($"Cleanup failed: {ex.Message}");
        }
    }
} 