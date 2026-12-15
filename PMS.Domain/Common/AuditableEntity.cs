namespace PMS.Domain.Common;

/// <summary>
/// Базовая сущность, для которой фиксируются даты создания и последнего изменения.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>
    /// Дата и время создания сущности в UTC.
    /// </summary>
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата и время последнего изменения сущности в UTC.
    /// </summary>
    public DateTime? UpdatedAtUtc { get; private set; }

    /// <summary>
    /// Обновляет дату последнего изменения.
    /// </summary>
    public void MarkAsUpdated() => UpdatedAtUtc = DateTime.UtcNow;
}
