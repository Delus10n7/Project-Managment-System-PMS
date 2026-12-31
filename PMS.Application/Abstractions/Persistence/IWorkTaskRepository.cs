using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий рабочих задач.</summary>
public interface IWorkTaskRepository
{
    /// <summary>Возвращает задачу по идентификатору.</summary>
    Task<WorkTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, существует ли задача.</summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Возвращает задачи, назначенные пользователю (без отменённых).</summary>
    Task<IReadOnlyList<WorkTask>> GetByAssigneeAsync(
        Guid assigneeId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает задачи, требующие уведомления о дедлайне:
    /// дедлайн в диапазоне <paramref name="fromDate"/>..<paramref name="toDate"/>,
    /// задача не в статусе <c>Completed</c>/<c>Cancelled</c>, есть исполнитель.
    /// </summary>
    /// <param name="fromDate">Начало диапазона дедлайнов (включительно).</param>
    /// <param name="toDate">Окончание диапазона дедлайнов (включительно).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTask>> GetNotifiableWithDeadlineInRangeAsync(
        DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken);

    /// <summary>Добавляет задачу.</summary>
    Task AddAsync(WorkTask workTask, CancellationToken cancellationToken);

    /// <summary>Обновляет задачу.</summary>
    void Update(WorkTask workTask);

    /// <summary>Удаляет задачу.</summary>
    void Remove(WorkTask workTask);

    /// <summary>Проверяет, есть ли у задачи подзадачи.</summary>
    Task<bool> HasSubtasksAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, зависят ли от задачи другие задачи.</summary>
    Task<bool> HasDependentTasksAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, есть ли по задаче учёт времени.</summary>
    Task<bool> HasTimeEntriesAsync(Guid id, CancellationToken cancellationToken);
}
