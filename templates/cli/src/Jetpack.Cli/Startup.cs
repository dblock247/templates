using System.Diagnostics;
using System.Reflection;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Jetpack.Cli;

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

            // add mediator
            builder.Services.AddMediator(options
                => options.ServiceLifetime = ServiceLifetime.Scoped);

            builder.Services.AddValidatorsFromAssemblyContaining<ICliMarker>(ServiceLifetime.Singleton, includeInternalTypes: true);

            TypeAdapterConfig.GlobalSettings.Scan(
                typeof(ICliMarker).Assembly);

            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            return builder;
        }
    }
}
