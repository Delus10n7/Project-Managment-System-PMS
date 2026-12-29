using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Timesheets.GetPendingTimesheets;

/// <summary>
/// Обработчик запроса списка отправленных табелей.
/// Доступ проверяется атрибутом <c>[Authorize(Roles=...)]</c> в контроллере.
/// </summary>
internal sealed class GetPendingTimesheetsQueryHandler
    : IRequestHandler<GetPendingTimesheetsQuery, Result<IReadOnlyList<TimesheetResult>>>
{
    private readonly ITimesheetRepository _timesheets;

    /// <summary>Создаёт обработчик.</summary>
    public GetPendingTimesheetsQueryHandler(ITimesheetRepository timesheets)
    {
        _timesheets = timesheets;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<TimesheetResult>>> Handle(
        GetPendingTimesheetsQuery request, CancellationToken cancellationToken)
    {
        var timesheets = await _timesheets.GetByStatusAsync(
            TimesheetStatus.Submitted, cancellationToken);
        var result = timesheets.Select(TimesheetResult.From).ToList();
        return Result<IReadOnlyList<TimesheetResult>>.Success(result);
    }
}
