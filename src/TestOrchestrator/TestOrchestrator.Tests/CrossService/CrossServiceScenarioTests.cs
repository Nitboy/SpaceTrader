using Xunit;
using TestOrchestrator.Infrastructure;
using TestOrchestrator.Scenarios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TestOrchestrator.Tests.CrossService;

/// <summary>
/// Cross-service integration tests using comprehensive scenarios
/// Tests the complete SpaceTrader system with multiple services working together
/// </summary>
public class CrossServiceScenarioTests : IClassFixture<TestOrchestratorFixture>
{
    private readonly TestOrchestratorFixture _fixture;
    private readonly IServiceOrchestrator _orchestrator;
    private readonly ILogger<CrossServiceScenarioTests> _logger;

    public CrossServiceScenarioTests(TestOrchestratorFixture fixture)
    {
        _fixture = fixture;
        _orchestrator = _fixture.ServiceProvider.GetRequiredService<IServiceOrchestrator>();
        _logger = _fixture.ServiceProvider.GetRequiredService<ILogger<CrossServiceScenarioTests>>();
    }

    [Fact]
    [Trait("Category", "CrossService")]
    [Trait("Duration", "Medium")]
    public async Task TradeRouteScenario_ShouldCompleteSuccessfully()
    {
        // Arrange
        var scenario = new TradeRouteScenario();
        _logger.LogInformation("Starting Trade Route Scenario: {Description}", scenario.Description);

        try
        {
            // Act - Setup
            await _orchestrator.StartServicesAsync(scenario.RequiredServices);
            await scenario.SetupAsync(_orchestrator);

            // Act - Execute
            var result = await scenario.ExecuteAsync(_orchestrator);

            // Act - Validate
            var validation = await scenario.ValidateAsync(_orchestrator, result);

            // Assert
            Assert.True(result.Success, $"Scenario execution failed: {result.ErrorMessage}");
            Assert.True(validation.IsValid, $"Scenario validation failed: {string.Join(", ", validation.Errors)}");
            
            // Performance assertions
            Assert.True(result.Duration <= scenario.ExpectedDuration.Add(TimeSpan.FromMinutes(2)), 
                $"Scenario took too long: {result.Duration} > {scenario.ExpectedDuration}");
            
            // Business logic assertions
            Assert.True(result.Metrics.ContainsKey("totalDecisions"), "Should record agent decisions");
            Assert.True(result.Metrics.ContainsKey("agentId"), "Should track agent ID");
            
            // Log results
            _logger.LogInformation("Trade Route Scenario completed successfully in {Duration}", result.Duration);
            _logger.LogInformation("Metrics: {Metrics}", string.Join(", ", result.Metrics.Select(kvp => $"{kvp.Key}={kvp.Value}")));
        }
        finally
        {
            // Cleanup
            await scenario.CleanupAsync(_orchestrator);
            await _orchestrator.StopAllServicesAsync();
        }
    }

    [Fact]
    [Trait("Category", "CrossService")]
    [Trait("Duration", "Medium")]
    public async Task ResourceMiningScenario_ShouldCompleteSuccessfully()
    {
        // Arrange
        var scenario = new ResourceMiningScenario();
        _logger.LogInformation("Starting Resource Mining Scenario: {Description}", scenario.Description);

        try
        {
            // Act - Setup
            await _orchestrator.StartServicesAsync(scenario.RequiredServices);
            await scenario.SetupAsync(_orchestrator);

            // Act - Execute
            var result = await scenario.ExecuteAsync(_orchestrator);

            // Act - Validate
            var validation = await scenario.ValidateAsync(_orchestrator, result);

            // Assert
            Assert.True(result.Success, $"Scenario execution failed: {result.ErrorMessage}");
            Assert.True(validation.IsValid, $"Scenario validation failed: {string.Join(", ", validation.Errors)}");
            
            // Performance assertions
            Assert.True(result.Duration <= scenario.ExpectedDuration.Add(TimeSpan.FromMinutes(1)), 
                $"Scenario took too long: {result.Duration} > {scenario.ExpectedDuration}");
            
            // Mining-specific assertions
            Assert.True(result.Metrics.ContainsKey("miningMessages"), "Should record mining operations");
            Assert.True(validation.ValidationMetrics.ContainsKey("cargoCount"), "Should validate cargo collection");
            
            // Log results
            _logger.LogInformation("Resource Mining Scenario completed successfully in {Duration}", result.Duration);
            _logger.LogInformation("Validation Metrics: {Metrics}", 
                string.Join(", ", validation.ValidationMetrics.Select(kvp => $"{kvp.Key}={kvp.Value}")));
        }
        finally
        {
            // Cleanup
            await scenario.CleanupAsync(_orchestrator);
            await _orchestrator.StopAllServicesAsync();
        }
    }

