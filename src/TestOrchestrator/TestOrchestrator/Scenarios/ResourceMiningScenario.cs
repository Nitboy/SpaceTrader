using System.Text.Json;
using TestOrchestrator.Infrastructure;

namespace TestOrchestrator.Scenarios;

/// <summary>
/// Tests resource mining operations involving Data Generation, Agent Behavior, and Economy services
/// Validates: Resource discovery, mining operations, agent behavior patterns, economic resource flow
/// </summary>
public class ResourceMiningScenario : ITestScenario
{
    public string ScenarioId => "resource-mining-001";
    public string Name => "Asteroid Mining Operation";
    public string Description => "Agent discovers and mines asteroid resources, testing resource generation and economic integration";
    
    public string[] RequiredServices => new string[]
    {
        "DataGeneratorService",
        "UniverseService", 
        "EconomySimulationService",
        "AgentBehaviorService"
    };
    
    public TimeSpan ExpectedDuration => TimeSpan.FromMinutes(3);
    
    private string _testAgentId = string.Empty;
    private string _testShipId = string.Empty;
    private string _asteroidBeltId = string.Empty;
    private readonly List<string> _logEntries = new();

    public async Task SetupAsync(IServiceOrchestrator orchestrator)
    {
        _logEntries.Add("Setting up Resource Mining Scenario");
        
        // 1. Generate universe with asteroid belt rich in resources
        var universeSetup = new
        {
            systems = new object[]
            {
                new
                {
                    name = "Kepler",
                    celestialBodies = new object[]
                    {
                        new { name = "Mining Station Alpha", type = "station", x = 0, y = 0 },
                        new { name = "Asteroid Belt Zeta", type = "asteroid_belt", x = 50, y = 25, 
                              resources = new string[] { "iron_ore", "rare_metals", "crystals" },
                              abundance = "high" }
                    }
                }
            }
        };
        
        await orchestrator.SendHttpRequestAsync("DataGeneratorService", "/api/universe/generate", 
            HttpMethod.Post, JsonSerializer.Serialize(universeSetup));
        
        // 2. Create mining agent with specialized mining ship
        var agentSetup = new
        {
            name = "MinerBot",
            faction = "Mining_Guild",
            credits = 5000,
            homeBase = "Mining Station Alpha",
            ships = new object[]
            {
                new { type = "mining_vessel", name = "Excavator1", location = "Mining Station Alpha",
                      equipment = new string[] { "mining_laser", "ore_processor", "cargo_hold" } }
            }
        };
        
        var agentResponse = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/agents", 
            HttpMethod.Post, JsonSerializer.Serialize(agentSetup));
        
        var agentData = JsonSerializer.Deserialize<JsonElement>(await agentResponse.Content.ReadAsStringAsync());
        _testAgentId = agentData.GetProperty("agentId").GetString() ?? string.Empty;
        _testShipId = agentData.GetProperty("ships").EnumerateArray().First().GetProperty("shipId").GetString() ?? string.Empty;
        
        // 3. Set up resource market demand
        var marketSetup = new
        {
            markets = new object[]
            {
                new
                {
                    location = "Mining Station Alpha",
                    goods = new object[]
                    {
                        new { type = "iron_ore", demand = 2000, price = 25 },
                        new { type = "rare_metals", demand = 500, price = 150 },
                        new { type = "crystals", demand = 100, price = 500 }
                    }
                }
            }
        };
        
        await orchestrator.SendHttpRequestAsync("EconomySimulationService", "/api/markets/setup",
            HttpMethod.Post, JsonSerializer.Serialize(marketSetup));
        
