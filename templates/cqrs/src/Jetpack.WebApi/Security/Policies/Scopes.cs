namespace Jetpack.WebApi.Security.Policies;

public class Scopes
{
    private static readonly string[] ScalarKeys = [BaseAccess, AdminAccess];
    public const string BaseAccess = "jetpack-service";
    public const string AdminAccess = "jetpack-service-admin";
    public const string AuthenticatedUser = "authenticated-user";

    public static Dictionary<string, string> ScalarScopes
        => ApplicationScopes
            .Where(x => ScalarKeys.Contains(x.Key))
            .ToDictionary(x => x.Key, x => x.Value);

    public static readonly Dictionary<string, string> ApplicationScopes = new()
    {
        { BaseAccess, "Ability to call api endpoints for Jetpack Service" },
        { AdminAccess, "Access to the Admin api endpoints" }
    };
}
