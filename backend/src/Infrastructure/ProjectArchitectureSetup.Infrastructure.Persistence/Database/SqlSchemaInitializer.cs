using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Database;

public sealed class SqlSchemaInitializer(
    SqlDatabaseOptions options,
    ILogger<SqlSchemaInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (!options.InitializeSchemaOnStartup)
        {
            logger.LogInformation("SQL schema initialization is disabled.");
            return;
        }

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            logger.LogWarning("SQL schema initialization skipped because the connection string is empty.");
            return;
        }

        var scriptsDirectory = Path.Combine(AppContext.BaseDirectory, "Scripts");
        if (!Directory.Exists(scriptsDirectory))
        {
            logger.LogWarning("SQL schema initialization skipped because script directory {ScriptsDirectory} was not found.", scriptsDirectory);
            return;
        }

        await using var connection = new SqlConnection(options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        foreach (var scriptPath in Directory.GetFiles(scriptsDirectory, "*.sql").OrderBy(static path => path, StringComparer.OrdinalIgnoreCase))
        {
            var script = await File.ReadAllTextAsync(scriptPath, cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = script;
            await command.ExecuteNonQueryAsync(cancellationToken);
            logger.LogInformation("Executed SQL initialization script {ScriptPath}.", scriptPath);
        }

        logger.LogInformation("SQL schema initialization completed successfully.");
    }
}
