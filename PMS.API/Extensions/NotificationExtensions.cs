using Microsoft.AspNetCore.SignalR;

using PMS.API.Hubs;
using PMS.API.Services;
using PMS.Application.Abstractions.Services;

namespace PMS.API.Extensions;

/// <summary>
/// Регистрация SignalR-хаба, сервиса уведомлений и фонового сервиса дедлайнов.
/// </summary>
public static class NotificationExtensions
{
    /// <summary>
    /// Регистрирует:
    /// <list type="bullet">
    /// <item>SignalR (<c>AddSignalR</c>);</item>
    /// <item>свой <see cref="IUserIdProvider"/> — для адресной рассылки по
    /// <c>ClaimTypes.NameIdentifier</c>;</item>
    /// <item><see cref="INotificationService"/> → <see cref="SignalRNotificationService"/>;</item>
    /// <item>фоновый сервис проверки дедлайнов
    /// (<see cref="DeadlineNotificationBackgroundService"/>).</item>
    /// </list>
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Та же коллекция сервисов.</returns>
    public static IServiceCollection AddNotifications(this IServiceCollection services)
    {
        services.AddSignalR();

        // Используем собственную реализацию, чтобы явно зафиксировать,
        // из какого claim берётся идентификатор пользователя.
        services.AddSingleton<IUserIdProvider, NameIdentifierUserIdProvider>();

        services.AddSingleton<INotificationService, SignalRNotificationService>();

        // Регистрируем конкретный тип, чтобы контроллер мог вызвать RunOnceAsync
        // вручную (для тестирования).
        services.AddSingleton<DeadlineNotificationBackgroundService>();
        services.AddHostedService(sp =>
            sp.GetRequiredService<DeadlineNotificationBackgroundService>());

        return services;
    }
}
