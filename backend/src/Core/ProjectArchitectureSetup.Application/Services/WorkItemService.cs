using ProjectArchitectureSetup.Application.Abstractions.Persistence;
using ProjectArchitectureSetup.Application.DTOs;
using ProjectArchitectureSetup.Domain.Entities;

namespace ProjectArchitectureSetup.Application.Services;

public sealed class WorkItemService(IWorkItemRepository workItemRepository) : IWorkItemService
{
    public async Task<IReadOnlyCollection<WorkItemResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var workItems = await workItemRepository.ListAsync(cancellationToken);
        return workItems.Select(Map).ToArray();
    }

    public async Task<WorkItemResponse> CreateAsync(CreateWorkItemRequest request, CancellationToken cancellationToken)
    {
        var workItem = WorkItem.Create(request.Title, request.Description, DateTimeOffset.UtcNow);
        await workItemRepository.CreateAsync(workItem, cancellationToken);
        return Map(workItem);
    }

    public async Task<WorkItemResponse?> CompleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var workItem = await workItemRepository.GetByIdAsync(id, cancellationToken);
        if (workItem is null)
        {
            return null;
        }

        workItem.MarkCompleted(DateTimeOffset.UtcNow);
        await workItemRepository.UpdateAsync(workItem, cancellationToken);

        return Map(workItem);
    }

    private static WorkItemResponse Map(WorkItem workItem)
    {
        return new WorkItemResponse(
            workItem.Id,
            workItem.Title,
            workItem.Description,
            workItem.Status.ToString(),
            workItem.CreatedUtc,
            workItem.UpdatedUtc);
    }
}
