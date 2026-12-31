using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий этапов проектов на EF Core.</summary>
public sealed class ProjectStageRepository : IProjectStageRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public ProjectStageRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<ProjectStage?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.ProjectStages.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProjectStage>> GetByProjectAsync(
        Guid projectId, CancellationToken cancellationToken)
    {
        var stages = await _context.ProjectStages
            .AsNoTracking()
            .Where(s => s.ProjectId == projectId)
            .OrderBy(s => s.Order)
            .ToListAsync(cancellationToken);
        return stages;
    }

    /// <inheritdoc />
    public Task<bool> ExistsWithOrderAsync(
        Guid projectId, int order, CancellationToken cancellationToken)
        => _context.ProjectStages.AnyAsync(
            s => s.ProjectId == projectId && s.Order == order, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(ProjectStage stage, CancellationToken cancellationToken)
        => await _context.ProjectStages.AddAsync(stage, cancellationToken);

    /// <inheritdoc />
    public void Update(ProjectStage stage) => _context.ProjectStages.Update(stage);
}
