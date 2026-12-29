using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий табелей учёта рабочего времени.
/// </summary>
public interface ITimesheetRepository
{
    /// <summary>Возвращает табель по идентификатору без записей.</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Timesheet?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает табель по идентификатору с загруженным составом (<see cref="Timesheet.Entries"/>).
    /// Используется всеми сценариями, где требуется доступ к записям табеля.
    /// </summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Timesheet?> GetByIdWithEntriesAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Возвращает табель пользователя за период.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="weekStart">Начало периода.</param>
    /// <param name="weekEnd">Окончание периода.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Timesheet?> GetByUserAndPeriodAsync(
        Guid userId, DateOnly weekStart, DateOnly weekEnd, CancellationToken cancellationToken);

    /// <summary>Возвращает все табели пользователя с загруженным составом.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<Timesheet>> GetByUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Возвращает табели в указанном статусе с загруженным составом.</summary>
    /// <param name="status">Статус табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<Timesheet>> GetByStatusAsync(TimesheetStatus status, CancellationToken cancellationToken);

    /// <summary>Добавляет табель.</summary>
    /// <param name="timesheet">Табель.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(Timesheet timesheet, CancellationToken cancellationToken);

    /// <summary>Обновляет табель.</summary>
    /// <param name="timesheet">Табель.</param>
    void Update(Timesheet timesheet);
}
