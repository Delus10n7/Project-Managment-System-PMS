using MediatR;

using PMS.Application.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Auth.Register;

/// <summary>
/// Команда регистрации нового пользователя.
/// </summary>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Email">Электронная почта.</param>
/// <param name="Password">Пароль в открытом виде.</param>
/// <param name="Role">Системная роль.</param>
public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    UserRole Role = UserRole.Employee) : IRequest<Result<RegisterResult>>;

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
