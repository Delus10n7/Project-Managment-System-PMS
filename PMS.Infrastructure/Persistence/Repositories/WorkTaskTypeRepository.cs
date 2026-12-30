using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий типов рабочих задач на EF Core.</summary>
public sealed class WorkTaskTypeRepository : IWorkTaskTypeRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public WorkTaskTypeRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<WorkTaskType?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.WorkTaskTypes.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTaskType>> GetAllAsync(
        bool includeInactive, CancellationToken cancellationToken)
    {
        var query = _context.WorkTaskTypes.AsQueryable();
        if (!includeInactive)
            query = query.Where(t => t.IsActive);

        var items = await query
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
        return items;
    }

    /// <inheritdoc />
    public async Task AddAsync(WorkTaskType workTaskType, CancellationToken cancellationToken)
        => await _context.WorkTaskTypes.AddAsync(workTaskType, cancellationToken);

    /// <inheritdoc />
    public void Update(WorkTaskType workTaskType)
        => _context.WorkTaskTypes.Update(workTaskType);
}
