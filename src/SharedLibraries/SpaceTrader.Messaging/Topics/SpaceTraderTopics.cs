namespace SpaceTrader.Messaging.Topics;

/// <summary>
/// Centralized definition of all Kafka topics used in the SpaceTrader system.
/// Ensures consistency across all services and prevents topic name conflicts.
/// </summary>
public static class SpaceTraderTopics
{
    #region Universe and Movement Topics

    /// <summary>
    /// Position updates from UniverseService for ships, planets, and other assets.
    /// Contains grid coordinates, velocities, and ship status information.
    /// </summary>
    public const string PositionUpdates = "space-trader-position-updates";

    /// <summary>
    /// Ship movement commands sent to UniverseService.
    /// Includes manual thrust commands and autopilot destination changes.
    /// </summary>
    public const string ShipCommands = "space-trader-ship-commands";

    /// <summary>
    /// Navigation requests and route planning queries.
    /// Used for fuel-efficient pathfinding and intercept course calculations.
    /// </summary>
    public const string NavigationRequests = "space-trader-navigation-requests";

    /// <summary>
    /// Universe state changes and major events.
    /// Includes new ship spawns, asset destruction, region changes.
    /// </summary>
    public const string UniverseUpdates = "space-trader-universe-updates";

    /// <summary>
    /// Celestial body events and changes.
    /// Updates for planets, asteroids, space stations, etc.
    /// </summary>
    public const string CelestialEvents = "space-trader-celestial-events";

    /// <summary>
    /// Navigation alerts and warnings.
    /// Collision warnings, fuel shortage alerts, etc.
    /// </summary>
    public const string NavigationAlerts = "space-trader-navigation-alerts";

    #endregion

    #region Time Coordination Topics

    /// <summary>
    /// Simulation tick messages from UniverseService TimeCoordinationService.
    /// Master clock for synchronizing all services.
    /// </summary>
    public const string SimulationTicks = "simulation-ticks";

    /// <summary>
    /// Time control events (pause, resume, time scale changes).
    /// Allows debugging and administrative control of simulation time.
    /// </summary>
    public const string TimeControlEvents = "time-control-events";

    #endregion

    #region Agent and AI Topics

    /// <summary>
    /// Agent behavior updates and state changes.
    /// Published by AgentBehaviorService when agent decisions or status change.
    /// </summary>
    public const string AgentUpdates = "space-trader-agent-updates";

    /// <summary>
    /// AI decision events with reasoning and confidence metrics.
    /// Detailed information about agent decision-making processes.
    /// </summary>
    public const string AgentDecisions = "space-trader-agent-decisions";

    /// <summary>
    /// Agent commands to ships and other assets.
    /// Movement orders, trade instructions, combat commands.
    /// </summary>
    public const string AgentCommands = "space-trader-agent-commands";

    /// <summary>
    /// Mission assignments and updates.
    /// Mission creation, progress updates, completion notifications.
    /// </summary>
    public const string MissionUpdates = "space-trader-mission-updates";

    #endregion

    #region Economic Topics

    /// <summary>
    /// Market price updates and changes.
    /// Published by EconomySimulationService when commodity prices change.
    /// </summary>
    public const string MarketUpdates = "space-trader-market-updates";

    /// <summary>
    /// Trade transaction events.
    /// Buy/sell orders, transaction completions, trade route updates.
    /// </summary>
    public const string TradeTransactions = "space-trader-trade-transactions";

    /// <summary>
    /// Convoy and fleet operations.
    /// Convoy schedules, cargo manifests, delivery confirmations.
    /// </summary>
    public const string ConvoyOperations = "space-trader-convoy-operations";

    /// <summary>
    /// Storage facility updates.
    /// Inventory changes, capacity updates, storage costs.
    /// </summary>
    public const string StorageUpdates = "space-trader-storage-updates";

    /// <summary>
    /// Production facility events.
    /// Resource production, facility status, output changes.
    /// </summary>
    public const string ProductionUpdates = "space-trader-production-updates";

    /// <summary>
    /// Economic analysis and forecasting.
    /// Market trends, price predictions, trade opportunities.
    /// </summary>
    public const string EconomicAnalysis = "space-trader-economic-analysis";

    #endregion

    #region Visualization and Monitoring Topics

    /// <summary>
    /// Visualization update events.
    /// Chart updates, dashboard refreshes, visualization state changes.
    /// </summary>
    public const string VisualizationUpdates = "space-trader-visualization-updates";

