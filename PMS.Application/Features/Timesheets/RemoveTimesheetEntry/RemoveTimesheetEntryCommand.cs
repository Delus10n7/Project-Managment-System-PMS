using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.RemoveTimesheetEntry;

/// <summary>
/// Команда удаления элемента из табеля.
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
/// <param name="EntryId">Идентификатор элемента табеля.</param>
public sealed record RemoveTimesheetEntryCommand(Guid TimesheetId, Guid EntryId)
    : IRequest<Result<TimesheetResult>>;
