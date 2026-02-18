using Xunit;
using SpaceTrader.WorldData.Configuration;
using SpaceTrader.WorldData.Models;

namespace SpaceTrader.WorldData.Tests.Unit.Configuration;

[Trait("Category", "Unit")]
public class WorldDataLoaderTests
{
    [Fact]
    public async Task LoadCompleteWorldDataAsync_ShouldLoadAllDataSuccessfully()
    {
        // Arrange & Act
        var worldData = await WorldDataLoader.LoadCompleteWorldDataAsync();

        // Assert
        Assert.NotNull(worldData);
        Assert.NotNull(worldData.System);
        Assert.NotNull(worldData.ResourceProduction);
        Assert.NotNull(worldData.FactionsAndGuilds);
        Assert.NotNull(worldData.AgentAssets);
        Assert.NotNull(worldData.ShipStats);
    }

    [Fact]
    public async Task LoadSystemDataAsync_ShouldLoadDurenSystemCorrectly()
    {
        // Arrange & Act
        var systemData = await WorldDataLoader.LoadSystemDataAsync();

        // Assert
        Assert.NotNull(systemData);
        Assert.Equal("Duren's System", systemData.SystemName);
        Assert.NotEmpty(systemData.Nodes);
        
        // Verify canonical planets exist
        var planetNodes = systemData.Nodes.Where(n => n.Type.ToLower() == "planet").ToList();
        Assert.Contains(planetNodes, p => p.Name == "Orbus");
        Assert.Contains(planetNodes, p => p.Name == "Varae");
        Assert.Contains(planetNodes, p => p.Name == "Keltren");
        
        // Verify star exists
        var starNodes = systemData.Nodes.Where(n => n.Type.ToLower() == "star").ToList();
        Assert.Single(starNodes);
        Assert.Equal("Duren Star", starNodes.First().Name);
    }

    [Fact]
    public async Task LoadResourceProductionDataAsync_ShouldLoadMaterialsCorrectly()
    {
        // Arrange & Act
        var resourceData = await WorldDataLoader.LoadResourceProductionDataAsync();

        // Assert
        Assert.NotNull(resourceData);
        Assert.NotNull(resourceData.Materials);
        Assert.NotEmpty(resourceData.Materials.Common);
        Assert.NotEmpty(resourceData.Materials.Uncommon);
        Assert.NotEmpty(resourceData.Materials.Rare);
        Assert.NotEmpty(resourceData.Materials.Exotic);
        Assert.NotEmpty(resourceData.ProductionSites);
        
        // Verify materials have required properties
        var firstCommonMaterial = resourceData.Materials.Common.First();
        Assert.NotNull(firstCommonMaterial.Id);
        Assert.NotNull(firstCommonMaterial.Name);
        Assert.True(firstCommonMaterial.ValuePerUnit > 0);
    }

    [Fact]
    public async Task LoadFactionsDataAsync_ShouldLoadFactionsCorrectly()
    {
        // Arrange & Act
        var factionsData = await WorldDataLoader.LoadFactionsDataAsync();

        // Assert
        Assert.NotNull(factionsData);
        Assert.NotEmpty(factionsData.Factions);
        Assert.NotEmpty(factionsData.Corporations);
        Assert.NotEmpty(factionsData.Guilds);
        
        // Verify structure
        var firstFaction = factionsData.Factions.First();
        Assert.NotNull(firstFaction.Name);
        Assert.NotNull(firstFaction.Leader);
        Assert.NotNull(firstFaction.Fleet);
    }

    [Fact]
    public async Task LoadAgentAssetsDataAsync_ShouldLoadAgentsCorrectly()
    {
        // Arrange & Act
        var agentData = await WorldDataLoader.LoadAgentAssetsDataAsync();

        // Assert
        Assert.NotNull(agentData);
        Assert.NotEmpty(agentData.Agents);
        
        // Verify canonical agents exist
        var agentNames = agentData.Agents.Select(a => a.Name).ToList();
        Assert.Contains("Milo Grant", agentNames);
        Assert.Contains("Tena Vale", agentNames);
        Assert.Contains("Dr. Maren Lusk", agentNames);
        Assert.Contains("Jon \"Jugg\" Irel", agentNames);
        
        // Verify agents have assets
        foreach (var agent in agentData.Agents)
        {
            Assert.NotEmpty(agent.Assets);
            Assert.NotNull(agent.Affiliation);
        }
    }

    [Fact]
    public async Task LoadShipStatsDataAsync_ShouldLoadShipTypesCorrectly()
    {
        // Arrange & Act
        var shipData = await WorldDataLoader.LoadShipStatsDataAsync();

        // Assert
        Assert.NotNull(shipData);
        Assert.NotEmpty(shipData.ShipTypes);
        
        // Verify ship categories exist
        var categories = shipData.ShipTypes.Select(s => s.Category).Distinct().ToList();
        Assert.Contains("cargo", categories);
        Assert.Contains("mining", categories);
        Assert.Contains("combat", categories);
        Assert.Contains("specialized", categories);
        
        // Verify ship stats structure
        var firstShip = shipData.ShipTypes.First();
        Assert.NotNull(firstShip.TypeId);
        Assert.NotNull(firstShip.Name);
        Assert.NotNull(firstShip.BaseStats);
        Assert.True(firstShip.BaseStats.Hull > 0);
        Assert.True(firstShip.BaseStats.CargoCapacity >= 0);
    }

    [Fact]
    public async Task LoadEmbeddedJsonAsync_WithInvalidFile_ShouldThrowFileNotFoundException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<FileNotFoundException>(
            () => WorldDataLoader.LoadEmbeddedJsonAsync<DurenSystemData>("nonexistent.json"));
    }

    [Fact]
    public async Task LoadCompleteWorldDataAsync_ShouldHaveConsistentData()
    {
        // Arrange & Act
        var worldData = await WorldDataLoader.LoadCompleteWorldDataAsync();

        // Assert - Verify data consistency between files
        
        // Check that agent ship types exist in ship stats
        var shipTypeIds = worldData.ShipStats.ShipTypes.Select(s => s.TypeId).ToHashSet();
        foreach (var agent in worldData.AgentAssets.Agents)
        {
            foreach (var asset in agent.Assets.Where(a => a.ShipTypeId != null))
            {
                Assert.Contains(asset.ShipTypeId!, shipTypeIds);
            }
        }
        
        // Check that agent affiliations exist in factions/corporations/guilds
        var allEntityNames = new HashSet<string>();
        allEntityNames.UnionWith(worldData.FactionsAndGuilds.Factions.Select(f => f.Name));
        allEntityNames.UnionWith(worldData.FactionsAndGuilds.Corporations.Select(c => c.Name));
        allEntityNames.UnionWith(worldData.FactionsAndGuilds.Guilds.Select(g => g.Name));
        
        foreach (var agent in worldData.AgentAssets.Agents)
        {
            if (!string.IsNullOrEmpty(agent.Affiliation))
            {
                Assert.Contains(agent.Affiliation, allEntityNames);
            }
        }
    }
} 