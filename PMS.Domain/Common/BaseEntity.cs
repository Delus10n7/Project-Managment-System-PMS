namespace PMS.Domain.Common;

/// <summary>
/// Базовый класс доменной сущности с уникальным идентификатором.
/// </summary>
public abstract class BaseEntity : IEquatable<BaseEntity>
{
    /// <summary>
    /// Уникальный идентификатор сущности.
    /// </summary>
    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>
    /// Конструктор для создания сущности средствами ORM.
    /// </summary>
    protected BaseEntity() { }

    /// <summary>
    /// Сравнивает сущности по идентификатору и типу.
    /// </summary>
    /// <param name="other">Сущность для сравнения.</param>
    /// <returns>true, если сущности имеют одинаковый тип и идентификатор.</returns>
    public bool Equals(BaseEntity? other) =>
        other is not null && GetType() == other.GetType() && Id == other.Id;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is BaseEntity other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    /// <summary>
    /// Проверяет равенство двух сущностей.
    /// </summary>
    public static bool operator ==(BaseEntity? left, BaseEntity? right) =>
        ReferenceEquals(left, right) || (left is not null && left.Equals(right));

    /// <summary>
    /// Проверяет неравенство двух сущностей.
    /// </summary>
    public static bool operator !=(BaseEntity? left, BaseEntity? right) => !(left == right);
}
