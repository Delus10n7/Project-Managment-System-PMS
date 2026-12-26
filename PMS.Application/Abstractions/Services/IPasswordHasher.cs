namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Сервис хеширования и проверки паролей.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Вычисляет хеш пароля.</summary>
    /// <param name="password">Пароль в открытом виде.</param>
    string Hash(string password);

    /// <summary>Проверяет соответствие пароля хешу.</summary>
    /// <param name="password">Пароль в открытом виде.</param>
    /// <param name="passwordHash">Хеш пароля.</param>
    bool Verify(string password, string passwordHash);
}
