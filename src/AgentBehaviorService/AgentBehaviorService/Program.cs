using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgentBehaviorService.Behaviors;
using AgentBehaviorService.Kafka;
using AgentBehaviorService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Confluent.Kafka;
using SpaceTrader.Messaging.Producers;
using SpaceTrader.Messaging.Topics;
using Microsoft.AspNetCore.Builder;

namespace AgentBehaviorService
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            ConfigureServices(builder.Services, builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline
            ConfigureApp(app);

            await app.RunAsync();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Add ASP.NET Core services
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // Configure Kafka
            var bootstrapServers = configuration.GetValue<string>("Kafka:BootstrapServers") ?? "localhost:9092";
            var groupId = configuration.GetValue<string>("Kafka:GroupId") ?? "agent-behavior-service";

            // Configure decision interval
            var decisionIntervalMs = configuration.GetValue<int?>("DecisionInterval") ?? 3000; // Slower for grid coordinates
            var decisionInterval = TimeSpan.FromMilliseconds(decisionIntervalMs);

            // Register Kafka infrastructure for grid coordinates
            var kafkaConfig = new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Latest,
                EnableAutoCommit = true
            };

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                MessageSendMaxRetries = 3,
                RetryBackoffMs = 1000
            };

            // Register Kafka consumers for different message types
            services.AddSingleton<IConsumer<string, string>>(provider => 
            {
                var config = new ConsumerConfig
                {
                    BootstrapServers = kafkaConfig.BootstrapServers,
                    GroupId = $"{groupId}-position",
                    AutoOffsetReset = kafkaConfig.AutoOffsetReset,
                    EnableAutoCommit = kafkaConfig.EnableAutoCommit
                };
                return new ConsumerBuilder<string, string>(config).Build();
            });

            services.AddSingleton<IConsumer<string, string>>(provider => 
            {
                var config = new ConsumerConfig
                {
                    BootstrapServers = kafkaConfig.BootstrapServers,
                    GroupId = $"{groupId}-simulation",
                    AutoOffsetReset = kafkaConfig.AutoOffsetReset,
                    EnableAutoCommit = kafkaConfig.EnableAutoCommit
                };
                return new ConsumerBuilder<string, string>(config).Build();
            });

            services.AddSingleton<IProducer<string, string>>(provider => 
                new ProducerBuilder<string, string>(producerConfig).Build());

            // Register SpaceTrader.Messaging infrastructure
            services.AddSingleton<IMessageProducer, MessageProducer>();
            services.AddSingleton<GridCoordinateMessageService>();

            // Register ship route assignment services
            services.AddSingleton<ShipRouteAssignmentService>();
            services.AddSingleton<RouteAssignmentManager>();

            // Register behavior strategies (simplified)
            services.AddSingleton<TraderBehavior>();
            services.AddSingleton<MinerBehavior>();
            services.AddSingleton<SimpleBehavior>();
            
            // Register all behaviors as IBehavior
            services.AddSingleton<IEnumerable<IBehavior>>(provider => new List<IBehavior>
            {
                provider.GetRequiredService<TraderBehavior>(),
                provider.GetRequiredService<MinerBehavior>(),
                provider.GetRequiredService<SimpleBehavior>(),
            });

            // Register the new grid coordinate orchestrator
            services.AddSingleton<GridCoordinateAgentOrchestrator>(provider => 
                new GridCoordinateAgentOrchestrator(
                    provider.GetRequiredService<GridCoordinateMessageService>(),
                    provider.GetRequiredService<IEnumerable<IBehavior>>(),
                    decisionInterval,
                    provider.GetRequiredService<ILogger<GridCoordinateAgentOrchestrator>>()));

            // Register hosted service for grid coordinates
            services.AddHostedService<GridCoordinateHostedService>();
        }

        private static void ConfigureApp(WebApplication app)
        {
            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
        }
    }

    public class GridCoordinateHostedService : IHostedService
    {
        private readonly GridCoordinateAgentOrchestrator _orchestrator;
        private readonly ILogger<GridCoordinateHostedService> _logger;

        public GridCoordinateHostedService(
            GridCoordinateAgentOrchestrator orchestrator,
            ILogger<GridCoordinateHostedService> logger)
        {
            _orchestrator = orchestrator ?? throw new ArgumentNullException(nameof(orchestrator));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Grid Coordinate Agent Behavior Service");
            _orchestrator.Start();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping Grid Coordinate Agent Behavior Service");
            _orchestrator.Stop();
            return Task.CompletedTask;
        }
    }

    // Legacy hosted service for backwards compatibility
    public class AgentBehaviorHostedService : IHostedService
    {
        private readonly AgentBehaviorOrchestrator _orchestrator;
        private readonly ILogger<AgentBehaviorHostedService> _logger;

        public AgentBehaviorHostedService(
            AgentBehaviorOrchestrator orchestrator,
            ILogger<AgentBehaviorHostedService> logger)
        {
            _orchestrator = orchestrator ?? throw new ArgumentNullException(nameof(orchestrator));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Agent Behavior Service");
            _orchestrator.Start();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping Agent Behavior Service");
            _orchestrator.Stop();
            return Task.CompletedTask;
        }
    }
}
