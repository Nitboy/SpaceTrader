using System;
using System.Text;
using System.Threading.Tasks;
using Confluent.Kafka;
using AgentBehaviorService.Models;
using AgentBehaviorService.Behaviors;
using Newtonsoft.Json;

namespace AgentBehaviorService.Kafka
{
    public class KafkaProducer : IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _bootstrapServers;
        private readonly string _agentDecisionsTopic;
        private readonly string _agentCommandsTopic;

        public KafkaProducer(string bootstrapServers, string agentDecisionsTopic, string agentCommandsTopic)
        {
            _bootstrapServers = bootstrapServers;
            _agentDecisionsTopic = agentDecisionsTopic;
            _agentCommandsTopic = agentCommandsTopic;

            var config = new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                ClientId = $"agent-behavior-{Guid.NewGuid()}"
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public async Task PublishDecisionAsync(string agentId, DecisionResult decision)
        {
            if (string.IsNullOrEmpty(agentId))
                throw new ArgumentNullException(nameof(agentId));

            if (decision == null)
                throw new ArgumentNullException(nameof(decision));

            var decisionMessage = new AgentDecisionMessage
            {
                AgentId = agentId,
                Timestamp = DateTime.UtcNow,
                Decision = decision.Decision.ToString(),
                ShipId = decision.ShipId,
                TargetCelestialBodyId = decision.TargetCelestialBodyId,
                TargetShipId = decision.TargetShipId,
                ResourceType = decision.ResourceType,
                Quantity = decision.Quantity,
                Description = decision.Description
            };

            var json = JsonConvert.SerializeObject(decisionMessage);
            await PublishMessageAsync(_agentDecisionsTopic, agentId, json);
        }

        public async Task PublishCommandAsync(string agentId, string shipId, ShipCommand command)
        {
            if (string.IsNullOrEmpty(agentId))
                throw new ArgumentNullException(nameof(agentId));

            if (string.IsNullOrEmpty(shipId))
                throw new ArgumentNullException(nameof(shipId));

            if (command == null)
                throw new ArgumentNullException(nameof(command));

            var json = JsonConvert.SerializeObject(command);
            await PublishMessageAsync(_agentCommandsTopic, shipId, json);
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
                Console.WriteLine($"Delivered '{value}' to '{result.TopicPartitionOffset}'");
            }
            catch (ProduceException<string, string> e)
            {
                Console.WriteLine($"Failed to deliver message: {e.Message} [{e.Error.Code}]");
            }
        }

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }

    public class AgentDecisionMessage
    {
        [JsonProperty("agent_id")]
        public string AgentId { get; set; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonProperty("decision")]
        public string Decision { get; set; }

        [JsonProperty("ship_id")]
        public string ShipId { get; set; }

        [JsonProperty("target_celestial_body_id")]
        public string TargetCelestialBodyId { get; set; }

        [JsonProperty("target_ship_id")]
        public string TargetShipId { get; set; }

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; }

        [JsonProperty("quantity")]
        public float? Quantity { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        public AgentDecisionMessage()
        {
            AgentId = string.Empty;
            Decision = string.Empty;
            ShipId = string.Empty;
            TargetCelestialBodyId = string.Empty;
            TargetShipId = string.Empty;
            ResourceType = string.Empty;
            Description = string.Empty;
        }
    }

    public class ShipCommand
    {
        [JsonProperty("command_type")]
        public string CommandType { get; set; }

        [JsonProperty("ship_id")]
        public string ShipId { get; set; }

        [JsonProperty("agent_id")]
        public string AgentId { get; set; }

        [JsonProperty("target_id")]
        public string TargetId { get; set; }

        [JsonProperty("parameters")]
        public object Parameters { get; set; }

        public ShipCommand()
        {
            CommandType = string.Empty;
            ShipId = string.Empty;
            AgentId = string.Empty;
            TargetId = string.Empty;
            Parameters = new object();
        }
    }
} 