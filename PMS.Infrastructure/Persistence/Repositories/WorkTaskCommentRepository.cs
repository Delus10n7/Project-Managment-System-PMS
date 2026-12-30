using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий комментариев к задачам на EF Core.</summary>
public sealed class WorkTaskCommentRepository : IWorkTaskCommentRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public WorkTaskCommentRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<WorkTaskComment?> GetByIdWithAuthorAsync(
        Guid id, CancellationToken cancellationToken)
        => _context.WorkTaskComments
            .Include(c => c.Author)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTaskComment>> GetByTaskAsync(
        Guid workTaskId, CancellationToken cancellationToken)
    {
        var comments = await _context.WorkTaskComments
            .Include(c => c.Author)
            .Where(c => c.WorkTaskId == workTaskId)
            .OrderBy(c => c.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return comments;
    }

    /// <inheritdoc />
    public async Task AddAsync(WorkTaskComment comment, CancellationToken cancellationToken)
        => await _context.WorkTaskComments.AddAsync(comment, cancellationToken);

    /// <inheritdoc />
    public void Update(WorkTaskComment comment)
        => _context.WorkTaskComments.Update(comment);

    /// <inheritdoc />
    public void Remove(WorkTaskComment comment)
        => _context.WorkTaskComments.Remove(comment);
}
