using System;
using System.Threading.Tasks;
using Confluent.Kafka;
using Newtonsoft.Json;
using DataGeneratorService.Models;

namespace DataGeneratorService.Infrastructure
{
    public class KafkaProducerService : IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _universeTopic;
        private readonly string _shipsTopic;
        private readonly string _agentsTopic;
        private readonly string _celestialBodiesTopic;

        public KafkaProducerService(
            string bootstrapServers,
            string universeTopic,
            string shipsTopic,
            string agentsTopic,
            string celestialBodiesTopic)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                ClientId = $"space-trader-data-generator-{Guid.NewGuid()}"
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
            _universeTopic = universeTopic;
            _shipsTopic = shipsTopic;
            _agentsTopic = agentsTopic;
            _celestialBodiesTopic = celestialBodiesTopic;
        }

        public async Task PublishUniverseUpdateAsync(Universe universe)
        {
            if (universe == null)
                throw new ArgumentNullException(nameof(universe));

            var json = JsonConvert.SerializeObject(universe);
            await PublishMessageAsync(_universeTopic, universe.Id, json);
        }

        public async Task PublishShipUpdatesAsync(Universe universe)
        {
            if (universe == null || universe.Ships == null)
                throw new ArgumentNullException(nameof(universe));

            foreach (var ship in universe.Ships)
            {
                var json = JsonConvert.SerializeObject(ship);
                await PublishMessageAsync(_shipsTopic, ship.Id, json);
            }
        }

        public async Task PublishAgentUpdatesAsync(Universe universe)
        {
            if (universe == null || universe.Agents == null)
                throw new ArgumentNullException(nameof(universe));

            foreach (var agent in universe.Agents)
            {
                var json = JsonConvert.SerializeObject(agent);
                await PublishMessageAsync(_agentsTopic, agent.Id, json);
            }
        }

        public async Task PublishCelestialBodyUpdatesAsync(Universe universe)
        {
            if (universe == null || universe.CelestialBodies == null)
                throw new ArgumentNullException(nameof(universe));

            foreach (var body in universe.CelestialBodies)
            {
                var json = JsonConvert.SerializeObject(body);
                await PublishMessageAsync(_celestialBodiesTopic, body.Id, json);
            }
        }

        public async Task PublishAllUpdatesAsync(Universe universe)
        {
            await PublishUniverseUpdateAsync(universe);
            await PublishShipUpdatesAsync(universe);
            await PublishAgentUpdatesAsync(universe);
            await PublishCelestialBodyUpdatesAsync(universe);
        }

        private async Task PublishMessageAsync(string topic, string key, string value)
        {
            try
            {
                var message = new Message<string, string>
                {
                    Key = key,
                    Value = value
                };

                var result = await _producer.ProduceAsync(topic, message);
                Console.WriteLine($"Published to {topic}: {key} -> {result.TopicPartitionOffset}");
            }
            catch (ProduceException<string, string> e)
            {
                Console.WriteLine($"Failed to publish message to {topic}: {e.Message} [{e.Error.Code}]");
                throw;
            }
        }

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
} 