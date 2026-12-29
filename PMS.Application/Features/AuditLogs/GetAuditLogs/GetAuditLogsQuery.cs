using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.AuditLogs.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.AuditLogs.GetAuditLogs;

/// <summary>
/// Запрос страницы журнала аудита с фильтрацией.
/// Доступен только Administrator (проверяется в контроллере).
/// </summary>
/// <param name="EntityType">Тип сущности.</param>
/// <param name="EntityId">Идентификатор сущности.</param>
/// <param name="UserId">Идентификатор инициатора.</param>
/// <param name="Action">Тип действия.</param>
/// <param name="FromUtc">Начало диапазона (включительно).</param>
/// <param name="ToUtc">Окончание диапазона (включительно).</param>
/// <param name="Page">Номер страницы (с 1).</param>
/// <param name="PageSize">Размер страницы (1..200).</param>
public sealed record GetAuditLogsQuery(
    string? EntityType = null,
    Guid? EntityId = null,
    Guid? UserId = null,
    AuditAction? Action = null,
    DateTime? FromUtc = null,
    DateTime? ToUtc = null,
    int Page = 1,
    int PageSize = 50) : IRequest<Result<PagedResult<AuditLogResult>>>;
