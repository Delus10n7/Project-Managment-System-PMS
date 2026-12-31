using System.Collections.Concurrent;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;

namespace PMS.API.Services;

/// <summary>
/// Фоновый сервис периодической проверки дедлайнов задач и рассылки
/// уведомлений назначенным исполнителям через <see cref="INotificationService"/>.
/// </summary>
/// <remarks>
/// Логика:
/// <list type="bullet">
/// <item>Проходит каждые <see cref="CheckInterval"/>.</item>
/// <item>Запрашивает задачи с дедлайном в окне
/// <c>[today - OverdueLookbackDays .. today + ApproachingLookaheadDays]</c>,
/// в статусах, отличных от Completed/Cancelled, с назначенным исполнителем.</item>
/// <item>Дедлайн &lt; today → тип <see cref="DeadlineNotification.OverdueType"/>.</item>
/// <item>Иначе → тип <see cref="DeadlineNotification.ApproachingType"/>.</item>
/// <item>Повторно одному и тому же получателю по той же задаче и типу
/// не отправляет раньше <see cref="ApproachingCooldown"/> /
/// <see cref="OverdueCooldown"/> (антиспам в памяти процесса).</item>
/// </list>
/// </remarks>
public sealed class DeadlineNotificationBackgroundService : BackgroundService
{
    /// <summary>Интервал между проверками.</summary>
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(15);

    /// <summary>Cooldown для уведомлений «приближается».</summary>
    private static readonly TimeSpan ApproachingCooldown = TimeSpan.FromHours(12);

    /// <summary>Cooldown для уведомлений «просрочено».</summary>
    private static readonly TimeSpan OverdueCooldown = TimeSpan.FromHours(24);

    /// <summary>На сколько дней назад смотреть для просроченных задач.</summary>
    private const int OverdueLookbackDays = 1;

    /// <summary>На сколько дней вперёд смотреть для приближающихся.</summary>
    private const int ApproachingLookaheadDays = 1;

    /// <summary>Начальная задержка перед первым запуском (дать приложению стартовать).</summary>
    private static readonly TimeSpan StartupDelay = TimeSpan.FromSeconds(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly INotificationService _notifications;
    private readonly IDateTimeProvider _clock;
    private readonly ILogger<DeadlineNotificationBackgroundService> _logger;

    // Ключ — (TaskId, UserId, Type); значение — момент последней отправки.
    // Хранится в памяти процесса: при рестарте сбрасывается, уведомления
    // могут быть отправлены повторно. Для НИР приемлемо.
    private readonly ConcurrentDictionary<(Guid TaskId, Guid UserId, string Type), DateTime> _lastSent = new();

    // Защита от одновременного запуска фонового цикла и ручного триггера.
    private readonly SemaphoreSlim _runLock = new(1, 1);

    /// <summary>Создаёт сервис.</summary>
    public DeadlineNotificationBackgroundService(
        IServiceScopeFactory scopeFactory,
        INotificationService notifications,
        IDateTimeProvider clock,
        ILogger<DeadlineNotificationBackgroundService> logger)
    {
        ArgumentNullException.ThrowIfNull(scopeFactory);
        ArgumentNullException.ThrowIfNull(notifications);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(logger);
        _scopeFactory = scopeFactory;
        _notifications = notifications;
        _clock = clock;
        _logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try { await Task.Delay(StartupDelay, stoppingToken); }
        catch (OperationCanceledException) { return; }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в фоновой проверке дедлайнов");
            }

            try { await Task.Delay(CheckInterval, stoppingToken); }
            catch (OperationCanceledException) { return; }
        }
    }

    /// <summary>
    /// Выполняет одну проверку дедлайнов и рассылку уведомлений.
    /// Публичный метод — для ручного триггера через admin-эндпоинт.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await _runLock.WaitAsync(cancellationToken);
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var tasks = scope.ServiceProvider.GetRequiredService<IWorkTaskRepository>();

            var today = _clock.UtcToday;
            var from = today.AddDays(-OverdueLookbackDays);
            var to = today.AddDays(ApproachingLookaheadDays);
            var now = _clock.UtcNow;

            var candidates = await tasks.GetNotifiableWithDeadlineInRangeAsync(from, to, cancellationToken);

            var sentCount = 0;
            foreach (var task in candidates)
            {
                if (!task.AssigneeId.HasValue || !task.Deadline.HasValue)
                    continue;

                var isOverdue = task.Deadline.Value < today;
                var type = isOverdue
                    ? DeadlineNotification.OverdueType
                    : DeadlineNotification.ApproachingType;
                var cooldown = isOverdue ? OverdueCooldown : ApproachingCooldown;
                var userId = task.AssigneeId.Value;

                if (!TryClaimSlot(task.Id, userId, type, now, cooldown))
                    continue;

                var payload = new DeadlineNotification(
                    task.Id,
                    task.Title,
                    task.Deadline.Value,
                    task.ProjectId,
                    type,
                    now);

                try
                {
                    await _notifications.NotifyDeadlineAsync(userId, payload, cancellationToken);
                    sentCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Не удалось отправить уведомление о задаче {TaskId} пользователю {UserId}",
                        task.Id, userId);
                    // Снимаем отметку, чтобы следующая попытка снова отправила.
                    _lastSent.TryRemove((task.Id, userId, type), out _);
                }
            }

            _logger.LogInformation(
                "Проверка дедлайнов завершена: кандидатов {Candidates}, отправлено {Sent}",
                candidates.Count, sentCount);
        }
        finally
        {
            _runLock.Release();
        }
    }

    /// <summary>
    /// Пытается «забронировать» слот отправки: возвращает <c>true</c>,
    /// если с прошлой отправки прошло не меньше <paramref name="cooldown"/>.
    /// </summary>
    private bool TryClaimSlot(
        Guid taskId, Guid userId, string type, DateTime now, TimeSpan cooldown)
    {
        var key = (taskId, userId, type);
        if (_lastSent.TryGetValue(key, out var last) && now - last < cooldown)
            return false;

        _lastSent[key] = now;
        return true;
    }
}
