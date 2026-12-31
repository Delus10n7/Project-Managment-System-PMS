using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий рабочих задач на EF Core.</summary>
public sealed class WorkTaskRepository : IWorkTaskRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public WorkTaskRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<WorkTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.WorkTasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        => _context.WorkTasks.AnyAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTask>> GetByAssigneeAsync(
        Guid assigneeId, CancellationToken cancellationToken)
    {
        var tasks = await _context.WorkTasks
            .Where(t => t.AssigneeId == assigneeId && t.Status != WorkTaskStatus.Cancelled)
            .OrderBy(t => t.Status)
            .ThenBy(t => t.Deadline)
            .ThenBy(t => t.Title)
            .ToListAsync(cancellationToken);
        return tasks;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTask>> GetNotifiableWithDeadlineInRangeAsync(
        DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken)
    {
        var tasks = await _context.WorkTasks
            .AsNoTracking()
            .Where(t => t.Deadline != null
                        && t.Deadline >= fromDate
                        && t.Deadline <= toDate
                        && t.AssigneeId != null
                        && t.Status != WorkTaskStatus.Completed
                        && t.Status != WorkTaskStatus.Cancelled)
            .ToListAsync(cancellationToken);
        return tasks;
    }

    /// <inheritdoc />
    public async Task AddAsync(WorkTask workTask, CancellationToken cancellationToken)
        => await _context.WorkTasks.AddAsync(workTask, cancellationToken);

    /// <inheritdoc />
    public void Update(WorkTask workTask) => _context.WorkTasks.Update(workTask);

    /// <inheritdoc />
    public void Remove(WorkTask workTask) => _context.WorkTasks.Remove(workTask);

    /// <inheritdoc />
    public Task<bool> HasSubtasksAsync(Guid id, CancellationToken cancellationToken)
        => _context.WorkTasks.AnyAsync(t => t.ParentWorkTaskId == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasDependentTasksAsync(Guid id, CancellationToken cancellationToken)
        => _context.WorkTaskDependencies.AnyAsync(
            d => d.DependsOnWorkTaskId == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasTimeEntriesAsync(Guid id, CancellationToken cancellationToken)
        => _context.TimeEntries.AnyAsync(e => e.WorkTaskId == id, cancellationToken);
}
