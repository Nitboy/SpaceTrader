using System;

namespace AgentBehaviorService.Models
{
    /// <summary>
    /// Represents the current status of an agent in the universe.
    /// </summary>
    public enum AgentStatus
    {
        /// <summary>
        /// Agent is active and operational.
        /// </summary>
        Active,
        
        /// <summary>
        /// Agent is available for new missions.
        /// </summary>
        Available,
        
        /// <summary>
        /// Agent is busy with current activities.
        /// </summary>
        Busy,
        
        /// <summary>
        /// Agent is on a mission.
        /// </summary>
        OnMission,
        
        /// <summary>
        /// Agent is incapacitated and cannot act.
        /// </summary>
        Incapacitated,
        
        /// <summary>
        /// Agent is inactive or offline.
        /// </summary>
        Inactive,
        
        /// <summary>
        /// Agent is in a suspended state.
        /// </summary>
        Suspended,
        
        /// <summary>
        /// Agent has gone bankrupt.
        /// </summary>
        Bankrupt,
        
        /// <summary>
        /// Agent is under attack.
        /// </summary>
        UnderAttack,
        
        /// <summary>
        /// Agent is in a state of emergency.
        /// </summary>
        Emergency,
        
        /// <summary>
        /// Agent is in maintenance mode.
        /// </summary>
        Maintenance,
        
        /// <summary>
        /// Agent is a new arrival in the universe.
        /// </summary>
        NewArrival,
        
        /// <summary>
        /// Agent has been sanctioned by authorities.
        /// </summary>
        Sanctioned,
        
        /// <summary>
        /// Agent is a fugitive from authorities.
        /// </summary>
        Fugitive
    }
} 