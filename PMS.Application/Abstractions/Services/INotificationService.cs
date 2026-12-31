namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Абстракция сервиса push-уведомлений пользователю в реальном времени.
/// Реализация на стороне API использует SignalR.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Отправляет пользователю уведомление о приближающемся или просроченном
    /// дедлайне задачи. Если пользователь не подключён к хабу — вызов
    /// завершается успешно, но уведомление не доставляется.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя-получателя.</param>
    /// <param name="notification">Данные уведомления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task NotifyDeadlineAsync(
        Guid userId, DeadlineNotification notification, CancellationToken cancellationToken);
}
