using MediatR;

using PMS.Application.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.TimeEntries.StartTimer;

/// <summary>
/// Команда запуска таймера учёта времени по задаче.
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="Description">Описание работы.</param>
public sealed record StartTimerCommand(Guid WorkTaskId, string? Description)
    : IRequest<Result<TimeEntryResult>>;

/// <summary>
/// Результат операции над записью времени.
/// Используется как HTTP-модель ответа и генерируется NSwag в <c>PMS.ApiClient</c>.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="WorkDate">Дата работы.</param>
/// <param name="DurationMinutes">Продолжительность в минутах.</param>
/// <param name="IsRunning">Признак активного таймера.</param>
/// <param name="StartedAtUtc">Момент запуска в UTC.</param>
/// <param name="EndedAtUtc">Момент остановки в UTC.</param>
/// <param name="Description">Описание работы.</param>
public sealed record TimeEntryResult(
    Guid Id,
    Guid WorkTaskId,
    Guid UserId,
    DateOnly WorkDate,
    int DurationMinutes,
    bool IsRunning,
    DateTime? StartedAtUtc,
    DateTime? EndedAtUtc,
    string? Description)
{
    /// <summary>Преобразует доменную сущность в результат сценария.</summary>
    /// <param name="entry">Запись времени.</param>
    public static TimeEntryResult From(TimeEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new TimeEntryResult(
            entry.Id, entry.WorkTaskId, entry.UserId, entry.WorkDate,
            entry.DurationMinutes, entry.IsRunning,
            entry.StartedAtUtc, entry.EndedAtUtc, entry.Description);
    }
}
