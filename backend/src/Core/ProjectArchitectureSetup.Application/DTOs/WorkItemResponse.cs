namespace ProjectArchitectureSetup.Application.DTOs;

public sealed record WorkItemResponse(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTimeOffset CreatedUtc,
    DateTimeOffset UpdatedUtc);
