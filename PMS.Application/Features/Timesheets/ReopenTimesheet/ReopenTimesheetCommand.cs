using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.ReopenTimesheet;

/// <summary>
/// Команда возврата утверждённого или отклонённого табеля в черновик.
/// Доступна только Manager/Administrator.
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
public sealed record ReopenTimesheetCommand(Guid TimesheetId)
    : IRequest<Result<TimesheetResult>>;
