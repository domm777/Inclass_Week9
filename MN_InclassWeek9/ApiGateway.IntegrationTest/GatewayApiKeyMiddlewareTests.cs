//using Microsoft.AspNetCore.Mvc.Testing;
//using Microsoft.VisualStudio.TestPlatform.TestHost;
//using Xunit;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Text;
//using System.Threading.Tasks;

//namespace ApiGateway.IntegrationTest {
//    public class GatewayApiKeyMiddlewareTests : IClassFixture<GatewayWebApplicationFactory> {

//        public GatewayApiKeyMiddlewareTests() {
//            var factory = new WebApplicationFactory<Program>();
//            _client = factory.CreateClient();
//            _client.DefaultRequestHeaders.Add("X-Api-Key", "super-secret-key-123");
//        }

//        [Fact]
//        public async Task ServiceA_ReturnsOk_WithValidApiKey() {
//            var response = await _client.GetAsync("/service-a/weatherforcast");
//            Assert.Equals(HttpStatusCode.OK, response.StatusCode);
//        }

//        [Fact]
//        public async Task Returns401_WithMissingApiKey() {
//            var client = new HttpClient { BaseAddress = new Uri("http://localhost:{port}") };
//            var response = await client.GetAsync("/service-a/weatherforcast");
//            Assert.Equals(HttpStatusCode.Unauthorized, response.StatusCode);
//        }
//    }
//}
