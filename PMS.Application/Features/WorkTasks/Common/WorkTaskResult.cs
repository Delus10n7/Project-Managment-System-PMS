using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTasks.Common;

/// <summary>
/// Проекция рабочей задачи для возврата в API и для NSwag-клиента.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="ProjectStageId">Идентификатор этапа (если задан).</param>
/// <param name="SprintId">Идентификатор спринта (если задан).</param>
/// <param name="ParentWorkTaskId">Идентификатор родительской задачи (если задан).</param>
/// <param name="Title">Заголовок.</param>
/// <param name="Description">Описание.</param>
/// <param name="AssigneeId">Исполнитель.</param>
/// <param name="PlannedStartDate">Плановая дата начала.</param>
/// <param name="PlannedEndDate">Плановая дата окончания.</param>
/// <param name="Deadline">Крайний срок.</param>
/// <param name="EstimatedHours">Оценка в часах.</param>
/// <param name="Priority">Приоритет.</param>
/// <param name="Status">Текущее состояние.</param>
/// <param name="CompletedAtUtc">Момент завершения в UTC.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент последнего изменения в UTC.</param>
public sealed record WorkTaskResult(
    Guid Id,
    Guid ProjectId,
    Guid? ProjectStageId,
    Guid? SprintId,
    Guid? ParentWorkTaskId,
    string Title,
    string? Description,
    Guid? AssigneeId,
    DateOnly? PlannedStartDate,
    DateOnly? PlannedEndDate,
    DateOnly? Deadline,
    decimal? EstimatedHours,
    WorkTaskPriority Priority,
    WorkTaskStatus Status,
    DateTime? CompletedAtUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в результат сценария.</summary>
    /// <param name="task">Рабочая задача.</param>
    public static WorkTaskResult From(WorkTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return new WorkTaskResult(
            task.Id,
            task.ProjectId,
            task.ProjectStageId,
            task.SprintId,
            task.ParentWorkTaskId,
            task.Title,
            task.Description,
            task.AssigneeId,
            task.PlannedStartDate,
            task.PlannedEndDate,
            task.Deadline,
            task.EstimatedHours,
            task.Priority,
            task.Status,
            task.CompletedAtUtc,
            task.CreatedAtUtc,
            task.UpdatedAtUtc);
    }
}
