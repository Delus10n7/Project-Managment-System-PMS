using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PMS.API.Hubs;

/// <summary>
/// SignalR-хаб для push-уведомлений пользователей.
/// Авторизация — обязательна: клиент передаёт JWT в query-параметре
/// <c>access_token</c> (обрабатывается в <see cref="Extensions.AuthenticationExtensions"/>).
/// Методов «клиент → сервер» не объявлено — хаб используется только
/// для серверной push-рассылки.
/// </summary>
[Authorize]
public sealed class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    /// <summary>Создаёт хаб.</summary>
    /// <param name="logger">Логгер.</param>
    public NotificationHub(ILogger<NotificationHub> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <inheritdoc />
    public override Task OnConnectedAsync()
    {
        _logger.LogInformation(
            "SignalR: пользователь {UserId} подключился. ConnectionId={ConnectionId}",
            Context.UserIdentifier, Context.ConnectionId);
        return base.OnConnectedAsync();
    }

    /// <inheritdoc />
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation(
            "SignalR: пользователь {UserId} отключился. ConnectionId={ConnectionId}",
            Context.UserIdentifier, Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
}
