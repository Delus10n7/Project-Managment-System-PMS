using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий проектов.
/// </summary>
public interface IProjectRepository
{
    /// <summary>Возвращает проект по идентификатору.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Добавляет проект.</summary>
    /// <param name="project">Проект.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(Project project, CancellationToken cancellationToken);

    /// <summary>Обновляет проект.</summary>
    /// <param name="project">Проект.</param>
    void Update(Project project);
}
