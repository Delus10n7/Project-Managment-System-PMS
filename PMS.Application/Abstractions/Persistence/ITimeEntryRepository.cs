using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий записей учёта рабочего времени.
/// </summary>
public interface ITimeEntryRepository
{
    /// <summary>Возвращает запись по идентификатору.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<TimeEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает активный таймер пользователя.
    /// Использует filtered unique index <c>UX_TimeEntries_ActiveTimer_PerUser</c>.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<TimeEntry?> GetActiveTimerAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Возвращает записи времени пользователя за период.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="dateFrom">Начало периода.</param>
    /// <param name="dateTo">Окончание периода.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<TimeEntry>> GetByUserAndPeriodAsync(
        Guid userId, DateOnly dateFrom, DateOnly dateTo, CancellationToken cancellationToken);

    /// <summary>Добавляет запись времени.</summary>
    /// <param name="entry">Запись.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(TimeEntry entry, CancellationToken cancellationToken);

    /// <summary>Обновляет запись времени.</summary>
    /// <param name="entry">Запись.</param>
    void Update(TimeEntry entry);
}
