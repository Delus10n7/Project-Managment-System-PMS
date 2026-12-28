using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTasks.CreateWorkTask;

/// <summary>
/// Команда создания рабочей задачи.
/// Доступна только ролям <c>Administrator</c> и <c>ProjectManager</c>.
/// </summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Title">Заголовок.</param>
/// <param name="Description">Описание.</param>
/// <param name="AssigneeId">Идентификатор исполнителя.</param>
/// <param name="ProjectStageId">Идентификатор этапа проекта.</param>
/// <param name="WorkTaskTypeId">Идентификатор типа задачи.</param>
/// <param name="Deadline">Крайний срок.</param>
/// <param name="EstimatedHours">Оценка трудозатрат в часах.</param>
/// <param name="Priority">Приоритет (по умолчанию <see cref="WorkTaskPriority.Normal"/>).</param>
/// <param name="ParentWorkTaskId">Идентификатор родительской задачи.</param>
public sealed record CreateWorkTaskCommand(
    Guid ProjectId,
    string Title,
    string? Description = null,
    Guid? AssigneeId = null,
    Guid? ProjectStageId = null,
    Guid? WorkTaskTypeId = null,
    DateOnly? Deadline = null,
    decimal? EstimatedHours = null,
    WorkTaskPriority Priority = WorkTaskPriority.Normal,
    Guid? ParentWorkTaskId = null) : IRequest<Result<WorkTaskResult>>;
