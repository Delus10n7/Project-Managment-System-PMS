using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий рабочих задач.
/// </summary>
public interface IWorkTaskRepository
{
    /// <summary>Возвращает задачу по идентификатору.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<WorkTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, существует ли задача.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает задачи, назначенные пользователю (use case «Просмотр своих задач»).
    /// Отменённые (<c>Cancelled</c>) задачи не включаются.
    /// </summary>
    /// <param name="assigneeId">Идентификатор исполнителя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTask>> GetByAssigneeAsync(
        Guid assigneeId, CancellationToken cancellationToken);

    /// <summary>Добавляет задачу.</summary>
    /// <param name="workTask">Задача.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(WorkTask workTask, CancellationToken cancellationToken);

    /// <summary>Обновляет задачу.</summary>
    /// <param name="workTask">Задача.</param>
    void Update(WorkTask workTask);
}
