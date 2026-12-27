using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Domain.Entities;
using PMS.Infrastructure.Authentication;
using PMS.Infrastructure.Persistence;
using PMS.Infrastructure.Persistence.Repositories;
using PMS.Infrastructure.Services;

namespace PMS.Infrastructure;

/// <summary>
/// Методы регистрации компонентов инфраструктурного слоя в DI-контейнере.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует контекст EF Core, репозитории и сервисы инфраструктуры.
    /// JWT-аутентификация (AddAuthentication/AddJwtBearer) регистрируется
    /// отдельно в слое API — это HTTP-специфика.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Та же коллекция сервисов для продолжения настройки.</returns>
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, если строка подключения <c>DefaultConnection</c> не задана.
    /// </exception>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "Не найдена строка подключения 'DefaultConnection'. Проверьте appsettings.json.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // --- Настройки JWT (читаются JwtTokenService) ---
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        // --- Репозитории ---
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ITimeEntryRepository, TimeEntryRepository>();
        services.AddScoped<IWorkTaskRepository, WorkTaskRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // --- Сервисы ---
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        // PasswordHasher<User> из ASP.NET Core Identity — без состояния.
        services.AddScoped<Microsoft.AspNetCore.Identity.IPasswordHasher<User>,
            Microsoft.AspNetCore.Identity.PasswordHasher<User>>();
        services.AddScoped<IPasswordHasher, AspNetCorePasswordHasher>();

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuditService, NullAuditService>();

        return services;
    }
}
