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
        if (userId == Guid.Empty)
            throw new ArgumentException("Пользователь обязателен.", nameof(userId));
        if (weekEnd < weekStart)
            throw new ArgumentException("Окончание периода не может быть раньше начала.");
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
    /// Параметр обязателен: он может быть <c>null</c> (если ставка у сотрудника не задана),
    /// но должен передаваться явно — чтобы исключить молчаливую потерю стоимости
    /// из-за незагруженной навигации <see cref="User"/>.
    /// Ответственность за получение ставки (из <see cref="User.HourlyRate"/>)
    /// лежит на слое Application.
    /// </param>
    public void AddEntry(TimeEntry timeEntry, decimal? hourlyRateSnapshot)
    {
        ArgumentNullException.ThrowIfNull(timeEntry);
        EnsureEditable();

        if (timeEntry.UserId != UserId)
            throw new InvalidOperationException("Запись времени принадлежит другому пользователю.");
        if (timeEntry.WorkDate < WeekStart || timeEntry.WorkDate > WeekEnd)
            throw new InvalidOperationException("Запись времени вне периода табеля.");
        if (_entries.Any(x => x.TimeEntryId == timeEntry.Id))
            throw new InvalidOperationException("Запись времени уже включена в табель.");
        if (hourlyRateSnapshot < 0)
            throw new ArgumentOutOfRangeException(nameof(hourlyRateSnapshot),
                "Ставка не может быть отрицательной.");

        var entry = new TimesheetEntry(
            Id,
            timeEntry.Id,
            timeEntry.DurationMinutes,
            timeEntry.WorkDate,
            timeEntry.WorkTaskId,
            timeEntry.WorkTask.ProjectId,
            timeEntry.UserId,
            hourlyRateSnapshot);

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

    /// <summary>
    /// Корректирует продолжительность записи табеля.
    /// Доступна только в состоянии <see cref="TimesheetStatus.Submitted"/> —
    /// используется руководителем при утверждении табеля
    /// (требование ТЗ «Возможность корректировки записей с фиксацией в аудите»).
    /// Запись факта корректировки в <c>AuditLog</c> выполняет сценарий Application.
    /// </summary>
    /// <param name="entry">Запись табеля, принадлежащая этому табелю.</param>
    /// <param name="newDurationMinutes">Новая продолжительность в минутах.</param>
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, если табель не в состоянии <see cref="TimesheetStatus.Submitted"/>
    /// или запись не принадлежит табелю.
    /// </exception>
    public void CorrectEntry(TimesheetEntry entry, int newDurationMinutes)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (Status != TimesheetStatus.Submitted)
            throw new InvalidOperationException(
                "Корректировать записи можно только в отправленном табеле.");
        if (!_entries.Contains(entry))
            throw new InvalidOperationException("Запись не принадлежит табелю.");

        entry.SetDuration(newDurationMinutes);
        MarkAsUpdated();
    }

    /// <summary>Отправляет табель на утверждение.</summary>
    /// <param name="submittedAtUtc">
    /// Момент отправки в UTC. Если не задан — используется <see cref="DateTime.UtcNow"/>.
    /// </param>
    public void Submit(DateTime? submittedAtUtc = null)
    {
        if (Status is not (TimesheetStatus.Draft or TimesheetStatus.Rejected))
            throw new InvalidOperationException("Табель нельзя отправить в текущем состоянии.");
        if (_entries.Count == 0)
            throw new InvalidOperationException("Нельзя отправить пустой табель.");
        if (_entries.Any(x => x.DurationMinutes <= 0))
            throw new InvalidOperationException("Табель содержит некорректную продолжительность.");
        if (submittedAtUtc.HasValue && submittedAtUtc.Value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Время должно быть в UTC.", nameof(submittedAtUtc));

        Status = TimesheetStatus.Submitted;
        SubmittedAtUtc = submittedAtUtc ?? DateTime.UtcNow;
        ApprovedAtUtc = null;
        ApprovedById = null;
        RejectionReason = null;
        MarkAsUpdated();
    }

    /// <summary>Утверждает отправленный табель.</summary>
    /// <param name="approvedById">Идентификатор утверждающего пользователя.</param>
    /// <param name="approvedAtUtc">
    /// Момент утверждения в UTC. Если не задан — используется <see cref="DateTime.UtcNow"/>.
    /// </param>
    public void Approve(Guid approvedById, DateTime? approvedAtUtc = null)
    {
        if (Status != TimesheetStatus.Submitted)
            throw new InvalidOperationException("Утвердить можно только отправленный табель.");
        if (approvedById == Guid.Empty)
            throw new ArgumentException("Утверждающий пользователь обязателен.", nameof(approvedById));
        if (approvedAtUtc.HasValue && approvedAtUtc.Value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Время должно быть в UTC.", nameof(approvedAtUtc));

        Status = TimesheetStatus.Approved;
        ApprovedById = approvedById;
        ApprovedAtUtc = approvedAtUtc ?? DateTime.UtcNow;
        RejectionReason = null;
        MarkAsUpdated();
    }

    /// <summary>Отклоняет отправленный табель.</summary>
    /// <param name="reason">Причина отклонения.</param>
    public void Reject(string reason)
    {
        if (Status != TimesheetStatus.Submitted)
            throw new InvalidOperationException("Отклонить можно только отправленный табель.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Укажите причину отклонения.", nameof(reason));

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
            throw new InvalidOperationException(
                "Повторно открыть можно только утверждённый или отклонённый табель.");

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
