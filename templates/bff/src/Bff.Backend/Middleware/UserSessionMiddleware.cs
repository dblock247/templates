using Bff.Backend.Security;

namespace Bff.Backend.Middleware;

public class UserSessionMiddleware
{
    private readonly RequestDelegate _next;
    public UserSessionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserSession userSession, ILogger<UserSessionMiddleware> logger)
    {
        var playerId = context.User.Claims
            .FirstOrDefault(x => x.Type == "sub")
            ?.Value;

        userSession.Id = playerId;

        await _next(context);
    }
}
