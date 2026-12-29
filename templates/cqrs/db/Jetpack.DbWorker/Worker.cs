using System;
using System.Reflection;
using System.Threading.Tasks;
using DbUp;
#if (UseSqlServer)
using Microsoft.Data.SqlClient;
#endif
#if (UsePostgres || UsePostgres == null)
using Npgsql;
#endif

namespace Jetpack.DbWorker;

public class Worker
{
#if (UsePostgres || UsePostgres == null)
    public static async Task EnsureDatabaseExistsAsync(string masterConnectionString, string databaseName)
    {
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(masterConnectionString);
        var dataSource = dataSourceBuilder.Build();

        await using var connection = await dataSource.OpenConnectionAsync();
        connection.Open();
        await using var command = connection.CreateCommand();
        command.CommandText = $"""
           IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{databaseName}')
           BEGIN
               CREATE DATABASE [{databaseName}];
           END
           """;

        command.ExecuteNonQuery();
    }
#endif
#if (UseSqlServer)
    public static void EnsureDatabaseExistsAsync(string masterConnectionString, string databaseName)
    {
        using var connection = new SqlConnection(masterConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
           IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{databaseName}')
           BEGIN
               CREATE DATABASE [{databaseName}];
           END
           """;

        command.ExecuteNonQuery();
    }
#endif

    public static async Task<bool> ExecuteUpgrade(string connectionString, string databaseName)
    {
        await EnsureDatabaseExistsAsync(connectionString, databaseName);
        return await ExecuteUpgrade(connectionString);
    }

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
    public static async Task<bool> ExecuteUpgrade(string connectionString)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
    {
        // For development set a usersecret to your location for your development database like below
        //      "ConnectionString" : "Server=localhost; Integrated Security=true; Database=Db"
        Console.Write(connectionString);

        //EnsureDatabase.For.SqlDatabase(connectionString);
        var comparer = new FileComparer();
        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
            .WithExecutionTimeout(TimeSpan.FromSeconds(300))
            .WithScriptNameComparer(comparer)
            .LogToConsole()
            .Build();

        var result = upgrader.PerformUpgrade();
        if (!result.Successful)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(result.Error);
            Console.ResetColor();
            return false;
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Success!");
        Console.ResetColor();

        return true;
    }
}
