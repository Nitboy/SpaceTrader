using UniverseService.Models;
using UniverseService.Services;

namespace UniverseService.Examples
{
    /// <summary>
    /// Example demonstrating the fuel configuration system
    /// </summary>
    public static class FuelConfigExample
    {
        /// <summary>
        /// Demonstrate fuel cost calculations using JSON configuration
        /// </summary>
        public static void RunExample()
        {
            Console.WriteLine("=== Fuel Configuration Example ===\n");

            // Create different ship types
            var ships = new List<Ship>
            {
                new() { Type = ShipType.Fighter, OwnerId = "player1" },
                new() { Type = ShipType.Freighter, OwnerId = "player1" },
                new() { Type = ShipType.Heavy, OwnerId = "player1" },
                new() { Type = ShipType.Interceptor, OwnerId = "player1" }
            };

            Console.WriteLine("Fuel Cost Comparison (from JSON config):");
            Console.WriteLine("Ship Type        | Single Axis | Dual Axis | Description");
            Console.WriteLine("-----------------|-------------|-----------|------------------");

            foreach (var ship in ships)
            {
                var fuelConfig = FuelConfigurationService.Instance.GetFuelCost(ship.Type);
                
                Console.WriteLine($"{ship.Type,-15} | {fuelConfig.SingleAxis,11} | {fuelConfig.DualAxis,9} | {fuelConfig.Description}");
            }

            Console.WriteLine("\n=== Movement Fuel Cost Examples ===\n");

            // Example movements
            foreach (var ship in ships)
            {
                ship.CurrentFuel = 100; // Start with full fuel
                
                Console.WriteLine($"\n{ship.Type} Movements:");
                
                // Single axis movement (X or Y only)
                var singleAxisCost = ship.GetFuelCost(dualAxis: false);
                Console.WriteLine($"  Single axis move: {singleAxisCost} fuel");
                
                // Dual axis movement (diagonal)
                var dualAxisCost = ship.GetFuelCost(dualAxis: true);
                Console.WriteLine($"  Dual axis move: {dualAxisCost} fuel");
                
                // Calculate how many moves possible
                var singleAxisMoves = (int)(ship.CurrentFuel / singleAxisCost);
                var dualAxisMoves = (int)(ship.CurrentFuel / dualAxisCost);
                
                Console.WriteLine($"  Max single axis moves with 100 fuel: {singleAxisMoves}");
                Console.WriteLine($"  Max dual axis moves with 100 fuel: {dualAxisMoves}");
            }

            Console.WriteLine("\n=== Journey Planning Example ===\n");

            var explorer = new Ship 
            { 
                Type = ShipType.Explorer, 
                GridPosition = new GridCoordinate(0, 0),
                CurrentFuel = 50 
            };

            var destinations = new[]
            {
                new GridCoordinate(5, 0),   // 5 units away
                new GridCoordinate(10, 10), // 20 units away
                new GridCoordinate(25, 15)  // 40 units away
            };

            Console.WriteLine("Explorer Journey Planning:");
            foreach (var destination in destinations)
            {
                var fuelRequired = explorer.EstimateFuelRequired(destination);
                var journeyTime = explorer.EstimateJourneyTime(destination);
                var distance = explorer.GridPosition.DistanceTo(destination);
                
                Console.WriteLine($"  To {destination}: Distance={distance}, Fuel={fuelRequired}, Time={journeyTime} turns");
            }
        }

        /// <summary>
        /// Show how to modify fuel costs at runtime
        /// </summary>
        public static void ShowRuntimeConfigExample()
        {
            Console.WriteLine("\n=== Runtime Configuration Update Example ===\n");

            var ship = new Ship { Type = ShipType.Fighter };
            
            Console.WriteLine("Before config reload:");
            var beforeCost = ship.GetFuelCost(false);
            Console.WriteLine($"Fighter single axis cost: {beforeCost}");

            // You could modify the fuel-costs.json file here and then reload
            Console.WriteLine("\nTo update fuel costs at runtime:");
            Console.WriteLine("1. Modify the fuel-costs.json file");
            Console.WriteLine("2. Call FuelConfigurationService.ReloadConfiguration()");
            Console.WriteLine("3. New costs will be used immediately");

            // Example of reloading (would read from updated JSON file)
            FuelConfigurationService.ReloadConfiguration();
            
            var afterCost = ship.GetFuelCost(false);
            Console.WriteLine($"Fighter single axis cost after reload: {afterCost}");
        }
    }
} 