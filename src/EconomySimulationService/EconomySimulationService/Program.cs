using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Services;
using EconomySimulationService.Services.Storage;
using EconomySimulationService.Services.Convoy;

namespace EconomySimulationService
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            
            // Initialize and start the economy simulation
            var starter = host.Services.GetRequiredService<EconomySimulationStarter>();
            await starter.InitializeEconomyAsync();
            starter.StartSimulation();
            
            await host.RunAsync();
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureLogging((hostContext, logging) =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                    logging.AddDebug();
                    
                    // Add file logging - commented out until we add the file logger package
                    // string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                    // Directory.CreateDirectory(logDirectory);
                    // logging.AddFile(Path.Combine(logDirectory, "economy-simulation-{Date}.log"));
                })
                .ConfigureServices((hostContext, services) =>
                {
                    // Register services
                    RegisterServices(services);
                });
                
        static void RegisterServices(IServiceCollection services)
        {
            // Register core services
            services.AddSingleton<EconomySimulationStarter>();
            
            // Register storage system services
            services.AddSingleton<StorageFacilityManager>();
            services.AddSingleton<StorageMarketSimulator>();
            services.AddSingleton<StorageContractManager>();
            
            // Register convoy system services
            services.AddSingleton<ConvoyManager>();
            
            // Register hosted services for background processing
            services.AddHostedService<EconomySimulationBackgroundService>();
        }
    }
    
    public class EconomySimulationBackgroundService : BackgroundService
    {
        private readonly ILogger<EconomySimulationBackgroundService> _logger;
        private readonly EconomySimulationStarter _economySimulationStarter;
        
        public EconomySimulationBackgroundService(
            ILogger<EconomySimulationBackgroundService> logger,
            EconomySimulationStarter economySimulationStarter)
        {
            _logger = logger;
            _economySimulationStarter = economySimulationStarter;
        }
        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Economy Simulation Background Service is starting");
            
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogDebug("Economy Simulation Background Service is running");
                    
                    // Add any continuous processing logic here
                    
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
            catch (Exception ex) when (ex is not TaskCanceledException)
            {
                _logger.LogError(ex, "An error occurred in the Economy Simulation Background Service");
                throw;
            }
            finally
            {
                _economySimulationStarter.StopSimulation();
                _logger.LogInformation("Economy Simulation Background Service has stopped");
            }
        }
    }
}
