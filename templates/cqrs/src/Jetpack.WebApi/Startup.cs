using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json.Serialization;
using FluentValidation;
using Jetpack.Application;
using Jetpack.Application.Converters;
using Jetpack.Application.Settings;
using Jetpack.Infrastructure;
using Mapster;
using MapsterMapper;
using Serilog;
#if (UseWolverine)
using Wolverine;
#endif

namespace Jetpack.WebApi;

public static class Startup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder BuildConfiguration(string[]? args = null)
        {
            builder.Configuration.SetBasePath(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!)
                .AddJsonFile("appsettings.json", false, true)
                .AddJsonFile("appsettings.Serilog.json", false, true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
                .AddEnvironmentVariables();

            // adding user secrets back because service config will override them
            if (builder.Environment.IsDevelopment())
                builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly(), true);

            return builder;
        }

        public WebApplicationBuilder ConfigureServices()
        {
            builder.Services.AddLogging();

            builder.Services.AddScoped<UserSession>();
            builder.Services.AddScoped<IUserSession>(x => x.GetRequiredService<UserSession>());

            builder.Services.AddSerilog((context, configuration) => configuration
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithCorrelationId()
                .Enrich.WithCorrelationIdHeader()
                .Enrich.WithProperty("ApplicationName", typeof(Program).Assembly.GetName().Name!)
                .Enrich.WithProperty("Environment", builder.Environment)
                .Enrich.WithProperty("DebuggerAttached", Debugger.IsAttached));

            // add validators
            builder.Services.AddValidatorsFromAssemblyContaining<IApiMarker>(ServiceLifetime.Singleton, includeInternalTypes: true);

            TypeAdapterConfig.GlobalSettings.Scan(
                typeof(IApiMarker).Assembly
                , typeof(IApplicationMarker).Assembly
                , typeof(IInfrastructureMarker).Assembly);

            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            builder.AddApplication();
            builder.AddInfrastructure();

            builder.Services.AddSingleton(builder.Services);

            return builder;
        }
    }
}
