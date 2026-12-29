using System.Security.Claims;
using Duende.IdentityServer.Extensions;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;

namespace Jetpack.Idp.Persistence.Services;

public class LocalUserProfileService : IProfileService
{
    private readonly ILocalUserService _localUserService;

    public LocalUserProfileService(ILocalUserService localUserService)
    {
        _localUserService = localUserService;
    }

    public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken ct)
    {
        var subjectId = context.Subject.GetSubjectId();
        var claims = await _localUserService.GetUserClaimsBySubjectAsync(subjectId, ct);

        context.AddRequestedClaims(claims
            .Select(x => new Claim(x.Type, x.Value)));
    }

    public async Task IsActiveAsync(IsActiveContext context, CancellationToken ct)
    {
        var subjectId = context.Subject.GetSubjectId();
        context.IsActive = await _localUserService.IsUserActiveAsync(subjectId, ct);
    }
}
