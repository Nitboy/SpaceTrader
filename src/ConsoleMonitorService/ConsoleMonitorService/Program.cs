using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ConsoleMonitorService.Configuration;
using ConsoleMonitorService.Services;
using Spectre.Console;

namespace ConsoleMonitorService;

/// <summary>
/// SpaceTrader Console Monitor Service
/// A Kafka consumer that displays SpaceTrader messages in a formatted console interface
/// Built following CodeAIBehavior standards with .NET 10+ and dependency injection
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            AnsiConsole.Write(new FigletText("SpaceTrader")
                .LeftJustified()
                .Color(Color.Blue));
            
            AnsiConsole.MarkupLine("[bold blue]Console Monitor Service[/]");
            AnsiConsole.MarkupLine("[gray]Alternative to web visualizer for debugging and monitoring[/]");
            AnsiConsole.WriteLine();

            // Build and run the host
            var host = CreateHostBuilder(args).Build();
            
            // Handle graceful shutdown
            var cancellationTokenSource = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                cancellationTokenSource.Cancel();
                AnsiConsole.MarkupLine("\n[yellow]Shutting down gracefully...[/]");
            };

            await host.RunAsync(cancellationTokenSource.Token);
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex);
            Environment.Exit(1);
        }
    }

    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true)
                    .AddJsonFile("topics.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables("SPACETRADER_")
                    .AddCommandLine(args);
            })
            .ConfigureLogging((context, logging) =>
            {
                logging.ClearProviders();
                logging.AddConsole(options =>
                {
                    options.LogToStandardErrorThreshold = LogLevel.Warning;
                });
                
                // Only show warnings and errors in console to avoid cluttering the message display
                logging.SetMinimumLevel(LogLevel.Warning);
            })
            .ConfigureServices((context, services) =>
            {
                // Configuration
                services.Configure<ConsoleMonitorConfiguration>(
                    context.Configuration.GetSection(ConsoleMonitorConfiguration.SectionName));

                // Core services
                services.AddSingleton<IMessageParserService, MessageParserService>();
                services.AddSingleton<IConsoleDisplayService, ConsoleDisplayService>();
                services.AddSingleton<IStatisticsService, StatisticsService>();
                
                // Background services
                services.AddHostedService<KafkaConsumerService>();
                
                // Health checks
                services.AddHealthChecks()
                    .AddCheck<KafkaHealthCheck>("kafka");
            })
            .UseConsoleLifetime();
}

/// <summary>
/// Health check for Kafka connectivity
/// </summary>
public class KafkaHealthCheck : Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck
{
    private readonly ILogger<KafkaHealthCheck> _logger;
    private readonly ConsoleMonitorConfiguration _config;

    public KafkaHealthCheck(ILogger<KafkaHealthCheck> logger, Microsoft.Extensions.Options.IOptions<ConsoleMonitorConfiguration> config)
    {
        _logger = logger;
        _config = config.Value;
    }

    public Task<Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult> CheckHealthAsync(
        Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckContext context, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Simple connectivity check - create an admin client and get metadata
            using var adminClient = new Confluent.Kafka.AdminClientBuilder(
                new Confluent.Kafka.AdminClientConfig 
                { 
                    BootstrapServers = _config.Kafka.BootstrapServers,
                    SocketTimeoutMs = 5000
                }).Build();
            
            var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(5));
            
            return Task.FromResult(Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(
                $"Connected to Kafka cluster with {metadata.Brokers.Count} brokers"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kafka health check failed");
            return Task.FromResult(Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy(
                "Cannot connect to Kafka cluster", ex));
        }
    }
}

 
