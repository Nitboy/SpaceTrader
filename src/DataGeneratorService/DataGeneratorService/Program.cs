using System;
using System.CommandLine;
using System.Threading;
using System.Threading.Tasks;
using DataGeneratorService.Infrastructure;
using DataGeneratorService.Services;

namespace DataGeneratorService
{
    public class Program
    {
        public static async Task<int> Main(string[] args)
        {
            var rootCommand = new RootCommand("Space Trader Data Generator Service")
            {
                new Option<string>(
                    "--bootstrap-servers",
                    getDefaultValue: () => "localhost:9092",
                    description: "Kafka bootstrap servers"),
                
                new Option<string>(
                    "--universe-topic",
                    getDefaultValue: () => "universe-updates",
                    description: "Kafka topic for universe updates"),
                
                new Option<string>(
                    "--ships-topic",
                    getDefaultValue: () => "ship-updates",
                    description: "Kafka topic for ship updates"),
                
                new Option<string>(
                    "--agents-topic",
                    getDefaultValue: () => "agent-updates",
                    description: "Kafka topic for agent updates"),
                
                new Option<string>(
                    "--celestial-bodies-topic",
                    getDefaultValue: () => "celestial-body-updates",
                    description: "Kafka topic for celestial body updates"),
                
                new Option<int>(
                    "--tick-interval",
                    getDefaultValue: () => 1000,
                    description: "Simulation tick interval in milliseconds"),
                
                new Option<float>(
                    "--simulation-time-step",
                    getDefaultValue: () => 0.1f,
                    description: "Simulation time step for physics calculations"),
                
                new Option<int>(
                    "--trader-count",
                    getDefaultValue: () => 5,
                    description: "Number of trader agents to generate"),
                
                new Option<int>(
                    "--miner-count",
                    getDefaultValue: () => 3,
                    description: "Number of miner agents to generate"),
                
                new Option<int>(
                    "--explorer-count",
                    getDefaultValue: () => 2,
                    description: "Number of explorer agents to generate"),
                
                new Option<int>(
                    "--security-count",
                    getDefaultValue: () => 3,
                    description: "Number of security agents to generate"),
                
                new Option<int?>(
                    "--seed",
                    description: "Random seed for universe generation")
            };

            rootCommand.SetHandler(RunAsync);

            return await rootCommand.InvokeAsync(args);
        }

        private static async Task<int> RunAsync()
        {
            // Use default values for now - in a real implementation, these would come from configuration
            var bootstrapServers = "localhost:9092";
            var universeTopic = "universe-updates";
            var shipsTopic = "ship-updates";
            var agentsTopic = "agent-updates";
            var celestialBodiesTopic = "celestial-body-updates";
            var tickInterval = 1000;
            var simulationTimeStep = 0.1f;
            var traderCount = 5;
            var minerCount = 3;
            var explorerCount = 2;
            var securityCount = 3;
            int? seed = null;

            Console.WriteLine("Starting Space Trader Data Generator Service");
            Console.WriteLine($"Kafka Bootstrap Servers: {bootstrapServers}");
            Console.WriteLine($"Universe Topic: {universeTopic}");
            Console.WriteLine($"Ships Topic: {shipsTopic}");
            Console.WriteLine($"Agents Topic: {agentsTopic}");
            Console.WriteLine($"Celestial Bodies Topic: {celestialBodiesTopic}");
            Console.WriteLine($"Tick Interval: {tickInterval}ms");
            Console.WriteLine($"Simulation Time Step: {simulationTimeStep}");
            Console.WriteLine($"Agent Counts - Traders: {traderCount}, Miners: {minerCount}, Explorers: {explorerCount}, Security: {securityCount}");
            
            if (seed.HasValue)
                Console.WriteLine($"Using random seed: {seed.Value}");
            else
                Console.WriteLine("Using random seed from system time");

            try
            {
                // Create Kafka producer
                var kafkaProducer = new KafkaProducerService(
                    bootstrapServers,
                    universeTopic,
                    shipsTopic,
                    agentsTopic,
                    celestialBodiesTopic);

                // Create universe generator
                var universeGenerator = new UniverseGeneratorService(seed);

                // Create simulation service
                var simulationService = new UniverseSimulationService(
                    kafkaProducer,
                    universeGenerator,
                    TimeSpan.FromMilliseconds(tickInterval),
                    simulationTimeStep);

                // Initialize universe
                await simulationService.InitializeAsync(traderCount, minerCount, explorerCount, securityCount);

                // Start simulation
                await simulationService.StartAsync();

                Console.WriteLine("Press Ctrl+C to stop the service...");

                // Handle cancellation
                var cts = new CancellationTokenSource();
                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;
                    cts.Cancel();
                };

                // Wait for cancellation
                try
                {
                    await Task.Delay(Timeout.Infinite, cts.Token);
                }
                catch (TaskCanceledException)
                {
                    // Expected when cancellation is requested
                }

                // Stop simulation
                simulationService.Stop();
                Console.WriteLine("Service stopped.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return 1;
            }

            return 0;
        }
    }
}
