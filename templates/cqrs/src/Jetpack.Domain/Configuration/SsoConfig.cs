namespace Jetpack.Domain.Configuration;

public class SsoConfig
{
    public const string SectionName = "Sso";
    public required string Audience { get; init; }
    public required string Authority { get; init; }
    public required string ClientId { get; init; }
    public required string ClientSecret { get; init; }
    public required bool IgnoreSslErrors { get; init; }
}
