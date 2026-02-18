using System;
using Xunit;
using EconomySimulationService.Models;
using EconomySimulationService.Models.Storage;
using EconomySimulationService.Models.Convoy;

namespace EconomySimulationService.Tests.Unit
{
    [Trait("Category", "Unit")]
    public class BasicModelTests
    {
        [Fact]
        public void Resource_ShouldCreateWithBasicProperties()
        {
            // Arrange & Act
            var resource = new Resource
            {
                Id = "test_resource",
                Name = "Test Resource",
                Description = "A test resource for unit testing",
                BasePrice = 100,
                Category = ResourceCategory.RawMaterial
            };
            
            // Assert
            Assert.Equal("test_resource", resource.Id);
            Assert.Equal("Test Resource", resource.Name);
            Assert.Equal(100, resource.BasePrice);
            Assert.Equal(ResourceCategory.RawMaterial, resource.Category);
        }
        
        [Fact]
        public void Market_ShouldCreateWithBasicProperties()
        {
            // Arrange & Act
            var market = new Market
            {
                Id = "test_market",
                Name = "Test Market",
                CelestialBodyId = "test_station",
                Specialization = "General Trade",
                ControllingFaction = "test_faction"
            };
            
            // Assert
            Assert.Equal("test_market", market.Id);
            Assert.Equal("Test Market", market.Name);
            Assert.Equal("test_station", market.CelestialBodyId);
            Assert.Equal("General Trade", market.Specialization);
            Assert.Equal("test_faction", market.ControllingFaction);
        }
        
        [Fact]
        public void StorageFacility_ShouldCreateWithBasicProperties()
        {
            // Arrange & Act
            var facility = new StorageFacility
            {
                Id = "test_facility",
                Name = "Test Storage Facility",
                Location = "Test Station Alpha",
                OwningEntity = "Test Corporation",
                SecurityLevel = "Standard",
                TotalCapacity = 1000,
                AvailableCapacity = 1000
            };
            
            // Assert
            Assert.Equal("test_facility", facility.Id);
            Assert.Equal("Test Storage Facility", facility.Name);
            Assert.Equal(1000, facility.TotalCapacity);
            Assert.Equal(1000, facility.AvailableCapacity);
        }
        
        [Fact]
        public void ConvoySchedule_ShouldCreateWithBasicProperties()
        {
            // Arrange & Act
            var convoy = new ConvoySchedule
            {
                Id = "test_convoy",
                ArrivalDate = DateTime.Now.AddDays(5),
                DepartureDate = DateTime.Now.AddDays(10),
                Status = ConvoyStatus.Scheduled
            };
            
            // Assert
            Assert.Equal("test_convoy", convoy.Id);
            Assert.Equal(ConvoyStatus.Scheduled, convoy.Status);
            Assert.True(convoy.DepartureDate > convoy.ArrivalDate);
        }
        
        [Fact]
        public void StorageContract_ShouldCreateWithBasicProperties()
        {
            // Arrange & Act
            var contract = new StorageContract
            {
                Id = "test_contract",
                ClientId = "test_client",
                FacilityId = "test_facility",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                SpaceType = "Standard",
                UnitsReserved = 1000,
                DailyRate = 100.0m
            };
            
            // Assert
            Assert.Equal("test_contract", contract.Id);
            Assert.Equal("test_client", contract.ClientId);
            Assert.Equal("test_facility", contract.FacilityId);
            Assert.Equal(1000, contract.UnitsReserved);
            Assert.Equal(100.0m, contract.DailyRate);
            Assert.True(contract.EndDate > contract.StartDate);
        }
    }
} 