using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTaskComments.Common;

/// <summary>Проекция комментария к задаче.</summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="AuthorId">Идентификатор автора.</param>
/// <param name="AuthorFullName">Полное имя автора.</param>
/// <param name="Content">Текст комментария.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент изменения в UTC.</param>
public sealed record WorkTaskCommentResult(
    Guid Id,
    Guid WorkTaskId,
    Guid AuthorId,
    string AuthorFullName,
    string Content,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="comment">Комментарий (с загруженным <see cref="WorkTaskComment.Author"/>).</param>
    public static WorkTaskCommentResult From(WorkTaskComment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);
        return new WorkTaskCommentResult(
            comment.Id,
            comment.WorkTaskId,
            comment.AuthorId,
            comment.Author?.FullName ?? string.Empty,
            comment.Content,
            comment.CreatedAtUtc,
            comment.UpdatedAtUtc);
    }
}
