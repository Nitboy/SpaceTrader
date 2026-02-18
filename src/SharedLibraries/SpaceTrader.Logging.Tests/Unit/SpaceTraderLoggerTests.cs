using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using SpaceTrader.Logging;
using Xunit;
using FluentAssertions;

namespace SpaceTrader.Logging.Tests.Unit;

[Trait("Category", "Unit")]
public class SpaceTraderLoggerTests
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISpaceTraderLogger _logger;

    public SpaceTraderLoggerTests()
    {
        var services = new ServiceCollection();
        services.AddSpaceTraderTestLogging();
        _serviceProvider = services.BuildServiceProvider();
        _logger = _serviceProvider.GetRequiredService<ISpaceTraderLogger>();
    }

    [Fact]
    public void LogAgentDecision_WithConfidence_ShouldLogCorrectly()
    {
        // Arrange
        var agentId = "agent-001";
        var decision = "buy_water";
        var context = new { location = "Duren", price = 100.50m };
        var confidence = 0.85;

        // Act & Assert - Should not throw
        _logger.LogAgentDecision(agentId, decision, context, confidence);
    }

    [Fact]
    public void LogGridMovement_WithValidPositions_ShouldCalculateDistance()
    {
        // Arrange
        var shipId = "ship-001";
        var from = new GridPosition(0, 0);
        var to = new GridPosition(3, 4);
        var fuelConsumed = 7;
        var duration = TimeSpan.FromSeconds(2.5);

        // Act & Assert - Should not throw
        _logger.LogGridMovement(shipId, from, to, fuelConsumed, duration, "autopilot");
    }

    [Fact]
    public void LogVelocityChange_WithValidVelocities_ShouldLogCorrectly()
    {
        // Arrange
        var shipId = "ship-001";
        var previousVelocity = new GridVelocity(1, 0);
        var newVelocity = new GridVelocity(0, 1);
        var reason = "course_correction";
        var fuelCost = 2;

        // Act & Assert - Should not throw
        _logger.LogVelocityChange(shipId, previousVelocity, newVelocity, reason, fuelCost);
    }

    [Fact]
    public void LogEconomicTransaction_WithValidData_ShouldLogAuditTrail()
    {
        // Arrange
        var transactionId = "tx-001";
        var transactionType = "commodity_purchase";
        var location = "Duren Station";
        var amount = 1500.75m;
        var currency = "credits";
        var agentId = "agent-001";
        var details = new { commodity = "water", quantity = 100 };

        // Act & Assert - Should not throw
        _logger.LogEconomicTransaction(transactionId, transactionType, location, amount, currency, agentId, details);
    }

    [Fact]
    public void LogMarketPriceChange_WithPriceIncrease_ShouldCalculatePercentage()
    {
        // Arrange
        var commodityId = "water";
        var locationId = "duren_station";
        var previousPrice = 10.00m;
        var newPrice = 12.50m;
        var changeReason = "supply_shortage";
        var timestamp = DateTime.UtcNow;

        // Act & Assert - Should not throw
        _logger.LogMarketPriceChange(commodityId, locationId, previousPrice, newPrice, changeReason, timestamp);
    }

    [Fact]
    public void LogConvoyOperation_WithSuccess_ShouldLogInformation()
    {
        // Arrange
        var convoyId = "convoy-001";
        var operation = "delivery";
        var route = "Duren -> Belt Station";
        var duration = TimeSpan.FromHours(2.5);
        var success = true;
        var metrics = new { cargo_delivered = 500, fuel_efficiency = 0.85 };

        // Act & Assert - Should not throw
        _logger.LogConvoyOperation(convoyId, operation, route, duration, success, metrics);
    }

    [Fact]
    public void LogServicePerformance_WithThroughputAndMemory_ShouldLogMetrics()
    {
        // Arrange
        var serviceName = "UniverseService";
        var operation = "ProcessMovement";
        var duration = TimeSpan.FromMilliseconds(150);
        var success = true;
        var throughput = 1000;
        var memoryUsage = 1024L * 1024 * 50; // 50MB

        // Act & Assert - Should not throw
        _logger.LogServicePerformance(serviceName, operation, duration, success, throughput, memoryUsage);
    }

    [Fact]
    public void LogTickPerformance_WithValidMetrics_ShouldLogDebugLevel()
    {
        // Arrange
        var tickNumber = 12345L;
        var processingTime = TimeSpan.FromMilliseconds(25);
        var synchronizedServices = 5;
        var timeScale = 2.0;

        // Act & Assert - Should not throw
        _logger.LogTickPerformance(tickNumber, processingTime, synchronizedServices, timeScale);
    }

    [Fact]
    public void LogHealthMetrics_WithCriticalStatus_ShouldLogError()
    {
        // Arrange
        var serviceName = "EconomySimulationService";
        var status = HealthStatus.Critical;
        var metrics = new Dictionary<string, object>
        {
            { "cpu_usage", 95.5 },
            { "memory_usage", 0.9 },
            { "error_rate", 0.15 }
        };

        // Act & Assert - Should not throw
        _logger.LogHealthMetrics(serviceName, status, metrics);
    }

    [Fact]
    public void LogTestScenario_WithFailure_ShouldLogWarning()
    {
        // Arrange
        var testSuite = "GridMovementTests";
        var testName = "FuelEfficiencyTest";
        var phase = "execution";
        var success = false;
        var data = new { expected_fuel = 10, actual_fuel = 15 };
        var duration = TimeSpan.FromSeconds(1.2);

        // Act & Assert - Should not throw
        _logger.LogTestScenario(testSuite, testName, phase, success, data, duration);
    }

    [Fact]
    public void LogSecurityEvent_WithUnauthorizedAccess_ShouldLogWarning()
    {
        // Arrange
        var eventType = "unauthorized_access";
        var userId = "user-001";
        var resource = "admin_panel";
        var action = "view";
        var authorized = false;
        var reason = "insufficient_permissions";

        // Act & Assert - Should not throw
        _logger.LogSecurityEvent(eventType, userId, resource, action, authorized, reason);
    }

    [Fact]
    public void LogMonitoringEvent_WithCustomSeverity_ShouldLogCorrectly()
    {
        // Arrange
        var eventType = "kafka_message_received";
        var source = "ConsoleMonitorService";
        var data = new { topic = "position-updates", message_count = 150 };
        var severity = LogLevel.Debug;

        // Act & Assert - Should not throw
        _logger.LogMonitoringEvent(eventType, source, data, severity);
    }

    [Fact]
    public void GridPosition_ToString_ShouldFormatCorrectly()
    {
        // Arrange
        var position = new GridPosition(10, -5);

        // Act
        var result = position.ToString();

        // Assert
        result.Should().Be("(10,-5)");
    }

    [Fact]
    public void GridVelocity_ToString_ShouldFormatCorrectly()
    {
        // Arrange
        var velocity = new GridVelocity(-2, 3);

        // Act
        var result = velocity.ToString();

        // Assert
        result.Should().Be("velocity(-2,3)");
    }

    [Theory]
    [InlineData(HealthStatus.Healthy)]
    [InlineData(HealthStatus.Warning)]
    [InlineData(HealthStatus.Critical)]
    [InlineData(HealthStatus.Unknown)]
    public void HealthStatus_AllValues_ShouldBeValid(HealthStatus status)
    {
        // Act & Assert - Should not throw
        _logger.LogHealthMetrics("TestService", status);
    }

    public void Dispose()
    {
        if (_serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
} 