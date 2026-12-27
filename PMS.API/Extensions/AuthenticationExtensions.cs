using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using PMS.Infrastructure.Authentication;

namespace PMS.API.Extensions;

/// <summary>
/// Настройка JWT-аутентификации и авторизации.
/// </summary>
public static class AuthenticationExtensions
{
    /// <summary>
    /// Регистрирует JWT-аутентификацию и авторизацию по секции <c>Jwt</c> конфигурации.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Та же коллекция сервисов для продолжения настройки.</returns>
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, если секция <c>Jwt</c> не найдена или ключ короче 32 байт.
    /// </exception>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "Секция конфигурации 'Jwt' не найдена в appsettings.json.");

        if (string.IsNullOrWhiteSpace(jwt.Key) || Encoding.UTF8.GetByteCount(jwt.Key) < 32)
            throw new InvalidOperationException(
                "Jwt:Key должен содержать минимум 32 байта (256 бит) для HS256.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    // Небольшой допуск на расхождение часов клиент/сервер.
                    ClockSkew = TimeSpan.FromMinutes(1),
                };
            });

        services.AddAuthorization();
        return services;
    }
}
