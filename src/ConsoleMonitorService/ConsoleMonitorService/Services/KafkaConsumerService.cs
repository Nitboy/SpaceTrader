using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ConsoleMonitorService.Configuration;
using ConsoleMonitorService.Models;
using System.Collections.Concurrent;

namespace ConsoleMonitorService.Services;

/// <summary>
/// Kafka consumer service for SpaceTrader messages
/// Follows CodeAIBehavior patterns with proper cancellation and error handling
/// </summary>
public class KafkaConsumerService : BackgroundService
{
    private readonly ILogger<KafkaConsumerService> _logger;
    private readonly ConsoleMonitorConfiguration _config;
    private readonly IMessageParserService _messageParser;
    private readonly IConsoleDisplayService _consoleDisplay;
    private readonly IStatisticsService _statisticsService;
    
    private IConsumer<string, string>? _consumer;
    private readonly CancellationTokenSource _internalCts = new();

    public KafkaConsumerService(
        ILogger<KafkaConsumerService> logger,
        IOptions<ConsoleMonitorConfiguration> config,
        IMessageParserService messageParser,
        IConsoleDisplayService consoleDisplay,
        IStatisticsService statisticsService)
    {
        _logger = logger;
        _config = config.Value;
        _messageParser = messageParser;
        _consoleDisplay = consoleDisplay;
        _statisticsService = statisticsService;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting SpaceTrader Console Monitor");
        
        await _consoleDisplay.DisplayHeaderAsync();
        
        if (_config.Display.ShowHelp)
        {
            await _consoleDisplay.DisplayHelpAsync();
            await Task.Delay(2000, cancellationToken);
        }

        // Initialize Kafka consumer
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _config.Kafka.BootstrapServers,
            GroupId = _config.Kafka.GroupId,
            AutoOffsetReset = _config.Kafka.AutoOffsetReset,
            EnableAutoCommit = true,
            StatisticsIntervalMs = 30000,
            SessionTimeoutMs = 30000,
            HeartbeatIntervalMs = 10000,
            MaxPollIntervalMs = 300000
        };

        _consumer = new ConsumerBuilder<string, string>(consumerConfig)
            .SetErrorHandler(OnError)
            .SetStatisticsHandler(OnStatistics)
            .SetPartitionsAssignedHandler(OnPartitionsAssigned)
            .SetPartitionsRevokedHandler(OnPartitionsRevoked)
            .Build();

        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_consumer == null)
        {
            _logger.LogError("Consumer not initialized");
            return;
        }

        try
        {
            // Subscribe to configured topics
            var topics = _config.Topics.Keys.ToList();
            _consumer.Subscribe(topics);
            
            _logger.LogInformation("Subscribed to topics: {Topics}", string.Join(", ", topics));

            // Start statistics display task
            var statisticsTask = StartStatisticsDisplay(stoppingToken);

            // Main consumption loop
            await ConsumeMessages(stoppingToken);
            
            await statisticsTask;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Console monitor cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error in console monitor");
            throw;
        }
        finally
        {
            try
            {
                _consumer?.Close();
                _consumer?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error disposing consumer");
            }
        }
    }

    private async Task ConsumeMessages(CancellationToken cancellationToken)
    {
        if (_consumer == null) return;

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = _consumer.Consume(TimeSpan.FromSeconds(1));
                
                if (consumeResult?.Message != null)
                {
                    await ProcessMessage(consumeResult);
                }
            }
            catch (ConsumeException ex)
            {
                _logger.LogWarning(ex, "Consume error: {Error}", ex.Error.Reason);
                
                // Handle recoverable errors
                if (ex.Error.IsFatal)
                {
                    _logger.LogError("Fatal consume error, stopping consumer");
                    break;
                }
                
                // Brief delay on error to prevent tight loop
                await Task.Delay(1000, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in consume loop");
                await Task.Delay(5000, cancellationToken);
            }
        }
    }

    private async Task ProcessMessage(ConsumeResult<string, string> consumeResult)
    {
        try
        {
            var message = consumeResult.Message;
            var timestamp = consumeResult.Message.Timestamp.UtcDateTime;
            
            // Parse message using the parser service
            var parsedMessage = _messageParser.ParseMessage(
                consumeResult.Topic,
                message.Key ?? string.Empty,
                message.Value,
                timestamp);

            // Update statistics
            _statisticsService.RecordMessage(consumeResult.Topic, parsedMessage);

            // Display message
            await _consoleDisplay.DisplayMessageAsync(parsedMessage);

            // Log raw message if debug enabled
            if (_config.Debug.LogRawMessages)
            {
                _logger.LogDebug("Raw message from {Topic}: {Message}", 
                    consumeResult.Topic, message.Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message from topic {Topic}", 
                consumeResult.Topic);
        }
    }

    private async Task StartStatisticsDisplay(CancellationToken cancellationToken)
    {
        if (!_config.Display.ShowStatistics)
            return;

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(_config.Display.StatisticsIntervalSeconds * 1000, cancellationToken);
                
                var statistics = _statisticsService.GetStatistics();
                if (statistics.Any())
                {
                    await _consoleDisplay.DisplayStatisticsAsync(statistics);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when shutting down
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in statistics display task");
        }
    }

    private void OnError(IConsumer<string, string> consumer, Error error)
    {
        if (error.IsFatal)
        {
            _logger.LogError("Fatal Kafka error: {Error}", error.Reason);
        }
        else
        {
            _logger.LogWarning("Kafka error: {Error}", error.Reason);
        }
    }

    private void OnStatistics(IConsumer<string, string> consumer, string statistics)
    {
        if (_config.Debug.LogKafkaStatistics)
        {
            _logger.LogDebug("Kafka statistics: {Statistics}", statistics);
        }
    }

    private void OnPartitionsAssigned(IConsumer<string, string> consumer, List<TopicPartition> partitions)
    {
        _logger.LogInformation("Partitions assigned: {Partitions}", 
            string.Join(", ", partitions.Select(p => $"{p.Topic}:{p.Partition}")));
    }

    private void OnPartitionsRevoked(IConsumer<string, string> consumer, List<TopicPartitionOffset> partitions)
    {
        _logger.LogInformation("Partitions revoked: {Partitions}", 
            string.Join(", ", partitions.Select(p => $"{p.Topic}:{p.Partition}")));
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping SpaceTrader Console Monitor");
        
        _internalCts.Cancel();
        
        try
        {
            await base.StopAsync(cancellationToken);
        }
        finally
        {
            _consumer?.Close();
            _consumer?.Dispose();
        }
    }

    public override void Dispose()
    {
        _internalCts.Dispose();
        _consumer?.Dispose();
        base.Dispose();
    }
} 