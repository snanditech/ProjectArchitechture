using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using ProjectArchitectureSetup.Application.Abstractions.Agents;
using ProjectArchitectureSetup.Application.DTOs;
using ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Configuration;
using ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Models;

namespace ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Services;

public sealed class McpServerClient(
    HttpClient httpClient,
    McpServerOptions options,
    ILogger<McpServerClient> logger) : IMcpServerClient
{
    public Task<McpServerOverviewResponse> GetOverviewAsync(CancellationToken cancellationToken)
    {
        IReadOnlyCollection<string> operations =
        [
            "tools/list",
            "tools/call"
        ];

        var connectors = options.Connectors
            .Select(static connector => new McpConnectorResponse(
                connector.Name,
                connector.Namespace,
                connector.Description,
                connector.Enabled))
            .ToArray();

        var allowedNamespaces = options.Connectors
            .Where(static connector => connector.Enabled && !string.IsNullOrWhiteSpace(connector.Namespace))
            .Select(static connector => connector.Namespace)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return Task.FromResult(new McpServerOverviewResponse(
            options.ServerName,
            options.BaseUrl,
            options.Enabled,
            operations,
            connectors,
            allowedNamespaces));
    }

    public Task<IReadOnlyCollection<McpToolDefinitionResponse>> GetToolCatalogAsync(CancellationToken cancellationToken)
    {
        IReadOnlyCollection<McpToolDefinitionResponse> tools = options.Tools
            .Select(static tool => new McpToolDefinitionResponse(
                tool.Name,
                tool.Title,
                tool.Description,
                tool.Connector,
                tool.ExampleArguments))
            .ToArray();

        return Task.FromResult(tools);
    }

    public async Task<InvokeToolResponse> CallToolAsync(InvokeToolRequest request, CancellationToken cancellationToken)
    {
        if (!options.Enabled)
        {
            return new InvokeToolResponse(false, "MCP integration is disabled in configuration.", null);
        }

        if (string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            return new InvokeToolResponse(false, "MCP server base URL is not configured.", null);
        }

        if (!IsAllowedTool(request.ToolName))
        {
            return new InvokeToolResponse(
                false,
                $"Tool '{request.ToolName}' is not allowed by the configured MCP gateway catalog.",
                null);
        }

        var rpcRequest = new JsonRpcToolRequest
        {
            Params = new JsonObject
            {
                ["name"] = request.ToolName,
                ["arguments"] = request.Arguments?.DeepClone() ?? new JsonObject()
            }
        };

        logger.LogInformation("Invoking MCP tool {ToolName} against {BaseUrl}.", request.ToolName, options.BaseUrl);

        using var response = await httpClient.PostAsJsonAsync(string.Empty, rpcRequest, cancellationToken);
        JsonObject? payload = null;

        try
        {
            payload = await response.Content.ReadFromJsonAsync<JsonObject>(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to deserialize the MCP response body.");
        }

        if (!response.IsSuccessStatusCode)
        {
            return new InvokeToolResponse(
                false,
                $"MCP server returned {(int)response.StatusCode} {response.ReasonPhrase}.",
                payload);
        }

        var errorMessage = payload?["error"]?["message"]?.GetValue<string>();
        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            return new InvokeToolResponse(false, errorMessage, payload);
        }

        return new InvokeToolResponse(true, null, payload?["result"]?.DeepClone() ?? payload);
    }

    private bool IsAllowedTool(string toolName)
    {
        if (string.IsNullOrWhiteSpace(toolName))
        {
            return false;
        }

        if (options.Tools.Count == 0)
        {
            return true;
        }

        return options.Tools.Any(tool => string.Equals(tool.Name, toolName, StringComparison.OrdinalIgnoreCase));
    }
}
