using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Jetpack.WebApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Jetpack.WebApi.Controllers;

[ApiController]
[ApiVersion("1")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AccountController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("login-cookie")]
    public async Task<IActionResult> LoginCookie([FromBody] Login model)
    {
        if (model.Username == "Londre" && model.Password == "test")
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, model.Username),
                new(ClaimTypes.Email, "londre.blocker@gmail.com"),
                new(ClaimTypes.Country, "United States")
            };

            var claimsIdentity = new ClaimsIdentity(claims
                , CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrinciple = new ClaimsPrincipal(claimsIdentity);

            var authProperties = new AuthenticationProperties
            {
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(20)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme
                , claimsPrinciple
                , authProperties);

            return Ok();
        }

        return BadRequest();
    }

    [HttpPost("login-jwt")]
    public async Task<IActionResult> LoginJwt([FromBody] Login model)
    {
        if (model.Username == "Londre" && model.Password == "test")
        {
            var securityKey = new SymmetricSecurityKey(
                Convert.FromBase64String(_configuration["Authentication:SecretForKey"]
                    ?? throw new KeyNotFoundException("SecretForKey not found or invalid")));

            var singingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new("sub", "1234"),
                new(ClaimTypes.GivenName, "Londre"),
                new(ClaimTypes.Surname, "Blocker"),
                new(ClaimTypes.Name, model.Username),
                new(ClaimTypes.Email, "londre.blocker@gmail.com"),
            };

            var jwtSecurityToken = new JwtSecurityToken(_configuration["Authentication:Issuer"]
                , _configuration["Authentication:Audience"]
                , claims
                , DateTime.UtcNow
                , DateTime.UtcNow.AddHours(1)
                , singingCredentials);

            var token = new JwtSecurityTokenHandler { MapInboundClaims = false }
                .WriteToken(jwtSecurityToken);

            return Ok(token);
        }

        return Unauthorized();
    }

    [Authorize]
    [HttpGet("logout-cookies")]
    public async Task<IActionResult> LogoutCookies()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    [Authorize]
    [HttpGet("logout-oidc")]
    public async Task LogoutOidc()
    {
        // Clears the local cookie
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // Redirects to the IDP linked to scheme
        // "OpenIdConnectDefaults.AuthenticationScheme" (oidc)
        // so it can clear its own session/cookie
        await HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
    }

    [Authorize]
    [HttpGet("ApiKey")]
    public async Task<ActionResult<string>> ApiKey()
    {
        return GenerateApiKey();
    }

    public string GenerateApiKey(int size = 64)
    {
        using (var rng = RandomNumberGenerator.Create())
        {
            var bytes = new byte[size];
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
