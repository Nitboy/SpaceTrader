using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EconomySimulationService.Models;
using EconomySimulationService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EconomySimulationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EconomyController : ControllerBase
    {
        private readonly ILogger<EconomyController> _logger;
        private readonly ResourceManager _resourceManager;
        private readonly MarketManager _marketManager;

        private readonly FuelSystem _fuelSystem;

        public EconomyController(
            ILogger<EconomyController> logger,
            ResourceManager resourceManager,
            MarketManager marketManager,
            FuelSystem fuelSystem)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
            _marketManager = marketManager ?? throw new ArgumentNullException(nameof(marketManager));
            _fuelSystem = fuelSystem ?? throw new ArgumentNullException(nameof(fuelSystem));
        }

        [HttpGet("resources")]
        public ActionResult<IEnumerable<Resource>> GetResources()
        {
            return Ok(_resourceManager.GetAllResources());
        }

        [HttpGet("resources/{id}")]
        public ActionResult<Resource> GetResource(string id)
        {
            var resource = _resourceManager.GetResource(id);
            if (resource == null)
                return NotFound();

            return Ok(resource);
        }

        [HttpGet("markets")]
        public ActionResult<IEnumerable<Market>> GetMarkets()
        {
            return Ok(_marketManager.GetAllMarkets());
        }

        [HttpGet("markets/{id}")]
        public ActionResult<Market> GetMarket(string id)
        {
            var market = _marketManager.GetMarket(id);
            if (market == null)
                return NotFound();

            return Ok(market);
        }



        [HttpGet("fuel")]
        public ActionResult<FuelSystem> GetFuelSystem()
        {
            return Ok(_fuelSystem);
        }

        [HttpGet("markets/selling/{resourceId}")]
        public ActionResult<IEnumerable<Market>> GetMarketsSelling(string resourceId)
        {
            return Ok(_marketManager.FindMarketsWithResource(resourceId));
        }

        [HttpGet("markets/buying/{resourceId}")]
        public ActionResult<IEnumerable<Market>> GetMarketsBuying(string resourceId)
        {
            return Ok(_marketManager.FindMarketsBuyingResource(resourceId));
        }

        [HttpGet("markets/bestbuy/{resourceId}")]
        public ActionResult<Market> GetBestMarketToBuy(string resourceId)
        {
            var market = _marketManager.FindBestMarketToBuy(resourceId);
            if (market == null)
                return NotFound();

            return Ok(market);
        }

        [HttpGet("markets/bestsell/{resourceId}")]
        public ActionResult<Market> GetBestMarketToSell(string resourceId)
        {
            var market = _marketManager.FindBestMarketToSell(resourceId);
            if (market == null)
                return NotFound();

            return Ok(market);
        }
    }
} 