using Bff.Backend;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var logger = Log.ForContext<Program>();

try
{
    logger.Information("Starting up");
    var app = WebApplication.CreateBuilder(args)
        .BuildConfiguration(args)
        .ConfigureServices()
        .ConfigurePipeline();

    await app.RunAsync();
}
finally
{
    logger.Information("Shut down complete");
    await Log.CloseAndFlushAsync();
}
