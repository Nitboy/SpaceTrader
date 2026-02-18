using System.Text.Json;
using TestOrchestrator.Infrastructure;
using TestOrchestrator.Fixtures;

namespace TestOrchestrator.Scenarios;

/// <summary>
/// Tests a complete trade route scenario involving Universe, Economy, and Agent services
/// Validates: Agent decision making, ship movement, economic transactions, universe state updates
/// </summary>
public class TradeRouteScenario : ITestScenario
{
    public string ScenarioId => "trade-route-001";
    public string Name => "Complete Trade Route";
    public string Description => "Agent executes a full trade mission from Varae to Orbus, testing cross-service integration";
    
    public string[] RequiredServices => new[]
    {
        "DataGeneratorService",
        "UniverseService", 
        "EconomySimulationService",
        "AgentBehaviorService"
    };
    
    public TimeSpan ExpectedDuration => TimeSpan.FromMinutes(5);
    
    private string _testAgentId = string.Empty;
    private string _testShipId = string.Empty;
    private readonly List<string> _logEntries = new();

    public async Task SetupAsync(IServiceOrchestrator orchestrator)
    {
        _logEntries.Add("Setting up Trade Route Scenario");
        
        // 1. Generate a small test universe with Varae and Orbus
        var universeSetup = new
        {
            systems = new[]
            {
                new
                {
                    name = "Sol",
                    celestialBodies = new[]
                    {
                                                 new { name = "Varae", type = "planet", x = 0, y = 0, resources = new string[] { "manufactured_goods" } },
                         new { name = "Orbus", type = "planet", x = 100, y = 50, resources = new string[] { "raw_materials" } }
                    }
                }
            }
        };
        
        await orchestrator.SendHttpRequestAsync("DataGeneratorService", "/api/universe/generate", 
            HttpMethod.Post, JsonSerializer.Serialize(universeSetup));
        
        // 2. Create test agent with a freighter ship at Varae
        var agentSetup = new TestAgentSetup
        {
            Name = "TestTrader",
            Faction = "Independent",
            Credits = 10000,
            HomeBase = "Varae",
            Ships = new[]
            {
                new TestShip { Type = "freighter", Name = "TradeShip1", Location = "Varae" }
            }
        };
        
        var agentResponse = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/agents", 
            HttpMethod.Post, JsonSerializer.Serialize(agentSetup));
        
        var agentData = JsonSerializer.Deserialize<JsonElement>(await agentResponse.Content.ReadAsStringAsync());
        _testAgentId = agentData.GetProperty("agentId").GetString() ?? string.Empty;
        _testShipId = agentData.GetProperty("ships").EnumerateArray().First().GetProperty("shipId").GetString() ?? string.Empty;
        
        // 3. Set up market conditions
        var marketSetup = new TestMarketSetup
        {
            Markets = new[]
            {
                new TestMarket
                {
                    Location = "Varae",
                    Goods = new[]
                    {
                        new TestGood { Type = "manufactured_goods", Supply = 1000, Price = 50 }
                    }
                },
                new TestMarket
                {
                    Location = "Orbus", 
                    Goods = new[]
                    {
                        new TestGood { Type = "manufactured_goods", Demand = 800, Price = 75 }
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
            _logEntries.Add("Starting trade route execution");
            
            // 1. Issue trade mission to agent
            var tradeMission = new TestMission
            {
                AgentId = _testAgentId,
                ShipId = _testShipId,
                MissionType = "trade",
                Origin = "Varae",
                Destination = "Orbus",
                Cargo = "manufactured_goods",
                Quantity = 500
            };
            
            await orchestrator.SendHttpRequestAsync("AgentBehaviorService", "/api/missions",
                HttpMethod.Post, JsonSerializer.Serialize(tradeMission));
            
            _logEntries.Add("Trade mission issued");
            
            // 2. Monitor agent decisions via Kafka
            var decisionMessages = new List<string>();
            var monitoringTask = Task.Run(async () =>
            {
                for (int i = 0; i < 30; i++) // Monitor for 5 minutes
                {
                    var messages = await orchestrator.ConsumeMessagesAsync("agent-decisions", TimeSpan.FromSeconds(10));
                    decisionMessages.AddRange(messages);
                    
                    if (messages.Any(m => m.Contains("trade_complete")))
                        break;
                        
                    await Task.Delay(10000); // Wait 10 seconds between checks
                }
            });
            
            // 3. Simulate universe ticks to allow movement and trading
            for (int tick = 0; tick < 100; tick++)
            {
                await orchestrator.PublishMessageAsync("universe-tick", "system", $"{{\"tick\": {tick}}}");
                await Task.Delay(1000); // 1 second per tick
                
                // Check if mission is complete
                var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService", 
                    $"/api/agents/{_testAgentId}/status", HttpMethod.Get);
                var statusData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
                
                if (statusData.TryGetProperty("currentMission", out var mission) && 
                    mission.GetProperty("status").GetString() == "completed")
                {
                    _logEntries.Add($"Mission completed at tick {tick}");
                    break;
                }
            }
            
            await monitoringTask;
            
            // 4. Collect final metrics
            metrics["totalDecisions"] = decisionMessages.Count;
            metrics["missionDuration"] = DateTime.UtcNow - startTime;
            metrics["agentId"] = _testAgentId;
            metrics["shipId"] = _testShipId;
            
            _logEntries.Add($"Execution complete - {decisionMessages.Count} decisions recorded");
            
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
            _logEntries.Add($"Execution failed: {ex.Message}");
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
            // 1. Validate agent reached destination
            var agentStatus = await orchestrator.SendHttpRequestAsync("AgentBehaviorService",
                $"/api/agents/{_testAgentId}/status", HttpMethod.Get);
            var agentData = JsonSerializer.Deserialize<JsonElement>(await agentStatus.Content.ReadAsStringAsync());
            
            var currentLocation = agentData.GetProperty("location").GetString();
            if (currentLocation != "Orbus")
            {
                errors.Add($"Agent did not reach destination. Current location: {currentLocation}");
            }
            
            // 2. Validate economic transaction occurred
            var economicHistory = await orchestrator.SendHttpRequestAsync("EconomySimulationService",
                $"/api/transactions/agent/{_testAgentId}", HttpMethod.Get);
            var transactions = JsonSerializer.Deserialize<JsonElement>(await economicHistory.Content.ReadAsStringAsync());
            
            if (transactions.GetArrayLength() == 0)
            {
                errors.Add("No economic transactions recorded for agent");
            }
            else
            {
                validationMetrics["transactionCount"] = transactions.GetArrayLength();
            }
            
            // 3. Validate universe state consistency
            var universeState = await orchestrator.SendHttpRequestAsync("UniverseService",
                "/api/universe/state", HttpMethod.Get);
            var universeData = JsonSerializer.Deserialize<JsonElement>(await universeState.Content.ReadAsStringAsync());
            
            var ships = universeData.GetProperty("ships").EnumerateArray();
            var testShip = ships.FirstOrDefault(s => s.GetProperty("id").GetString() == _testShipId);
            
            if (testShip.ValueKind == JsonValueKind.Undefined)
            {
                errors.Add("Test ship not found in universe state");
            }
            else
            {
                var shipLocation = testShip.GetProperty("location").GetString();
                validationMetrics["finalShipLocation"] = shipLocation ?? "unknown";
            }
            
            // 4. Performance validations
            if (result.Duration > ExpectedDuration)
            {
                warnings.Add($"Scenario took longer than expected: {result.Duration} > {ExpectedDuration}");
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
            
            // Reset universe state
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