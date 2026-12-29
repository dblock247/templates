using Jetpack.Application.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Jetpack.WebApi.Security.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ApiKeyFilter : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (!IsValidApiKey(context))
        {
            context.Result = new UnauthorizedResult();
        }
    }

    private bool IsValidApiKey(AuthorizationFilterContext context)
    {
        var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var apiKey = config.GetValue<string>("Authentication:ApiKey");

        if (apiKey.IsEmpty)
            throw new KeyNotFoundException("ApiKey not found in configuration.");

        if (!context.HttpContext.Request.Headers.TryGetValue("X-ApiKey", out var extractedApiKey))
        {
            if (!context.HttpContext.Request.Query.TryGetValue("X-ApiKey", out extractedApiKey))
            {
                return false;
            }
        }

        return apiKey!.Equals(extractedApiKey);
    }
}
