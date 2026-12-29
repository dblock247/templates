using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Oakton;

namespace Jetpack.Cli.Models;

public class BaseInput
{
    [IgnoreOnCommandLine]
    public IHost? Host { get; set; }
    private IServiceProvider? _serviceProvider;
    private IServiceScope? _serviceScope;

    public IConfiguration Configuration => Services.GetRequiredService<IConfiguration>();
    private IServiceScope ServiceScope => _serviceScope ??= Host!.Services.CreateScope();
    private IServiceProvider Services => _serviceProvider ??= ServiceScope.ServiceProvider;

    public T GetRequiredService<T>() where T : class
    {
        return Services!.GetRequiredService<T>();
    }
}
