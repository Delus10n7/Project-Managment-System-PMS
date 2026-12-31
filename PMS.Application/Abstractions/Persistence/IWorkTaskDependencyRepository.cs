using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий зависимостей между рабочими задачами.</summary>
public interface IWorkTaskDependencyRepository
{
    /// <summary>
    /// Возвращает зависимости задачи: задачи, которые должны быть завершены
    /// до начала текущей (<c>WorkTaskId = workTaskId</c>). Включает навигации
    /// <see cref="WorkTaskDependency.WorkTask"/> и
    /// <see cref="WorkTaskDependency.DependsOnWorkTask"/>.
    /// </summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTaskDependency>> GetDependenciesAsync(
        Guid workTaskId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает зависимые задачи: задачи, которые зависят от текущей
    /// (<c>DependsOnWorkTaskId = workTaskId</c>). Включает навигации.
    /// </summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTaskDependency>> GetDependentsAsync(
        Guid workTaskId, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, существует ли уже такая зависимость
    /// (<paramref name="workTaskId"/> зависит от <paramref name="dependsOnWorkTaskId"/>).
    /// </summary>
    /// <param name="workTaskId">Зависимая задача.</param>
    /// <param name="dependsOnWorkTaskId">Задача, от которой зависит.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<bool> ExistsAsync(
        Guid workTaskId, Guid dependsOnWorkTaskId, CancellationToken cancellationToken);

    /// <summary>Добавляет зависимость.</summary>
    /// <param name="dependency">Зависимость.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(WorkTaskDependency dependency, CancellationToken cancellationToken);

    /// <summary>Удаляет зависимость.</summary>
    /// <param name="dependency">Зависимость.</param>
    void Remove(WorkTaskDependency dependency);
}
