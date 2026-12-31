using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий этапов проектов.</summary>
public interface IProjectStageRepository
{
    /// <summary>Возвращает этап по идентификатору.</summary>
    /// <param name="id">Идентификатор этапа.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<ProjectStage?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает этапы проекта, упорядоченные по <c>Order</c> по возрастанию.
    /// </summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<ProjectStage>> GetByProjectAsync(
        Guid projectId, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, существует ли в проекте этап с указанным порядковым номером.
    /// Используется для валидации уникальности перед вставкой (уникальный
    /// индекс на <c>(ProjectId, Order)</c>).
    /// </summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="order">Порядковый номер.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<bool> ExistsWithOrderAsync(
        Guid projectId, int order, CancellationToken cancellationToken);

    /// <summary>Добавляет этап.</summary>
    /// <param name="stage">Этап.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(ProjectStage stage, CancellationToken cancellationToken);

    /// <summary>Обновляет этап.</summary>
    /// <param name="stage">Этап.</param>
    void Update(ProjectStage stage);
}
