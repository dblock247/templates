using Jetpack.Application.Extensions;

namespace Jetpack.WebApi.Security.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var config = context.RequestServices.GetRequiredService<IConfiguration>();
        var apiKey = config.GetValue<string>("Authentication:ApiKey");

        if (apiKey.IsEmpty)
            throw new KeyNotFoundException("ApiKey not found in configuration.");

        if (!context.Request.Headers.TryGetValue("X-ApiKey", out var extractedApiKey))
        {
            if (!context.Request.Query.TryGetValue("X-ApiKey", out extractedApiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("No ApiKey provided.");
                return;
            }
        }

        if (!apiKey!.Equals(extractedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid ApiKey provided.");
            return;
        }

        await _next(context);
    }
}
