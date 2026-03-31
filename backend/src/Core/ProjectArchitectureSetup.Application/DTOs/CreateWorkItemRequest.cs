using System.ComponentModel.DataAnnotations;

namespace ProjectArchitectureSetup.Application.DTOs;

public sealed class CreateWorkItemRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; init; }
}
