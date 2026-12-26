using PMS.Domain.Enums;

namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Сервис записи событий в журнал аудита.
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Записывает событие аудита.
    /// </summary>
    /// <param name="entityType">Тип изменённой сущности.</param>
    /// <param name="entityId">Идентификатор сущности.</param>
    /// <param name="action">Тип действия.</param>
    /// <param name="description">Описание действия.</param>
    /// <param name="oldValues">Старые значения (JSON).</param>
    /// <param name="newValues">Новые значения (JSON).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task LogAsync(
        string entityType,
        Guid entityId,
        AuditAction action,
        string description,
        string? oldValues,
        string? newValues,
        CancellationToken cancellationToken);
}
