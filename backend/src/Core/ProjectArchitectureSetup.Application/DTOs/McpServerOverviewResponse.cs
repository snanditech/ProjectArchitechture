namespace ProjectArchitectureSetup.Application.DTOs;

public sealed record McpServerOverviewResponse(
    string ServerName,
    string BaseUrl,
    bool Enabled,
    IReadOnlyCollection<string> SupportedOperations,
    IReadOnlyCollection<McpConnectorResponse> Connectors,
    IReadOnlyCollection<string> AllowedToolNamespaces);
