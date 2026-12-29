using System.Security.Claims;
using Jetpack.Application.Extensions;
using Jetpack.Application.Settings;

namespace Jetpack.WebApi.Security.Middleware;

public class UserSessionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<UserSessionMiddleware> _logger;

    public UserSessionMiddleware(RequestDelegate next, ILogger<UserSessionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, UserSession userSession)
    {
        if (!(context.User.Identity?.IsAuthenticated ?? false))
        {
            // TODO: create problem
            return;
        }

        var clientApp = ((ClaimsIdentity)context.User.Identity).Claims
            .FirstOrDefault(x => x.Type == "client_id")
            ?.Value;

        userSession.UserName = context.Request.Headers["UserName"];
        if (userSession.UserName.IsEmpty)
        {
            // TODO: create problem
            return;
        }

        _logger.LogDebug("Some logging");
        await _next(context);
    }
}
