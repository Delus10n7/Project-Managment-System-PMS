using System.Security.Cryptography;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Auth.TokenRefresh;

/// <summary>
/// Обработчик команды обновления токена.
/// Реализует ротацию refresh-токенов: старый отзывается, выдаётся новый.
/// </summary>
internal sealed class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResult>>
{
    private const int RefreshTokenLifetimeDays = 30;

    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUserRepository _users;
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IUserRepository users,
        IJwtTokenService jwt,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _refreshTokens = refreshTokens;
        _users = users;
        _jwt = jwt;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<RefreshTokenResult>> Handle(
        RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var token = await _refreshTokens.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (token is null || !token.IsActive)
            return Result<RefreshTokenResult>.Fail(
                Errors.Unauthorized("Refresh-токен недействителен."));

        var user = await _users.GetByIdAsync(token.UserId, cancellationToken);
        if (user is null || !user.IsActive)
            return Result<RefreshTokenResult>.Fail(
                Errors.Unauthorized("Пользователь недоступен."));

        // Ротация: отзываем старый токен с указанием замены.
        var newRefreshValue = GenerateRefreshTokenValue();
        token.Revoke(newRefreshValue);

        var newRefresh = new RefreshToken(
            user.Id, newRefreshValue, _clock.UtcNow.AddDays(RefreshTokenLifetimeDays));

        // RefreshToken — самостоятельный агрегат: сохраняем через IRefreshTokenRepository,
        // в навигацию User не добавляем.
        await _refreshTokens.AddAsync(newRefresh, cancellationToken);
        _refreshTokens.Update(token);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RefreshTokenResult>.Success(new RefreshTokenResult(
            _jwt.GenerateAccessToken(user),
            newRefreshValue,
            _jwt.AccessTokenLifetimeSeconds));
    }

    /// <summary>Генерирует криптографически стойкое значение refresh-токена.</summary>
    private static string GenerateRefreshTokenValue()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}
