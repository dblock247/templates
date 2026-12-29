using System;
using Jetpack.DbWorker;
using Microsoft.Extensions.Configuration;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var logger = Log.ForContext<Program>();

try
{
    logger.Information("Starting up");
    var config = new ConfigurationBuilder()
        .AddEnvironmentVariables()
        .AddUserSecrets(typeof(Program).Assembly, true)
        .Build();

    // For development set a user secrets to your location for your development database like below
    var connectionString = config.GetConnectionString("Jetpack");
    if (connectionString is null)
        throw new ArgumentException($"Invalid Connection String: {connectionString}");

    var result = await Worker.ExecuteUpgrade(connectionString);
    return result ? 0 : -1;
}
catch (Exception ex)
{
    logger.Fatal(ex, "Unhandled exception");
    return -1;
}
finally
{
    logger.Information("Shut down complete");
    await Log.CloseAndFlushAsync();
}
