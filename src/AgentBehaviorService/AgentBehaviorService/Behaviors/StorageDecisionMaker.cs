using System;
using System.Collections.Generic;
using System.Linq;
using AgentBehaviorService.Models;

namespace AgentBehaviorService.Behaviors
{
    /// <summary>
    /// Helps agents make decisions about storage options
    /// </summary>
    public class StorageDecisionMaker
    {
        /// <summary>
        /// The storage facility manager
        /// </summary>
        private readonly StorageFacilityManager _storageFacilityManager;
        
        /// <summary>
        /// The convoy manager
        /// </summary>
        private readonly ConvoyManager _convoyManager;
        
        /// <summary>
        /// Creates a new storage decision maker
        /// </summary>
        /// <param name="storageFacilityManager">The storage facility manager</param>
        /// <param name="convoyManager">The convoy manager</param>
        public StorageDecisionMaker(
            StorageFacilityManager storageFacilityManager, 
            ConvoyManager convoyManager)
        {
            _storageFacilityManager = storageFacilityManager;
            _convoyManager = convoyManager;
        }
        
        /// <summary>
        /// Storage opportunity type
        /// </summary>
        public enum OpportunityType
        {
            /// <summary>
            /// Store for a pre-convoy price increase
            /// </summary>
            PreConvoy,
            
            /// <summary>
            /// Store for direct sale to convoy
            /// </summary>
            ConvoySale,
            
            /// <summary>
            /// Store due to post-convoy price drop
            /// </summary>
            PostConvoy,
            
            /// <summary>
            /// Store for market price fluctuations unrelated to convoys
            /// </summary>
            MarketFluctuation
        }
        
        /// <summary>
        /// Storage opportunity recommendation
        /// </summary>
        public class StorageOpportunity
        {
            /// <summary>
            /// The resource to store
            /// </summary>
            public string ResourceId { get; set; }
            
            /// <summary>
            /// The recommended amount to store
            /// </summary>
            public int RecommendedAmount { get; set; }
            
            /// <summary>
            /// The optimal storage facility
            /// </summary>
            public string RecommendedFacilityId { get; set; }
            
            /// <summary>
            /// The recommended storage duration in days
            /// </summary>
            public int RecommendedDuration { get; set; }
            
            /// <summary>
            /// The current market price of the resource
            /// </summary>
            public decimal CurrentPrice { get; set; }
            
            /// <summary>
            /// The expected price at the time of sale
            /// </summary>
            public decimal ExpectedSalePrice { get; set; }
            
            /// <summary>
            /// The expected profit per unit
            /// </summary>
            public decimal ExpectedProfitPerUnit { get; set; }
            
            /// <summary>
            /// The total expected profit
            /// </summary>
            public decimal TotalExpectedProfit { get; set; }
            
            /// <summary>
            /// The opportunity type
            /// </summary>
            public OpportunityType Type { get; set; }
            
            /// <summary>
            /// The recommended contract type
            /// </summary>
            public string RecommendedContractType { get; set; }
            
            /// <summary>
            /// The estimated storage cost
            /// </summary>
            public decimal EstimatedStorageCost { get; set; }
            
            /// <summary>
            /// The risk level of the opportunity (0.0-1.0)
            /// </summary>
            public decimal RiskLevel { get; set; }

            public StorageOpportunity()
            {
                ResourceId = string.Empty;
                RecommendedFacilityId = string.Empty;
                RecommendedContractType = string.Empty;
            }
        }
        
