using Jetpack.Domain.Configuration;
using Jetpack.WebApi.Security.Policies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

namespace Jetpack.WebApi.Security.OpenApi;

public class DocumentTransformer : IOpenApiDocumentTransformer
{
    private readonly IAuthenticationSchemeProvider _provider;

    public DocumentTransformer(IAuthenticationSchemeProvider provider)
    {
        _provider = provider;
    }

    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info.Version = context.DocumentName;
        document.Info.Title = "Jetpack Service";
        document.Info.Description = $"API methods for Jetpack Service version {context.DocumentName}";

        var schemes = await _provider.GetAllSchemesAsync();
        if (schemes.All(x => x.Name != "Bearer"))
        {
            var ssoConfig = context.ApplicationServices.GetRequiredService<IOptionsMonitor<SsoConfig>>();
            var securitySchemes = new Dictionary<string, IOpenApiSecurityScheme>
            {
                ["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Description = "SSO Authentication",
                    Scheme = "bearer", // "bearer" refers to the header name here
                    In = ParameterLocation.Header,
                    BearerFormat = "Json Web Token",
                    Flows = new OpenApiOAuthFlows
                    {
                        Implicit = new OpenApiOAuthFlow
                        {
                            // Scopes = Scopes.ScalarScopes,
                            Scopes = new Dictionary<string, string>
                            {
                                { "openid", "sgs" },
                                { "profile", "sgsgs" }
                            },
                            AuthorizationUrl = new Uri($"{ssoConfig.CurrentValue.Authority}/connect/authorize"),
                            TokenUrl = new Uri($"{ssoConfig.CurrentValue.Authority}/connect/token")
                        }
                    }
                }
            };

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes = securitySchemes;
        }
    }
}
