using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.AuditLogs.Common;

namespace PMS.Application.Features.AuditLogs.GetAuditLogs;

/// <summary>Обработчик запроса журнала аудита.</summary>
internal sealed class GetAuditLogsQueryHandler
    : IRequestHandler<GetAuditLogsQuery, Result<PagedResult<AuditLogResult>>>
{
    private const int MaxPageSize = 200;

    private readonly IAuditLogRepository _auditLogs;

    /// <summary>Создаёт обработчик.</summary>
    public GetAuditLogsQueryHandler(IAuditLogRepository auditLogs)
    {
        _auditLogs = auditLogs;
    }

    /// <inheritdoc />
    public async Task<Result<PagedResult<AuditLogResult>>> Handle(
        GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1)
            return Result<PagedResult<AuditLogResult>>.Fail(
                Errors.Validation("Номер страницы должен быть не меньше 1."));
        if (request.PageSize < 1 || request.PageSize > MaxPageSize)
            return Result<PagedResult<AuditLogResult>>.Fail(
                Errors.Validation($"Размер страницы должен быть от 1 до {MaxPageSize}."));

        var page = await _auditLogs.GetAsync(
            request.EntityType,
            request.EntityId,
            request.UserId,
            request.Action,
            request.FromUtc,
            request.ToUtc,
            request.Page,
            request.PageSize,
            cancellationToken);

        var items = page.Items.Select(AuditLogResult.From).ToList();
        var result = new PagedResult<AuditLogResult>(items, page.Total, page.Page, page.PageSize);

        return Result<PagedResult<AuditLogResult>>.Success(result);
    }
}
