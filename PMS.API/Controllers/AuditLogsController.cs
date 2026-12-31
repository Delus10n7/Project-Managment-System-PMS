using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Common;
using PMS.Application.Features.AuditLogs.Common;
using PMS.Application.Features.AuditLogs.GetAuditLogs;
using PMS.Domain.Enums;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Просмотр журнала аудита. Доступен только Administrator.
/// </summary>
[ApiController]
[Route("api/audit-logs")]
[Tags("AuditLogs")]
[Authorize(Roles = "Administrator")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public AuditLogsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает страницу журнала аудита с фильтрацией.</summary>
    /// <param name="entityType">Фильтр по типу сущности.</param>
    /// <param name="entityId">Фильтр по идентификатору сущности.</param>
    /// <param name="userId">Фильтр по инициатору.</param>
    /// <param name="action">Фильтр по типу действия.</param>
    /// <param name="fromUtc">Начало диапазона <c>OccurredAtUtc</c>.</param>
    /// <param name="toUtc">Окончание диапазона <c>OccurredAtUtc</c>.</param>
    /// <param name="page">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы (1..200).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [SwaggerOperation(OperationId = "AuditLogs_Get")]
    [ProducesResponseType(typeof(PagedResult<AuditLogResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Get(
        [FromQuery] string? entityType,
        [FromQuery] Guid? entityId,
        [FromQuery] Guid? userId,
        [FromQuery] AuditAction? action,
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery(
            entityType, entityId, userId, action, fromUtc, toUtc, page, pageSize);

        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }
}
