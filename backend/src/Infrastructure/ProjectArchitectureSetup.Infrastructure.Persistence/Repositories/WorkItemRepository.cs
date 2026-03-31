using Dapper;
using ProjectArchitectureSetup.Application.Abstractions.Persistence;
using ProjectArchitectureSetup.Domain.Entities;
using ProjectArchitectureSetup.Domain.Enums;
using ProjectArchitectureSetup.Infrastructure.Persistence.Database;

namespace ProjectArchitectureSetup.Infrastructure.Persistence.Repositories;

public sealed class WorkItemRepository(SqlConnectionFactory connectionFactory) : IWorkItemRepository
{
    public async Task<IReadOnlyCollection<WorkItem>> ListAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                Id,
                Title,
                Description,
                Status,
                CreatedUtc,
                UpdatedUtc
            FROM dbo.WorkItems
            ORDER BY CreatedUtc DESC;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<WorkItemRow>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.Select(Map).ToArray();
    }

    public async Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                Id,
                Title,
                Description,
                Status,
                CreatedUtc,
                UpdatedUtc
            FROM dbo.WorkItems
            WHERE Id = @Id;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var row = await connection.QuerySingleOrDefaultAsync<WorkItemRow>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));

        return row is null ? null : Map(row);
    }

    public async Task CreateAsync(WorkItem workItem, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.WorkItems (Id, Title, Description, Status, CreatedUtc, UpdatedUtc)
            VALUES (@Id, @Title, @Description, @Status, @CreatedUtc, @UpdatedUtc);
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    workItem.Id,
                    workItem.Title,
                    workItem.Description,
                    Status = workItem.Status.ToString(),
                    workItem.CreatedUtc,
                    workItem.UpdatedUtc
                },
                cancellationToken: cancellationToken));
    }

    public async Task UpdateAsync(WorkItem workItem, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.WorkItems
            SET
                Title = @Title,
                Description = @Description,
                Status = @Status,
                UpdatedUtc = @UpdatedUtc
            WHERE Id = @Id;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    workItem.Id,
                    workItem.Title,
                    workItem.Description,
                    Status = workItem.Status.ToString(),
                    workItem.UpdatedUtc
                },
                cancellationToken: cancellationToken));
    }

    private static WorkItem Map(WorkItemRow row)
    {
        if (!Enum.TryParse<WorkItemStatus>(row.Status, ignoreCase: true, out var status))
        {
            status = WorkItemStatus.Draft;
        }

        return WorkItem.Rehydrate(
            row.Id,
            row.Title,
            row.Description,
            status,
            row.CreatedUtc,
            row.UpdatedUtc);
    }

    private sealed class WorkItemRow
    {
        public Guid Id { get; init; }

        public string Title { get; init; } = string.Empty;

        public string? Description { get; init; }

        public string Status { get; init; } = string.Empty;

        public DateTimeOffset CreatedUtc { get; init; }

        public DateTimeOffset UpdatedUtc { get; init; }
    }
}
