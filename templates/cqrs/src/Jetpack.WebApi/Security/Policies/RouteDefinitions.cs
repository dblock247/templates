//-:replacements:noEmit

using Jetpack.Gatekeeper.Models;
using Jetpack.Gatekeeper.Perimeter;

//+:replacements:noEmit

namespace Jetpack.WebApi.Security.Policies;

public class RouteDefinitions
{
    public static IReadOnlyCollection<Template> ClientProtectedRoutes
        => GateBuilder.CreateDefaultBuilder()
            .Deny("healtcheck")
            .Grant("WeatherForecast")
            .DenyAll()
            .Build();

    public static IReadOnlyCollection<Template> ScalarRoutes
        => GateBuilder.CreateDefaultBuilder()
            .Grant("scalar")
            .DenyAll()
            .Build();

    public static IReadOnlyCollection<Template> UserSessionRoutes
        => GateBuilder.CreateDefaultBuilder()
            .Deny("healtcheck")
            .GrantAll()
            .Build();
}
