using System.Net;
using System.Text.Json.Serialization;
using Jetpack.Application.Converters;
using Jetpack.Domain.Configuration;
//-:replacements:noEmit
using Jetpack.Results;
//+:replacements:noEmit
using Jetpack.WebApi.Security.OpenApi;
using Jetpack.WebApi.Security.Policies;
using Jetpack.WebApi.Security.Transforms;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using IPNetwork = System.Net.IPNetwork;

namespace Jetpack.WebApi;

public static class StartupExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplication ConfigureSecurity(string[]? args = null)
        {
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
                    options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
                });

            builder.Services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            });

            builder.Services.AddVersionedApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.SubstituteApiVersionInUrl = true;
            });

            builder.AddApiVersions();

            builder.Services.AddHealthChecks();
            builder.Services.AddHttpContextAccessor();

            // clear out the default/outdated claim mappings.
            JsonWebTokenHandler.DefaultInboundClaimTypeMap.Clear();

            var ssoConfig = builder.Configuration.GetSection("Sso").Get<SsoConfig>()!;
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            }).AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.Authority = ssoConfig.Authority;
                options.ClientId = ssoConfig.ClientId;
                options.ClientSecret = ssoConfig.ClientSecret;
                options.ResponseType = "code";
                // options.Scope.Add("openid"); // this is requested automatically
                // options.Scope.Add("profile"); // this is requested automatically
                // options.CallbackPath = new PathString("signin-oidc"); // default value
                // SignedOutCallbackPath: default = host:port/signout-callback-oidc
                // Must match with the post logout redirect URI at IDP client config if
                // you want to automatically return to the application after logging out
                // of IdentityServer.
                // To change, set SignedOutCallbackPath
                // e: SignedOutCallbackPath = "pathaftersignout"
                options.SaveTokens = true;
                options.GetClaimsFromUserInfoEndpoint = true;
                options.ClaimActions.Remove("aud");
                options.ClaimActions.DeleteClaim("sid");
                options.ClaimActions.DeleteClaim("idp");
                options.Scope.Add("roles");
                options.Scope.Add("jetpack.technologies.fullaccess");
                options.ClaimActions.MapJsonKey("role", "role");
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "given_name",
                    RoleClaimType = "role"
                };

                // options.MapInboundClaims = false;
            });

            builder.Services.AddAuthorization(options =>
            {
                // default policy
                options.AddPolicy("access", x => x.RequireAuthenticatedUser());

                options.AddPolicy("user", x
                    => x.RequireAuthenticatedUser()
                        .RequireRole("admin"));
            });

            builder.Services.AddSingleton<IAuthorizationHandler, HasScopeHandler>();
            builder.Services.AddTransient<IClaimsTransformation, ClaimsTransformation>();

            return builder.Build();
        }

        private void AddApiVersions()
        {
            string[] versions = ["1.0"];
            foreach (var version in versions)
            {
                builder.Services.AddOpenApi($"v{version}", options =>
                {
                    options.AddDocumentTransformer<DocumentTransformer>();
                    options.AddOperationTransformer<OperationTransformer>();
                    options.AddSchemaTransformer<SchemaTransformer>();
                    options.AddScalarTransformers();
                    options.ShouldInclude = (description) =>
                    {
                        var apiVersion = description.GetApiVersion();
                        return $"{apiVersion.MajorVersion}.{apiVersion.MinorVersion ?? 0}" == version;
                    };
                });
            }
        }
    }

    extension(WebApplication app)
    {
        public WebApplication ConfigurePipeline()
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler();
                app.UseHsts();
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.MapScalarApiReference("swagger");
            }

            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                string[] versions = ["1.0"];
                var documents = versions
                    .Select(version
                        => new ScalarDocument($"v{version}", $"Jetpack Service {version}"));

                var scalarConfig = app.Configuration.GetSection("Scalar").Get<ScalarConfig>()!;
                options.WithTitle("Client Service")
                    .AddDocuments(documents)
                    .WithTheme(ScalarTheme.Default)
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                    .AddPreferredSecuritySchemes("Bearer")
                    .AddOAuth2Flows("Bearer", flows =>
                    {
                        flows.AuthorizationCode = new AuthorizationCodeFlow
                        {
                            ClientId = scalarConfig.ClientId,
                            AuthorizationUrl = $"{scalarConfig.AuthUrl}/connect/authorize",
                            TokenUrl = $"{scalarConfig.AuthUrl}/connect/token",
                            ClientSecret = scalarConfig.ClientSecret,
                            SelectedScopes = scalarConfig.Scopes,
                            RedirectUri = scalarConfig.RedirectUrl,
                            Pkce = Pkce.Sha256,
                            CredentialsLocation = CredentialsLocation.Header
                        };

                        flows.ClientCredentials = new ClientCredentialsFlow
                        {
                            ClientId = scalarConfig.ClientId,
                            ClientSecret = scalarConfig.ClientSecret,
                            TokenUrl = $"{scalarConfig.AuthUrl}/connect/token",
                            SelectedScopes = scalarConfig.Scopes
                        };
                    });
            });


            // TODO: find out if this is necessary.
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
                KnownIPNetworks =
                {
                    // new IPNetwork(IPAddress.Loopback, 0),
                    // new IPNetwork(IPAddress.Parse("172.0.0.0"), 8),
                   new IPNetwork(IPAddress.Any, 0)
                }
            });

            // Configure the HTTP request pipeline.
            app.UseExceptionHandler(app.Environment.IsDevelopment() ? "/error-local-development" : "/error");

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
//-:replacements:noEmit
            app.UseJetpackResults();
//+:replacements:noEmit

            app.MapControllers();
            app.MapHealthChecks("/api/v1/health");

            return app;
        }

        public void ConfigureMiddleware()
        {

        }
    }
}
