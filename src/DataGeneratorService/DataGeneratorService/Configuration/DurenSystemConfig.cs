using SpaceTrader.WorldData.Configuration;
using SpaceTrader.WorldData.Models;

namespace DataGeneratorService.Configuration;

/// <summary>
/// Configuration loader for the Duren System that provides a simple interface for test integration
/// </summary>
public static class DurenSystemConfig
{
    /// <summary>
    /// Loads the complete Duren System data from embedded resources
    /// </summary>
    /// <returns>Complete world data including system, resources, factions, agents, and ships</returns>
    public static async Task<CompleteDurenSystemData> LoadDurenSystemAsync()
    {
        return await WorldDataLoader.LoadCompleteWorldDataAsync();
    }
} 