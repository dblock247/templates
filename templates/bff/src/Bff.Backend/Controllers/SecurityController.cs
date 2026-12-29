using System.Text;
using Bff.Backend.Services.ImageGallery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Bff.Backend.Controllers;

[Authorize]
[ApiController]
[Route("bff/[controller]")]
public class SecurityController : ControllerBase
{
    private readonly IImageGallerySvc _svc;
    private readonly ILogger<SecurityController> _logger;

    public SecurityController(ILogger<SecurityController> logger)
    {
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        await LogIdentityInformationAsync();
        var images = await _svc.GetImagesAsync();

        return Ok(images.Value);
    }

    [AllowAnonymous]
    [HttpGet("user")]
    public async Task<IActionResult> GetUser()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        await LogIdentityInformationAsync();
        return Ok(new
        {
            name = User.Identity.Name
        });
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public async Task<IActionResult> Login([FromQuery] string? returnUrl)
    {
        var safeReturnUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl!
            : "/home";

        await LogIdentityInformationAsync();
        return Challenge(
            new AuthenticationProperties
            {
                RedirectUri = safeReturnUrl
            },
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    [AllowAnonymous]
    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        await LogIdentityInformationAsync();
        return SignOut(
            new AuthenticationProperties
            {
                RedirectUri = "/logged-out"
            },
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    private async Task LogIdentityInformationAsync()
    {
        // get the saved identity token
        var identityToken = await HttpContext
            .GetTokenAsync(OpenIdConnectParameterNames.IdToken);

        var accessToken = await HttpContext
            .GetTokenAsync(OpenIdConnectParameterNames.AccessToken);

        var refreshToken = await HttpContext
            .GetTokenAsync(OpenIdConnectParameterNames.RefreshToken);

        var sb = new StringBuilder();
        foreach (var claim in User.Claims)
        {
            sb.AppendLine(
                $"Claim type: {claim.Type} - Claim value: {claim.Value}");
        }

        // log token & claims
        _logger.LogInformation(
            "Identity token & user claims: \n{Token} \n{Value}", identityToken, sb);

        _logger.LogInformation(
            "Access token: \n{Token}", accessToken);

        _logger.LogInformation(
            "Refresh token: \n{Token}", refreshToken);
    }
}
