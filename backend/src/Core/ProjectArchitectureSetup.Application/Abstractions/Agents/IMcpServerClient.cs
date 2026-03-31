using ProjectArchitectureSetup.Application.DTOs;

namespace ProjectArchitectureSetup.Application.Abstractions.Agents;

public interface IMcpServerClient
{
    Task<McpServerOverviewResponse> GetOverviewAsync(CancellationToken cancellationToken);

    Task<IReadOnlyCollection<McpToolDefinitionResponse>> GetToolCatalogAsync(CancellationToken cancellationToken);

    Task<InvokeToolResponse> CallToolAsync(InvokeToolRequest request, CancellationToken cancellationToken);
}
