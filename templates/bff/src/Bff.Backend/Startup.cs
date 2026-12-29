using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bff.Backend.Configuration;
using Bff.Backend.Converters;
using Bff.Backend.Flurl;
using Bff.Backend.Middleware;
using Bff.Backend.Proxy;
using Bff.Backend.Security;
using Duende.IdentityModel;
using FluentValidation;
using Flurl.Http;
using Flurl.Http.Configuration;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Yarp.ReverseProxy.Configuration;

namespace Bff.Backend;

public static class Startup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder BuildConfiguration(string[] args)
        {
            builder.Configuration.SetBasePath(Path.GetDirectoryName(Assembly.GetExecutingAssembly()?.Location)!)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Proxy.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Serilog.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true,
                    reloadOnChange: true)
                .AddJsonFile("appsettings.ServiceConfig.json", optional: true, reloadOnChange: true);

            if (builder.Environment.IsDevelopment())
                builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly(), optional: false);

            builder.Configuration.AddEnvironmentVariables();

            return builder;
        }

        public WebApplication ConfigureServices()
        {
            builder.Services.AddHealthChecks();
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
                    options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
                });

            builder.Services
                .Configure<FormOptions>(options => options.MultipartBodyLengthLimit = int.MaxValue);

            builder.Services.AddLogging();

            builder.Services.AddValidatorsFromAssemblyContaining<IBackendMarker>(ServiceLifetime.Singleton
                , includeInternalTypes: true);

            builder.Services.AddSerilog((context, configuration) => configuration.ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ApplicationName", typeof(Program).Assembly.GetName().Name!)
                .Enrich.WithProperty("Environment", builder.Environment)
                .Enrich.WithProperty("DebuggerAttached", Debugger.IsAttached));

            TypeAdapterConfig.GlobalSettings.Scan(
                typeof(IBackendMarker).Assembly);

            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            builder.Services.AddSingleton(builder.Services);

            builder.Services.AddSingleton<IProxyConfigProvider, ServiceConfigProvider>();
            builder.Services.AddOpenApi();

            builder.Services.AddScoped<UserSession>();
            builder.Services.AddScoped<IUserSession>(x => x.GetRequiredService<UserSession>());

            builder.Services.AddHttpForwarder();
            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
                .AddTransformFactory<MyTransformFactory>()
                .AddConfigFilter<YarpFilter>()
                .AddTransforms<YarpTransform>();

            // JsonWebTokenHandler.DefaultInboundClaimTypeMap.Clear();
            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
                }).AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    // options.AccessDeniedPath = "/logged-out";
                })
                .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
                {
                    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.Authority = "https://localhost:5001";
                    options.ClientId = "bff.backend";
                    options.ClientSecret = "Secret";
                    options.ResponseType = "code";
                    // options.Scope.Add("openid"); // default
                    // options.Scope.Add("profile"); // default
                    // options.CallbackPath = new PathString("signin-oidc"); //default
                    options.SignedOutCallbackPath = "/signout-callback-oidc";
                    options.SignedOutRedirectUri = "logged-out";
                    options.SaveTokens = true;
                    options.GetClaimsFromUserInfoEndpoint = true;
                    // options.ClaimActions.Remove("aud");
                    options.ClaimActions.DeleteClaim("aud");
                    options.ClaimActions.DeleteClaim("sid");
                    options.ClaimActions.DeleteClaim("idp");
                    options.Scope.Add("roles");
                    // options.Scope.Add("jetpack.technologies.fullaccess");
                    options.Scope.Add("jetpack.technologies.read");
                    options.Scope.Add("jetpack.technologies.write");
                    options.Scope.Add("country");
                    options.Scope.Add("offline_access");
                    options.ClaimActions.MapJsonKey("role", "role");
                    options.ClaimActions.MapUniqueJsonKey("country", "country");
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        NameClaimType = "given_name",
                        RoleClaimType = "role"
                    };
                });

            builder.Services.AddLogging();
            return builder.Build();
        }
    }

    extension(WebApplication app)
    {
        public WebApplication ConfigurePipeline()
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.MapOpenApi();
            }

            // Configure the HTTP request pipeline.
            app.UseExceptionHandler(app.Environment.IsDevelopment() ? "/error-local-development" : "/error");

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseWhen(
                context => context.Request.Path.StartsWithSegments("/api"),
                builder => builder.UseMiddleware<UserSessionMiddleware>());

           //   app.MapGet("/bff/user", (ClaimsPrincipal user) =>
           //     user.Identity?.IsAuthenticated == true
           //         ? Results.Ok(new { name = user.Identity.Name })
           //         : Results.StatusCode(StatusCodes.Status401Unauthorized))
           //     .AllowAnonymous();
           //
           // app.MapGet("/bff/login", (string? returnUrl) =>
           //     Results.Challenge(
           //         new AuthenticationProperties { RedirectUri = returnUrl ?? "/home" },
           //         [OpenIdConnectDefaults.AuthenticationScheme]))
           //     .AllowAnonymous();
           //
           //  app.MapGet("/bff/logout", () =>
           //     Results.SignOut(
           //         new AuthenticationProperties
           //         {
           //             RedirectUri = "/logged-out"
           //         },
           //         [
           //             CookieAuthenticationDefaults.AuthenticationScheme,
           //             OpenIdConnectDefaults.AuthenticationScheme
           //         ]))
           //     .AllowAnonymous();

            app.MapControllers();
            app.MapHealthChecks("/bff/healthcheck");

            app.MapReverseProxy(builder =>
            {
                builder.Use(MyCustomProxyStep);
                builder.UseMiddleware<CustomMiddleware>();
                builder.UseSessionAffinity();
                builder.UseLoadBalancing();
            });

            app.MapFallbackToFile("index.html");

            return app;
        }
    }

    /// <summary>
    /// Custom proxy step that filters destinations based on a header in the inbound request
    /// Looks at each destination metadata, and filters in/out based on their debug flag and the inbound header
    /// </summary>
    static Task MyCustomProxyStep(HttpContext context, Func<Task> next)
    {
        // // Can read data from the request via the context
        // var useDebugDestinations = context.Request.Headers.TryGetValue(DEBUG_HEADER, out var headerValues) && headerValues.Count == 1 && headerValues[0] == DEBUG_VALUE;
        //
        // // The context also stores a ReverseProxyFeature which holds proxy specific data such as the cluster, route and destinations
        // var availableDestinationsFeature = context.Features.Get<IReverseProxyFeature>();
        // var filteredDestinations = new List<DestinationState>();
        //
        // // Filter destinations based on criteria
        // foreach (var d in availableDestinationsFeature.AvailableDestinations)
        // {
        //     //Todo: Replace with a lookup of metadata - but not currently exposed correctly here
        //     if (d.DestinationId.Contains("debug") == useDebugDestinations) { filteredDestinations.Add(d); }
        // }
        // availableDestinationsFeature.AvailableDestinations = filteredDestinations;

        // Important - required to move to the next step in the proxy pipeline
        return next();
    }

    extension(IServiceCollection services)
    {
        private IServiceCollection ConfigureHttpClients(IConfiguration configuration)
{
    var ssoConfig = configuration.GetSection("SSO").Get<SsoConfig>()!;
    services.AddSingleton(sp => new FlurlClientCache()
        .WithDefaults(builder =>
        {
            builder.EventHandlers.Add((FlurlEventType.BeforeCall
                , new BeforeCallHandler(sp.GetRequiredService<ILogger<BeforeCallHandler>>()
                    , sp.GetRequiredService<IHostEnvironment>())));
            builder.EventHandlers.Add((FlurlEventType.AfterCall
                , new AfterCallHandler(sp.GetRequiredService<ILogger<AfterCallHandler>>()
                    , sp.GetRequiredService<IHostEnvironment>())));
            builder.EventHandlers.Add((FlurlEventType.OnRedirect
                , new RedirectCallHandler(sp.GetRequiredService<ILogger<RedirectCallHandler>>()
                    , sp.GetRequiredService<IHostEnvironment>())));
            builder.EventHandlers.Add((FlurlEventType.OnError
                , new ErrorCallHandler(sp.GetRequiredService<ILogger<ErrorCallHandler>>()
                    , sp.GetRequiredService<IHostEnvironment>())));
            builder.WithHeader("Username", "DocOcrService");
            builder.ConfigureInnerHandler(config =>
            {
                if (!ssoConfig.IgnoreSslErrors) return;
                config.ClientCertificateOptions = ClientCertificateOption.Manual;
                config.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            });

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            builder.Settings.JsonSerializer = new DefaultJsonSerializer(options);
        })
    );

    // var httpBuilder = services.AddHttpClient<TokenManager>();
    // if (!ssoConfig.IgnoreSslErrors)
    //     return services;

    // httpBuilder.ConfigurePrimaryHttpMessageHandler(_ => new HttpClientHandler
    // {
    //     ClientCertificateOptions = ClientCertificateOption.Manual,
    //     ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    // });

    return services;
}

    }
}
