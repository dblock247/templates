namespace Jetpack.Domain.Configuration;

public class ScalarConfig
{
    public const string SectionName = "Scalar";
    public required string AuthUrl { get; init; }
    public required string ClientId { get; init; }
    public required string ClientSecret { get; init; }
    public required string RedirectUrl { get; init; }
    public required List<string> Scopes { get; set; } = [];
}
