namespace Bff.Backend.Services.Security;

public interface ITokenManager
{
    Task<string?> GetTokenAsync(string scope
        , CancellationToken ct = default);
}