        /// <summary>
        /// Finds pre-convoy storage opportunities
        /// </summary>
        /// <param name="systemResources">Information about resources in the system</param>
        /// <param name="currentDate">The current date</param>
        /// <param name="agentCapital">The available capital of the agent</param>
        /// <param name="maxOpportunities">The maximum number of opportunities to return</param>
        /// <returns>A list of storage opportunities</returns>
        public List<StorageOpportunity> FindPreConvoyOpportunities(
            Dictionary<string, ResourceInfo> systemResources,
            DateTime currentDate,
            decimal agentCapital,
            int maxOpportunities = 3)
        {
            var opportunities = new List<StorageOpportunity>();
            
            // Check if there is a scheduled convoy
            var nextConvoy = _convoyManager.NextConvoy;
            if (nextConvoy == null)
            {
                return opportunities;
            }
            
            // Calculate days until convoy arrival
            double daysUntilArrival = (nextConvoy.ArrivalDate - currentDate).TotalDays;
            
            // Only consider opportunities if convoy is scheduled to arrive within 30 days
            if (daysUntilArrival < 0 || daysUntilArrival > 30)
            {
                return opportunities;
            }
            
            // Check each resource that the convoy will purchase
            foreach (var quota in nextConvoy.PurchaseQuotas)
            {
                // Skip if resource info isn't available
                if (!systemResources.TryGetValue(quota.ResourceId, out var resourceInfo))
                {
                    continue;
                }
                
                // Calculate potential profit
                decimal currentPrice = resourceInfo.CurrentMarketPrice;
                decimal convoyPrice = quota.MaximumPrice; // Use maximum price for conservative estimate
                decimal potentialProfitPerUnit = convoyPrice - currentPrice;
                
                // Skip if not profitable
                if (potentialProfitPerUnit <= 0)
                {
                    continue;
                }
                
                // Find optimal storage facility
                var facility = _storageFacilityManager.FindOptimalStorageFacility(
                    quota.ResourceId, 
                    quota.TargetAmount,
                    StorageOptimizationPriority.Cost);
                
                if (facility == null)
                {
                    continue;
                }
                
                // Calculate storage costs
                int durationDays = (int)Math.Ceiling(daysUntilArrival) + 5; // Add 5 days for convoy stay
                decimal storageRate = 0;
                if (facility.RatesByType.TryGetValue("Standard", out var rate))
                {
                    storageRate = rate.BaseRate;
                }
                
                decimal storageCost = storageRate * quota.TargetAmount * durationDays;
                
                // Calculate net profit
                decimal netProfitPerUnit = potentialProfitPerUnit - (storageCost / quota.TargetAmount);
                
                // Skip if not profitable after storage costs
                if (netProfitPerUnit <= 0)
                {
                    continue;
                }
                
                // Calculate affordable amount based on agent capital
                int affordableAmount = (int)(agentCapital / currentPrice);
                int recommendedAmount = Math.Min(affordableAmount, quota.TargetAmount);
                
                // Skip if amount is too small to be worthwhile
                if (recommendedAmount < 100)
                {
                    continue;
                }
                
                // Calculate risk level based on proximity to convoy
                decimal riskLevel = 0.2m + (0.8m * (1.0m - (decimal)(daysUntilArrival / 30)));
                
                opportunities.Add(new StorageOpportunity
                {
                    ResourceId = quota.ResourceId,
                    RecommendedAmount = recommendedAmount,
                    RecommendedFacilityId = facility.Id,
                    RecommendedDuration = durationDays,
                    CurrentPrice = currentPrice,
                    ExpectedSalePrice = convoyPrice,
                    ExpectedProfitPerUnit = netProfitPerUnit,
                    TotalExpectedProfit = netProfitPerUnit * recommendedAmount,
                    Type = OpportunityType.PreConvoy,
                    RecommendedContractType = "Standard",
                    EstimatedStorageCost = storageCost,
                    RiskLevel = riskLevel
                });
            }
            
            // Return top opportunities based on total expected profit
            return opportunities
                .OrderByDescending(o => o.TotalExpectedProfit)
                .Take(maxOpportunities)
                .ToList();
        }
        
