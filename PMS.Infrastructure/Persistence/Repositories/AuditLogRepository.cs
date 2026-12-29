using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий чтения журнала аудита на EF Core.
/// </summary>
public sealed class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public AuditLogRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PagedResult<AuditLog>> GetAsync(
        string? entityType,
        Guid? entityId,
        Guid? userId,
        AuditAction? action,
        DateTime? fromUtc,
        DateTime? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(l => l.EntityType == entityType);
        if (entityId.HasValue)
            query = query.Where(l => l.EntityId == entityId.Value);
        if (userId.HasValue)
            query = query.Where(l => l.UserId == userId.Value);
        if (action.HasValue)
            query = query.Where(l => l.Action == action.Value);
        if (fromUtc.HasValue)
            query = query.Where(l => l.OccurredAtUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(l => l.OccurredAtUtc <= toUtc.Value);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(l => l.OccurredAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditLog>(items, total, page, pageSize);
    }
}
