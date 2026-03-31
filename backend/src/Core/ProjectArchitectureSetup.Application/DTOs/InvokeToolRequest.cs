using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;

namespace ProjectArchitectureSetup.Application.DTOs;

public sealed class InvokeToolRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string ToolName { get; init; } = string.Empty;

    public JsonObject? Arguments { get; init; }
}
