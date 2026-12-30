using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий комментариев к рабочим задачам.</summary>
public interface IWorkTaskCommentRepository
{
    /// <summary>
    /// Возвращает комментарий по идентификатору с загруженным автором
    /// (<see cref="WorkTaskComment.Author"/>).
    /// </summary>
    /// <param name="id">Идентификатор комментария.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<WorkTaskComment?> GetByIdWithAuthorAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает комментарии задачи с загруженными авторами,
    /// упорядоченные по времени создания (от старых к новым).
    /// </summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTaskComment>> GetByTaskAsync(
        Guid workTaskId, CancellationToken cancellationToken);

    /// <summary>Добавляет комментарий.</summary>
    /// <param name="comment">Комментарий.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(WorkTaskComment comment, CancellationToken cancellationToken);

    /// <summary>Обновляет комментарий.</summary>
    /// <param name="comment">Комментарий.</param>
    void Update(WorkTaskComment comment);

    /// <summary>Удаляет комментарий.</summary>
    /// <param name="comment">Комментарий.</param>
    void Remove(WorkTaskComment comment);
}
