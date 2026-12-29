namespace Bff.Backend.Configuration;

public class SsoConfig
{
    public const string SectionName = "SSO";
    public string Authority { get; init; } = null!;
    public string ClientName { get; init; } = null!;
    public string ClientSecret { get; init; } = null!;
    public bool IgnoreSslErrors { get; init; }
    public string ResponseType { get; init; } = null!;
    public string Scopes { get; init; } = null!;

}