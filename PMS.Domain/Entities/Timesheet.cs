using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Табель рабочего времени пользователя за определённый период.
/// </summary>
public class Timesheet : AuditableEntity
{
    /// <summary>Идентификатор владельца табеля.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Пользователь, которому принадлежит табель.</summary>
    public User User { get; private set; } = null!;

    /// <summary>Начало отчётной недели.</summary>
    public DateOnly WeekStart { get; private set; }

    /// <summary>Окончание отчётной недели.</summary>
    public DateOnly WeekEnd { get; private set; }

    /// <summary>Текущее состояние табеля.</summary>
    public TimesheetStatus Status { get; private set; } = TimesheetStatus.Draft;

    /// <summary>Дата отправки на утверждение в UTC.</summary>
    public DateTime? SubmittedAtUtc { get; private set; }

    /// <summary>Дата утверждения в UTC.</summary>
    public DateTime? ApprovedAtUtc { get; private set; }

    /// <summary>Идентификатор утвердившего пользователя.</summary>
    public Guid? ApprovedById { get; private set; }

    /// <summary>Пользователь, утвердивший табель.</summary>
    public User? ApprovedBy { get; private set; }

    /// <summary>Причина отклонения табеля.</summary>
    public string? RejectionReason { get; private set; }

    private readonly List<TimesheetEntry> _entries = [];

    /// <summary>Состав табеля — снимки записей рабочего времени.</summary>
    public IReadOnlyCollection<TimesheetEntry> Entries => _entries.AsReadOnly();

    /// <summary>Суммарная продолжительность по записям табеля в минутах.</summary>
    public int TotalMinutes => _entries.Sum(x => x.DurationMinutes);

    /// <summary>Суммарная продолжительность по записям табеля в часах.</summary>
    public decimal TotalHours => Math.Round(TotalMinutes / 60m, 2);

    /// <summary>
    /// Суммарная стоимость работ по табелю, рассчитанная по снимкам ставок.
    /// Учитываются только записи, для которых сохранён <see cref="TimesheetEntry.HourlyRateSnapshot"/>.
    /// </summary>
    public decimal TotalCost => Math.Round(
        _entries
            .Where(x => x.HourlyRateSnapshot.HasValue)
            .Sum(x => x.DurationMinutes / 60m * x.HourlyRateSnapshot!.Value),
        2);

    private Timesheet() { }

    /// <summary>Создаёт табель за период.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="weekStart">Начало периода.</param>
    /// <param name="weekEnd">Окончание периода.</param>
    public Timesheet(Guid userId, DateOnly weekStart, DateOnly weekEnd)
    {
        if (userId == Guid.Empty) throw new ArgumentException("Пользователь обязателен.", nameof(userId));
        if (weekEnd < weekStart) throw new ArgumentException("Окончание периода не может быть раньше начала.");
        UserId = userId;
        WeekStart = weekStart;
        WeekEnd = weekEnd;
    }

    /// <summary>
    /// Добавляет снимок записи времени в табель.
    /// </summary>
    /// <param name="timeEntry">Исходная запись времени.</param>
    /// <param name="hourlyRateSnapshot">
    /// Снимок стоимости часа на момент включения в табель.
    /// Если не передан — берётся <see cref="User.HourlyRate"/> владельца табеля.
    /// </param>
    public void AddEntry(TimeEntry timeEntry, decimal? hourlyRateSnapshot = null)
    {
        ArgumentNullException.ThrowIfNull(timeEntry);
        EnsureEditable();
        if (timeEntry.UserId != UserId)
            throw new InvalidOperationException("Запись времени принадлежит другому пользователю.");
        if (timeEntry.WorkDate < WeekStart || timeEntry.WorkDate > WeekEnd)
            throw new InvalidOperationException("Запись времени вне периода табеля.");
        if (_entries.Any(x => x.TimeEntryId == timeEntry.Id))
            throw new InvalidOperationException("Запись времени уже включена в табель.");

        // Если ставка не передана явно — фиксируем текущую ставку владельца табеля.
        var rate = hourlyRateSnapshot ?? User?.HourlyRate;

        var entry = new TimesheetEntry(
            Id,
            timeEntry.Id,
            timeEntry.DurationMinutes,
            timeEntry.WorkDate,
            timeEntry.WorkTaskId,
            timeEntry.WorkTask.ProjectId,
            timeEntry.UserId,
            rate);

        _entries.Add(entry);
        MarkAsUpdated();
    }

    /// <summary>Удаляет запись из табеля.</summary>
    /// <param name="entry">Запись для удаления.</param>
    public void RemoveEntry(TimesheetEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        EnsureEditable();
        _entries.Remove(entry);
        MarkAsUpdated();
    }

    /// <summary>Отправляет табель на утверждение.</summary>
    public void Submit()
    {
        if (Status is not (TimesheetStatus.Draft or TimesheetStatus.Rejected))
            throw new InvalidOperationException("Табель нельзя отправить в текущем состоянии.");
        if (_entries.Count == 0) throw new InvalidOperationException("Нельзя отправить пустой табель.");
        if (_entries.Any(x => x.DurationMinutes <= 0)) throw new InvalidOperationException("Табель содержит некорректную продолжительность.");
        Status = TimesheetStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
        ApprovedAtUtc = null;
        ApprovedById = null;
        RejectionReason = null;
        MarkAsUpdated();
    }

    /// <summary>Утверждает отправленный табель.</summary>
    /// <param name="approvedById">Идентификатор утверждающего пользователя.</param>
    public void Approve(Guid approvedById)
    {
        if (Status != TimesheetStatus.Submitted) throw new InvalidOperationException("Утвердить можно только отправленный табель.");
        if (approvedById == Guid.Empty) throw new ArgumentException("Утверждающий пользователь обязателен.", nameof(approvedById));
        Status = TimesheetStatus.Approved;
        ApprovedById = approvedById;
        ApprovedAtUtc = DateTime.UtcNow;
        RejectionReason = null;
        MarkAsUpdated();
    }

    /// <summary>Отклоняет отправленный табель.</summary>
    /// <param name="reason">Причина отклонения.</param>
    public void Reject(string reason)
    {
        if (Status != TimesheetStatus.Submitted) throw new InvalidOperationException("Отклонить можно только отправленный табель.");
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Укажите причину отклонения.", nameof(reason));
        Status = TimesheetStatus.Rejected;
        RejectionReason = reason.Trim();
        ApprovedById = null;
        ApprovedAtUtc = null;
        MarkAsUpdated();
    }

    /// <summary>Возвращает отклонённый или утверждённый табель в черновик для корректировки.</summary>
    public void Reopen()
    {
        if (Status is not (TimesheetStatus.Approved or TimesheetStatus.Rejected))
            throw new InvalidOperationException("Повторно открыть можно только утверждённый или отклонённый табель.");
        Status = TimesheetStatus.Draft;
        SubmittedAtUtc = null;
        ApprovedAtUtc = null;
        ApprovedById = null;
        RejectionReason = null;
        MarkAsUpdated();
    }

    private void EnsureEditable()
    {
        if (Status is not (TimesheetStatus.Draft or TimesheetStatus.Rejected))
            throw new InvalidOperationException("Состав табеля нельзя изменять в текущем состоянии.");
    }
}
