using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Токен обновления сессии пользователя.
/// Хранится в базе для возможности отзыва и ротации.
/// </summary>
public class RefreshToken : BaseEntity
{
    /// <summary>Идентификатор пользователя — владельца токена.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Пользователь — владелец токена.</summary>
    public User User { get; private set; } = null!;

    /// <summary>Криптографически стойкое значение токена.</summary>
    public string Token { get; private set; } = string.Empty;

    /// <summary>Момент истечения срока действия в UTC.</summary>
    public DateTime ExpiresAtUtc { get; private set; }

    /// <summary>Момент создания токена в UTC.</summary>
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    /// <summary>Момент отзыва токена в UTC, если отозван.</summary>
    public DateTime? RevokedAtUtc { get; private set; }

    /// <summary>Значение токена, которым данный был заменён при ротации.</summary>
    public string? ReplacedByToken { get; private set; }

    /// <summary>Признак того, что токен активен (не отозван и не истёк).</summary>
    public bool IsActive => RevokedAtUtc is null && ExpiresAtUtc > DateTime.UtcNow;

    private RefreshToken() { }

    /// <summary>Создаёт новый refresh-токен.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="token">Значение токена.</param>
    /// <param name="expiresAtUtc">Момент истечения в UTC.</param>
    public RefreshToken(Guid userId, string token, DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty) throw new ArgumentException("Пользователь обязателен.", nameof(userId));
        if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Токен обязателен.", nameof(token));
        if (expiresAtUtc <= DateTime.UtcNow) throw new ArgumentException("Срок действия должен быть в будущем.", nameof(expiresAtUtc));
        UserId = userId;
        Token = token;
        ExpiresAtUtc = expiresAtUtc;
    }

    /// <summary>Отзывает токен с возможностью указать заменяющий токен.</summary>
    /// <param name="replacedByToken">Значение нового токена при ротации.</param>
    public void Revoke(string? replacedByToken = null)
    {
        if (RevokedAtUtc is not null) throw new InvalidOperationException("Токен уже отозван.");
        RevokedAtUtc = DateTime.UtcNow;
        ReplacedByToken = replacedByToken;
    }
}
