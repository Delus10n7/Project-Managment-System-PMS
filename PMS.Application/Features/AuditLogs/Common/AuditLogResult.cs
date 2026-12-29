using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.AuditLogs.Common;

/// <summary>Проекция записи журнала аудита для возврата в API.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="UserId">Идентификатор инициатора.</param>
/// <param name="EntityType">Тип сущности.</param>
/// <param name="EntityId">Идентификатор сущности.</param>
/// <param name="Action">Тип действия.</param>
/// <param name="Description">Описание действия.</param>
/// <param name="OldValues">Старые значения (JSON).</param>
/// <param name="NewValues">Новые значения (JSON).</param>
/// <param name="OccurredAtUtc">Момент события в UTC.</param>
public sealed record AuditLogResult(
    Guid Id,
    Guid? UserId,
    string EntityType,
    Guid EntityId,
    AuditAction Action,
    string Description,
    string? OldValues,
    string? NewValues,
    DateTime OccurredAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="log">Запись журнала аудита.</param>
    public static AuditLogResult From(AuditLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        return new AuditLogResult(
            log.Id, log.UserId, log.EntityType, log.EntityId, log.Action,
            log.Description, log.OldValues, log.NewValues, log.OccurredAtUtc);
    }
}
