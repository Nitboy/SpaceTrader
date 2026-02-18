using System.Net;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Linq;
using VisualizerService.Services;

namespace VisualizerService.Tests.Integration.Api
{
    // No-op background service to replace KafkaConsumerBackgroundService
    public class NoOpBackgroundService : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    // Custom factory disables KafkaConsumerBackgroundService
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real KafkaConsumerBackgroundService registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(IHostedService) &&
                         d.ImplementationType == typeof(KafkaConsumerBackgroundService));
                if (descriptor != null)
                    services.Remove(descriptor);

                // Add a no-op background service
                services.AddSingleton<IHostedService, NoOpBackgroundService>();
            });
        }
    }

    public class VisualizerServiceStartupTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public VisualizerServiceStartupTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/js/duren-system.js")]
        [InlineData("/api/duren-system/status")]
        [InlineData("/api/duren-system/data")]
        [InlineData("/api/duren-system/hub-stats")]
        [InlineData("/api/duren-system/kafka-stats")]
        [InlineData("/api/duren-system/batch-stats")]
        [Trait("Category", "Integration")]
        public async Task Endpoints_ReturnSuccess(string url)
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync(url);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
} 
