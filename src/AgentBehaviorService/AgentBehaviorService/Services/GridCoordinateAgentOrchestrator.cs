using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.Logging;
using AgentBehaviorService.Behaviors;

namespace AgentBehaviorService.Services
{
    /// <summary>
    /// Simple grid coordinate agent orchestrator - simplified following YAGNI principles
    /// </summary>
    public class GridCoordinateAgentOrchestrator : IDisposable
    {
        private readonly ILogger<GridCoordinateAgentOrchestrator> _logger;
        private Timer? _decisionTimer;
        private bool _isRunning;

        public GridCoordinateAgentOrchestrator(
            GridCoordinateMessageService messageService,
            IEnumerable<IBehavior> behaviorStrategies,
            TimeSpan decisionInterval,
            ILogger<GridCoordinateAgentOrchestrator> logger)
        {
            _logger = logger;
            _logger.LogInformation("Initializing simplified grid coordinate agent orchestrator");
        }

        public void Start()
        {
            if (_isRunning)
            {
                _logger.LogWarning("Agent orchestrator is already running");
                return;
            }

            _logger.LogInformation("Starting simplified agent orchestrator");
            _isRunning = true;
            
            // Simple timer that just logs activity
            _decisionTimer = new Timer(LogActivity, null, TimeSpan.Zero, TimeSpan.FromSeconds(10));
        }

        public void Stop()
        {
            if (!_isRunning)
            {
                _logger.LogWarning("Agent orchestrator is not running");
                return;
            }

            _logger.LogInformation("Stopping agent orchestrator");
            _isRunning = false;
            _decisionTimer?.Dispose();
            _decisionTimer = null;
        }

        private void LogActivity(object? state)
        {
            _logger.LogDebug("Grid coordinate agent orchestrator running (simplified mode)");
        }

        public void Dispose()
        {
            Stop();
            _decisionTimer?.Dispose();
        }
    }

    /// <summary>
    /// Simple grid agent state
    /// </summary>
    public record GridAgentState
    {
        public string Id { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string BehaviorType { get; init; } = string.Empty;
        public string ShipId { get; init; } = string.Empty;
        public GridAgentStatus Status { get; init; } = GridAgentStatus.Active;
        public decimal Credits { get; init; } = 10000m;
        public string Faction { get; init; } = "Independent";
        public string CurrentMission { get; init; } = "None";
        public DateTime LastDecisionTime { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Simple agent status enum
    /// </summary>
    public enum GridAgentStatus
    {
        Active,
        Inactive,
        Traveling,
        Trading,
        Mining,
        Docked,
        OutOfFuel,
        Destroyed
    }
} 