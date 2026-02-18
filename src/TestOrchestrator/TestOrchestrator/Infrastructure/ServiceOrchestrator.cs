using System.Diagnostics;
using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TestOrchestrator.Infrastructure;

/// <summary>
/// Implementation of service orchestration for test scenarios
/// </summary>
public class ServiceOrchestrator : IServiceOrchestrator, IDisposable
{
    private readonly ILogger<ServiceOrchestrator> _logger;
    private readonly HttpClient _httpClient;
    private readonly OrchestratorConfiguration _config;
    private readonly Dictionary<string, Process> _runningServices = new();
    private readonly IProducer<string, string> _kafkaProducer;
    private readonly IConsumer<string, string> _kafkaConsumer;

    public ServiceOrchestrator(ILogger<ServiceOrchestrator> logger, HttpClient httpClient, IOptions<OrchestratorConfiguration> config)
    {
        _logger = logger;
        _httpClient = httpClient;
        _config = config.Value;

        // Initialize Kafka producer
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = _config.KafkaBootstrapServers,
            ClientId = "test-orchestrator-producer"
        };
        _kafkaProducer = new ProducerBuilder<string, string>(producerConfig).Build();

        // Initialize Kafka consumer
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _config.KafkaBootstrapServers,
            GroupId = "test-orchestrator-consumer",
            AutoOffsetReset = AutoOffsetReset.Latest
        };
        _kafkaConsumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
    }

    public async Task StartServicesAsync(string[] serviceNames)
    {
        _logger.LogInformation("Starting services: {Services}", string.Join(", ", serviceNames));

        foreach (var serviceName in serviceNames)
        {
            if (_runningServices.ContainsKey(serviceName))
            {
                _logger.LogInformation("Service {ServiceName} is already running", serviceName);
                continue;
            }

            await StartServiceAsync(serviceName);
            await WaitForServiceHealthyAsync(serviceName, _config.ServiceStartupTimeout);
        }

        _logger.LogInformation("All services started successfully");
    }

    private async Task StartServiceAsync(string serviceName)
    {
        try
        {
            // Get the solution root directory and construct absolute path
            var currentDirectory = Directory.GetCurrentDirectory();
            var solutionRoot = currentDirectory.Contains("SpaceTrader") 
                ? currentDirectory.Substring(0, currentDirectory.IndexOf("SpaceTrader") + "SpaceTrader".Length)
                : currentDirectory;
            
            var serviceDirectory = Path.Combine(solutionRoot, "src", serviceName, serviceName);
            
            if (!Directory.Exists(serviceDirectory))
            {
                throw new DirectoryNotFoundException($"Service directory not found: {serviceDirectory}");
            }
            
            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "run",
                WorkingDirectory = serviceDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = Process.Start(startInfo);
            if (process != null)
            {
                _runningServices[serviceName] = process;
                _logger.LogInformation("Started service {ServiceName} with PID {ProcessId}", serviceName, process.Id);

                // Give the service a moment to start
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
            else
            {
                throw new InvalidOperationException($"Failed to start service {serviceName}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start service {ServiceName}", serviceName);
            throw;
        }
    }

    public async Task StopAllServicesAsync()
    {
        _logger.LogInformation("Stopping all services");

        var stopTasks = _runningServices.Select(async kvp =>
        {
            try
            {
                var (serviceName, process) = kvp;
                if (!process.HasExited)
                {
                    process.Kill(true);
                    await process.WaitForExitAsync();
                }
                _logger.LogInformation("Stopped service {ServiceName}", serviceName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error stopping service {ServiceName}", kvp.Key);
            }
        });

        await Task.WhenAll(stopTasks);
        _runningServices.Clear();
    }

    public async Task<bool> IsServiceHealthyAsync(string serviceName)
    {
        try
        {
            if (!_config.ServicePorts.TryGetValue(serviceName, out var port))
            {
                _logger.LogWarning("No port configured for service {ServiceName}", serviceName);
                return false;
            }

            var healthUrl = $"http://localhost:{port}/health";
            var response = await _httpClient.GetAsync(healthUrl);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Health check failed for service {ServiceName}", serviceName);
            return false;
        }
    }

    public async Task WaitForServiceHealthyAsync(string serviceName, TimeSpan timeout)
    {
        var stopwatch = Stopwatch.StartNew();
        
        while (stopwatch.Elapsed < timeout)
        {
            if (await IsServiceHealthyAsync(serviceName))
            {
                _logger.LogInformation("Service {ServiceName} is healthy after {Elapsed}", serviceName, stopwatch.Elapsed);
                return;
            }

            await Task.Delay(TimeSpan.FromSeconds(2));
        }

        throw new TimeoutException($"Service {serviceName} did not become healthy within {timeout}");
    }

    public async Task PublishMessageAsync(string topic, string key, string message)
    {
        try
        {
            var kafkaMessage = new Message<string, string>
            {
                Key = key,
                Value = message
            };

            var result = await _kafkaProducer.ProduceAsync(topic, kafkaMessage);
            _logger.LogDebug("Published message to {Topic}: {Key} = {Message}", topic, key, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message to {Topic}", topic);
            throw;
        }
    }

    public async Task<List<string>> ConsumeMessagesAsync(string topic, TimeSpan timeout)
    {
        var messages = new List<string>();
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _kafkaConsumer.Subscribe(topic);

            while (stopwatch.Elapsed < timeout)
            {
                var consumeResult = _kafkaConsumer.Consume(TimeSpan.FromSeconds(1));
                if (consumeResult != null)
                {
                    messages.Add(consumeResult.Message.Value);
                    _logger.LogDebug("Consumed message from {Topic}: {Message}", topic, consumeResult.Message.Value);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error consuming messages from {Topic}", topic);
        }
        finally
        {
            _kafkaConsumer.Unsubscribe();
        }

        return messages;
    }

    public async Task<HttpResponseMessage> SendHttpRequestAsync(string serviceName, string endpoint, HttpMethod method, string? content = null)
    {
        try
        {
            if (!_config.ServicePorts.TryGetValue(serviceName, out var port))
            {
                throw new ArgumentException($"No port configured for service {serviceName}");
            }

            var baseUrl = $"http://localhost:{port}";
            var requestUri = $"{baseUrl}{endpoint}";

            var request = new HttpRequestMessage(method, requestUri);
            
            if (content != null && (method == HttpMethod.Post || method == HttpMethod.Put))
            {
                request.Content = new StringContent(content, System.Text.Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request);
            _logger.LogDebug("HTTP {Method} {Uri} -> {StatusCode}", method, requestUri, response.StatusCode);
            
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "HTTP request failed: {Method} {ServiceName}{Endpoint}", method, serviceName, endpoint);
            throw;
        }
    }

    public async Task<Dictionary<string, object>> GetServiceMetricsAsync(string serviceName)
    {
        try
        {
            var response = await SendHttpRequestAsync(serviceName, "/metrics", HttpMethod.Get);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var metrics = JsonSerializer.Deserialize<Dictionary<string, object>>(content);
                return metrics ?? new Dictionary<string, object>();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get metrics for service {ServiceName}", serviceName);
        }

        return new Dictionary<string, object>();
    }

    public async Task ResetServiceStateAsync(string serviceName)
    {
        try
        {
            var response = await SendHttpRequestAsync(serviceName, "/admin/reset", HttpMethod.Post);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Reset state for service {ServiceName}", serviceName);
            }
            else
            {
                _logger.LogWarning("Failed to reset state for service {ServiceName}: {StatusCode}", serviceName, response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error resetting state for service {ServiceName}", serviceName);
        }
    }

    public void Dispose()
    {
        try
        {
            StopAllServicesAsync().Wait(TimeSpan.FromSeconds(30));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during disposal");
        }

        _kafkaProducer?.Dispose();
        _kafkaConsumer?.Dispose();
        _httpClient?.Dispose();
    }
}

/// <summary>
/// Configuration for the service orchestrator
/// </summary>
public class OrchestratorConfiguration
{
    public string KafkaBootstrapServers { get; set; } = "localhost:9092";
    public TimeSpan ServiceHealthCheckTimeout { get; set; } = TimeSpan.FromSeconds(30);
    public TimeSpan ServiceStartupTimeout { get; set; } = TimeSpan.FromMinutes(2);
    public Dictionary<string, int> ServicePorts { get; set; } = new();
} 