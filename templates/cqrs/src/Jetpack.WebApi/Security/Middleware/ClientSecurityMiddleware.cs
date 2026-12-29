using Jetpack.Application.Settings;

namespace Jetpack.WebApi.Security.Middleware;

public class ClientSecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ClientSecurityMiddleware> _logger;

    public ClientSecurityMiddleware(RequestDelegate next, ILogger<ClientSecurityMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, UserSession userSession)
    {
        var guid = context.Request.Headers["ClientId"];
        if (!Guid.TryParse(guid, out var clientId))
        {
            // TODO: create problem
            return;
        }

        userSession.ClientId = clientId;

        _logger.LogDebug("Some logging");
        await _next(context);
    }
}
