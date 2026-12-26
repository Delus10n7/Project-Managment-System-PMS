using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Элемент табеля, сохраняющий снимок записи рабочего времени
/// с денормализованными полями для построения отчётов без джойнов.
/// </summary>
public class TimesheetEntry : BaseEntity
{
    /// <summary>Идентификатор табеля.</summary>
    public Guid TimesheetId { get; private set; }

    /// <summary>Табель, в который включена запись.</summary>
    public Timesheet Timesheet { get; private set; } = null!;

    /// <summary>Идентификатор исходной записи рабочего времени.</summary>
    public Guid TimeEntryId { get; private set; }

    /// <summary>Исходная запись рабочего времени.</summary>
    public TimeEntry TimeEntry { get; private set; } = null!;

    /// <summary>Идентификатор пользователя — владельца времени.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Идентификатор задачи.</summary>
    public Guid WorkTaskId { get; private set; }

    /// <summary>Идентификатор проекта.</summary>
    public Guid ProjectId { get; private set; }

    /// <summary>Дата, за которую учитывается время.</summary>
    public DateOnly WorkDate { get; private set; }

    /// <summary>Продолжительность в минутах на момент включения в табель.</summary>
    public int DurationMinutes { get; private set; }

    /// <summary>Снимок стоимости часа пользователя на момент включения записи в табель.</summary>
    public decimal? HourlyRateSnapshot { get; private set; }

    private TimesheetEntry() { }

    /// <summary>Создаёт элемент табеля на основе записи времени.</summary>
    /// <param name="timesheetId">Идентификатор табеля.</param>
    /// <param name="timeEntryId">Идентификатор записи времени.</param>
    /// <param name="durationMinutes">Зафиксированная продолжительность в минутах.</param>
    /// <param name="workDate">Дата работы.</param>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="hourlyRateSnapshot">Снимок стоимости часа или null.</param>
    public TimesheetEntry(Guid timesheetId, Guid timeEntryId, int durationMinutes,
        DateOnly workDate, Guid workTaskId, Guid projectId, Guid userId,
        decimal? hourlyRateSnapshot = null)
    {
        if (timesheetId == Guid.Empty)
            throw new ArgumentException("Табель обязателен.", nameof(timesheetId));
        if (timeEntryId == Guid.Empty)
            throw new ArgumentException("Запись времени обязательна.", nameof(timeEntryId));
        if (durationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Продолжительность должна быть больше нуля.");
        if (workTaskId == Guid.Empty)
            throw new ArgumentException("Задача обязательна.", nameof(workTaskId));
        if (projectId == Guid.Empty)
            throw new ArgumentException("Проект обязателен.", nameof(projectId));
        if (userId == Guid.Empty)
            throw new ArgumentException("Пользователь обязателен.", nameof(userId));
        if (hourlyRateSnapshot < 0)
            throw new ArgumentOutOfRangeException(nameof(hourlyRateSnapshot),
                "Ставка не может быть отрицательной.");

        TimesheetId = timesheetId;
        TimeEntryId = timeEntryId;
        DurationMinutes = durationMinutes;
        WorkDate = workDate;
        WorkTaskId = workTaskId;
        ProjectId = projectId;
        UserId = userId;
        HourlyRateSnapshot = hourlyRateSnapshot;
    }

    /// <summary>
    /// Изменяет продолжительность записи.
    /// Используется при корректировке табеля руководителем
    /// (требование ТЗ «Возможность корректировки записей с фиксацией в аудите»).
    /// </summary>
    /// <param name="durationMinutes">Новая продолжительность в минутах (строго больше нуля).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если продолжительность не положительна.
    /// </exception>
    public void SetDuration(int durationMinutes)
    {
        if (durationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(durationMinutes),
                "Продолжительность должна быть больше нуля.");
        DurationMinutes = durationMinutes;
    }
}
