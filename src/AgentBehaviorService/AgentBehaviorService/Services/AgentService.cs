using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AgentBehaviorService.Models;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using SpaceTrader.Common;

namespace AgentBehaviorService.Services
{
    public class AgentService
    {
        private readonly AgentRepository _agentRepository;
        private readonly IProducer<string, string> _producer;
        private readonly string _topicAgentUpdates;
        private readonly string _topicAgentMissions;
        private readonly Random _random = new Random();
        private readonly ILogger<AgentService> _logger;
        
        public AgentService(
            AgentRepository agentRepository, 
            IProducer<string, string> producer,
            string topicAgentUpdates,
            string topicAgentMissions,
            ILogger<AgentService> logger)
        {
            _agentRepository = agentRepository;
            _producer = producer;
            _topicAgentUpdates = topicAgentUpdates;
            _topicAgentMissions = topicAgentMissions;
            _logger = logger;
        }
        
        public async Task UpdateAgentLocations(CancellationToken cancellationToken)
        {
            foreach (var agent in _agentRepository.GetAllAgents())
            {
                // Skip agents who are incapacitated
                if (agent.Status == AgentStatus.Incapacitated)
                {
                    continue;
                }
                
                // Randomly update some agent locations
                if (_random.Next(100) < 20) // 20% chance to move
                {
                    // Simple stub: Update agent location randomly
                    if (agent.Assets.Any(a => a.Type == "ship"))
                    {
                        // Generate a random nearby position
                        var currentPos = agent.GridPosition;
                        var newPosition = new GridCoordinate(
                            currentPos.X + _random.Next(-2, 3),
                            currentPos.Y + _random.Next(-2, 3)
                        );
                        
                        // Update the agent's location
                        _agentRepository.UpdateAgentLocation(
                            agent.Id, 
                            GetLocationNameFromGrid(newPosition), 
                            newPosition);
                        
                        // Publish update
                        await PublishAgentUpdate(agent);
                    }
                }
            }
        }
        
        public Task ProcessMovementPlanning(CancellationToken cancellationToken)
        {
            foreach (var agent in _agentRepository.GetAllAgents())
            {
                if (agent.Status == AgentStatus.Available || agent.Status == AgentStatus.Busy)
                {
                    // Simplified stub: just mark agent as planning movement
                    if (agent.Assets.Any(a => a.Type == "ship"))
                    {
                        // Simple planning - just update status
                        // In a full implementation, this would plan complex ship movements
                        _logger.LogDebug($"Planning movement for agent {agent.Id}");
                    }
                }
            }
            return Task.CompletedTask;
        }
        
        public async Task GenerateRandomMissions(CancellationToken cancellationToken)
        {
            // Get all available agents
            var availableAgents = new List<Agent>();
            foreach (var agent in _agentRepository.GetAllAgents())
            {
                if (agent.Status == AgentStatus.Available)
                {
                    availableAgents.Add(agent);
                }
            }
            
            // Skip if no available agents
            if (availableAgents.Count == 0)
            {
                return;
            }
            
            // 10% chance to generate a new mission
            if (_random.Next(100) < 10)
            {
                // Select a random available agent
                var agent = availableAgents[_random.Next(availableAgents.Count)];
                
                // Create a mission
                var mission = GenerateRandomMission();
                
                // Assign to agent
                _agentRepository.AssignMission(agent.Id, mission);
                
                // Publish mission assignment
                await PublishMissionUpdate(agent.Id, mission);
                
                // Publish agent status update
                await PublishAgentUpdate(agent);
            }
            
            // Check for mission completions (30% chance for active missions)
            foreach (var agent in _agentRepository.GetAllAgents())
            {
                var activeMissions = new List<Mission>();
                foreach (var mission in agent.CurrentMissions)
                {
                    if (mission.Status == MissionStatus.Active)
                    {
                        activeMissions.Add(mission);
                    }
                }
                
                foreach (var mission in activeMissions)
                {
                    if (_random.Next(100) < 30)
                    {
                        _agentRepository.CompleteMission(agent.Id, mission.Id);
                        
                        // Publish mission completion
                        await PublishMissionUpdate(agent.Id, mission);
                        
                        // Publish agent status update
                        await PublishAgentUpdate(agent);
                    }
                }
            }
        }
        
