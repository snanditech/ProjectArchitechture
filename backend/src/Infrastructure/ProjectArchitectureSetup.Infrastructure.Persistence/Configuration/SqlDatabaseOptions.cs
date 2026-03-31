namespace ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;

public sealed class SqlDatabaseOptions
{
    public string ConnectionString { get; init; } = string.Empty;

    public bool InitializeSchemaOnStartup { get; init; }
}