    /// <summary>
    /// Real-time monitoring events.
    /// Performance metrics, health checks, system status.
    /// </summary>
    public const string MonitoringEvents = "space-trader-monitoring-events";

    /// <summary>
    /// Alert and notification messages.
    /// System alerts, user notifications, emergency messages.
    /// </summary>
    public const string Alerts = "space-trader-alerts";

    #endregion

    #region Data and Testing Topics

    /// <summary>
    /// Data generation requests and completion events.
    /// Test data creation, universe seeding, scenario generation.
    /// </summary>
    public const string DataGeneration = "space-trader-data-generation";

    /// <summary>
    /// Test orchestration and coordination.
    /// Cross-service test coordination, scenario execution.
    /// </summary>
    public const string TestOrchestration = "space-trader-test-orchestration";

    /// <summary>
    /// Configuration changes and updates.
    /// Dynamic configuration updates across services.
    /// </summary>
    public const string ConfigurationUpdates = "space-trader-configuration-updates";

    #endregion

    #region Administrative Topics

    /// <summary>
    /// Service health and status updates.
    /// Health checks, service registration, status reports.
    /// </summary>
    public const string ServiceHealth = "space-trader-service-health";

    /// <summary>
    /// Audit trail events.
    /// Security events, administrative actions, compliance logging.
    /// </summary>
    public const string AuditTrail = "space-trader-audit-trail";

    /// <summary>
    /// Error and exception events.
    /// Service errors, exception notifications, failure reports.
    /// </summary>
    public const string ErrorEvents = "space-trader-error-events";

    #endregion

    /// <summary>
    /// Gets all defined topic names for validation and configuration purposes.
    /// </summary>
    /// <returns>Array of all topic names</returns>
    public static string[] GetAllTopics()
    {
        return new[]
        {
            // Universe and Movement
            PositionUpdates, ShipCommands, NavigationRequests, UniverseUpdates, 
            CelestialEvents, NavigationAlerts,
            
            // Time Coordination
            SimulationTicks, TimeControlEvents,
            
            // Agent and AI
            AgentUpdates, AgentDecisions, AgentCommands, MissionUpdates,
            
            // Economic
            MarketUpdates, TradeTransactions, ConvoyOperations, StorageUpdates,
            ProductionUpdates, EconomicAnalysis,
            
            // Visualization and Monitoring
            VisualizationUpdates, MonitoringEvents, Alerts,
            
            // Data and Testing
            DataGeneration, TestOrchestration, ConfigurationUpdates,
            
            // Administrative
            ServiceHealth, AuditTrail, ErrorEvents
        };
    }

    /// <summary>
    /// Gets topics relevant to a specific service.
    /// </summary>
    /// <param name="serviceName">Name of the service</param>
    /// <returns>Array of relevant topic names</returns>
    public static string[] GetTopicsForService(string serviceName)
    {
        return serviceName.ToLowerInvariant() switch
        {
            "universeservice" => new[]
            {
                PositionUpdates, ShipCommands, NavigationRequests, UniverseUpdates,
                CelestialEvents, NavigationAlerts, SimulationTicks, TimeControlEvents,
                ServiceHealth, ErrorEvents
            },
            
            "agentbehaviorservice" => new[]
            {
                PositionUpdates, AgentUpdates, AgentDecisions, AgentCommands,
                MissionUpdates, MarketUpdates, ServiceHealth, ErrorEvents
            },
            
            "economysimulationservice" => new[]
            {
                MarketUpdates, TradeTransactions, ConvoyOperations, StorageUpdates,
                ProductionUpdates, EconomicAnalysis, ServiceHealth, ErrorEvents
            },
            
            "visualizerservice" => new[]
            {
                PositionUpdates, AgentUpdates, MarketUpdates, VisualizationUpdates,
                MonitoringEvents, Alerts, ServiceHealth, ErrorEvents
            },
            
            "consolemonitorservice" => new[]
            {
                PositionUpdates, SimulationTicks, AgentDecisions, MarketUpdates,
                TimeControlEvents, MonitoringEvents, Alerts, ServiceHealth, ErrorEvents
            },
            
            "datageneratorservice" => new[]
            {
                DataGeneration, UniverseUpdates, ConfigurationUpdates,
                ServiceHealth, ErrorEvents
            },
            
            "testorchestrator" => new[]
            {
                TestOrchestration, ServiceHealth, ErrorEvents,
                // Can consume all topics for testing
            }.Concat(GetAllTopics()).Distinct().ToArray(),
            
            _ => new[] { ServiceHealth, ErrorEvents } // Default for unknown services
        };
    }
} 