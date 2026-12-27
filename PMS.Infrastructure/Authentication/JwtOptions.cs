namespace PMS.Infrastructure.Authentication;

/// <summary>
/// Настройки генерации и валидации JWT-токенов.
/// Заполняется из секции <c>Jwt</c> конфигурации приложения.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>Имя секции конфигурации.</summary>
    public const string SectionName = "Jwt";

    /// <summary>Симметричный ключ подписи. Минимум 32 байта (256 бит) для HS256.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Издатель токена (<c>iss</c>).</summary>
    public string Issuer { get; init; } = string.Empty;

    /// <summary>Получатель токена (<c>aud</c>).</summary>
    public string Audience { get; init; } = string.Empty;

    /// <summary>Время жизни access-токена в минутах.</summary>
    public int AccessTokenLifetimeMinutes { get; init; } = 15;
}
