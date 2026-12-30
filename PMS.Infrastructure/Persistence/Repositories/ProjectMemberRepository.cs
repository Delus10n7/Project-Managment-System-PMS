using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий участников проектов на EF Core.</summary>
public sealed class ProjectMemberRepository : IProjectMemberRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public ProjectMemberRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<ProjectMember?> GetByProjectAndUserAsync(
        Guid projectId, Guid userId, CancellationToken cancellationToken)
        => _context.ProjectMembers
            .Include(m => m.User)
            .FirstOrDefaultAsync(
                m => m.ProjectId == projectId && m.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProjectMember>> GetByProjectAsync(
        Guid projectId, CancellationToken cancellationToken)
    {
        var members = await _context.ProjectMembers
            .Include(m => m.User)
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.Role)
            .ThenBy(m => m.User.LastName)
            .ThenBy(m => m.User.FirstName)
            .ToListAsync(cancellationToken);
        return members;
    }

    /// <inheritdoc />
    public async Task AddAsync(ProjectMember member, CancellationToken cancellationToken)
        => await _context.ProjectMembers.AddAsync(member, cancellationToken);

    /// <inheritdoc />
    public void Update(ProjectMember member)
        => _context.ProjectMembers.Update(member);

    /// <inheritdoc />
    public void Remove(ProjectMember member)
        => _context.ProjectMembers.Remove(member);
}
