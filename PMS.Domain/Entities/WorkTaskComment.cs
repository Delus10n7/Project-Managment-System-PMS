using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Комментарий пользователя к рабочей задаче.
/// </summary>
public class WorkTaskComment : AuditableEntity
{
    /// <summary>Идентификатор рабочей задачи.</summary>
    public Guid WorkTaskId { get; private set; }
    /// <summary>Рабочая задача, к которой относится комментарий.</summary>
    public WorkTask WorkTask { get; private set; } = null!;
    /// <summary>Идентификатор автора комментария.</summary>
    public Guid AuthorId { get; private set; }
    /// <summary>Автор комментария.</summary>
    public User Author { get; private set; } = null!;
    /// <summary>Текст комментария.</summary>
    public string Content { get; private set; } = string.Empty;

    private WorkTaskComment() { }

    /// <summary>Создаёт комментарий к рабочей задаче.</summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="authorId">Идентификатор автора.</param>
    /// <param name="content">Текст комментария.</param>
    public WorkTaskComment(Guid workTaskId, Guid authorId, string content)
    {
        if (workTaskId == Guid.Empty) throw new ArgumentException("Задача обязательна.", nameof(workTaskId));
        if (authorId == Guid.Empty) throw new ArgumentException("Автор обязателен.", nameof(authorId));
        WorkTaskId = workTaskId;
        AuthorId = authorId;
        UpdateContent(content);
    }

    /// <summary>Изменяет текст комментария.</summary>
    /// <param name="content">Новый текст.</param>
    public void UpdateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Комментарий не может быть пустым.", nameof(content));
        Content = content.Trim();
        MarkAsUpdated();
    }
}
