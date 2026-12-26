using MediatR;

using PMS.Application.Common;

namespace PMS.Application.Features.Auth.Login;

/// <summary>
/// Команда входа пользователя в систему.
/// </summary>
/// <param name="Email">Электронная почта.</param>
/// <param name="Password">Пароль в открытом виде.</param>
public sealed record LoginCommand(string Email, string Password)
    : IRequest<Result<LoginResult>>;

/// <summary>
/// Результат успешного входа.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="AccessToken">Access-токен JWT.</param>
/// <param name="RefreshToken">Refresh-токен.</param>
/// <param name="ExpiresIn">Срок действия access-токена в секундах.</param>
public sealed record LoginResult(
    Guid UserId,
    string AccessToken,
    string RefreshToken,
    int ExpiresIn);
