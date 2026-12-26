using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий refresh-токенов пользователей.
/// </summary>
public interface IRefreshTokenRepository
{
    /// <summary>Возвращает refresh-токен по его значению.</summary>
    /// <param name="token">Значение токена.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken);

    /// <summary>Добавляет refresh-токен.</summary>
    /// <param name="token">Токен.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(RefreshToken token, CancellationToken cancellationToken);

    /// <summary>Обновляет refresh-токен.</summary>
    /// <param name="token">Токен.</param>
    void Update(RefreshToken token);
}
