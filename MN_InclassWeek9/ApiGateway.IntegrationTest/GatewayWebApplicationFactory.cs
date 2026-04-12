using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using Xunit;
namespace ApiGateway.IntegrationTest {
    public class GatewayIntegrationTests : WebApplicationFactory<Program> {
        private readonly HttpClient _client;

        protected override void ConfigureWebHost(IWebHostBuilder builder) {
            builder.ConfigureServices(services => {
                //builder.UseStartup<Startup>();
                // Override any services here if needed for testing
                // Example: Use in-memory databases, mock external services, etc.
            });
            builder.ConfigureAppConfiguration((context, config) => {
                // Optional: Load test-specific appsettings
                config.AddJsonFile("appsettings.Testing.json", optional: true);
            });
        }
    }
}