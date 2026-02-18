using System;
using Newtonsoft.Json;

namespace AgentBehaviorService.Models
{
    public class CelestialBody
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public required string Name { get; set; }

        [JsonProperty("type")]
        public required string Type { get; set; }

        [JsonProperty("position")]
        public Vector2D Position { get; set; }

        [JsonProperty("velocity")]
        public Vector2D Velocity { get; set; }

        [JsonProperty("mass")]
        public float Mass { get; set; }

        [JsonProperty("radius")]
        public float Radius { get; set; }

        [JsonProperty("description")]
        public required string Description { get; set; }

        [JsonProperty("distance_from_star")]
        public float? DistanceFromStar { get; set; }

        [JsonProperty("image_key")]
        public required string ImageKey { get; set; }

        // Additional properties for behavior service
        [JsonProperty("resources")]
        public Dictionary<string, ResourceDeposit> Resources { get; set; }

        [JsonProperty("docking_fee")]
        public int DockingFee { get; set; }

        [JsonProperty("controlling_faction")]
        public required string ControllingFaction { get; set; }

        [JsonProperty("security_level")]
        public float SecurityLevel { get; set; }

        [JsonProperty("trade_volume")]
        public int TradeVolume { get; set; }

        [JsonProperty("market_prices")]
        public Dictionary<string, int> MarketPrices { get; set; }

        public CelestialBody()
        {
            Id = Guid.NewGuid().ToString();
            Position = new Vector2D();
            Velocity = new Vector2D();
            Resources = new Dictionary<string, ResourceDeposit>();
            MarketPrices = new Dictionary<string, int>();
            SecurityLevel = 1.0f; // Default high security
        }

        public float CalculateDistanceTo(Vector2D otherPosition)
        {
            float dx = otherPosition.X - Position.X;
            float dy = otherPosition.Y - Position.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public bool IsInDockingRange(Ship ship)
        {
            return CalculateDistanceTo(ship.Position) <= Radius + 5.0f;
        }

        public int GetResourcePrice(string resourceType)
        {
            return MarketPrices.ContainsKey(resourceType) ? MarketPrices[resourceType] : 0;
        }

        public void SetResourcePrice(string resourceType, int price)
        {
            MarketPrices[resourceType] = price;
        }

        public bool HasResource(string resourceType)
        {
            return Resources.ContainsKey(resourceType) && Resources[resourceType].CurrentAmount > 0;
        }

        public float ExtractResource(string resourceType, float amount)
        {
            if (!HasResource(resourceType))
                return 0;

            var deposit = Resources[resourceType];
            float extractedAmount = Math.Min(amount, deposit.CurrentAmount);
            
            deposit.CurrentAmount -= extractedAmount;
            
            return extractedAmount;
        }

        public void AddResource(string resourceType, float amount, float extractionDifficulty = 1.0f)
        {
            if (!Resources.ContainsKey(resourceType))
            {
                Resources[resourceType] = new ResourceDeposit
                {
                    ResourceType = resourceType,
                    MaxAmount = amount * 2, // Max is double the initial amount
                    CurrentAmount = amount,
                    ExtractionDifficulty = extractionDifficulty,
                    RegenerationRate = 0.01f // Default slow regeneration
                };
            }
            else
            {
                var deposit = Resources[resourceType];
                deposit.CurrentAmount = Math.Min(deposit.MaxAmount, deposit.CurrentAmount + amount);
            }
        }

        public void UpdateResources(float deltaTime)
        {
            foreach (var resource in Resources.Values)
            {
                if (resource.CurrentAmount < resource.MaxAmount)
                {
                    resource.CurrentAmount = Math.Min(
                        resource.MaxAmount,
                        resource.CurrentAmount + (resource.RegenerationRate * deltaTime)
                    );
                }
            }
        }

        public Dictionary<string, int> GenerateMarketPrices()
        {
            var prices = new Dictionary<string, int>();
            
            // Base prices for common resources
            prices["water"] = 25;
            prices["food"] = 30;
            prices["minerals"] = 40;
            prices["metals"] = 60;
            prices["fuel"] = 35;
            prices["luxury_goods"] = 100;
            prices["technology"] = 150;
            prices["medical_supplies"] = 80;
            
            // Adjust based on celestial body type
            switch (Type.ToLower())
            {
                case "planet":
                    // Planets have cheaper basic resources
                    prices["water"] = (int)(prices["water"] * 0.8);
                    prices["food"] = (int)(prices["food"] * 0.7);
                    prices["minerals"] = (int)(prices["minerals"] * 0.9);
                    break;
                    
                case "asteroid":
                    // Asteroids have cheaper minerals and metals
                    prices["minerals"] = (int)(prices["minerals"] * 0.6);
                    prices["metals"] = (int)(prices["metals"] * 0.7);
                    // But more expensive basics
                    prices["water"] = (int)(prices["water"] * 1.5);
                    prices["food"] = (int)(prices["food"] * 1.8);
                    break;
                    
                case "space station":
                    // Space stations have more expensive minerals but cheaper tech
                    prices["minerals"] = (int)(prices["minerals"] * 1.2);
                    prices["technology"] = (int)(prices["technology"] * 0.9);
                    prices["fuel"] = (int)(prices["fuel"] * 0.8);
                    break;
            }
            
            return prices;
        }
    }

    public class ResourceDeposit
    {
        [JsonProperty("resource_type")]
        public required string ResourceType { get; set; }

        [JsonProperty("max_amount")]
        public float MaxAmount { get; set; }

        [JsonProperty("current_amount")]
        public float CurrentAmount { get; set; }

        [JsonProperty("extraction_difficulty")]
        public float ExtractionDifficulty { get; set; }

        [JsonProperty("regeneration_rate")]
        public float RegenerationRate { get; set; }
    }
} 