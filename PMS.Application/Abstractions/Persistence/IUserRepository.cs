using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий пользователей системы.
/// </summary>
public interface IUserRepository
{
    /// <summary>Возвращает пользователя по идентификатору.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Возвращает пользователя по адресу электронной почты.</summary>
    /// <param name="email">Электронная почта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>Возвращает пользователя с загруженными refresh-токенами.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<User?> GetWithRefreshTokensAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Проверяет, занят ли адрес электронной почты.</summary>
    /// <param name="email">Электронная почта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);

    /// <summary>Добавляет пользователя.</summary>
    /// <param name="user">Пользователь.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(User user, CancellationToken cancellationToken);

    /// <summary>Обновляет пользователя.</summary>
    /// <param name="user">Пользователь.</param>
    void Update(User user);
}
