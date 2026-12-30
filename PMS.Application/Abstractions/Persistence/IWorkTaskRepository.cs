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

    /// <summary>Добавляет задачу.</summary>
    Task AddAsync(WorkTask workTask, CancellationToken cancellationToken);

    /// <summary>Обновляет задачу.</summary>
    void Update(WorkTask workTask);

    /// <summary>Удаляет задачу.</summary>
    void Remove(WorkTask workTask);

    /// <summary>Проверяет, есть ли у задачи подзадачи (задачи с <c>ParentWorkTaskId = id</c>).</summary>
    Task<bool> HasSubtasksAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, зависят ли от задачи другие задачи (<c>DependsOnWorkTaskId = id</c>).</summary>
    Task<bool> HasDependentTasksAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, есть ли по задаче учёт времени.</summary>
    Task<bool> HasTimeEntriesAsync(Guid id, CancellationToken cancellationToken);
}
