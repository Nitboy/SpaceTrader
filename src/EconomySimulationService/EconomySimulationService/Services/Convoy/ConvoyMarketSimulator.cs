using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using EconomySimulationService.Models.Convoy;

namespace EconomySimulationService.Services.Convoy
{
    public class ConvoyMarketSimulator
    {
        private readonly ILogger<ConvoyMarketSimulator> _logger;
        private readonly ConvoyManager _convoyManager;
        
        // Constants for price adjustments
        private const decimal QUOTA_FILLED_MIN_PRICE_FACTOR = 0.70m; // 70% of base price when quota nearly filled
        private const decimal EARLY_PURCHASE_BONUS = 0.05m; // 5% bonus for early sales
        private const decimal FORWARD_CONTRACT_DISCOUNT = 0.10m; // 10% discount for forward contracts
        private const decimal MINIMUM_PROFIT_MARGIN = 0.15m; // 15% minimum profit margin for forward contracts
        
        public ConvoyMarketSimulator(ILogger<ConvoyMarketSimulator> logger, ConvoyManager convoyManager)
        {
            _logger = logger;
            _convoyManager = convoyManager;
        }
        
        public decimal CalculatePurchasePrice(ResourceQuota quota, int currentPurchased, int amount = 1)
        {
            if (quota == null)
            {
                throw new ArgumentNullException(nameof(quota));
            }
            
            if (quota.TargetAmount == 0)
            {
                return 0m;
            }
            
            // Calculate the completion percentage after this potential purchase
            decimal completionPercentage = (decimal)(currentPurchased) / quota.TargetAmount;
            
            // Price decreases as quota fills up
            decimal priceFactor = 1.0m - (completionPercentage * (1.0m - QUOTA_FILLED_MIN_PRICE_FACTOR));
            
            // Ensure price stays within the min/max range
            decimal adjustedPrice = quota.BasePrice * priceFactor;
            adjustedPrice = Math.Max(quota.MinimumPrice, Math.Min(quota.MaximumPrice, adjustedPrice));
            
            _logger.LogDebug($"Calculated purchase price for {quota.ResourceId} at {completionPercentage:P} completion: {adjustedPrice}");
            return adjustedPrice;
        }
        
        public decimal CalculateTotalPurchasePrice(ResourceQuota quota, int amount)
        {
            if (quota == null)
            {
                throw new ArgumentNullException(nameof(quota));
            }
            
            if (amount <= 0)
            {
                return 0m;
            }
            
            decimal totalPrice = 0m;
            int currentPurchased = quota.CurrentPurchased;
            
            // Calculate price for each unit individually as each purchase affects the completion percentage
            // This gives a sliding scale effect
            for (int i = 0; i < amount; i++)
            {
                decimal price = CalculatePurchasePrice(quota, currentPurchased);
                totalPrice += price;
                currentPurchased++;
            }
            
            return totalPrice;
        }
        
        public ForwardContract? GenerateForwardContract(string resourceId, int amount, decimal priceFactor, DateTime deliveryDeadline)
        {
            // Find the most recent quote for this resource
            var currentConvoy = _convoyManager.GetCurrentConvoy();
            var upcomingConvoys = _convoyManager.GetUpcomingConvoys();
            
            ResourceQuota? quota = null;
            
            if (currentConvoy != null)
            {
                quota = currentConvoy.PurchaseQuotas.FirstOrDefault(q => q.ResourceId == resourceId);
            }
            
            if (quota == null && upcomingConvoys.Count > 0)
            {
                quota = upcomingConvoys[0].PurchaseQuotas.FirstOrDefault(q => q.ResourceId == resourceId);
            }
            
            if (quota == null)
            {
                _logger.LogWarning($"Cannot generate forward contract: No price data for resource {resourceId}");
                return null;
            }
            
            // Calculate contract price with discount
            decimal basePrice = quota.BasePrice;
            decimal contractPrice = basePrice * priceFactor * (1.0m - FORWARD_CONTRACT_DISCOUNT);
            
            // Ensure contract price doesn't go below minimum profitable price
            decimal minimumPrice = basePrice * (1.0m - MINIMUM_PROFIT_MARGIN);
            contractPrice = Math.Max(contractPrice, minimumPrice);
            
            // Create the contract
            var contract = new ForwardContract
            {
                Id = Guid.NewGuid().ToString(),
                ResourceId = resourceId,
                Amount = amount,
                PricePerUnit = contractPrice,
                CreationDate = DateTime.Now,
                DeliveryDeadline = deliveryDeadline,
                IsCompleted = false
            };
            
            _logger.LogInformation($"Generated forward contract for {amount} units of {resourceId} at {contractPrice} per unit");
            return contract;
        }
        
