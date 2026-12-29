//-:replacements:noEmit
using Jetpack.Gatekeeper.Models;
using Jetpack.Gatekeeper.Perimeter;
//+:replacements:noEmit
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace Jetpack.WebApi.Extensions;

public static class RouteMatchExtensions
{
    extension(ApiDescription description)
    {
        public bool IsMatch(IEnumerable<Template> routes)
        {
            return Bouncer.IsAllowed(description.RelativePath!, description.HttpMethod! , routes);
        }
    }
}
