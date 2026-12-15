using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PMS.Infrastructure.Persistence;

namespace PMS.Infrastructure;

/// <summary>
/// Методы регистрации компонентов инфраструктурного слоя в DI-контейнере.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует контекст EF Core и SQL Server provider.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <param name="configuration">Конфигурация приложения, содержащая строку подключения.</param>
    /// <returns>Та же коллекция сервисов для продолжения настройки.</returns>
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, если строка подключения DefaultConnection не задана.
    /// </exception>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не найдена строка подключения 'DefaultConnection'. Проверьте appsettings.json.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
