using System;
using System.IO;
using System.Reflection;
using Jetpack.Application.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Jetpack.Infrastructure.Persistence;

internal class JetpackContextFactory : IDesignTimeDbContextFactory<JetpackContext>
{
    public JetpackContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var builder = new ConfigurationBuilder().SetBasePath(Path.Combine(Directory.GetCurrentDirectory()))
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        if (environment == "Development")
            builder.AddUserSecrets(Assembly.Load("Jetpack.WebApi"), optional: true);

        var configuration = builder.Build();
        var connectionString = configuration.GetConnectionString("DataContext");
        var optionsBuilder = new DbContextOptionsBuilder<JetpackContext>();

        var assembly = typeof(IInfrastructureMarker).GetTypeInfo().Assembly;
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly(assembly));

        var userSession = new UserSession { UserName = "Migrations" };
        return new JetpackContext(optionsBuilder.Options, userSession);
    }
}
