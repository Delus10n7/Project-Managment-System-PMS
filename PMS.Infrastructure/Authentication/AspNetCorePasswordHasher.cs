using Microsoft.AspNetCore.Identity;

using PMS.Application.Abstractions.Services;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Authentication;

/// <summary>
/// Хеширование и проверка паролей на основе <see cref="PasswordHasher{TUser}"/>
/// из ASP.NET Core Identity (PBKDF2, стандарт OWASP-совместимых параметров).
/// </summary>
public sealed class AspNetCorePasswordHasher : IPasswordHasher
{
    private static readonly User DummyUser = new(
        "dummy", "dummy", "dummy@dummy.local", UserRole.Employee);

    private readonly Microsoft.AspNetCore.Identity.IPasswordHasher<User> _inner;

    /// <summary>Создаёт сервис.</summary>
    /// <param name="inner">Внутренний <see cref="PasswordHasher{TUser}"/>.</param>
    public AspNetCorePasswordHasher(Microsoft.AspNetCore.Identity.IPasswordHasher<User> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <inheritdoc />
    public string Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Пароль обязателен.", nameof(password));
        return _inner.HashPassword(DummyUser, password);
    }

    /// <inheritdoc />
    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(passwordHash))
            return false;

        var result = _inner.VerifyHashedPassword(DummyUser, passwordHash, password);
        return result != PasswordVerificationResult.Failed;
    }
}
