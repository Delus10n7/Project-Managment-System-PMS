using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий спринтов.</summary>
public interface ISprintRepository
{
    /// <summary>Возвращает спринт по идентификатору.</summary>
    /// <param name="id">Идентификатор спринта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Sprint?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Возвращает спринты проекта, упорядоченные по дате начала (по убыванию).</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<Sprint>> GetByProjectAsync(
        Guid projectId, CancellationToken cancellationToken);

    /// <summary>Добавляет спринт.</summary>
    /// <param name="sprint">Спринт.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(Sprint sprint, CancellationToken cancellationToken);

    /// <summary>Обновляет спринт.</summary>
    /// <param name="sprint">Спринт.</param>
    void Update(Sprint sprint);
}
