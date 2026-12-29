using PMS.Domain.Entities;

namespace PMS.Application.Features.Timesheets.Common;

/// <summary>
/// Проекция элемента табеля для возврата в API.
/// </summary>
/// <param name="Id">Идентификатор элемента табеля.</param>
/// <param name="TimeEntryId">Идентификатор исходной записи времени.</param>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="UserId">Идентификатор владельца времени.</param>
/// <param name="WorkDate">Дата работы.</param>
/// <param name="DurationMinutes">Продолжительность в минутах.</param>
/// <param name="HourlyRateSnapshot">Снимок ставки на момент включения.</param>
public sealed record TimesheetEntryResult(
    Guid Id,
    Guid TimeEntryId,
    Guid WorkTaskId,
    Guid ProjectId,
    Guid UserId,
    DateOnly WorkDate,
    int DurationMinutes,
    decimal? HourlyRateSnapshot)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="entry">Элемент табеля.</param>
    public static TimesheetEntryResult From(TimesheetEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new TimesheetEntryResult(
            entry.Id, entry.TimeEntryId, entry.WorkTaskId, entry.ProjectId,
            entry.UserId, entry.WorkDate, entry.DurationMinutes, entry.HourlyRateSnapshot);
    }
}
