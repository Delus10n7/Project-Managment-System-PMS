using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий проектов на EF Core.
/// </summary>
public sealed class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public ProjectRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(Project project, CancellationToken cancellationToken)
        => await _context.Projects.AddAsync(project, cancellationToken);

    /// <inheritdoc />
    public void Update(Project project) => _context.Projects.Update(project);
}
