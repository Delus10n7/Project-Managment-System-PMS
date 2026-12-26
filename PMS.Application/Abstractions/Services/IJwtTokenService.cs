using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Сервис генерации access-токенов JWT.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>Генерирует access-токен для пользователя.</summary>
    /// <param name="user">Пользователь.</param>
    /// <returns>Строка JWT.</returns>
    string GenerateAccessToken(User user);

    /// <summary>Возвращает срок действия access-токена в секундах.</summary>
    int AccessTokenLifetimeSeconds { get; }
}
