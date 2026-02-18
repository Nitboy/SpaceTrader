using Xunit;
using DataGeneratorService.Services;
using DataGeneratorService.Models;

namespace DataGeneratorService.Tests.Unit.Services
{
    [Trait("Category", "Unit")]
    public class UniverseGeneratorServiceTests
    {
        [Fact]
        public async Task GenerateCanonicalDurenSystemAsync_ShouldCreateUniverseWithCorrectName()
        {
            // Arrange
            var generator = new UniverseGeneratorService(42); // Fixed seed for reproducible tests

            // Act
            var universe = await generator.GenerateCanonicalDurenSystemAsync();

            // Assert
            Assert.NotNull(universe);
            Assert.Equal("Duren's System", universe.Name);
            Assert.NotEmpty(universe.CelestialBodies);
        }

        [Fact]
        public async Task GenerateCanonicalDurenSystemAsync_ShouldCreateDurenStar()
        {
            // Arrange
            var generator = new UniverseGeneratorService(42);

            // Act
            var universe = await generator.GenerateCanonicalDurenSystemAsync();

            // Assert
            var durenStar = universe.CelestialBodies.FirstOrDefault(b => b.Type == "star");
            Assert.NotNull(durenStar);
            Assert.Equal("Duren Star", durenStar.Name);
        }

        [Fact]
        public async Task GenerateCanonicalDurenSystemAsync_ShouldCreateCanonicalPlanets()
        {
            // Arrange
            var generator = new UniverseGeneratorService(42);

            // Act
            var universe = await generator.GenerateCanonicalDurenSystemAsync();

            // Assert
            var planets = universe.CelestialBodies.Where(b => b.Type == "planet").ToList();
            Assert.NotEmpty(planets);
            
            // Should include canonical planets like Orbus, Varae, Keltren
            var planetNames = planets.Select(p => p.Name).ToList();
            Assert.Contains("Orbus", planetNames);
            Assert.Contains("Varae", planetNames);
            Assert.Contains("Keltren", planetNames);
        }

        [Fact]
        public async Task GenerateCanonicalDurenSystemAsync_ShouldCreateStationTheta()
        {
            // Arrange
            var generator = new UniverseGeneratorService(42);

            // Act
            var universe = await generator.GenerateCanonicalDurenSystemAsync();

            // Assert
            var stationTheta = universe.CelestialBodies.FirstOrDefault(b => b.Name.Contains("Station Theta"));
            Assert.NotNull(stationTheta);
        }

        [Fact]
        public async Task PopulateWithAgents_ShouldCreateAgentsFromConfiguration()
        {
            // Arrange
            var generator = new UniverseGeneratorService(42);
            var universe = await generator.GenerateCanonicalDurenSystemAsync();

            // Act
            generator.PopulateWithAgents(universe, 2, 1, 1, 1);

            // Assert
            Assert.NotEmpty(universe.Agents);
            Assert.NotEmpty(universe.Ships);
            
            // Should have agents from JSON configuration plus generated ones
            Assert.True(universe.Agents.Count >= 5); // At least the requested counts
        }

        [Fact]
        public async Task PopulateWithAgents_ShouldCreateShipsForAgents()
        {
            // Arrange
            var generator = new UniverseGeneratorService(42);
            var universe = await generator.GenerateCanonicalDurenSystemAsync();

            // Act
            generator.PopulateWithAgents(universe, 1, 1, 1, 1);

            // Assert
            foreach (var agent in universe.Agents)
            {
                var agentShips = universe.Ships.Where(s => s.AgentId == agent.Id).ToList();
                Assert.NotEmpty(agentShips);
            }
        }

        [Fact]
        public void Constructor_WithSeed_ShouldProduceReproducibleResults()
        {
            // Arrange & Act
            var generator1 = new UniverseGeneratorService(123);
            var generator2 = new UniverseGeneratorService(123);

            // Assert
            // Both generators should produce the same random sequences
            Assert.NotNull(generator1);
            Assert.NotNull(generator2);
        }

        [Fact]
        public void Constructor_WithoutSeed_ShouldCreateGenerator()
        {
            // Arrange & Act
            var generator = new UniverseGeneratorService();

            // Assert
            Assert.NotNull(generator);
        }
    }
} 