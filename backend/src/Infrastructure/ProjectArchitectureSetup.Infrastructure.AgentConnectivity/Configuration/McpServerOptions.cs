namespace ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Configuration;

public sealed class McpServerOptions
{
    public string ServerName { get; init; } = "Primary MCP Server";

    public string BaseUrl { get; init; } = string.Empty;

    public bool Enabled { get; init; } = true;

    public int TimeoutSeconds { get; init; } = 30;

    public List<McpConnectorOptions> Connectors { get; init; } = [];

    public List<McpToolOptions> Tools { get; init; } = [];
}

public sealed class McpConnectorOptions
{
    public string Name { get; init; } = string.Empty;

    public string Namespace { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public bool Enabled { get; init; } = true;
}

public sealed class McpToolOptions
{
    public string Name { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Connector { get; init; } = string.Empty;

    public string ExampleArguments { get; init; } = "{}";
}
