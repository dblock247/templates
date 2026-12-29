using System;
using System.Threading.Tasks;
using Flurl.Http;
using Jetpack.Application.Settings;
using Jetpack.DbWorker;
using Jetpack.Infrastructure.Persistence;
using Jetpack.Tests.Common.Helpers;
using Jetpack.WebApi.Tests.Integration.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Xunit;

[assembly: AssemblyFixture(typeof(ApiFixture))]
namespace Jetpack.WebApi.Tests.Integration.Fixtures;

/// <summary>
///
/// </summary>
/// <see href="https://www.youtube.com/watch?v=ssRE0pBNvpE"/>
/// <see href="https://www.youtube.com/watch?v=YtF0rzIYgEk"/>
public sealed class ApiFixture : WebApplicationFactory<IApiMarker>, IAsyncLifetime
{
    public IFlurlClient Client { get; }
    public IServiceScope Scope { get; }

    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage(Constants.PostgresImage)
        .WithDatabase("Jetpack")
        .Build();

    public ApiFixture()
    {
        Scope = Services.CreateScope();
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://localhost/api/v1/")
        });

        Client = new FlurlClient(client);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<JetpackContext>>();
            services.AddDbContext<JetpackContext>(options =>
            {
                options.EnableSensitiveDataLogging();
                options.UseNpgsql(_dbContainer.GetConnectionString());
            });

            services.RemoveAll<IUserSession>();
            services.AddScoped<UserSession>();
            services.AddScoped<IUserSession>(x => x.GetRequiredService<UserSession>());
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _dbContainer.StartAsync();
        await Worker.ExecuteUpgrade(_dbContainer.GetConnectionString());
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await base.DisposeAsync();
    }
}
