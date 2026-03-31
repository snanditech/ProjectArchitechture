using Microsoft.Extensions.DependencyInjection;
using ProjectArchitectureSetup.Application.Services;

namespace ProjectArchitectureSetup.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IWorkItemService, WorkItemService>();
        services.AddScoped<IAgentWorkspaceService, AgentWorkspaceService>();

        return services;
    }
}
