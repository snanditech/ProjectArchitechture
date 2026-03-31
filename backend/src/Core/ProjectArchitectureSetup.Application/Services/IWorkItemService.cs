using ProjectArchitectureSetup.Application.DTOs;

namespace ProjectArchitectureSetup.Application.Services;

public interface IWorkItemService
{
    Task<IReadOnlyCollection<WorkItemResponse>> ListAsync(CancellationToken cancellationToken);

    Task<WorkItemResponse> CreateAsync(CreateWorkItemRequest request, CancellationToken cancellationToken);

    Task<WorkItemResponse?> CompleteAsync(Guid id, CancellationToken cancellationToken);
}
