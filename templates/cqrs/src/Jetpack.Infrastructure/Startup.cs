using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Flurl.Http;
using Flurl.Http.Configuration;
using Jetpack.Application.Converters;
using Jetpack.Application.Extensions;
using Jetpack.Application.Services;
using Jetpack.Domain.Configuration;
using Jetpack.Infrastructure.Flurl;
using Jetpack.Infrastructure.Persistence;
using Jetpack.Infrastructure.Services.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jetpack.Infrastructure;

public static class Startup
{
    extension(IHostApplicationBuilder builder)
    {
        public IHostApplicationBuilder AddInfrastructure()
        {
            // add configuration
            builder.AddConfiguration();

            // add validators
            builder.Services.AddValidatorsFromAssemblyContaining<IInfrastructureMarker>(ServiceLifetime.Singleton, includeInternalTypes: true);

            // add caching
            builder.Services.AddMemoryCache();

            // configure http clients
            builder.ConfigureHttpClient();

            // add persistence
            builder.AddPersistence();

            return builder;
        }

        private IHostApplicationBuilder AddPersistence()
        {
            // add database context
            builder.Services.AddDbContext<JetpackContext>(options =>
            {
                options.EnableSensitiveDataLogging(builder.Environment.IsDevelopment());
                var connectionString = builder.Configuration.GetConnectionString("Jetpack");
#if (UsePostgres || UsePostgres == null)
                options.UseNpgsql(connectionString);
#endif
#if (UseSqlServer)
                options.UseSqlServer(connectionString);
#endif
            });

            // add validators
            builder.Services.AddValidatorsFromAssemblyContaining<IInfrastructureMarker>(ServiceLifetime.Singleton, includeInternalTypes: true);

            return builder;
        }

        private IHostApplicationBuilder AddConfiguration()
        {
            builder.Services.AddOptions<EndpointsConfig>()
                .BindConfiguration(EndpointsConfig.SectionName)
                .ValidateFluently()
                .ValidateOnStart();

            builder.Services.AddOptions<ScalarConfig>()
                .BindConfiguration(ScalarConfig.SectionName)
                .ValidateFluently()
                .ValidateOnStart();

            builder.Services.AddOptions<SsoConfig>()
                .BindConfiguration(SsoConfig.SectionName)
                .ValidateFluently()
                .ValidateOnStart();

            return builder;
        }

        private IHostApplicationBuilder ConfigureHttpClient()
        {
            var ssoConfig = builder.Configuration.GetSection("SSO").Get<SsoConfig>()!;
            builder.Services.AddSingleton(sp => new FlurlClientCache()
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
                    builder.WithHeader("Username", "Jetpack");
                    builder.ConfigureInnerHandler(config =>
                    {
                        if (!ssoConfig.IgnoreSslErrors) return;
                        config.ClientCertificateOptions = ClientCertificateOption.Manual;
                        config.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                    });

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters =
                        {
                            new JsonStringEnumConverter(),
                            new DateOnlyJsonConverter(),
                            new TimeOnlyJsonConverter()
                        }
                    };

                    builder.Settings.JsonSerializer = new DefaultJsonSerializer(options);
                })
            );

            var httpBuilder = builder.Services.AddHttpClient<TokenManager>();
            if (!ssoConfig.IgnoreSslErrors)
                return builder;

            httpBuilder.ConfigurePrimaryHttpMessageHandler(_ => new HttpClientHandler
            {
                ClientCertificateOptions = ClientCertificateOption.Manual,
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            });

            return builder;
        }
    }
}
