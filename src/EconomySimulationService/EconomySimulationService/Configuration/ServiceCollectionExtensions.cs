using Microsoft.Extensions.DependencyInjection;
using EconomySimulationService.Services;
using EconomySimulationService.Services.Storage;
using EconomySimulationService.Services.Convoy;

namespace EconomySimulationService.Configuration
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEconomyServices(this IServiceCollection services, string? configPath = null)
        {
            // Register configuration loader
            services.AddSingleton<ConfigurationLoader>(sp => 
                new ConfigurationLoader(sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<ConfigurationLoader>>(), configPath));
            
            // Register core services
            services.AddSingleton<ServiceCostManager>();
            services.AddSingleton<MarketManager>();
            services.AddSingleton<StorageContractManager>();
            services.AddSingleton<StorageFacilityManager>();
            services.AddSingleton<ConvoyManager>();
            
            return services;
        }
    }
} 