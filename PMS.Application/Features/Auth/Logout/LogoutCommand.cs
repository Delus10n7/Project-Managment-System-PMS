using MediatR;

using PMS.Application.Common;

namespace PMS.Application.Features.Auth.Logout;

/// <summary>
/// Команда выхода пользователя из системы.
/// </summary>
/// <param name="RefreshToken">Значение refresh-токена для отзыва.</param>
public sealed record LogoutCommand(string RefreshToken)
    : IRequest<Result<bool>>;
