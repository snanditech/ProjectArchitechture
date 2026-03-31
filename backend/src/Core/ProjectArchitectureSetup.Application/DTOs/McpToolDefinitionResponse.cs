namespace ProjectArchitectureSetup.Application.DTOs;

public sealed record McpToolDefinitionResponse(
    string Name,
    string Title,
    string Description,
    string Connector,
    string ExampleArguments);
