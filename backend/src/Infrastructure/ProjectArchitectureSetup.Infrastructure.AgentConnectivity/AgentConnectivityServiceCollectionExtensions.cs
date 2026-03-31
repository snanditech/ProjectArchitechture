using Microsoft.Extensions.DependencyInjection;
using ProjectArchitectureSetup.Application.Abstractions.Agents;
using ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Configuration;
using ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Services;

namespace ProjectArchitectureSetup.Infrastructure.AgentConnectivity;

public static class AgentConnectivityServiceCollectionExtensions
{
    public static IServiceCollection AddAgentConnectivityInfrastructure(
        this IServiceCollection services,
        McpServerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        services.AddSingleton(options);
        services.AddHttpClient<IMcpServerClient, McpServerClient>((_, client) =>
        {
            if (!string.IsNullOrWhiteSpace(options.BaseUrl))
            {
                client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
            }

            client.Timeout = TimeSpan.FromSeconds(Math.Clamp(options.TimeoutSeconds, 5, 300));
        });

        return services;
    }
}
