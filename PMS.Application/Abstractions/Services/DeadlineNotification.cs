namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Уведомление о приближающемся или просроченном дедлайне задачи.
/// Сериализуется SignalR клиенту как payload метода <c>DeadlineNotification</c>.
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="Title">Заголовок задачи.</param>
/// <param name="Deadline">Крайний срок.</param>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Type">
/// Тип уведомления: <c>Approaching</c> — дедлайн в ближайшие 24 часа;
/// <c>Overdue</c> — дедлайн уже прошёл.
/// </param>
/// <param name="OccurredAtUtc">Момент генерации уведомления в UTC.</param>
public sealed record DeadlineNotification(
    Guid WorkTaskId,
    string Title,
    DateOnly Deadline,
    Guid ProjectId,
    string Type,
    DateTime OccurredAtUtc)
{
    /// <summary>Тип: дедлайн приближается.</summary>
    public const string ApproachingType = "Approaching";

    /// <summary>Тип: дедлайн просрочен.</summary>
    public const string OverdueType = "Overdue";
}
