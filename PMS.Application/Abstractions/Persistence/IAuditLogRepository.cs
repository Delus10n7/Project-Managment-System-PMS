using PMS.Application.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий чтения журнала аудита.
/// Запись событий выполняет <see cref="Services.IAuditService"/>.
/// </summary>
public interface IAuditLogRepository
{
    /// <summary>
    /// Возвращает страницу записей журнала аудита с опциональной фильтрацией.
    /// Записи отсортированы по времени события по убыванию.
    /// </summary>
    /// <param name="entityType">Тип сущности (если задан — фильтр по точному совпадению).</param>
    /// <param name="entityId">Идентификатор сущности.</param>
    /// <param name="userId">Идентификатор пользователя-инициатора.</param>
    /// <param name="action">Тип действия.</param>
    /// <param name="fromUtc">Начало диапазона <c>OccurredAtUtc</c> (включительно).</param>
    /// <param name="toUtc">Окончание диапазона <c>OccurredAtUtc</c> (включительно).</param>
    /// <param name="page">Номер страницы (начиная с 1).</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<PagedResult<AuditLog>> GetAsync(
        string? entityType,
        Guid? entityId,
        Guid? userId,
        AuditAction? action,
        DateTime? fromUtc,
        DateTime? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
