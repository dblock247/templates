using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace Bff.Backend.Proxy;

public class YarpTransform : ITransformProvider
{
    public void ValidateRoute(TransformRouteValidationContext context)
    {
        // // Check all routes for a custom property and validate the associated transform data.
        // if (context.Route.Metadata?.TryGetValue("CustomMetadata", out var value) ?? false)
        // {
        //     if (string.IsNullOrEmpty(value))
        //     {
        //         context.Errors.Add(new ArgumentException("A non-empty CustomMetadata value is required"));
        //     }
        // }
    }

    public void ValidateCluster(TransformClusterValidationContext context)
    {
        // // Check all clusters for a custom property and validate the associated transform data.
        // if (context.Cluster.Metadata?.TryGetValue("CustomMetadata", out var value) ?? false)
        // {
        //     if (string.IsNullOrEmpty(value))
        //     {
        //         context.Errors.Add(new ArgumentException("A non-empty CustomMetadata value is required"));
        //     }
        // }
    }

    /***
     * This is where you can alter the request dynamically.
     */
    public void Apply(TransformBuilderContext transformBuildContext)
    {
        transformBuildContext.AddRequestTransform(async context =>
        {
            // custom handling for some routes.
            Func<RequestTransformContext, Task> getTokenAsync = context.HttpContext.Request switch
            {
                { Path: var path } when path.StartsWithSegments("/user") => SetAccessTokenAsync,
                { Path: var path } when path.StartsWithSegments("/weeklypicks") => SetAccessTokenAsync,
                { Path: var path } when path.StartsWithSegments("/func") => SetApiKeyAsync,
                _ => SetPassthroughAsync,
            };

            await getTokenAsync(context);
        });

        // Check all routes for a custom property and add the associated transform.
        if ((transformBuildContext.Route.Metadata?.TryGetValue("CustomMetadata", out var value) ?? false)
            || (transformBuildContext.Cluster?.Metadata?.TryGetValue("CustomMetadata", out value) ?? false))
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("A non-empty CustomMetadata value is required");
            }

            transformBuildContext.AddRequestTransform(transformContext =>
            {
                transformContext.ProxyRequest.Options.Set(new HttpRequestOptionsKey<string>("CustomMetadata"), value);
                return default;
            });
        }
    }

    private async Task SetAccessTokenAsync(RequestTransformContext context)
    {
        Console.WriteLine("Get Weekly Picks Override");
        // var token = await context.HttpContext
        //     .GetTokenAsync(OpenIdConnectParameterNames.AccessToken);

        var token = await context.HttpContext.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectParameterNames.AccessToken);

        context.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task SetIdTokenAsync(RequestTransformContext context)
    {
        Console.WriteLine("Get Weekly Picks Override");
        var token = await context.HttpContext
            .GetTokenAsync(OpenIdConnectParameterNames.IdToken);

        context.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task SetApiKeyAsync(RequestTransformContext context)
    {
        Console.WriteLine("Get Weekly Picks Override");
        var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var key = config.GetValue<string?>("Functions:Key");

        context.ProxyRequest.Headers.Add("x-functions-key", key);
    }

    private async Task<string> SetPassthroughAsync(RequestTransformContext context)
    {
        Console.WriteLine("Get Weekly Picks Override");

        return string.Empty;
    }
}
