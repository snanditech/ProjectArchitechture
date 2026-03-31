using Microsoft.Data.SqlClient;
using ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Database;

public sealed class SqlConnectionFactory(SqlDatabaseOptions options)
{
    public async Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            throw new InvalidOperationException("SQL connection string is not configured.");
        }

        var connection = new SqlConnection(options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
