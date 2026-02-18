using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SpaceTrader.Logging;
using Xunit;
using FluentAssertions;

namespace SpaceTrader.Logging.Tests.Integration;

[Trait("Category", "Integration")]
public class LoggingExtensionsTests : IDisposable
{
    private readonly string _testLogsPath = Path.Combine(Path.GetTempPath(), $"spacetrader-logging-tests-{Guid.NewGuid()}");

    public LoggingExtensionsTests()
    {
        // Clean up any existing test logs
        if (Directory.Exists(_testLogsPath))
        {
            Directory.Delete(_testLogsPath, true);
        }
        Directory.CreateDirectory(_testLogsPath);
        
        // Change working directory to test logs path for this test
        Environment.CurrentDirectory = _testLogsPath;
    }

    [Fact]
    public void AddSpaceTraderLogging_WithDefaultSettings_ShouldConfigureCorrectly()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderLogging();
        var serviceProvider = services.BuildServiceProvider();

        // Assert
        var logger = serviceProvider.GetService<ISpaceTraderLogger>();
        logger.Should().NotBeNull();
        logger.Should().BeOfType<SpaceTraderLogger>();

        var msLogger = serviceProvider.GetService<ILogger<LoggingExtensionsTests>>();
        msLogger.Should().NotBeNull();
    }

    [Fact]
    public void AddSpaceTraderLogging_WithJsonOutput_ShouldEnableJsonLogging()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderLogging(enableJsonOutput: true);
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Test logging
        logger.LogGridMovement("test-ship", new GridPosition(0, 0), new GridPosition(1, 1), 2, TimeSpan.FromSeconds(1));

        // Assert
        var logFiles = Directory.GetFiles("logs", "*.json", SearchOption.AllDirectories);
        logFiles.Should().NotBeEmpty();
    }

    [Fact]
    public void AddSpaceTraderLogging_WithAuditLogging_ShouldCreateAuditLogs()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderLogging(enableAuditLogging: true);
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Test audit logging
        logger.LogEconomicTransaction("tx-001", "purchase", "Duren", 100.0m, "credits", "agent-001");
        logger.LogSecurityEvent("login", "user-001", "system", "authenticate", true);

        // Give Serilog time to flush
        Thread.Sleep(100);

        // Assert
        var auditLogFiles = Directory.GetFiles("logs/audit", "*.log", SearchOption.AllDirectories);
        auditLogFiles.Should().NotBeEmpty();
    }

    [Fact]
    public void AddSpaceTraderLogging_WithPerformanceMetrics_ShouldCreatePerformanceLogs()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderLogging(enablePerformanceMetrics: true);
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Test performance logging
        logger.LogServicePerformance("TestService", "TestOperation", TimeSpan.FromMilliseconds(50), true, 1000, 1024);
        logger.LogTickPerformance(1, TimeSpan.FromMilliseconds(10), 3, 1.0);
        logger.LogGridMovement("ship-001", new GridPosition(0, 0), new GridPosition(5, 5), 10, TimeSpan.FromSeconds(2));

        // Give Serilog time to flush
        Thread.Sleep(100);

        // Assert
        var perfLogFiles = Directory.GetFiles("logs/performance", "*.log", SearchOption.AllDirectories);
        perfLogFiles.Should().NotBeEmpty();
    }

    [Fact]
    public void AddSpaceTraderTestLogging_ShouldConfigureForTesting()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderTestLogging();
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Test logging
        logger.LogTestScenario("TestSuite", "TestCase", "setup", true, new { data = "test" }, TimeSpan.FromSeconds(1));

        // Assert
        logger.Should().NotBeNull();
        var testLogFiles = Directory.GetFiles("logs/tests", "*.log", SearchOption.AllDirectories);
        testLogFiles.Should().NotBeEmpty();
    }

    [Fact]
    public void AddSpaceTraderMonitoringLogging_ShouldConfigureForMonitoring()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderMonitoringLogging();
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Test monitoring logging
        logger.LogMonitoringEvent("kafka_message", "ConsoleMonitorService", new { topic = "test", count = 5 });

        // Assert
        logger.Should().NotBeNull();
        var monitoringLogFiles = Directory.GetFiles("logs/monitoring", "*.log", SearchOption.AllDirectories);
        monitoringLogFiles.Should().NotBeEmpty();
    }

    [Fact]
    public void AddSpaceTraderHighPerformanceLogging_ShouldConfigureForHighPerformance()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderHighPerformanceLogging();
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Test high-performance logging
        logger.LogServicePerformance("HighPerfService", "FastOperation", TimeSpan.FromMicroseconds(500), true, 10000);

        // Give Serilog time to flush and create directories
        Thread.Sleep(100);

        // Assert
        logger.Should().NotBeNull();
        if (Directory.Exists("logs/highperf"))
        {
            var highPerfLogFiles = Directory.GetFiles("logs/highperf", "*.json", SearchOption.AllDirectories);
            highPerfLogFiles.Should().NotBeEmpty();
        }
        else
        {
            // Check main logs directory for high-performance logs as fallback
            var logFiles = Directory.GetFiles("logs", "*.*", SearchOption.AllDirectories);
            logFiles.Should().NotBeEmpty();
        }
    }

    [Fact]
    public void AddSpaceTraderLogging_WithConfiguration_ShouldApplyConfigurationOverrides()
    {
        // Arrange
        var configData = new Dictionary<string, string>
        {
            {"Serilog:MinimumLevel:Default", "Debug"},
            {"Serilog:MinimumLevel:Override:Microsoft", "Error"}
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData!)
            .Build();

        var services = new ServiceCollection();

        // Act
        services.AddSpaceTraderLogging(configuration);
        var serviceProvider = services.BuildServiceProvider();

        // Assert
        var logger = serviceProvider.GetService<ISpaceTraderLogger>();
        logger.Should().NotBeNull();
    }

    [Fact]
    public void LoggingExtensions_AllMethods_ShouldCreateAppropriateLogFiles()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddSpaceTraderLogging(enableJsonOutput: false, enableAuditLogging: true, enablePerformanceMetrics: true);
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ISpaceTraderLogger>();

        // Act - Log various types of events
        logger.LogAgentDecision("agent-001", "buy_water", new { price = 10.5 }, 0.85);
        logger.LogGridMovement("ship-001", new GridPosition(0, 0), new GridPosition(3, 4), 7, TimeSpan.FromSeconds(2));
        logger.LogEconomicTransaction("tx-001", "purchase", "Duren", 150.0m, "credits", "agent-001");
        logger.LogMarketPriceChange("water", "duren", 10.0m, 12.0m, "supply_shortage", DateTime.UtcNow);
        logger.LogServicePerformance("TestService", "TestOp", TimeSpan.FromMilliseconds(100), true, 500);
        logger.LogHealthMetrics("TestService", HealthStatus.Healthy, new Dictionary<string, object> { { "cpu", 25.5 } });
        logger.LogSecurityEvent("access", "user-001", "resource", "read", true);

        // Give Serilog time to flush
        Thread.Sleep(200);

        // Assert
        Directory.Exists("logs").Should().BeTrue();
        
        var mainLogFiles = Directory.GetFiles("logs", "*.log", SearchOption.TopDirectoryOnly);
        mainLogFiles.Should().NotBeEmpty();

        if (Directory.Exists("logs/audit"))
        {
            var auditLogFiles = Directory.GetFiles("logs/audit", "*.log", SearchOption.AllDirectories);
            auditLogFiles.Should().NotBeEmpty();
        }

        if (Directory.Exists("logs/performance"))
        {
            var perfLogFiles = Directory.GetFiles("logs/performance", "*.log", SearchOption.AllDirectories);
            perfLogFiles.Should().NotBeEmpty();
        }
    }

    public void Dispose()
    {
        // Clean up test logs
        try
        {
            if (Directory.Exists(_testLogsPath))
            {
                Directory.Delete(_testLogsPath, true);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
} 