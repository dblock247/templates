using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using Dumpify;
using Jetpack.WebApi.Security;
using Jetpack.WebApi.Security.Filters;
using Mediator;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Weather = Jetpack.Application.Features.Weather;

namespace Jetpack.WebApi.Controllers;

[ApiController]
[ApiVersion("1")]
[Route("api/v{version:apiVersion}/[controller]")]
// [Authorize(Policy = Policies.AdminAccess)]
[Authorize]
public class WeatherForecastController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(IMediator mediator, ILogger<WeatherForecastController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public async Task<IEnumerable<Weather.Get.Response>> Get()
    {
        await LogIdentityInformation();
        var request = new Weather.Get.Request();
        var response = await _mediator.Send(request);

        return response;
    }

    public async Task LogIdentityInformation()
    {
        var token = await HttpContext.GetTokenAsync(OpenIdConnectParameterNames.IdToken);
        var auth = new Auth(token!);

        var sb = new StringBuilder();
        foreach (var claim in User.Claims)
        {
            sb.AppendLine(
                $"Claim type: {claim.Type} - Claim value: {claim.Value}");

            auth.Claims.Add($"Claim type: {claim.Type} - Claim value: {claim.Value}");
        }

        _logger.LogInformation("Identity token & user claims: \n{Token}", token);
        auth.Dump();
    }
}

public class Auth
{
    public required string Token { get; set; }
    public List<string> Claims { get; set; } = [];

    public Auth()
    {

    }

    [SetsRequiredMembers]
    public Auth(string token) => Token = token;
}
