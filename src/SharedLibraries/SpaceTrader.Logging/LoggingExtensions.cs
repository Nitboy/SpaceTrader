using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Formatting.Json;
using Serilog.Events;

namespace SpaceTrader.Logging;

/// <summary>
/// Extension methods for setting up SpaceTrader logging
/// Phase 8 enhancement with structured logging, audit trails, and performance metrics
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Add SpaceTrader logging to the service collection with enhanced configuration
    /// </summary>
    public static IServiceCollection AddSpaceTraderLogging(
        this IServiceCollection services, 
        IConfiguration? configuration = null,
        bool enableJsonOutput = false,
        bool enableAuditLogging = true,
        bool enablePerformanceMetrics = true)
    {
        var loggerConfig = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "SpaceTrader")
            .Enrich.WithProperty("Environment", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development")
            .Enrich.WithMachineName()
            .Enrich.WithProcessId()
            .Enrich.WithThreadId();

        // Configure output format and destinations
        if (enableJsonOutput)
        {
            loggerConfig.WriteTo.Console(new JsonFormatter());
            loggerConfig.WriteTo.File(new JsonFormatter(), "logs/spacetrader-.json", 
                rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30);
        }
        else
        {
            loggerConfig.WriteTo.Console(outputTemplate: 
                "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}");
            loggerConfig.WriteTo.File("logs/spacetrader-.log", 
                rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30);
        }

        // Add audit logging if enabled
        if (enableAuditLogging)
        {
            loggerConfig.WriteTo.Logger(auditConfig => auditConfig
                .Filter.ByIncludingOnly(e => e.Properties.ContainsKey("AuditEvent") || 
                                           e.MessageTemplate.Text.Contains("[ECONOMIC_AUDIT]") ||
                                           e.MessageTemplate.Text.Contains("[SECURITY_AUDIT]"))
                .WriteTo.File("logs/audit/audit-.log", 
                    rollingInterval: RollingInterval.Day, retainedFileCountLimit: 90));
        }

        // Add performance metrics logging if enabled
        if (enablePerformanceMetrics)
        {
            loggerConfig.WriteTo.Logger(perfConfig => perfConfig
                .Filter.ByIncludingOnly(e => e.MessageTemplate.Text.Contains("[SERVICE_PERFORMANCE]") ||
                                           e.MessageTemplate.Text.Contains("[TICK_PERFORMANCE]") ||
                                           e.MessageTemplate.Text.Contains("[GRID_MOVEMENT]"))
                .WriteTo.File("logs/performance/performance-.log", 
                    rollingInterval: RollingInterval.Hour, retainedFileCountLimit: 168)); // 1 week of hourly logs
        }

        // Apply configuration overrides if provided
        if (configuration != null)
        {
            loggerConfig.ReadFrom.Configuration(configuration);
        }

        Log.Logger = loggerConfig.CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog();
        });

        services.AddScoped<ISpaceTraderLogger, SpaceTraderLogger>();

        return services;
    }

    /// <summary>
    /// Add SpaceTrader logging configured for testing scenarios
    /// </summary>
    public static IServiceCollection AddSpaceTraderTestLogging(this IServiceCollection services)
    {
        var loggerConfig = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "SpaceTrader.Tests")
            .WriteTo.Console(outputTemplate: 
                "[TEST {Timestamp:HH:mm:ss}] {Message:lj}{NewLine}")
            .WriteTo.File("logs/tests/spacetrader-test-.log", 
                rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7);

        Log.Logger = loggerConfig.CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        services.AddScoped<ISpaceTraderLogger, SpaceTraderLogger>();

        return services;
    }

    /// <summary>
    /// Add SpaceTrader logging configured for ConsoleMonitorService integration
    /// </summary>
    public static IServiceCollection AddSpaceTraderMonitoringLogging(this IServiceCollection services)
    {
        var loggerConfig = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "SpaceTrader.Monitoring")
            .WriteTo.Console(outputTemplate: 
                "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .WriteTo.File("logs/monitoring/monitoring-.log", 
                rollingInterval: RollingInterval.Hour, retainedFileCountLimit: 24);

        Log.Logger = loggerConfig.CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        services.AddScoped<ISpaceTraderLogger, SpaceTraderLogger>();

        return services;
    }

    /// <summary>
    /// Add SpaceTrader logging configured for high-performance scenarios
    /// </summary>
    public static IServiceCollection AddSpaceTraderHighPerformanceLogging(this IServiceCollection services)
    {
        var loggerConfig = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
            .MinimumLevel.Override("System", LogEventLevel.Error)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "SpaceTrader.HighPerf")
            .WriteTo.Async(a => a.Console(new JsonFormatter()))
            .WriteTo.Async(a => a.File(new JsonFormatter(), "logs/highperf/spacetrader-.json", 
                rollingInterval: RollingInterval.Hour, retainedFileCountLimit: 48));

        Log.Logger = loggerConfig.CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog();
        });

        services.AddScoped<ISpaceTraderLogger, SpaceTraderLogger>();

        return services;
    }
} 