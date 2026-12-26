using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Запись о времени, затраченном пользователем на выполнение рабочей задачи.
/// </summary>
public class TimeEntry : AuditableEntity
{
    /// <summary>Идентификатор рабочей задачи.</summary>
    public Guid WorkTaskId { get; private set; }
    /// <summary>Рабочая задача.</summary>
    public WorkTask WorkTask { get; private set; } = null!;
    /// <summary>Идентификатор пользователя.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Пользователь, зарегистрировавший время.</summary>
    public User User { get; private set; } = null!;
    /// <summary>Дата, за которую учитывается время.</summary>
    public DateOnly WorkDate { get; private set; }
    /// <summary>Продолжительность в минутах.</summary>
    public int DurationMinutes { get; private set; }
    /// <summary>Момент запуска таймера в UTC.</summary>
    public DateTime? StartedAtUtc { get; private set; }
    /// <summary>Момент остановки таймера в UTC.</summary>
    public DateTime? EndedAtUtc { get; private set; }
    /// <summary>Источник регистрации времени.</summary>
    public TimeEntrySource Source { get; private set; }
    /// <summary>Описание выполненной работы.</summary>
    public string? Description { get; private set; }
    /// <summary>Признак работающего таймера.</summary>
    public bool IsRunning { get; private set; }

    private TimeEntry() { }

    /// <summary>Запускает таймер учёта времени.</summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="description">Описание работы.</param>
    /// <param name="startedAtUtc">
    /// Момент запуска в UTC. Если не задан — используется <see cref="DateTime.UtcNow"/>.
    /// Передавайте значение из <c>IDateTimeProvider</c> для тестируемости сценариев.
    /// </param>
    /// <returns>Новая запись с активным таймером.</returns>
    /// <exception cref="ArgumentException">
    /// Выбрасывается, если идентификаторы пустые или переданное время не в UTC.
    /// </exception>
    public static TimeEntry StartTimer(
        Guid workTaskId,
        Guid userId,
        string? description = null,
        DateTime? startedAtUtc = null)
    {
        ValidateIds(workTaskId, userId);

        var started = startedAtUtc ?? DateTime.UtcNow;
        if (startedAtUtc.HasValue && started.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Время должно быть в UTC.", nameof(startedAtUtc));

        return new TimeEntry
        {
            WorkTaskId = workTaskId,
            UserId = userId,
            WorkDate = DateOnly.FromDateTime(started),
            StartedAtUtc = started,
            Source = TimeEntrySource.Timer,
            Description = Normalize(description),
            IsRunning = true
        };
    }

    /// <summary>Создаёт запись рабочего времени вручную.</summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="workDate">Дата выполнения работы.</param>
    /// <param name="durationMinutes">Продолжительность в минутах.</param>
    /// <param name="description">Описание работы.</param>
    /// <returns>Новая ручная запись времени.</returns>
    public static TimeEntry CreateManual(Guid workTaskId, Guid userId, DateOnly workDate,
        int durationMinutes, string? description = null)
    {
        ValidateIds(workTaskId, userId);
        if (durationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(durationMinutes),
                "Продолжительность должна быть больше нуля.");

        return new TimeEntry
        {
            WorkTaskId = workTaskId,
            UserId = userId,
            WorkDate = workDate,
            DurationMinutes = durationMinutes,
            Source = TimeEntrySource.Manual,
            Description = Normalize(description)
        };
    }

    /// <summary>Останавливает таймер и рассчитывает продолжительность.</summary>
    /// <param name="endedAtUtc">
    /// Время остановки в UTC; если не задано, используется текущее время.
    /// </param>
    public void StopTimer(DateTime? endedAtUtc = null)
    {
        if (Source != TimeEntrySource.Timer || !IsRunning || StartedAtUtc is null)
            throw new InvalidOperationException("Активный таймер отсутствует.");

        var end = endedAtUtc ?? DateTime.UtcNow;
        if (end.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Время должно быть в UTC.", nameof(endedAtUtc));
        if (end <= StartedAtUtc.Value)
            throw new ArgumentException("Остановка должна быть позже запуска.", nameof(endedAtUtc));

        EndedAtUtc = end;
        DurationMinutes = Math.Max(
            1,
            (int)Math.Round((end - StartedAtUtc.Value).TotalMinutes, MidpointRounding.AwayFromZero));
        WorkDate = DateOnly.FromDateTime(StartedAtUtc.Value);
        IsRunning = false;
        MarkAsUpdated();
    }

    /// <summary>Корректирует ручную запись рабочего времени.</summary>
    /// <param name="workDate">Новая дата работы.</param>
    /// <param name="durationMinutes">Новая продолжительность.</param>
    public void UpdateManualEntry(DateOnly workDate, int durationMinutes)
    {
        if (Source != TimeEntrySource.Manual)
            throw new InvalidOperationException("Можно изменять только ручные записи.");
        if (durationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Продолжительность должна быть больше нуля.");

        WorkDate = workDate;
        DurationMinutes = durationMinutes;
        MarkAsUpdated();
    }

    /// <summary>Изменяет описание записи.</summary>
    /// <param name="description">Новое описание.</param>
    public void UpdateDescription(string? description)
    {
        Description = Normalize(description);
        MarkAsUpdated();
    }

    private static void ValidateIds(Guid workTaskId, Guid userId)
    {
        if (workTaskId == Guid.Empty)
            throw new ArgumentException("Задача обязательна.", nameof(workTaskId));
        if (userId == Guid.Empty)
            throw new ArgumentException("Пользователь обязателен.", nameof(userId));
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
