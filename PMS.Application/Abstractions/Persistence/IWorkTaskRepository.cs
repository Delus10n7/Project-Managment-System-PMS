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
}