    [Fact]
    [Trait("Category", "CrossService")]
    [Trait("Duration", "Long")]
    public async Task MultiAgentCompetitionScenario_ShouldHandleConcurrentOperations()
    {
        // Arrange
        var scenario = new MultiAgentCompetitionScenario();
        _logger.LogInformation("Starting Multi-Agent Competition Scenario: {Description}", scenario.Description);

        try
        {
            // Act - Setup
            await _orchestrator.StartServicesAsync(scenario.RequiredServices);
            await scenario.SetupAsync(_orchestrator);

            // Act - Execute
            var result = await scenario.ExecuteAsync(_orchestrator);

            // Act - Validate
            var validation = await scenario.ValidateAsync(_orchestrator, result);

            // Assert
            Assert.True(result.Success, $"Scenario execution failed: {result.ErrorMessage}");
            
            // Allow some validation warnings for complex scenarios, but no errors
            Assert.True(validation.Errors.Count == 0, $"Scenario validation had errors: {string.Join(", ", validation.Errors)}");
            
            // Performance and scalability assertions
            Assert.True(result.Metrics.ContainsKey("totalAgents"), "Should track total agents");
            Assert.True(result.Metrics.ContainsKey("completedAgents"), "Should track completion");
            
            var totalAgents = (int)result.Metrics["totalAgents"];
            var completedAgents = (int)result.Metrics["completedAgents"];
            
            Assert.True(completedAgents >= totalAgents * 0.6, 
                $"Too few agents completed: {completedAgents}/{totalAgents}");
            
            // Concurrency assertions
            Assert.True(result.Metrics.ContainsKey("totalDecisions"), "Should record concurrent decisions");
            var totalDecisions = (int)result.Metrics["totalDecisions"];
            Assert.True(totalDecisions >= totalAgents * 5, 
                $"Insufficient decision activity: {totalDecisions} for {totalAgents} agents");
            
            // Log results
            _logger.LogInformation("Multi-Agent Competition completed: {Completed}/{Total} agents finished in {Duration}", 
                completedAgents, totalAgents, result.Duration);
            _logger.LogInformation("Performance: {Decisions} total decisions, {Conflicts} conflicts", 
                result.Metrics["totalDecisions"], result.Metrics["conflictEvents"]);
            
            // Log warnings if any
            if (validation.Warnings.Count > 0)
            {
                _logger.LogWarning("Scenario warnings: {Warnings}", string.Join(", ", validation.Warnings));
            }
        }
        finally
        {
            // Cleanup
            await scenario.CleanupAsync(_orchestrator);
            await _orchestrator.StopAllServicesAsync();
        }
    }

    [Fact]
    [Trait("Category", "CrossService")]
    [Trait("Duration", "Long")]
    public async Task AllScenariosSequential_ShouldExecuteWithoutInterference()
    {
        // This test runs all scenarios in sequence to ensure they don't interfere with each other
        _logger.LogInformation("Starting sequential execution of all scenarios");

        var scenarios = new ITestScenario[]
        {
            new TradeRouteScenario(),
            new ResourceMiningScenario(),
            new MultiAgentCompetitionScenario()
        };

        var results = new List<(string ScenarioId, bool Success, TimeSpan Duration)>();

        foreach (var scenario in scenarios)
        {
            _logger.LogInformation("Executing scenario: {ScenarioId} - {Name}", scenario.ScenarioId, scenario.Name);
            
            try
            {
                // Setup and execute
                await _orchestrator.StartServicesAsync(scenario.RequiredServices);
                await scenario.SetupAsync(_orchestrator);
                
                var result = await scenario.ExecuteAsync(_orchestrator);
                var validation = await scenario.ValidateAsync(_orchestrator, result);
                
                results.Add((scenario.ScenarioId, result.Success && validation.IsValid, result.Duration));
                
                // Cleanup before next scenario
                await scenario.CleanupAsync(_orchestrator);
                await _orchestrator.StopAllServicesAsync();
                
                // Brief pause between scenarios
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Scenario {ScenarioId} failed", scenario.ScenarioId);
                results.Add((scenario.ScenarioId, false, TimeSpan.Zero));
            }
        }

        // Assert all scenarios succeeded
        var failedScenarios = results.Where(r => !r.Success).ToList();
        Assert.Empty(failedScenarios);
        
        // Log summary
        var totalDuration = results.Sum(r => r.Duration.TotalSeconds);
        _logger.LogInformation("All scenarios completed successfully. Total duration: {TotalSeconds}s", totalDuration);
        
        foreach (var (scenarioId, success, duration) in results)
        {
            _logger.LogInformation("  {ScenarioId}: {Status} in {Duration}", scenarioId, success ? "SUCCESS" : "FAILED", duration);
        }
    }
} 