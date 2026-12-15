using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Запись журнала аудита о действии пользователя над объектом системы.
/// </summary>
public class AuditLog : BaseEntity
{
    /// <summary>Идентификатор пользователя, выполнившего действие.</summary>
    public Guid? UserId { get; private set; }
    /// <summary>Пользователь, выполнивший действие.</summary>
    public User? User { get; private set; }
    /// <summary>Тип изменённой сущности.</summary>
    public string EntityType { get; private set; } = string.Empty;
    /// <summary>Идентификатор изменённой сущности.</summary>
    public Guid EntityId { get; private set; }
    /// <summary>Тип выполненного действия.</summary>
    public AuditAction Action { get; private set; }
    /// <summary>Текстовое описание действия.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Сериализованные старые значения объекта.</summary>
    public string? OldValues { get; private set; }
    /// <summary>Сериализованные новые значения объекта.</summary>
    public string? NewValues { get; private set; }
    /// <summary>Дата и время события в UTC.</summary>
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;

    private AuditLog() { }

    /// <summary>Создаёт запись журнала аудита.</summary>
    /// <param name="entityType">Тип сущности.</param>
    /// <param name="entityId">Идентификатор сущности.</param>
    /// <param name="action">Выполненное действие.</param>
    /// <param name="description">Описание.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="oldValues">Старые значения в формате JSON.</param>
    /// <param name="newValues">Новые значения в формате JSON.</param>
    public AuditLog(string entityType, Guid entityId, AuditAction action, string description,
        Guid? userId = null, string? oldValues = null, string? newValues = null)
    {
        if (string.IsNullOrWhiteSpace(entityType)) throw new ArgumentException("Тип сущности обязателен.", nameof(entityType));
        if (entityId == Guid.Empty) throw new ArgumentException("Идентификатор сущности обязателен.", nameof(entityId));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Описание обязательно.", nameof(description));
        EntityType = entityType.Trim();
        EntityId = entityId;
        Action = action;
        Description = description.Trim();
        UserId = userId;
        OldValues = oldValues;
        NewValues = newValues;
    }
}
