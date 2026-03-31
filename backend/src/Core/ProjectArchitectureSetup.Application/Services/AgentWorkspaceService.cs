using ProjectArchitectureSetup.Application.Abstractions.Agents;
using ProjectArchitectureSetup.Application.DTOs;

namespace ProjectArchitectureSetup.Application.Services;

public sealed class AgentWorkspaceService(IMcpServerClient mcpServerClient) : IAgentWorkspaceService
{
    public Task<McpServerOverviewResponse> GetServerOverviewAsync(CancellationToken cancellationToken)
    {
        return mcpServerClient.GetOverviewAsync(cancellationToken);
    }

    public Task<IReadOnlyCollection<McpToolDefinitionResponse>> GetToolCatalogAsync(CancellationToken cancellationToken)
    {
        return mcpServerClient.GetToolCatalogAsync(cancellationToken);
    }

    public Task<InvokeToolResponse> InvokeToolAsync(InvokeToolRequest request, CancellationToken cancellationToken)
    {
        return mcpServerClient.CallToolAsync(request, cancellationToken);
    }
}
