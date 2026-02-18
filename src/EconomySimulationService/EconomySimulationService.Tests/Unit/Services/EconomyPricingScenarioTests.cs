using System;
using EconomySimulationService.Models;
using EconomySimulationService.Services.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EconomySimulationService.Tests.Unit.Services
{
    [Trait("Category", "Unit")]
    public class EconomyPricingScenarioTests
    {
        [Fact]
        public void StoragePricing_ShouldIncreaseAsConvoyArrivalApproaches()
        {
            // Arrange
            var simulator = new StorageMarketSimulator(NullLogger<StorageMarketSimulator>.Instance)
            {
                ConvoyArrivalDate = new DateTime(2026, 3, 20)
            };

            decimal baseCost = 100m;
            decimal farFromConvoy = simulator.AdjustStorageCost(
                baseCost,
                "theta_standard",
                "Station Theta",
                "standard",
                new DateTime(2026, 3, 6));

            decimal oneDayBeforeConvoy = simulator.AdjustStorageCost(
                baseCost,
                "theta_standard",
                "Station Theta",
                "standard",
                new DateTime(2026, 3, 19));

            // Surge formula in implementation: 1 + 0.4 * (1 - daysUntilConvoy / 7)
            decimal expectedRatio = 1.0m + (0.4m * (1.0m - (1m / 7m)));
            decimal actualRatio = oneDayBeforeConvoy / farFromConvoy;

            // Assert
            Assert.InRange(actualRatio, expectedRatio - 0.0001m, expectedRatio + 0.0001m);
        }

        [Fact]
        public void StoragePricing_OnConvoyArrivalDay_ShouldApplyMaxPreConvoySurge()
        {
            // Arrange
            var simulator = new StorageMarketSimulator(NullLogger<StorageMarketSimulator>.Instance)
            {
                ConvoyArrivalDate = new DateTime(2026, 3, 20)
            };

            decimal baseCost = 100m;
            decimal outsideSurgeWindow = simulator.AdjustStorageCost(
                baseCost,
                "theta_standard",
                "Station Theta",
                "standard",
                new DateTime(2026, 3, 6));

            decimal convoyArrivalDay = simulator.AdjustStorageCost(
                baseCost,
                "theta_standard",
                "Station Theta",
                "standard",
                new DateTime(2026, 3, 20));

            decimal expectedRatio = 1.4m;
            decimal actualRatio = convoyArrivalDay / outsideSurgeWindow;

            // Assert
            Assert.InRange(actualRatio, expectedRatio - 0.0001m, expectedRatio + 0.0001m);
        }

        [Fact]
        public void FuelPricing_WhenProductionIsZero_ShouldReturnExtremeShortagePrice()
        {
            // Arrange
            var fuelSystem = new FuelSystem
            {
                BaseFuelPrice = 30,
                TotalProduction = 0,
                TotalConsumption = 100,
                GlobalReserve = 500
            };

            // Act
            int price = fuelSystem.CalculateGlobalFuelPrice();

            // Assert
            Assert.Equal(90, price);
        }

        [Fact]
        public void FuelSystem_Update_WhenDemandExceedsReserve_ShouldDepleteReserveWithoutGoingNegative()
        {
            // Arrange
            var fuelSystem = new FuelSystem
            {
                TotalProduction = 0,
                TotalConsumption = 100,
                GlobalReserve = 50
            };

            // Act
            fuelSystem.Update(1.0f);

            // Assert
            Assert.Equal(0, fuelSystem.GlobalReserve);
            Assert.Equal(50, fuelSystem.TotalConsumption);
        }
    }
}
