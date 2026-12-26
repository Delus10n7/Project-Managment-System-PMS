using System.Security.Cryptography;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Auth.Register;

/// <summary>
/// Обработчик команды регистрации пользователя.
/// </summary>
internal sealed class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, Result<RegisterResult>>
{
    private const int RefreshTokenLifetimeDays = 30;

    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public RegisterCommandHandler(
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
    public async Task<Result<RegisterResult>> Handle(
        RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await _users.EmailExistsAsync(normalizedEmail, cancellationToken))
            return Result<RegisterResult>.Fail(Errors.Conflict("Пользователь с таким email уже существует."));

        var user = new User(request.FirstName, request.LastName, normalizedEmail, request.Role);
        user.SetPasswordHash(_passwordHasher.Hash(request.Password));

        var refreshValue = GenerateRefreshTokenValue();
        var refreshExpiresAt = _clock.UtcNow.AddDays(RefreshTokenLifetimeDays);
        var refreshEntity = new RefreshToken(user.Id, refreshValue, refreshExpiresAt);

        user.AddRefreshToken(refreshEntity);

        await _users.AddAsync(user, cancellationToken);
        await _refreshTokens.AddAsync(refreshEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = _jwt.GenerateAccessToken(user);

        return Result<RegisterResult>.Success(new RegisterResult(
            user.Id,
            accessToken,
            refreshValue,
            _jwt.AccessTokenLifetimeSeconds));
    }

    /// <summary>Генерирует криптографически стойкое значение refresh-токена.</summary>
    private static string GenerateRefreshTokenValue()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}
