using Bff.Backend.Services.ImageGallery.Models;
using FluentResults;

namespace Bff.Backend.Services.ImageGallery;

public interface IImageGallerySvc
{
    Task<Result<List<Image>>> GetImagesAsync(CancellationToken ct = default);
}