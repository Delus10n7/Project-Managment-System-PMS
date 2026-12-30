using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Sprints.Common;

/// <summary>Проекция спринта.</summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="Goal">Цель.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Дата окончания.</param>
/// <param name="Status">Текущее состояние.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент изменения в UTC.</param>
public sealed record SprintResult(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Goal,
    DateOnly StartDate,
    DateOnly EndDate,
    SprintStatus Status,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="sprint">Спринт.</param>
    public static SprintResult From(Sprint sprint)
    {
        ArgumentNullException.ThrowIfNull(sprint);
        return new SprintResult(
            sprint.Id,
            sprint.ProjectId,
            sprint.Name,
            sprint.Goal,
            sprint.StartDate,
            sprint.EndDate,
            sprint.Status,
            sprint.CreatedAtUtc,
            sprint.UpdatedAtUtc);
    }
}
