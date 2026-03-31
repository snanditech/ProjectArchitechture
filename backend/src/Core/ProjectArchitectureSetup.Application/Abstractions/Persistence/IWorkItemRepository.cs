using ProjectArchitectureSetup.Domain.Entities;

namespace ProjectArchitectureSetup.Application.Abstractions.Persistence;

public interface IWorkItemRepository
{
    Task<IReadOnlyCollection<WorkItem>> ListAsync(CancellationToken cancellationToken);

    Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task CreateAsync(WorkItem workItem, CancellationToken cancellationToken);

    Task UpdateAsync(WorkItem workItem, CancellationToken cancellationToken);
}
