using System;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Represents the current task that an agent is performing.
    /// </summary>
    public enum AgentTask
    {
        /// <summary>
        /// Agent is idle and available for new tasks.
        /// </summary>
        Idle,
        
        /// <summary>
        /// Agent is traveling to a destination.
        /// </summary>
        TravelingTo,
        
        /// <summary>
        /// Agent is mining resources.
        /// </summary>
        Mining,
        
        /// <summary>
        /// Agent is trading (buying or selling).
        /// </summary>
        Trading,
        
        /// <summary>
        /// Agent is docked at a station.
        /// </summary>
        Docked,
        
        /// <summary>
        /// Agent is refueling.
        /// </summary>
        Refueling,
        
        /// <summary>
        /// Agent is repairing.
        /// </summary>
        Repairing,
        
        /// <summary>
        /// Agent is in combat.
        /// </summary>
        InCombat,
        
        /// <summary>
        /// Agent is fleeing from danger.
        /// </summary>
        Fleeing,
        
        /// <summary>
        /// Agent is exploring new areas.
        /// </summary>
        Exploring,
        
        /// <summary>
        /// Agent is scanning for resources or information.
        /// </summary>
        Scanning,
        
        /// <summary>
        /// Agent is escorting another ship.
        /// </summary>
        Escorting,
        
        /// <summary>
        /// Agent is loading cargo.
        /// </summary>
        LoadingCargo,
        
        /// <summary>
        /// Agent is unloading cargo.
        /// </summary>
        UnloadingCargo,
        
        /// <summary>
        /// Agent is waiting for a specific event.
        /// </summary>
        Waiting,
        
        /// <summary>
        /// Agent is performing a special mission task.
        /// </summary>
        MissionTask,
        
        /// <summary>
        /// Agent is performing a custom task.
        /// </summary>
        CustomTask
    }
} 