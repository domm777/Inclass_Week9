using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MN_APIGateWay.MiddleWare {
    public class GatewayOnlyMiddleware {
        private readonly RequestDelegate _next;
        private readonly ILogger<GatewayOnlyMiddleware> _logger;

        public GatewayOnlyMiddleware(RequestDelegate next, ILogger<GatewayOnlyMiddleware> logger) {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) {
            // logic: inject a header so downstream services know 
            //        the request came from the gateway
            context.Request.Headers.Append("X-Forwarded-By", "YarpGateway");
            await _next(context);
        }
        //public async Task InvokeAsync(HttpContext context) {
        //    // global logic: Add a correlation ID to trace requests
        //    var correlationId = Guid.NewGuid().ToString();
        //    context.Request.Headers.TryAdd("X-Correlation-ID", correlationId);

        //    _logger.LogInformation("Incoming request: {Method} {Path} [CorrelationId: {Id}]",
        //        context.Request.Method, context.Request.Path, correlationId);

        //    await _next(context);

        //    _logger.LogInformation("Outgoing response: {StatusCode} [CorrelationId: {Id}]",
        //        context.Response.StatusCode, correlationId);
        //}
    }
}