using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий зависимостей между задачами на EF Core.</summary>
public sealed class WorkTaskDependencyRepository : IWorkTaskDependencyRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public WorkTaskDependencyRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTaskDependency>> GetDependenciesAsync(
        Guid workTaskId, CancellationToken cancellationToken)
    {
        var items = await _context.WorkTaskDependencies
            .AsNoTracking()
            .Include(d => d.WorkTask)
            .Include(d => d.DependsOnWorkTask)
            .Where(d => d.WorkTaskId == workTaskId)
            .ToListAsync(cancellationToken);
        return items;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTaskDependency>> GetDependentsAsync(
        Guid workTaskId, CancellationToken cancellationToken)
    {
        var items = await _context.WorkTaskDependencies
            .AsNoTracking()
            .Include(d => d.WorkTask)
            .Include(d => d.DependsOnWorkTask)
            .Where(d => d.DependsOnWorkTaskId == workTaskId)
            .ToListAsync(cancellationToken);
        return items;
    }

    /// <inheritdoc />
    public Task<bool> ExistsAsync(
        Guid workTaskId, Guid dependsOnWorkTaskId, CancellationToken cancellationToken)
        => _context.WorkTaskDependencies.AnyAsync(
            d => d.WorkTaskId == workTaskId && d.DependsOnWorkTaskId == dependsOnWorkTaskId,
            cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(WorkTaskDependency dependency, CancellationToken cancellationToken)
        => await _context.WorkTaskDependencies.AddAsync(dependency, cancellationToken);

    /// <inheritdoc />
    public void Remove(WorkTaskDependency dependency)
        => _context.WorkTaskDependencies.Remove(dependency);
}
