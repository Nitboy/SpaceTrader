using Microsoft.Extensions.DependencyInjection;
using SpaceTrader.Logging;

namespace SpaceTrader.Logging.Examples;

/// <summary>
/// Example showing how to integrate SpaceTrader.Logging in services
/// </summary>
public class ServiceIntegrationExample
{
    /// <summary>
    /// Example service setup in Program.cs
    /// </summary>
    public static void ConfigureServices(IServiceCollection services)
    {
        // Add logging for development
        services.AddSpaceTraderLogging(enableJsonOutput: false);
        
        // Or for testing scenarios
        // services.AddSpaceTraderTestLogging();
        
        // Add your other services
        services.AddScoped<ExampleAgentService>();
    }
}

/// <summary>
/// Example service using SpaceTrader logging
/// </summary>
public class ExampleAgentService
{
    private readonly ISpaceTraderLogger _logger;
    
    public ExampleAgentService(ISpaceTraderLogger logger)
    {
        _logger = logger;
    }
    
    public async Task ProcessAgentBehavior(string agentId)
    {
        // Log agent decision
        _logger.LogAgentDecision(agentId, "exploring", new 
        { 
            currentLocation = "(5,5)",
            targetLocation = "(10,12)",
            reason = "searching_for_better_prices"
        });
        
        // Simulate some processing time
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        await Task.Delay(100); // Simulate work
        
        // Log performance
        _logger.LogServicePerformance("ExampleAgentService", "ProcessBehavior", stopwatch.Elapsed);
        
        // Log movement
        _logger.LogGridMovement($"ship-{agentId}", new GridPosition(5, 5), new GridPosition(6, 5), 
            fuelConsumed: 2, duration: TimeSpan.FromSeconds(1));
        
        // Log economic activity
        _logger.LogEconomicTransaction($"trade-{agentId}-{DateTime.UtcNow.Ticks}", 
            "trade_completed", "Varae Station", 1200, "credits", agentId, new 
        {
            commodity = "fuel",
            quantity = 10
        });
    }
} 