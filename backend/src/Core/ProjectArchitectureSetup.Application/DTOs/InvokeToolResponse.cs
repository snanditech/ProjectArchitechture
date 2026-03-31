using System.Text.Json.Nodes;

namespace ProjectArchitectureSetup.Application.DTOs;

public sealed record InvokeToolResponse(
    bool Success,
    string? ErrorMessage,
    JsonNode? Payload);
