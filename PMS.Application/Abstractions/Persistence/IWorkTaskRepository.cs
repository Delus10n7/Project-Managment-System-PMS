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
    /// Реализация должна возвращать задачи со статусами, отличными от
    /// <see cref="PMS.Domain.Enums.WorkTaskStatus.Cancelled"/>, либо все — на усмотрение
    /// сценария-потребителя.
    /// </summary>
    /// <param name="assigneeId">Идентификатор исполнителя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTask>> GetByAssigneeAsync(
        Guid assigneeId, CancellationToken cancellationToken);
}
