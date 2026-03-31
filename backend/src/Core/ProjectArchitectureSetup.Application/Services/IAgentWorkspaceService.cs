using ProjectArchitectureSetup.Application.DTOs;

namespace ProjectArchitectureSetup.Application.Services;

public interface IAgentWorkspaceService
{
    Task<McpServerOverviewResponse> GetServerOverviewAsync(CancellationToken cancellationToken);

    Task<IReadOnlyCollection<McpToolDefinitionResponse>> GetToolCatalogAsync(CancellationToken cancellationToken);

    Task<InvokeToolResponse> InvokeToolAsync(InvokeToolRequest request, CancellationToken cancellationToken);
}