        /// <summary>
        /// Finds post-convoy storage opportunities
        /// </summary>
        /// <param name="systemResources">Information about resources in the system</param>
        /// <param name="currentDate">The current date</param>
        /// <param name="agentCapital">The available capital of the agent</param>
        /// <param name="maxOpportunities">The maximum number of opportunities to return</param>
        /// <returns>A list of storage opportunities</returns>
        public List<StorageOpportunity> FindPostConvoyOpportunities(
            Dictionary<string, ResourceInfo> systemResources,
            DateTime currentDate,
            decimal agentCapital,
            int maxOpportunities = 3)
        {
            var opportunities = new List<StorageOpportunity>();
            
            // Check if there is a current convoy in the system
            var currentConvoy = _convoyManager.CurrentConvoy;
            if (currentConvoy == null || currentConvoy.Status != ConvoyStatus.InSystem)
            {
                return opportunities;
            }
            
            // Calculate days until convoy departure
            double daysUntilDeparture = (currentConvoy.DepartureDate - currentDate).TotalDays;
            
            // Only consider opportunities if convoy is about to depart
            if (daysUntilDeparture < 0 || daysUntilDeparture > 2)
            {
                return opportunities;
            }
            
            // Check each imported good from the convoy
            foreach (var good in currentConvoy.ImportedGoods)
            {
                // Skip if the good is sold out
                if (good.GetAvailabilityPercentage() <= 0)
                {
                    continue;
                }
                
                // Skip if resource info isn't available
                if (!systemResources.TryGetValue(good.GoodId, out var resourceInfo))
                {
                    continue;
                }
                
                // Calculate potential profit
                decimal convoyPrice = currentConvoy.GetImportedGoodPrice(good.GoodId);
                decimal expectedFuturePrice = resourceInfo.CurrentMarketPrice * 1.2m; // Assume 20% increase after convoy
                decimal potentialProfitPerUnit = expectedFuturePrice - convoyPrice;
                
                // Skip if not profitable
                if (potentialProfitPerUnit <= 0)
                {
                    continue;
                }
                
                // Get amount available from convoy
                int availableAmount = currentConvoy.GetImportedGoodAvailability(good.GoodId);
                
                // Find optimal storage facility
                var facility = _storageFacilityManager.FindOptimalStorageFacility(
                    good.GoodId, 
                    availableAmount,
                    StorageOptimizationPriority.Cost);
                
                if (facility == null)
                {
                    continue;
                }
                
                // Calculate storage costs
                int durationDays = 14; // Store for 14 days after convoy leaves
                decimal storageRate = 0;
                if (facility.RatesByType.TryGetValue("Standard", out var rate))
                {
                    storageRate = rate.BaseRate;
                }
                
                decimal storageCost = storageRate * availableAmount * durationDays;
                
                // Calculate net profit
                decimal netProfitPerUnit = potentialProfitPerUnit - (storageCost / availableAmount);
                
                // Skip if not profitable after storage costs
                if (netProfitPerUnit <= 0)
                {
                    continue;
                }
                
                // Calculate affordable amount based on agent capital
                int affordableAmount = (int)(agentCapital / convoyPrice);
                int recommendedAmount = Math.Min(affordableAmount, availableAmount);
                
                // Skip if amount is too small to be worthwhile
                if (recommendedAmount < 100)
                {
                    continue;
                }
                
                opportunities.Add(new StorageOpportunity
                {
                    ResourceId = good.GoodId,
                    RecommendedAmount = recommendedAmount,
                    RecommendedFacilityId = facility.Id,
                    RecommendedDuration = durationDays,
                    CurrentPrice = convoyPrice,
                    ExpectedSalePrice = expectedFuturePrice,
                    ExpectedProfitPerUnit = netProfitPerUnit,
                    TotalExpectedProfit = netProfitPerUnit * recommendedAmount,
                    Type = OpportunityType.PostConvoy,
                    RecommendedContractType = "Standard",
                    EstimatedStorageCost = storageCost,
                    RiskLevel = 0.4m // Medium risk
                });
            }
            
            // Return top opportunities based on total expected profit
            return opportunities
                .OrderByDescending(o => o.TotalExpectedProfit)
                .Take(maxOpportunities)
                .ToList();
        }
        
