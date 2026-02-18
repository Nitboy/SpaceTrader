using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using System.Threading.Tasks;
using AgentBehaviorService.Models;
using SpaceTrader.Common;

namespace AgentBehaviorService.Services
{
    public class AgentRepository
    {
        private readonly Dictionary<string, Agent> _agents = new Dictionary<string, Agent>();
        private readonly string _agentDataPath;
        
        public AgentRepository(string agentDataPath)
        {
            _agentDataPath = agentDataPath;
        }
        
        public async Task Initialize()
        {
            try
            {
                await LoadAgents();
                Console.WriteLine($"Loaded {_agents.Count} agents");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing agent repository: {ex.Message}");
                throw;
            }
        }
        
        private async Task LoadAgents()
        {
            try
            {
                string jsonData = await File.ReadAllTextAsync(_agentDataPath);
                var agentData = JsonSerializer.Deserialize<AgentDataContainer>(jsonData, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (agentData == null || agentData.Agents == null)
                {
                    throw new InvalidOperationException("Failed to parse agent data");
                }
                
                foreach (var agentJson in agentData.Agents)
                {
                    var agent = new Agent
                    {
                        Id = agentJson.Id,
                        Name = agentJson.Name,
                        Affiliation = agentJson.Affiliation,
                        Assets = new List<Asset>(),
                        Status = AgentStatus.Available,
                        CurrentMissions = new List<Mission>()
                    };
                    
                    // Process assets
                    if (agentJson.Assets != null)
                    {
                        foreach (var assetJson in agentJson.Assets)
                        {
                            if (assetJson.Type == "vehicle")
                            {
                                var vehicle = new Vehicle
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    Name = assetJson.Name,
                                    Description = assetJson.Description,
                                    Location = assetJson.Location,
                                    Category = assetJson.Category,
                                    ShipTypeId = assetJson.ShipTypeId,
                                    CustomFeatures = assetJson.CustomFeatures?.ToList() ?? new List<string>()
                                };
                                agent.Assets.Add(vehicle);
                                
                                // Set agent's initial position based on their primary vehicle
                                if (agent.CurrentLocationName == string.Empty)
                                {
                                    agent.CurrentLocationName = assetJson.Location;
                                }
                            }
                            else if (assetJson.Type == "residence")
                            {
                                var residence = new Residence
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    Name = assetJson.Name,
                                    Description = assetJson.Description,
                                    Location = assetJson.Location,
                                    SecurityLevel = int.TryParse(assetJson.SecurityLevel, out var secLevel) ? secLevel : 1
                                };
                                agent.Assets.Add(residence);
                                
                                // If no location set yet, use residence
                                if (agent.CurrentLocationName == string.Empty)
                                {
                                    agent.CurrentLocationName = assetJson.Location;
                                }
                            }
                        }
                    }
                    
                    _agents[agent.Id] = agent;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading agent data: {ex.Message}");
                throw;
            }
        }
        
        public IEnumerable<Agent> GetAllAgents()
        {
            return _agents.Values;
        }
        
        public Agent? GetAgent(string agentId)
        {
            if (_agents.TryGetValue(agentId, out var agent))
            {
                return agent;
            }
            
            return null;
        }
        
        public IEnumerable<Agent> GetAgentsByAffiliation(string affiliation)
        {
            return _agents.Values.Where(a => a.Affiliation.Equals(affiliation, StringComparison.OrdinalIgnoreCase));
        }
        
        public IEnumerable<Agent> GetAgentsAtLocation(string location)
        {
            return _agents.Values.Where(a => a.CurrentLocationName.Contains(location, StringComparison.OrdinalIgnoreCase));
        }
        
        public void UpdateAgentLocation(string agentId, string locationName, GridCoordinate gridPosition)
        {
            if (_agents.TryGetValue(agentId, out var agent))
            {
                agent.CurrentLocationName = locationName;
                agent.GridPosition = gridPosition;
            }
        }
        
        public void UpdateAgentStatus(string agentId, AgentStatus status)
        {
            if (_agents.TryGetValue(agentId, out var agent))
            {
                agent.Status = status;
            }
        }
        
        public void AssignMission(string agentId, Mission mission)
        {
            if (_agents.TryGetValue(agentId, out var agent))
            {
                agent.CurrentMissions.Add(mission);
                agent.Status = AgentStatus.OnMission;
            }
        }
        
        public void CompleteMission(string agentId, string missionId)
        {
            if (_agents.TryGetValue(agentId, out var agent))
            {
                var mission = agent.CurrentMissions.FirstOrDefault(m => m.Id == missionId);
                if (mission != null)
                {
                    mission.Status = MissionStatus.Completed;
                    mission.EndTime = DateTime.UtcNow;
                    
                    // If no more active missions, set agent to available
                    if (!agent.CurrentMissions.Any(m => m.Status == MissionStatus.Active))
                    {
                        agent.Status = AgentStatus.Available;
                    }
                }
            }
        }
    }
    
    // Classes to help with JSON deserialization
    public class AgentDataContainer
    {
        public List<AgentJson> Agents { get; set; } = new List<AgentJson>();
    }
    
    public class AgentJson
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Affiliation { get; set; } = string.Empty;
        public List<AssetJson> Assets { get; set; } = new List<AssetJson>();
    }
    
    public class AssetJson
    {
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ShipTypeId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public List<string> CustomFeatures { get; set; } = new List<string>();
        public string SecurityLevel { get; set; } = string.Empty;
    }
} 