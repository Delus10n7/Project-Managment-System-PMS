using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.CreateManualTimeEntry;

/// <summary>
/// Команда ручного ввода рабочего времени по задаче.
/// Доступна любому аутентифицированному пользователю для своих задач.
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="WorkDate">Дата выполнения работы.</param>
/// <param name="DurationMinutes">Продолжительность в минутах (строго больше нуля).</param>
/// <param name="Description">Описание работы.</param>
public sealed record CreateManualTimeEntryCommand(
    Guid WorkTaskId,
    DateOnly WorkDate,
    int DurationMinutes,
    string? Description = null) : IRequest<Result<TimeEntryResult>>;