        _logEntries.Add($"Setup complete - Agent: {_testAgentId}, Ship: {_testShipId}");
    }

    public async Task<ScenarioResult> ExecuteAsync(IServiceOrchestrator orchestrator)
    {
        var startTime = DateTime.UtcNow;
        var metrics = new Dictionary<string, object>();
        
        try
        {
            _logEntries.Add("Starting mining operation");
            
            // 1. Issue exploration mission to find resources
            var explorationMission = new
            {
                agentId = _testAgentId,
                shipId = _testShipId,
                missionType = "exploration",
                targetArea = "Asteroid Belt Zeta",
                objective = "resource_survey"
            };
            
            await orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/missions",
                HttpMethod.Post, JsonSerializer.Serialize(explorationMission));
            
            _logEntries.Add("Exploration mission issued");
            
            // 2. Monitor for resource discovery
            var discoveryMessages = new List<string>();
            var miningMessages = new List<string>();
            
            // 3. Simulate universe ticks for exploration and mining
            for (int tick = 0; tick < 60; tick++)
            {
                await orchestrator.PublishMessageAsync("universe-tick", "system", $"{{\"tick\": {tick}}}");
                await Task.Delay(2000); // 2 seconds per tick
                
                // Check agent status
                var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", 
                    $"/api/agents/{_testAgentId}/status", HttpMethod.Get);
                var statusData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
                
                // Check for resource discovery
                if (statusData.TryGetProperty("discoveries", out var discoveries) && 
                    discoveries.GetArrayLength() > 0)
                {
                    _logEntries.Add($"Resources discovered at tick {tick}");
                    
                    // Issue mining mission
                    var miningMission = new
                    {
                        agentId = _testAgentId,
                        shipId = _testShipId,
                        missionType = "mining",
                        targetLocation = "Asteroid Belt Zeta",
                        resourceType = "iron_ore",
                        quantity = 1000
                    };
                    
                    await orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/missions",
                        HttpMethod.Post, JsonSerializer.Serialize(miningMission));
                    
                    _logEntries.Add("Mining mission issued");
                    break;
                }
            }
            
            // 4. Continue simulation for mining operations
            for (int tick = 60; tick < 120; tick++)
            {
                await orchestrator.PublishMessageAsync("universe-tick", "system", $"{{\"tick\": {tick}}}");
                await Task.Delay(1000); // 1 second per tick
                
                // Monitor mining progress
                var messages = await orchestrator.ConsumeMessagesAsync("agent-decisions", TimeSpan.FromSeconds(5));
                miningMessages.AddRange(messages);
                
                // Check if mining is complete
                var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", 
                    $"/api/agents/{_testAgentId}/status", HttpMethod.Get);
                var statusData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
                
                if (statusData.TryGetProperty("cargo", out var cargo) && 
                    cargo.GetArrayLength() > 0)
                {
                    _logEntries.Add($"Mining completed at tick {tick} - Cargo loaded");
                    break;
                }
            }
            
            // 5. Collect final metrics
            metrics["explorationTicks"] = 60;
            metrics["miningMessages"] = miningMessages.Count;
            metrics["totalDuration"] = DateTime.UtcNow - startTime;
            metrics["agentId"] = _testAgentId;
            
            _logEntries.Add($"Mining operation complete - {miningMessages.Count} mining actions recorded");
            
            return new ScenarioResult
            {
                ScenarioId = ScenarioId,
                StartTime = startTime,
                EndTime = DateTime.UtcNow,
                Success = true,
                Metrics = metrics,
                LogEntries = new List<string>(_logEntries)
            };
        }
        catch (Exception ex)
        {
            _logEntries.Add($"Mining operation failed: {ex.Message}");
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
            // 1. Validate agent has mined resources
            var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService",
                $"/api/agents/{_testAgentId}/status", HttpMethod.Get);
            var agentData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
            
            if (!agentData.TryGetProperty("cargo", out var cargo) || cargo.GetArrayLength() == 0)
            {
                errors.Add("Agent did not successfully mine any resources");
            }
            else
            {
                validationMetrics["cargoCount"] = cargo.GetArrayLength();
                var totalValue = 0;
                foreach (var item in cargo.EnumerateArray())
                {
                    if (item.TryGetProperty("value", out var value))
                    {
                        totalValue += value.GetInt32();
                    }
                }
                validationMetrics["totalCargoValue"] = totalValue;
            }
            
            // 2. Validate universe resource depletion
            var universeState = await orchestrator.SendHttpRequestAsync("UniverseService",
                "/api/universe/state", HttpMethod.Get);
            var universeData = JsonSerializer.Deserialize<JsonElement>(await universeState.Content.ReadAsStringAsync());
            
            var asteroidBelt = universeData.GetProperty("celestialBodies").EnumerateArray()
                .FirstOrDefault(cb => cb.GetProperty("name").GetString() == "Asteroid Belt Zeta");
            
            if (asteroidBelt.ValueKind != JsonValueKind.Undefined)
            {
                if (asteroidBelt.TryGetProperty("resourcesRemaining", out var remaining))
                {
                    validationMetrics["resourcesRemaining"] = remaining.GetInt32();
                }
            }
            
            // 3. Validate economic impact
            var economicData = await orchestrator.SendHttpRequestAsync("EconomySimulationService",
                "/api/markets/Mining Station Alpha", HttpMethod.Get);
            var marketData = JsonSerializer.Deserialize<JsonElement>(await economicData.Content.ReadAsStringAsync());
            
            if (marketData.TryGetProperty("supply", out var supply))
            {
                validationMetrics["marketSupplyIncrease"] = supply.GetInt32();
            }
            
            // 4. Performance validation
            if (result.Duration > ExpectedDuration)
            {
                warnings.Add($"Mining operation took longer than expected: {result.Duration} > {ExpectedDuration}");
            }
            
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
            // Clean up test data
            if (!string.IsNullOrEmpty(_testAgentId))
            {
                await orchestrator.SendHttpRequestAsync("AgentBehaviorService",
                    $"/api/agents/{_testAgentId}", HttpMethod.Delete);
            }
            
            // Reset services
            await orchestrator.ResetServiceStateAsync("UniverseService");
            await orchestrator.ResetServiceStateAsync("EconomySimulationService");
            
            _logEntries.Add("Cleanup completed");
        }
        catch (Exception ex)
        {
            _logEntries.Add($"Cleanup failed: {ex.Message}");
        }
    }
} 