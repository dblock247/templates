using Bff.Backend.Services.ImageGallery.Models;
using Bff.Backend.Services.Security;
using FluentResults;
using Flurl.Http;
using Flurl.Http.Configuration;
using Jetpack.Results.Extensions;
using Microsoft.Extensions.Caching.Memory;

namespace Bff.Backend.Services.ImageGallery;

internal class ImageGallerySvc : IImageGallerySvc
{
    private const string Scope = "";
    private readonly ITokenManager _tokenManager;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ImageGallerySvc> _logger;
    private readonly IFlurlClient _client;

    public ImageGallerySvc(IFlurlClientCache clients
        , ITokenManager tokenManager
        , IMemoryCache cache
        , ILogger<ImageGallerySvc> logger)
    {
        _tokenManager = tokenManager;
        _cache = cache;
        _logger = logger;

        _client = clients.GetOrAdd("image-gallery", "https://localhost:7075");
    }

    public async Task<Result<List<Image>>> GetImagesAsync(CancellationToken ct = default)
    {
        try
        {
            var token = await _tokenManager.GetTokenAsync(Scope, ct);
            var response = await _client
                .WithOAuthBearerToken(token)
                .Request("api/images")
                .GetJsonAsync<List<Image>>(cancellationToken: ct);

            return response;
        }
        catch (FlurlHttpException x)
        {
            _logger.LogError(x, "{Message}" , x.Message);
            return await x.ToResult<List<Image>>();
            throw;
        }
    }
}
