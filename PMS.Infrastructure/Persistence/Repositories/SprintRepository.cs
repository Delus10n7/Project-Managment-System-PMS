using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий спринтов на EF Core.</summary>
public sealed class SprintRepository : ISprintRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public SprintRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<Sprint?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.Sprints.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Sprint>> GetByProjectAsync(
        Guid projectId, CancellationToken cancellationToken)
    {
        var sprints = await _context.Sprints
            .Where(s => s.ProjectId == projectId)
            .OrderByDescending(s => s.StartDate)
            .ThenByDescending(s => s.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return sprints;
    }

    /// <inheritdoc />
    public async Task AddAsync(Sprint sprint, CancellationToken cancellationToken)
        => await _context.Sprints.AddAsync(sprint, cancellationToken);

    /// <inheritdoc />
    public void Update(Sprint sprint) => _context.Sprints.Update(sprint);
}
