namespace UserManagementAPI.Middleware
{
    public class SimpleAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public SimpleAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Bypass auth for Swagger UI so you can easily test
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            // Check for a header named "Authorization" with value "Bearer my-secret-token"
            if (!context.Request.Headers.TryGetValue("Authorization", out var extractedToken) || extractedToken != "Bearer my-secret-token")
            {
                context.Response.StatusCode = 401; // Unauthorized
                await context.Response.WriteAsync("Unauthorized: Invalid or missing token.");
                return;
            }

            await _next(context);
        }
    }
}