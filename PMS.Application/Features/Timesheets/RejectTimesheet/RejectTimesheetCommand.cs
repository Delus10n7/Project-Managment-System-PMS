using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.RejectTimesheet;

/// <summary>
/// Команда отклонения отправленного табеля с указанием причины.
/// Доступна только Manager/Administrator.
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
/// <param name="Reason">Причина отклонения.</param>
public sealed record RejectTimesheetCommand(Guid TimesheetId, string Reason)
    : IRequest<Result<TimesheetResult>>;
