using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.AddTimesheetEntry;

/// <summary>
/// Команда добавления записи времени в табель.
/// Ставка берётся из <see cref="PMS.Domain.Entities.User.HourlyRate"/> владельца табеля
/// и фиксируется снимком в элементе табеля.
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
/// <param name="TimeEntryId">Идентификатор записи времени.</param>
public sealed record AddTimesheetEntryCommand(Guid TimesheetId, Guid TimeEntryId)
    : IRequest<Result<TimesheetResult>>;
