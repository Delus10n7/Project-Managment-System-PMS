using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.ApproveTimesheet;

/// <summary>
/// Команда утверждения отправленного табеля.
/// Доступна только Manager/Administrator (проверяется в контроллере).
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
public sealed record ApproveTimesheetCommand(Guid TimesheetId)
    : IRequest<Result<TimesheetResult>>;
