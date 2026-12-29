using Microsoft.AspNetCore.Authorization;

namespace Bff.Backend.Security;

public static class Policies
{
    public static AuthorizationPolicy CanGetData()
    {
        return new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireClaim("country", "us")
            .RequireRole("PayingUser")
            .Build();
    }
}
