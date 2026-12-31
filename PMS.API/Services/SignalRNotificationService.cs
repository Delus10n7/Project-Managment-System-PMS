using Microsoft.AspNetCore.SignalR;

using PMS.API.Hubs;
using PMS.Application.Abstractions.Services;

namespace PMS.API.Services;

/// <summary>
/// Реализация <see cref="INotificationService"/> на SignalR.
/// Отправляет уведомление адресно пользователю через
/// <c>IHubContext&lt;NotificationHub&gt;.Clients.User(userId)</c>.
/// </summary>
internal sealed class SignalRNotificationService : INotificationService
{
    /// <summary>Имя метода-подписчика на стороне клиента.</summary>
    public const string DeadlineNotificationMethod = "DeadlineNotification";

    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<SignalRNotificationService> _logger;

    /// <summary>Создаёт сервис.</summary>
    /// <param name="hubContext">Контекст хаба для адресной отправки.</param>
    /// <param name="logger">Логгер.</param>
    public SignalRNotificationService(
        IHubContext<NotificationHub> hubContext,
        ILogger<SignalRNotificationService> logger)
    {
        ArgumentNullException.ThrowIfNull(hubContext);
        ArgumentNullException.ThrowIfNull(logger);
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task NotifyDeadlineAsync(
        Guid userId, DeadlineNotification notification, CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Идентификатор пользователя обязателен.", nameof(userId));
        ArgumentNullException.ThrowIfNull(notification);

        // Если пользователь не подключён — SendAsync завершится без ошибки,
        // уведомление просто не дойдёт. Это нормально для best-effort push.
        await _hubContext.Clients
            .User(userId.ToString())
            .SendAsync(DeadlineNotificationMethod, notification, cancellationToken);

        _logger.LogInformation(
            "SignalR: отправлено уведомление {Type} о задаче {TaskId} пользователю {UserId}",
            notification.Type, notification.WorkTaskId, userId);
    }
}
