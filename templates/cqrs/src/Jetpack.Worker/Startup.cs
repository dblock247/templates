using System.Diagnostics;
using System.IO;
using System.Reflection;
using FluentValidation;
using Jetpack.Application;
using Jetpack.Infrastructure;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Jetpack.Worker;

public static class Startup
{
    extension(HostApplicationBuilder builder)
    {
        public HostApplicationBuilder BuildConfiguration(string[]? args = null)
        {
            builder.Configuration.SetBasePath(Path.GetDirectoryName(Assembly.GetExecutingAssembly()?.Location)!)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Serilog.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true,
                    reloadOnChange: true)
                .AddJsonFile("appsettings.ServiceConfig.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            // adding user secrets back because service config will override them
            if (builder.Environment.IsDevelopment())
                builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true);

            return builder;
        }

        public HostApplicationBuilder ConfigureServices()
        {
            builder.Services.AddLogging();

            builder.Services.AddSerilog((context, configuration) => configuration
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ApplicationName", typeof(Program).Assembly.GetName().Name!)
                .Enrich.WithProperty("Environment", builder.Environment)
                .Enrich.WithProperty("DebuggerAttached", Debugger.IsAttached));

            builder.Services.AddValidatorsFromAssemblyContaining<IApplicationMarker>(ServiceLifetime.Singleton, includeInternalTypes: true);

            TypeAdapterConfig.GlobalSettings.Scan(
                typeof(IWorkerMarker).Assembly
                , typeof(IApplicationMarker).Assembly
                , typeof(IInfrastructureMarker).Assembly);

            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            builder.AddApplication();
            builder.AddInfrastructure();

            return builder;
        }
    }
}
