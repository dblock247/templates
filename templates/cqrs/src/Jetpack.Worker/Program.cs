using System;
#if (UseWolverine)
using JasperFx;
#endif
using Jetpack.Worker;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var logger = Log.ForContext<Program>();

try
{
    logger.Information("Starting up");
    var app = Host.CreateApplicationBuilder(args)
        .BuildConfiguration(args)
        .ConfigureServices()
        .Build();

#if (UseMediator || UseMediator == null)
    await app.RunAsync();
#endif
#if (UseWolverine)
    await app.RunJasperFxCommands(args);
#endif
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
