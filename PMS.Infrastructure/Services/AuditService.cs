using PMS.Application.Abstractions.Services;
using PMS.Domain.Entities;
using PMS.Domain.Enums;
using PMS.Infrastructure.Persistence;

namespace PMS.Infrastructure.Services;

/// <summary>
/// Реализация <see cref="IAuditService"/>: добавляет запись в
/// <see cref="ApplicationDbContext.AuditLogs"/> в рамках текущей единицы работы.
/// <see cref="SaveChangesAsync"/> НЕ вызывает — коммит делает вызывающий хендлер
/// через <c>IUnitOfWork</c>, чтобы операция и её аудит были атомарны.
/// Инициатор (<c>UserId</c>) берётся из <see cref="ICurrentUserService"/>.
/// </summary>
internal sealed class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    /// <summary>Создаёт сервис.</summary>
    /// <param name="context">Контекст EF Core.</param>
    /// <param name="currentUser">Сервис текущего пользователя.</param>
    public AuditService(ApplicationDbContext context, ICurrentUserService currentUser)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(currentUser);
        _context = context;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task LogAsync(
        string entityType,
        Guid entityId,
        AuditAction action,
        string description,
        string? oldValues,
        string? newValues,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.IsAuthenticated && _currentUser.UserId != Guid.Empty
            ? _currentUser.UserId
            : (Guid?)null;

        var log = new AuditLog(
            entityType, entityId, action, description, userId, oldValues, newValues);

        await _context.AuditLogs.AddAsync(log, cancellationToken);
    }
}
