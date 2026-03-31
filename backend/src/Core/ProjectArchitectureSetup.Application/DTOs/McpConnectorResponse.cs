namespace ProjectArchitectureSetup.Application.DTOs;

public sealed record McpConnectorResponse(
    string Name,
    string Namespace,
    string Description,
    bool Enabled);
