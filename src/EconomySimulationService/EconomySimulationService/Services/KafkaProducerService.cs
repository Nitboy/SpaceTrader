using System;
using System.Text;
using System.Threading.Tasks;
using Confluent.Kafka;
using EconomySimulationService.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EconomySimulationService.Services
{
    public class KafkaProducerService : IDisposable
    {
        private readonly ILogger<KafkaProducerService> _logger;
        private readonly string _bootstrapServers;
        private readonly string _marketsTopic;

        private readonly string _fuelSystemTopic;
        private readonly IProducer<string, string> _producer;
        private bool _disposed;

        public KafkaProducerService(
            ILogger<KafkaProducerService> logger,
            string bootstrapServers,
            string marketsTopic,
            string fuelSystemTopic)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _bootstrapServers = bootstrapServers ?? throw new ArgumentNullException(nameof(bootstrapServers));
            _marketsTopic = marketsTopic ?? throw new ArgumentNullException(nameof(marketsTopic));
            _fuelSystemTopic = fuelSystemTopic ?? throw new ArgumentNullException(nameof(fuelSystemTopic));

            var config = new ProducerConfig
            {
                BootstrapServers = _bootstrapServers,
                Acks = Acks.Leader
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        /// <summary>
        /// Publish a market update to Kafka.
        /// </summary>
        /// <param name="market">The market to publish</param>
        /// <returns>Task representing the asynchronous operation</returns>
        public async Task PublishMarketUpdateAsync(Market market)
        {
            if (market == null)
                throw new ArgumentNullException(nameof(market));

            try
            {
                var json = JsonConvert.SerializeObject(market);
                var message = new Message<string, string>
                {
                    Key = market.Id,
                    Value = json
                };

                var deliveryResult = await _producer.ProduceAsync(_marketsTopic, message);
                _logger.LogDebug($"Delivered market update: {deliveryResult.Topic}[{deliveryResult.Partition}] @ {deliveryResult.Offset}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error publishing market update for {market.Id}");
                throw;
            }
        }



        /// <summary>
        /// Publish a fuel system update to Kafka.
        /// </summary>
        /// <param name="fuelSystem">The fuel system to publish</param>
        /// <returns>Task representing the asynchronous operation</returns>
        public async Task PublishFuelSystemUpdateAsync(FuelSystem fuelSystem)
        {
            if (fuelSystem == null)
                throw new ArgumentNullException(nameof(fuelSystem));

            try
            {
                var json = JsonConvert.SerializeObject(fuelSystem);
                var message = new Message<string, string>
                {
                    Key = fuelSystem.Id,
                    Value = json
                };

                var deliveryResult = await _producer.ProduceAsync(_fuelSystemTopic, message);
                _logger.LogDebug($"Delivered fuel system update: {deliveryResult.Topic}[{deliveryResult.Partition}] @ {deliveryResult.Offset}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error publishing fuel system update for {fuelSystem.Id}");
                throw;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                _producer?.Dispose();
            }

            _disposed = true;
        }
    }
} 