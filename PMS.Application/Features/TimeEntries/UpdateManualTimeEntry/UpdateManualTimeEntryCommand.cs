using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.UpdateManualTimeEntry;

/// <summary>
/// Команда изменения ручной записи рабочего времени.
/// Доступна только владельцу записи и только для записей с источником
/// <see cref="PMS.Domain.Enums.TimeEntrySource.Manual"/>.
/// </summary>
/// <param name="TimeEntryId">Идентификатор записи.</param>
/// <param name="WorkDate">Новая дата работы.</param>
/// <param name="DurationMinutes">Новая продолжительность в минутах.</param>
/// <param name="Description">Новое описание.</param>
public sealed record UpdateManualTimeEntryCommand(
    Guid TimeEntryId,
    DateOnly WorkDate,
    int DurationMinutes,
    string? Description) : IRequest<Result<TimeEntryResult>>;
