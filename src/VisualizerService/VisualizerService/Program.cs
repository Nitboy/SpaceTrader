using Confluent.Kafka;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using SpaceTrader.Messaging.Producers;
using VisualizerService.Hubs;
using VisualizerService.Services;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor();

        // Add SignalR for real-time updates
        builder.Services.AddSignalR();

        // Add response compression for SignalR
        builder.Services.AddResponseCompression(opts =>
        {
            opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                new[] { "application/octet-stream" });
        });

        // Configure Kafka
        var kafkaBootstrapServers = builder.Configuration.GetValue<string>("Kafka:BootstrapServers") ?? "localhost:9092";
        var kafkaGroupId = builder.Configuration.GetValue<string>("Kafka:GroupId") ?? "visualizer-service";

        var kafkaConsumerConfig = new ConsumerConfig
        {
            BootstrapServers = kafkaBootstrapServers,
            GroupId = kafkaGroupId,
            AutoOffsetReset = AutoOffsetReset.Latest,
            EnableAutoCommit = true
        };

        var kafkaProducerConfig = new ProducerConfig
        {
            BootstrapServers = kafkaBootstrapServers,
            MessageSendMaxRetries = 3,
            RetryBackoffMs = 1000
        };

        // Register Kafka services
        builder.Services.AddSingleton(kafkaConsumerConfig);
        builder.Services.AddSingleton(kafkaProducerConfig);
        builder.Services.AddSingleton<IProducer<string, string>>(provider =>
            new ProducerBuilder<string, string>(kafkaProducerConfig).Build());
        builder.Services.AddSingleton<IMessageProducer, MessageProducer>();

        // Register application services
        builder.Services.AddSingleton<BatchUpdateService>();
        builder.Services.AddSingleton<DurenSystemDataService>();
        builder.Services.AddSingleton<KafkaConsumerBackgroundService>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<KafkaConsumerBackgroundService>());

        var app = builder.Build();

        // Configure the HTTP request pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
            app.UseHttpsRedirection();
        }
        app.UseStaticFiles();
        app.UseRouting();

        app.UseResponseCompression();

        app.MapRazorPages();
        app.MapBlazorHub();
        app.MapFallbackToPage("/_Host");

        // Map SignalR hub
        app.MapHub<DurenSystemHub>("/durensystemhub");

        // Add API endpoints
        app.MapGet("/api/duren-system/status", (DurenSystemDataService systemService) =>
        {
            return Results.Ok(new
            {
                TotalAssets = systemService.GetTotalAssetCount(),
                Ships = systemService.GetShipCount(),
                CelestialBodies = systemService.GetCelestialBodyCount(),
                LastUpdate = systemService.GetLastUpdateTime()
            });
        });

        app.MapGet("/api/duren-system/data", (DurenSystemDataService systemService) =>
        {
            return Results.Ok(systemService.GetCurrentState());
        });

        // Step 3: Enhanced monitoring endpoints
        app.MapGet("/api/duren-system/hub-stats", () =>
        {
            return Results.Ok(new
            {
                ConnectedClients = DurenSystemHub.GetConnectedClientCount(),
                TotalMessagesSent = DurenSystemHub.GetTotalMessagesSent(),
                Timestamp = DateTime.UtcNow
            });
        });

        app.MapGet("/api/duren-system/kafka-stats", ([FromServices] KafkaConsumerBackgroundService kafkaService) =>
        {
            var stats = kafkaService.GetStatistics();
            return Results.Ok(stats);
        });

        app.MapGet("/api/duren-system/batch-stats", ([FromServices] BatchUpdateService batchService) =>
        {
            var stats = batchService.GetStatistics();
            return Results.Ok(stats);
        });

        Console.WriteLine("🚀 Space Trader Blazor Visualizer Service");
        Console.WriteLine("==========================================");
        Console.WriteLine($"🌐 Web Interface: http://localhost:5000");
        Console.WriteLine($"📡 Kafka Servers: {kafkaBootstrapServers}");
        Console.WriteLine($"👥 Consumer Group: {kafkaGroupId}");
        Console.WriteLine();

        app.Run();
    }
} 
