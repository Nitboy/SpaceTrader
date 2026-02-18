using System.Reflection;
using System.Text.Json;
using SpaceTrader.WorldData.Models;

namespace SpaceTrader.WorldData.Configuration;

/// <summary>
/// Loads canonical Duren System world data from embedded JSON resources
/// </summary>
public static class WorldDataLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>
    /// Loads the complete Duren System data from embedded resources
    /// </summary>
    /// <returns>Complete world data including system, resources, factions, agents, and ships</returns>
    public static async Task<CompleteDurenSystemData> LoadCompleteWorldDataAsync()
    {
        var systemTask = LoadEmbeddedJsonAsync<DurenSystemData>("duren_system.json");
        var productionTask = LoadEmbeddedJsonAsync<DurenResourceProductionData>("duren_resource_production.json");
        var factionsTask = LoadEmbeddedJsonAsync<FactionsAndGuildsData>("factions_and_guilds.json");
        var agentAssetsTask = LoadEmbeddedJsonAsync<AgentAssetsData>("agent_assets.json");
        var shipStatsTask = LoadEmbeddedJsonAsync<ShipStatsData>("ship_stats.json");

        await Task.WhenAll(systemTask, productionTask, factionsTask, agentAssetsTask, shipStatsTask);

        return new CompleteDurenSystemData(
            System: await systemTask,
            ResourceProduction: await productionTask,
            FactionsAndGuilds: await factionsTask,
            AgentAssets: await agentAssetsTask,
            ShipStats: await shipStatsTask
        );
    }

    /// <summary>
    /// Loads individual data files from embedded resources
    /// </summary>
    /// <typeparam name="T">Type to deserialize to</typeparam>
    /// <param name="fileName">Name of the JSON file</param>
    /// <returns>Deserialized data object</returns>
    public static async Task<T> LoadEmbeddedJsonAsync<T>(string fileName) where T : class
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"SpaceTrader.WorldData.Data.{fileName}";
        
        await using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            throw new FileNotFoundException($"Embedded resource not found: {resourceName}");
        }

        var jsonData = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions);
        if (jsonData == null)
        {
            throw new InvalidOperationException($"Failed to deserialize JSON from embedded resource: {resourceName}");
        }

        return jsonData;
    }

    /// <summary>
    /// Loads the Duren System configuration only
    /// </summary>
    public static Task<DurenSystemData> LoadSystemDataAsync() =>
        LoadEmbeddedJsonAsync<DurenSystemData>("duren_system.json");

    /// <summary>
    /// Loads the resource production data only
    /// </summary>
    public static Task<DurenResourceProductionData> LoadResourceProductionDataAsync() =>
        LoadEmbeddedJsonAsync<DurenResourceProductionData>("duren_resource_production.json");

    /// <summary>
    /// Loads the factions and guilds data only
    /// </summary>
    public static Task<FactionsAndGuildsData> LoadFactionsDataAsync() =>
        LoadEmbeddedJsonAsync<FactionsAndGuildsData>("factions_and_guilds.json");

    /// <summary>
    /// Loads the agent assets data only
    /// </summary>
    public static Task<AgentAssetsData> LoadAgentAssetsDataAsync() =>
        LoadEmbeddedJsonAsync<AgentAssetsData>("agent_assets.json");

    /// <summary>
    /// Loads the ship statistics data only
    /// </summary>
    public static Task<ShipStatsData> LoadShipStatsDataAsync() =>
        LoadEmbeddedJsonAsync<ShipStatsData>("ship_stats.json");
} 