        public decimal CalculateImportGoodPrice(ImportedGood good, decimal demandFactor = 1.0m)
        {
            if (good == null)
            {
                throw new ArgumentNullException(nameof(good));
            }
            
            // Calculate the sold percentage
            decimal soldPercentage = 0;
            int totalAmount = good.AvailableAmount + good.SoldAmount;
            
            if (totalAmount > 0)
            {
                soldPercentage = (decimal)good.SoldAmount / totalAmount;
            }
            
            // Price increases as supply decreases (scarcity factor)
            decimal scarcityFactor = 1.0m + (soldPercentage * 0.3m); // Up to 30% increase as stock sells out
            
            // Apply the demand factor provided
            decimal price = good.BasePrice * scarcityFactor * demandFactor;
            
            _logger.LogDebug($"Calculated price for {good.GoodId}: {price} (sold: {soldPercentage:P})");
            return price;
        }
        
        public void SimulateMarketDay()
        {
            // Get current convoy if any
            var currentConvoy = _convoyManager.GetCurrentConvoy();
            if (currentConvoy == null)
            {
                // No active convoy, nothing to simulate
                return;
            }
            
            // Simulate trading activity
            SimulateResourcePurchases(currentConvoy);
            SimulateImportedGoodSales(currentConvoy);
            
            _logger.LogInformation($"Simulated market day for convoy {currentConvoy.Id}");
        }
        
        private void SimulateResourcePurchases(ConvoySchedule convoy)
        {
            // Simulate purchases based on quota completion
            foreach (var quota in convoy.PurchaseQuotas)
            {
                // Calculate remaining quota and days
                int remainingQuota = quota.TargetAmount - quota.CurrentPurchased;
                if (remainingQuota <= 0) continue;
                
                int daysRemaining = (int)Math.Max(1, (convoy.DepartureDate - DateTime.Now).TotalDays);
                
                // Target daily purchases to fulfill quota by departure
                int targetDailyPurchase = remainingQuota / daysRemaining;
                
                // Randomize a bit for realism
                Random random = new Random(quota.ResourceId.GetHashCode() + DateTime.Now.Day);
                double randomFactor = 0.8 + (random.NextDouble() * 0.4); // 80% to 120%
                int todayPurchase = (int)(targetDailyPurchase * randomFactor);
                
                // Ensure we don't exceed the remaining quota
                todayPurchase = Math.Min(todayPurchase, remainingQuota);
                
                if (todayPurchase > 0 && convoy.CanPurchaseResource(quota.ResourceId, todayPurchase))
                {
                    try
                    {
                        convoy.PurchaseResource(quota.ResourceId, todayPurchase);
                        _logger.LogInformation($"Simulated purchase of {todayPurchase} units of {quota.ResourceId}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error simulating purchase of {quota.ResourceId}");
                    }
                }
            }
        }
        
        private void SimulateImportedGoodSales(ConvoySchedule convoy)
        {
            // Simulate sales of imported goods
            foreach (var good in convoy.ImportedGoods)
            {
                if (good.AvailableAmount <= 0) continue;
                
                // Calculate days in system and expected daily sales
                int daysInSystem = convoy.GetDaysInSystem();
                int expectedDailySales = (good.AvailableAmount + good.SoldAmount) / daysInSystem;
                
                // Randomize sales for realism
                Random random = new Random(good.GoodId.GetHashCode() + DateTime.Now.Day);
                double randomFactor = 0.7 + (random.NextDouble() * 0.6); // 70% to 130%
                int todaySales = (int)(expectedDailySales * randomFactor);
                
                // Ensure we don't exceed available amount
                todaySales = Math.Min(todaySales, good.AvailableAmount);
                
                if (todaySales > 0)
                {
                    try
                    {
                        convoy.SellImportedGood(good.GoodId, todaySales);
                        _logger.LogInformation($"Simulated sale of {todaySales} units of {good.GoodId}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error simulating sale of {good.GoodId}");
                    }
                }
            }
        }
    }
    
    public class ForwardContract
    {
        public required string Id { get; set; }
        public required string ResourceId { get; set; }
        public int Amount { get; set; }
        public decimal PricePerUnit { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime DeliveryDeadline { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletionDate { get; set; }
        
        public decimal GetTotalValue()
        {
            return Amount * PricePerUnit;
        }
        
        public bool IsExpired()
        {
            return !IsCompleted && DateTime.Now > DeliveryDeadline;
        }
    }
} 