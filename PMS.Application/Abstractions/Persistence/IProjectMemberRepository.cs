using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий участий пользователей в проектах.</summary>
public interface IProjectMemberRepository
{
    /// <summary>
    /// Возвращает участие по паре (проект, пользователь) с загруженным
    /// <see cref="ProjectMember.User"/>.
    /// </summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<ProjectMember?> GetByProjectAndUserAsync(
        Guid projectId, Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает список участников проекта с загруженными пользователями,
    /// упорядоченный по роли, затем по имени.
    /// </summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<ProjectMember>> GetByProjectAsync(
        Guid projectId, CancellationToken cancellationToken);

    /// <summary>Добавляет участника.</summary>
    /// <param name="member">Участие.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(ProjectMember member, CancellationToken cancellationToken);

    /// <summary>Обновляет участие.</summary>
    /// <param name="member">Участие.</param>
    void Update(ProjectMember member);

    /// <summary>Удаляет участие.</summary>
    /// <param name="member">Участие.</param>
    void Remove(ProjectMember member);
}
