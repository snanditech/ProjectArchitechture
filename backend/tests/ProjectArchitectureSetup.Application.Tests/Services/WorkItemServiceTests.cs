using ProjectArchitectureSetup.Application.Abstractions.Persistence;
using ProjectArchitectureSetup.Application.DTOs;
using ProjectArchitectureSetup.Application.Services;
using ProjectArchitectureSetup.Domain.Entities;

namespace ProjectArchitectureSetup.Application.Tests.Services;

public sealed class WorkItemServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistWorkItem()
    {
        var repository = new InMemoryWorkItemRepository();
        var service = new WorkItemService(repository);

        var response = await service.CreateAsync(
            new CreateWorkItemRequest
            {
                Title = "Create Azure-ready architecture",
                Description = "Seed the project with clean backend boundaries."
            },
            CancellationToken.None);

        Assert.Equal("Create Azure-ready architecture", response.Title);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task CompleteAsync_ShouldMarkItemCompleted()
    {
        var repository = new InMemoryWorkItemRepository();
        var item = WorkItem.Create("Provision frontend shell", null, DateTimeOffset.UtcNow);
        await repository.CreateAsync(item, CancellationToken.None);

        var service = new WorkItemService(repository);
        var response = await service.CompleteAsync(item.Id, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal("Completed", response!.Status);
    }

    private sealed class InMemoryWorkItemRepository : IWorkItemRepository
    {
        public List<WorkItem> Items { get; } = [];

        public Task<IReadOnlyCollection<WorkItem>> ListAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<WorkItem>>(Items.ToArray());
        }

        public Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Items.SingleOrDefault(x => x.Id == id));
        }

        public Task CreateAsync(WorkItem workItem, CancellationToken cancellationToken)
        {
            Items.Add(workItem);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(WorkItem workItem, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
