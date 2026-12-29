using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.SubmitTimesheet;

/// <summary>
/// Команда отправки табеля на утверждение.
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
public sealed record SubmitTimesheetCommand(Guid TimesheetId)
    : IRequest<Result<TimesheetResult>>;
