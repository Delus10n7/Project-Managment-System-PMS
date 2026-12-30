using PMS.Application.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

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

    /// <summary>
    /// Возвращает страницу пользователей с опциональной фильтрацией.
    /// Записи включают навигацию <see cref="User.Position"/>.
    /// </summary>
    /// <param name="search">Поиск по имени/фамилии/email (подстрока, без учёта регистра).</param>
    /// <param name="role">Фильтр по роли.</param>
    /// <param name="isActive">Фильтр по активности.</param>
    /// <param name="page">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<PagedResult<User>> GetPagedAsync(
        string? search,
        UserRole? role,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, есть ли в системе другой активный администратор,
    /// отличный от <paramref name="excludeUserId"/>.
    /// Используется для защиты от «снятия последнего администратора».
    /// </summary>
    /// <param name="excludeUserId">Пользователь, которого нужно исключить из подсчёта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<bool> HasOtherAdminAsync(Guid excludeUserId, CancellationToken cancellationToken);

    /// <summary>Добавляет пользователя.</summary>
    /// <param name="user">Пользователь.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(User user, CancellationToken cancellationToken);

    /// <summary>Обновляет пользователя.</summary>
    /// <param name="user">Пользователь.</param>
    void Update(User user);
}
