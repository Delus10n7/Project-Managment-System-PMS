using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;

namespace PMS.Application.Features.Auth.Logout;

/// <summary>
/// Обработчик команды выхода. Отзывает указанный refresh-токен.
/// </summary>
internal sealed class LogoutCommandHandler
    : IRequestHandler<LogoutCommand, Result<bool>>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork unitOfWork)
    {
        _refreshTokens = refreshTokens;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<bool>> Handle(
        LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await _refreshTokens.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (token is null || !token.IsActive)
            // Идемпотентный выход: не считаем ошибкой отсутствие активного токена.
            return Result<bool>.Success(true);

        token.Revoke();
        _refreshTokens.Update(token);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
