using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Jetpack.WebApi.Security.Transforms;

public class ClaimsTransformation : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var identity = principal.Identity as ClaimsIdentity;
        if (identity is null)
            return principal;

        var sub = identity.FindFirst("sub");
        if (sub is not null)
            identity.RemoveClaim(sub);

        var sid = identity.FindFirst("sid");
        if (sid is not null)
            identity.RemoveClaim(sid);

        var idp = identity.FindFirst("idp");
        if (idp is not null)
            identity.RemoveClaim(idp);

        return principal;
    }
}
