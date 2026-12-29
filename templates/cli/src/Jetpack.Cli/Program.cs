using Jetpack.Cli;
using Jetpack.Cli.Models;
using Microsoft.Extensions.Hosting;
using Oakton;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var logger = Log.ForContext<Program>();

try
{
    var host = Host.CreateApplicationBuilder(args)
        .BuildConfiguration()
        .ConfigureServices()
        .Build();

    logger.Information("Starting up");
    var executor = CommandExecutor.For(x =>
    {
        x.SetAppName("Jetpack.Cli");
        x.RegisterCommands(typeof(ICliMarker).Assembly);

        x.ConfigureRun = run =>
        {
            if (run.Input is not BaseInput input)
                return;

            input.Host = host;
        };
    });

    await executor.ExecuteAsync(args);
}
catch (Exception ex)
{
    logger.Fatal(ex, "Unhandled exception");
}
finally
{
    logger.Information("Shut down complete");
    await Log.CloseAndFlushAsync();
}
