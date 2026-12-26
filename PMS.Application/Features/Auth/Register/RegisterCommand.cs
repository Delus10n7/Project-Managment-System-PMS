using MediatR;

using PMS.Application.Common;

namespace PMS.Application.Features.Auth.Register;

/// <summary>
/// Команда регистрации нового пользователя.
/// Роль всегда назначается <see cref="PMS.Domain.Enums.UserRole.Employee"/>:
/// выдача глобальных ролей — ответственность администратора
/// (требование ТЗ, блок «Администрирование»).
/// </summary>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Email">Электронная почта.</param>
/// <param name="Password">Пароль в открытом виде.</param>
public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password) : IRequest<Result<RegisterResult>>;

/// <summary>
/// Результат регистрации пользователя.
/// </summary>
/// <param name="UserId">Идентификатор созданного пользователя.</param>
/// <param name="AccessToken">Access-токен JWT.</param>
/// <param name="RefreshToken">Refresh-токен.</param>
/// <param name="ExpiresIn">Срок действия access-токена в секундах.</param>
public sealed record RegisterResult(
    Guid UserId,
    string AccessToken,
    string RefreshToken,
    int ExpiresIn);
