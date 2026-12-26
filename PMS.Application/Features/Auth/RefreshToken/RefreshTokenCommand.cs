using MediatR;

using PMS.Application.Common;

namespace PMS.Application.Features.Auth.RefreshToken;

/// <summary>
/// Команда обновления access-токена по refresh-токену.
/// </summary>
/// <param name="RefreshToken">Значение refresh-токена.</param>
public sealed record RefreshTokenCommand(string RefreshToken)
    : IRequest<Result<RefreshTokenResult>>;

/// <summary>
/// Результат обновления токена.
/// </summary>
/// <param name="AccessToken">Новый access-токен.</param>
/// <param name="RefreshToken">Новый refresh-токен (ротация).</param>
/// <param name="ExpiresIn">Срок действия access-токена в секундах.</param>
public sealed record RefreshTokenResult(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn);