        private GridCoordinate SimulateGridMovement(GridCoordinate currentPosition, ShipType shipType)
        {
            // Simple random movement within fuel constraints
            int maxMove = GetMaxMovementRange(shipType);
            
            int deltaX = _random.Next(-maxMove, maxMove + 1);
            int deltaY = _random.Next(-maxMove, maxMove + 1);
            
            return new GridCoordinate(
                currentPosition.X + deltaX, 
                currentPosition.Y + deltaY
            );
        }
        
        private int GetMaxMovementRange(ShipType shipType)
        {
            // Based on fuel efficiency and typical movement patterns
            return shipType switch
            {
                ShipType.Fighter or ShipType.Interceptor => 3,
                ShipType.Freighter or ShipType.Miner => 2,
                ShipType.Hauler => 1,
                ShipType.Heavy or ShipType.Destroyer => 1,
                _ => 2
            };
        }
        
        private int GetMovementFuelCost(ShipType shipType)
        {
            // Average fuel cost for AI movement
            return shipType switch
            {
                ShipType.Fighter or ShipType.Interceptor => 1,
                ShipType.Freighter or ShipType.Miner => 2,
                ShipType.Hauler => 3,
                ShipType.Heavy or ShipType.Destroyer => 4,
                _ => 2
            };
        }
        
        private SpaceTrader.Common.ShipType ParseShipType(string shipTypeString)
        {
            return shipTypeString?.ToLowerInvariant() switch
            {
                "fighter" => SpaceTrader.Common.ShipType.Fighter,
                "freighter" => SpaceTrader.Common.ShipType.Freighter,
                "miner" => SpaceTrader.Common.ShipType.Miner,
                "hauler" => SpaceTrader.Common.ShipType.Hauler,
                "interceptor" => SpaceTrader.Common.ShipType.Interceptor,
                "destroyer" => SpaceTrader.Common.ShipType.Destroyer,
                "heavy" => SpaceTrader.Common.ShipType.Heavy,
                _ => SpaceTrader.Common.ShipType.Freighter // Default fallback
            };
        }
        
        private string GetLocationNameFromGrid(GridCoordinate position)
        {
            // Map grid coordinates to location names based on known system layout
            if (position.X == 0 && position.Y == 0)
                return "Duren Star";
            
            if (Math.Abs(position.X) <= 5 && Math.Abs(position.Y) <= 5)
                return "Inner System";
            
            if (IsInDurensBelt(position))
                return "Duren's Belt";
            
            if (IsNearOrbus(position))
                return "Orbus Vicinity";
            
            if (IsNearVarae(position))
                return "Varae Vicinity";
            
            return "Deep Space";
        }
        
        private bool IsInDurensBelt(GridCoordinate position)
        {
            int distance = Math.Abs(position.X) + Math.Abs(position.Y);
            return distance >= 35 && distance <= 45;
        }
        
        private bool IsNearOrbus(GridCoordinate position)
        {
            // Orbus is at approximately (15, 8)
            return Math.Abs(position.X - 15) <= 3 && Math.Abs(position.Y - 8) <= 3;
        }
        
        private bool IsNearVarae(GridCoordinate position)
        {
            // Varae is at approximately (5, -30)
            return Math.Abs(position.X - 5) <= 3 && Math.Abs(position.Y + 30) <= 3;
        }
        
        private GridCoordinate GetTargetPositionForMission(Mission mission)
        {
            // Convert mission target to grid coordinates
            if (mission.Title.Contains("Orbus"))
                return new GridCoordinate(15, 8);
            
            if (mission.Title.Contains("Varae"))
                return new GridCoordinate(5, -30);
            
            if (mission.Title.Contains("Belt"))
                return GenerateBeltPosition();
            
            // Default to system center
            return new GridCoordinate(0, 0);
        }
        
