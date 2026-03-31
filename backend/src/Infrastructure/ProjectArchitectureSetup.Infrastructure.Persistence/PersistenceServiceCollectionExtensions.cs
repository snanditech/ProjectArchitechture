using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProjectArchitectureSetup.Application.Abstractions.Persistence;
using ProjectArchitectureSetup.Infrastructure.Persistence.Configuration;
using ProjectArchitectureSetup.Infrastructure.Persistence.Database;
using ProjectArchitectureSetup.Infrastructure.Persistence.Logging;
using ProjectArchitectureSetup.Infrastructure.Persistence.Repositories;

namespace ProjectArchitectureSetup.Infrastructure.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPersistenceInfrastructure(
        this IServiceCollection services,
        SqlDatabaseOptions options,
        DatabaseLogOptions databaseLogOptions)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(databaseLogOptions);

        services.AddSingleton(options);
        services.AddSingleton(databaseLogOptions);
        services.AddSingleton<SqlSchemaInitializer>();
        services.AddSingleton<SqlConnectionFactory>();
        services.AddScoped<IWorkItemRepository, WorkItemRepository>();

        if (databaseLogOptions.Enabled)
        {
            services.AddSingleton<IApplicationLogQueue, ApplicationLogQueue>();
            services.AddHostedService<DatabaseLogBackgroundService>();
            services.AddSingleton<ILoggerProvider, DatabaseLoggerProvider>();
        }

        return services;
    }
}
