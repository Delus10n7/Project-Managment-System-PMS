using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using PMS.Application.Abstractions.Services;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Authentication;

/// <summary>
/// Сервис генерации access-токенов JWT на основе <see cref="JwtOptions"/>.
/// </summary>
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;
    private readonly IDateTimeProvider _clock;

    /// <summary>Создаёт сервис.</summary>
    /// <param name="options">Настройки JWT.</param>
    /// <param name="clock">Провайдер времени.</param>
    public JwtTokenService(IOptions<JwtOptions> options, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(clock);

        _options = options.Value;
        _clock = clock;

        if (string.IsNullOrWhiteSpace(_options.Key) || Encoding.UTF8.GetByteCount(_options.Key) < 32)
            throw new InvalidOperationException(
                "Jwt:Key должен содержать минимум 32 байта (256 бит) для HS256.");
        if (string.IsNullOrWhiteSpace(_options.Issuer))
            throw new InvalidOperationException("Jwt:Issuer обязателен.");
        if (string.IsNullOrWhiteSpace(_options.Audience))
            throw new InvalidOperationException("Jwt:Audience обязателен.");
        if (_options.AccessTokenLifetimeMinutes <= 0)
            throw new InvalidOperationException(
                "Jwt:AccessTokenLifetimeMinutes должен быть положительным.");
    }

    /// <inheritdoc />
    public int AccessTokenLifetimeSeconds => _options.AccessTokenLifetimeMinutes * 60;

    /// <inheritdoc />
    public string GenerateAccessToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var claims = new List<Claim>
        {
            // Стандартные claims JWT (используются в JwtBearer-валидации).
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            // ASP.NET Core claims — из них читает CurrentUserService.
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Email),
            new(ClaimTypes.Role, user.Role.ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: _clock.UtcNow,
            expires: _clock.UtcNow.AddMinutes(_options.AccessTokenLifetimeMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
