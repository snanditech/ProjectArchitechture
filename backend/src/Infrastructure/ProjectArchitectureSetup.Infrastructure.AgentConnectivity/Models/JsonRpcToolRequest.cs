using System.Text.Json.Nodes;

namespace ProjectArchitectureSetup.Infrastructure.AgentConnectivity.Models;

internal sealed class JsonRpcToolRequest
{
    public string Jsonrpc { get; init; } = "2.0";

    public string Id { get; init; } = Guid.NewGuid().ToString("N");

    public string Method { get; init; } = "tools/call";

    public JsonObject Params { get; init; } = new();
}
