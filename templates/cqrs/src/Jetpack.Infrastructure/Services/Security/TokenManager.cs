using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Client;
using Jetpack.Application.Services.Security;
using Jetpack.Domain.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Jetpack.Infrastructure.Services.Security;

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

    public async Task<string?> GetTokenAsync(string scope, CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(scope.ToLower(), out var token))
        {
            return (string?)token;
        }

        var disco = await _client.GetDiscoveryDocumentAsync(_config.Authority, cancellationToken);

        if (disco.IsError) throw new ApplicationException(disco.Error);

        return await GetTokenAsync(disco.TokenEndpoint!, _config.ClientId, _config.ClientSecret, scope,
            cancellationToken);
    }

    private async Task<string?> GetTokenAsync(string endpoint, string clientName, string clientSecret, string scope, CancellationToken cancellationToken = default)
    {
        var request = new ClientCredentialsTokenRequest()
        {
            Address = endpoint,
            ClientId = clientName,
            ClientSecret = clientSecret,
            Scope = scope
        };
        var response = await _client.RequestClientCredentialsTokenAsync(request, cancellationToken);

        if (response.IsError) throw new ApplicationException(response.Error);
        _cache.Set(scope.ToLower(), response.AccessToken, DateTimeOffset.Now.AddMinutes(5));

        return response.AccessToken;
    }
}
