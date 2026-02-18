using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EconomySimulationService.Models;
using Microsoft.Extensions.Logging;

namespace EconomySimulationService.Services
{
    public class MarketManager
    {
        private readonly ILogger<MarketManager> _logger;
        private readonly Dictionary<string, Market> _markets = new Dictionary<string, Market>();

        public MarketManager(ILogger<MarketManager> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Add a market to the manager.
        /// </summary>
        /// <param name="market">The market to add</param>
        /// <returns>True if added successfully</returns>
        public bool AddMarket(Market market)
        {
            if (market == null)
                throw new ArgumentNullException(nameof(market));

            if (string.IsNullOrEmpty(market.Id))
                throw new ArgumentException("Market ID cannot be null or empty");

            if (_markets.ContainsKey(market.Id))
            {
                _logger.LogWarning($"Market with ID {market.Id} already exists");
                return false;
            }

            _markets[market.Id] = market;
            _logger.LogInformation($"Added market: {market.Name} (ID: {market.Id})");
            return true;
        }

        /// <summary>
        /// Get a market by its ID.
        /// </summary>
        /// <param name="marketId">Market ID</param>
        /// <returns>The market, or null if not found</returns>
        public Market? GetMarket(string marketId)
        {
            if (string.IsNullOrEmpty(marketId))
                return null;

            return _markets.TryGetValue(marketId, out var market) ? market : null;
        }

        /// <summary>
        /// Get a market by its celestial body ID.
        /// </summary>
        /// <param name="celestialBodyId">Celestial body ID</param>
        /// <returns>The market, or null if not found</returns>
        public Market? GetMarketByCelestialBodyId(string celestialBodyId)
        {
            if (string.IsNullOrEmpty(celestialBodyId))
                return null;

            return _markets.Values
                .FirstOrDefault(m => m.CelestialBodyId == celestialBodyId);
        }

        /// <summary>
        /// Update a market.
        /// </summary>
        /// <param name="market">The updated market</param>
        /// <returns>True if updated successfully</returns>
        public bool UpdateMarket(Market market)
        {
            if (market == null)
                throw new ArgumentNullException(nameof(market));

            if (string.IsNullOrEmpty(market.Id))
                throw new ArgumentException("Market ID cannot be null or empty");

            if (!_markets.ContainsKey(market.Id))
            {
                _logger.LogWarning($"Market with ID {market.Id} does not exist");
                return false;
            }

            _markets[market.Id] = market;
            _logger.LogInformation($"Updated market: {market.Name} (ID: {market.Id})");
            return true;
        }

        /// <summary>
        /// Remove a market.
        /// </summary>
        /// <param name="marketId">Market ID</param>
        /// <returns>True if removed successfully</returns>
        public bool RemoveMarket(string marketId)
        {
            if (string.IsNullOrEmpty(marketId))
                return false;

            if (!_markets.ContainsKey(marketId))
            {
                _logger.LogWarning($"Market with ID {marketId} does not exist");
                return false;
            }

            _markets.Remove(marketId);
            _logger.LogInformation($"Removed market with ID: {marketId}");
            return true;
        }

        /// <summary>
        /// Get all markets.
        /// </summary>
        /// <returns>List of all markets</returns>
        public List<Market> GetAllMarkets()
        {
            return _markets.Values.ToList();
        }

        /// <summary>
        /// Get markets by type.
        /// </summary>
        /// <param name="marketType">Market type</param>
        /// <returns>List of markets of the specified type</returns>
        public List<Market> GetMarketsByType(MarketType marketType)
        {
            return _markets.Values
                .Where(m => m.MarketType == marketType)
                .ToList();
        }

        /// <summary>
        /// Get markets by controlling faction.
        /// </summary>
        /// <param name="faction">Controlling faction</param>
        /// <returns>List of markets controlled by the specified faction</returns>
        public List<Market> GetMarketsByFaction(string faction)
        {
            if (string.IsNullOrEmpty(faction))
                return new List<Market>();

            return _markets.Values
                .Where(m => m.ControllingFaction == faction)
                .ToList();
        }

        /// <summary>
        /// Find markets that have a specific resource available.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>List of markets that have the resource</returns>
        public List<Market> FindMarketsWithResource(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return new List<Market>();

            return _markets.Values
                .Where(m => m.AvailableResources.ContainsKey(resourceId) && 
                           m.AvailableResources[resourceId].Supply > 0)
                .ToList();
        }

        /// <summary>
        /// Find markets that are buying a specific resource.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>List of markets that are buying the resource</returns>
        public List<Market> FindMarketsBuyingResource(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return new List<Market>();

            return _markets.Values
                .Where(m => m.AvailableResources.ContainsKey(resourceId) && 
                           m.AvailableResources[resourceId].Demand > 0)
                .ToList();
        }

        /// <summary>
        /// Find the best market to sell a resource.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>The market with the highest price for the resource, or null if none found</returns>
        public Market? FindBestMarketToSell(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return null;

            return _markets.Values
                .Where(m => m.AvailableResources.ContainsKey(resourceId) && 
                           m.AvailableResources[resourceId].Demand > 0)
                .OrderByDescending(m => m.GetResourcePrice(resourceId, false))
                .FirstOrDefault();
        }

        /// <summary>
        /// Find the best market to buy a resource.
        /// </summary>
        /// <param name="resourceId">Resource ID</param>
        /// <returns>The market with the lowest price for the resource, or null if none found</returns>
        public Market? FindBestMarketToBuy(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return null;

            return _markets.Values
                .Where(m => m.AvailableResources.ContainsKey(resourceId) && 
                           m.AvailableResources[resourceId].Supply > 0)
                .OrderBy(m => m.GetResourcePrice(resourceId, true))
                .FirstOrDefault();
        }
    }
} 