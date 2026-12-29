using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.CorrectTimesheetEntry;

/// <summary>
/// Команда корректировки продолжительности записи в отправленном табеле.
/// Доступна только Manager/Administrator. Факт корректировки фиксируется
/// в журнале аудита (требование ТЗ, блок «Утверждение времени»).
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
/// <param name="EntryId">Идентификатор элемента табеля.</param>
/// <param name="NewDurationMinutes">Новая продолжительность в минутах.</param>
public sealed record CorrectTimesheetEntryCommand(
    Guid TimesheetId,
    Guid EntryId,
    int NewDurationMinutes) : IRequest<Result<TimesheetResult>>;
