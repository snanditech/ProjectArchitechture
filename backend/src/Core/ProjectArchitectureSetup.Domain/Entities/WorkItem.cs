using ProjectArchitectureSetup.Domain.Enums;

namespace ProjectArchitectureSetup.Domain.Entities;

public sealed class WorkItem
{
    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string? Description { get; private set; }

    public WorkItemStatus Status { get; private set; }

    public DateTimeOffset CreatedUtc { get; private set; }

    public DateTimeOffset UpdatedUtc { get; private set; }

    private WorkItem(
        Guid id,
        string title,
        string? description,
        WorkItemStatus status,
        DateTimeOffset createdUtc,
        DateTimeOffset updatedUtc)
    {
        Id = id;
        Title = title;
        Description = description;
        Status = status;
        CreatedUtc = createdUtc;
        UpdatedUtc = updatedUtc;
    }

    public static WorkItem Create(string title, string? description, DateTimeOffset nowUtc)
    {
        ValidateTitle(title);

        return new WorkItem(
            Guid.NewGuid(),
            title.Trim(),
            NormalizeDescription(description),
            WorkItemStatus.Draft,
            nowUtc,
            nowUtc);
    }

    public static WorkItem Rehydrate(
        Guid id,
        string title,
        string? description,
        WorkItemStatus status,
        DateTimeOffset createdUtc,
        DateTimeOffset updatedUtc)
    {
        ValidateTitle(title);

        return new WorkItem(
            id,
            title.Trim(),
            NormalizeDescription(description),
            status,
            createdUtc,
            updatedUtc);
    }

    public void MarkCompleted(DateTimeOffset nowUtc)
    {
        Status = WorkItemStatus.Completed;
        UpdatedUtc = nowUtc;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Work item title is required.", nameof(title));
        }

        if (title.Trim().Length > 200)
        {
            throw new ArgumentException("Work item title cannot exceed 200 characters.", nameof(title));
        }
    }

    private static string? NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var normalized = description.Trim();
        return normalized.Length == 0 ? null : normalized;
    }
}
