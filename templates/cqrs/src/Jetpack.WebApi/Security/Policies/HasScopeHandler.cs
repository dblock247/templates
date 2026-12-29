using Microsoft.AspNetCore.Authorization;

namespace Jetpack.WebApi.Security.Policies;

public class HasScopeHandler : AuthorizationHandler<HasScopeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HasScopeRequirement requirement)
    {
        if (!context.User.HasClaim(x => x.Type == "scope" && x.Issuer == requirement.Issuer))
            return Task.CompletedTask;

        var scopes = context.User.FindAll(x => x.Type == "scope" && x.Issuer == requirement.Issuer);

        if (scopes.Any(x => x.Value == requirement.Scope))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
