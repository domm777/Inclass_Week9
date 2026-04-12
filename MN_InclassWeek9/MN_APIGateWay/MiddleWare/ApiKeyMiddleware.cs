namespace MN_APIGateWay.MiddleWare {
    public class ApiKeyMiddleware {
        private readonly RequestDelegate _next;
        private const string API_KEY_HEADER = "X-Api-Key";
        private const string VALID_API_KEY = "super-secret-key-123";

        public ApiKeyMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context) {
            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey) || extractedApiKey != VALID_API_KEY) {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: Invalid or missing API Key.");
                return;
            }
            await _next(context);
        }
    }
}