        /// <summary>
        /// Finds general market fluctuation storage opportunities
        /// </summary>
        /// <param name="systemResources">Information about resources in the system</param>
        /// <param name="agentCapital">The available capital of the agent</param>
        /// <param name="maxOpportunities">The maximum number of opportunities to return</param>
        /// <returns>A list of storage opportunities</returns>
        public List<StorageOpportunity> FindMarketFluctuationOpportunities(
            Dictionary<string, ResourceInfo> systemResources,
            decimal agentCapital,
            int maxOpportunities = 3)
        {
            var opportunities = new List<StorageOpportunity>();
            
            // Check each resource for price trends
            foreach (var resource in systemResources.Values)
            {
                // Skip resources with stable or decreasing prices
                if (resource.PriceTrend <= 1.0m)
                {
                    continue;
                }
                
                // Calculate expected future price
                decimal currentPrice = resource.CurrentMarketPrice;
                decimal priceTrend = resource.PriceTrend;
                decimal expectedFuturePrice = currentPrice * (1.0m + (priceTrend - 1.0m) * 3); // Project trend forward
                decimal potentialProfitPerUnit = expectedFuturePrice - currentPrice;
                
                // Skip if potential profit is too small
                if (potentialProfitPerUnit < currentPrice * 0.1m)
                {
                    continue;
                }
                
                // Find optimal storage facility
                int recommendedAmount = (int)(agentCapital * 0.25m / currentPrice); // Use 25% of capital
                
                var facility = _storageFacilityManager.FindOptimalStorageFacility(
                    resource.Id, 
                    recommendedAmount,
                    StorageOptimizationPriority.Balanced);
                
                if (facility == null)
                {
                    continue;
                }
                
                // Calculate storage costs
                int durationDays = 30; // Store for 30 days
                decimal storageRate = 0;
                if (facility.RatesByType.TryGetValue("Standard", out var rate))
                {
                    storageRate = rate.BaseRate;
                }
                
                decimal storageCost = storageRate * recommendedAmount * durationDays;
                
                // Calculate net profit
                decimal netProfitPerUnit = potentialProfitPerUnit - (storageCost / recommendedAmount);
                
                // Skip if not profitable after storage costs
                if (netProfitPerUnit <= 0)
                {
                    continue;
                }
                
                // Skip if amount is too small to be worthwhile
                if (recommendedAmount < 100)
                {
                    continue;
                }
                
                opportunities.Add(new StorageOpportunity
                {
                    ResourceId = resource.Id,
                    RecommendedAmount = recommendedAmount,
                    RecommendedFacilityId = facility.Id,
                    RecommendedDuration = durationDays,
                    CurrentPrice = currentPrice,
                    ExpectedSalePrice = expectedFuturePrice,
                    ExpectedProfitPerUnit = netProfitPerUnit,
                    TotalExpectedProfit = netProfitPerUnit * recommendedAmount,
                    Type = OpportunityType.MarketFluctuation,
                    RecommendedContractType = "Standard",
                    EstimatedStorageCost = storageCost,
                    RiskLevel = 0.7m // Higher risk due to market uncertainty
                });
            }
            
            // Return top opportunities based on total expected profit
            return opportunities
                .OrderByDescending(o => o.TotalExpectedProfit)
                .Take(maxOpportunities)
                .ToList();
        }
        
        /// <summary>
        /// Finds the best storage opportunities across all types
        /// </summary>
        /// <param name="systemResources">Information about resources in the system</param>
        /// <param name="currentDate">The current date</param>
        /// <param name="agentCapital">The available capital of the agent</param>
        /// <param name="riskTolerance">The risk tolerance of the agent (0.0-1.0)</param>
        /// <param name="maxOpportunities">The maximum number of opportunities to return</param>
        /// <returns>A list of storage opportunities</returns>
        public List<StorageOpportunity> FindBestStorageOpportunities(
            Dictionary<string, ResourceInfo> systemResources,
            DateTime currentDate,
            decimal agentCapital,
            decimal riskTolerance,
            int maxOpportunities = 5)
        {
            var allOpportunities = new List<StorageOpportunity>();
            
            // Collect opportunities from all sources
            allOpportunities.AddRange(FindPreConvoyOpportunities(systemResources, currentDate, agentCapital));
            allOpportunities.AddRange(FindPostConvoyOpportunities(systemResources, currentDate, agentCapital));
            allOpportunities.AddRange(FindMarketFluctuationOpportunities(systemResources, agentCapital));
            
            // Filter by risk tolerance
            allOpportunities = allOpportunities
                .Where(o => o.RiskLevel <= riskTolerance)
                .ToList();
            
            // Calculate a combined score based on profit and risk
            foreach (var opportunity in allOpportunities)
            {
                // Normalize profit to 0.0-1.0 scale
                decimal maxProfit = allOpportunities.Max(o => o.TotalExpectedProfit);
                decimal normalizedProfit = maxProfit > 0 ? opportunity.TotalExpectedProfit / maxProfit : 0;
                
                // Risk-adjusted score: profit * (1 - risk)
                opportunity.TotalExpectedProfit = normalizedProfit * (1.0m - opportunity.RiskLevel);
            }
            
            // Return top opportunities based on risk-adjusted profit
            return allOpportunities
                .OrderByDescending(o => o.TotalExpectedProfit)
                .Take(maxOpportunities)
                .ToList();
        }
    }
} 