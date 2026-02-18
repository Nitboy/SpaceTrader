using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TestOrchestrator.Infrastructure;

namespace TestOrchestrator.Tests;

/// <summary>
/// Test fixture that provides dependency injection and service orchestration for cross-service tests
/// </summary>
public class TestOrchestratorFixture : IDisposable
{
    public IServiceProvider ServiceProvider { get; private set; }
    private readonly IHost _host;

    public TestOrchestratorFixture()
    {
        var hostBuilder = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Add logging
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.SetMinimumLevel(LogLevel.Information);
                });

                // Add HTTP client for service communication
                services.AddSingleton<HttpClient>();

                // Add orchestrator services
                services.AddSingleton<IServiceOrchestrator, ServiceOrchestrator>();
                
                // Add configuration
                services.Configure<OrchestratorConfiguration>(options =>
                {
                    options.KafkaBootstrapServers = "localhost:9092";
                    options.ServiceHealthCheckTimeout = TimeSpan.FromSeconds(30);
                    options.ServiceStartupTimeout = TimeSpan.FromMinutes(2);
                    options.ServicePorts = new Dictionary<string, int>
                    {
                        ["DataGeneratorService"] = 5001,
                        ["UniverseService"] = 5002,
                        ["EconomySimulationService"] = 5003,
                        ["AgentBehaviorService"] = 5004,
                        ["VisualizerService"] = 5005
                    };
                });
            });

        _host = hostBuilder.Build();
        ServiceProvider = _host.Services;
    }

    public void Dispose()
    {
        _host?.Dispose();
    }
}

 