        private GridCoordinate GenerateBeltPosition()
        {
            // Generate random position within Duren's Belt
            double angle = _random.NextDouble() * 2 * Math.PI;
            int radius = _random.Next(35, 46);
            
            int x = (int)(Math.Cos(angle) * radius);
            int y = (int)(Math.Sin(angle) * radius);
            
            return new GridCoordinate(x, y);
        }
        
        private GridCoordinate GenerateExplorationTarget(GridCoordinate currentPosition)
        {
            // Generate exploration target within reasonable range
            int range = _random.Next(10, 30);
            int angle = _random.Next(0, 360);
            
            int deltaX = (int)(Math.Cos(angle * Math.PI / 180) * range);
            int deltaY = (int)(Math.Sin(angle * Math.PI / 180) * range);
            
            return new GridCoordinate(
                currentPosition.X + deltaX,
                currentPosition.Y + deltaY
            );
        }
        
        private void PlanMovementToTarget(Ship ship, GridCoordinate target)
        {
            // Set ship destination and enable autopilot (simplified)
            // In a full implementation, this would interface with the ship's navigation system
            Console.WriteLine($"Ship {ship.Name} planning movement to ({target.X}, {target.Y})");
        }
        
        private Mission GenerateRandomMission()
        {
            string[] missionTypes = { "Delivery", "Investigation", "Escort", "Patrol", "Mining" };
            string[] missionTargets = { "Orbus", "Varae", "Duren's Belt", "Inner System", "Deep Space" };
            
            string missionType = missionTypes[_random.Next(missionTypes.Length)];
            string missionTarget = missionTargets[_random.Next(missionTargets.Length)];
            
            return new Mission
            {
                Id = Guid.NewGuid().ToString(),
                Title = $"{missionType} Mission to {missionTarget}",
                Description = $"A {missionType.ToLower()} mission in the {missionTarget} region.",
                Status = MissionStatus.Active,
                StartTime = DateTime.UtcNow,
                Objectives = new List<string> { $"Travel to {missionTarget}", $"Complete {missionType.ToLower()} objective" },
                RelatedAgentIds = new List<string>()
            };
        }
        
        private async Task PublishAgentUpdate(Agent agent)
        {
            try
            {
                var agentUpdate = new
                {
                    id = agent.Id,
                    name = agent.Name,
                    affiliation = agent.Affiliation,
                    status = agent.Status.ToString(),
                    location = agent.CurrentLocationName,
                    gridPosition = agent.GridPosition,
                    assets = agent.Assets.Count,
                    activeMissions = agent.CurrentMissions.Count,
                    timestamp = DateTime.UtcNow
                };
                
                var message = JsonSerializer.Serialize(agentUpdate);
                
                await _producer.ProduceAsync(_topicAgentUpdates, new Message<string, string>
                {
                    Key = agent.Id,
                    Value = message
                });
            }
            catch (Exception ex)
            {
                // Log error but don't throw - publishing failures shouldn't halt processing
                Console.WriteLine($"Failed to publish agent update: {ex.Message}");
            }
        }
        
        private async Task PublishMissionUpdate(string agentId, Mission mission)
        {
            try
            {
                var missionUpdate = new
                {
                    agent_id = agentId,
                    mission_id = mission.Id,
                    title = mission.Title,
                    status = mission.Status.ToString(),
                    start_time = mission.StartTime,
                    end_time = mission.EndTime,
                    timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };
                
                var message = JsonSerializer.Serialize(missionUpdate);
                
                await _producer.ProduceAsync(
                    _topicAgentMissions,
                    new Message<string, string>
                    {
                        Key = mission.Id,
                        Value = message
                    });
                
                Console.WriteLine($"Published mission update: {mission.Title} - {mission.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error publishing mission update: {ex.Message}");
            }
        }
    }
} 