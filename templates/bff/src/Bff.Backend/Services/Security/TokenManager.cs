using Bff.Backend.Configuration;
using Duende.IdentityModel.Client;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Bff.Backend.Services.Security;

internal class TokenManager : ITokenManager
{
    private readonly SsoConfig _config;
    private readonly HttpClient _client;
    private readonly IMemoryCache _cache;

    public TokenManager(IOptionsMonitor<SsoConfig> config, HttpClient client, IMemoryCache cache)
    {
        _cache = cache;
        _config = config.CurrentValue;
        _client = client;
    }

    public async Task<string?> GetTokenAsync(string scope
        , CancellationToken ct = default)
    {
        if (_cache.TryGetValue(scope.ToLower(), out string? token))
        {
            return token;
        }

        var disco = await _client.GetDiscoveryDocumentAsync(_config.Authority, ct);
        if (disco.IsError)
            throw new ApplicationException(disco.Error);

        return await GetTokenAsync(disco.TokenEndpoint!, _config.ClientName, _config.ClientSecret, scope, ct);
    }

    private async Task<string?> GetTokenAsync(string endpoint
        , string clientName
        , string clientSecret
        , string scope
        , CancellationToken ct = default)
    {
        var request = new ClientCredentialsTokenRequest()
        {
            Address = endpoint,
            ClientId = clientName,
            ClientSecret = clientSecret,
            Scope = scope
        };
        var response = await _client.RequestClientCredentialsTokenAsync(request, ct);

        if (response.IsError) throw new ApplicationException(response.Error);
        _cache.Set(scope.ToLower(), response.AccessToken, DateTimeOffset.Now.AddMinutes(5));

        return response.AccessToken;
    }
}
