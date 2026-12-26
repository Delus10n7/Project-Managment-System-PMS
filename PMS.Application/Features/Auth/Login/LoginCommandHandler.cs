using System.Security.Cryptography;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Auth.Login;

/// <summary>
/// Обработчик команды входа пользователя.
/// </summary>
internal sealed class LoginCommandHandler
    : IRequestHandler<LoginCommand, Result<LoginResult>>
{
    private const int RefreshTokenLifetimeDays = 30;

    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public LoginCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwt,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<LoginResult>> Handle(
        LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(normalizedEmail, cancellationToken);

        // Намеренно возвращаем одну и ту же ошибку для «пользователь не найден»
        // и «неверный пароль», чтобы не раскрывать информацию о существовании email.
        if (user is null || user.PasswordHash is null ||
            !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<LoginResult>.Fail(Errors.Unauthorized("Неверный email или пароль."));

        if (!user.IsActive)
            return Result<LoginResult>.Fail(Errors.Forbidden("Учётная запись деактивирована."));

        var refreshValue = GenerateRefreshTokenValue();
        var refreshEntity = new RefreshToken(
            user.Id, refreshValue, _clock.UtcNow.AddDays(RefreshTokenLifetimeDays));

        // RefreshToken — самостоятельный агрегат; хранение через IRefreshTokenRepository.
        await _refreshTokens.AddAsync(refreshEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<LoginResult>.Success(new LoginResult(
            user.Id,
            _jwt.GenerateAccessToken(user),
            refreshValue,
            _jwt.AccessTokenLifetimeSeconds));
    }

    /// <summary>Генерирует криптографически стойкое значение refresh-токена.</summary>
    private static string GenerateRefreshTokenValue()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}
